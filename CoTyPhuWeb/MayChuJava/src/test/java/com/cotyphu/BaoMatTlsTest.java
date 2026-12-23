package com.cotyphu;

import com.cotyphu.config.MaHoaDuLieuAes;
import com.cotyphu.dao.PhongDAO;
import com.cotyphu.model.PhongChoi;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.boot.test.web.server.LocalServerPort;

import javax.net.ssl.SSLContext;
import javax.net.ssl.TrustManagerFactory;
import java.io.InputStream;
import java.net.URI;
import java.net.http.HttpClient;
import java.net.http.HttpRequest;
import java.net.http.HttpResponse;
import java.net.http.WebSocket;
import java.net.http.WebSocketHandshakeException;
import java.security.KeyStore;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.CompletionException;
import java.util.concurrent.CompletionStage;
import java.util.concurrent.TimeUnit;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertInstanceOf;
import static org.junit.jupiter.api.Assertions.assertNotEquals;
import static org.junit.jupiter.api.Assertions.assertNotNull;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.junit.jupiter.api.Assertions.assertTrue;

@SpringBootTest(webEnvironment = SpringBootTest.WebEnvironment.RANDOM_PORT, properties = {
        "server.ssl.enabled=true",
        "server.servlet.session.cookie.secure=true",
        "cotyphu.tls.http-redirect-port=0",
        "cotyphu.db.postgres.url=",
        "cotyphu.db.mssql.url=",
        "cotyphu.db.h2.url=jdbc:h2:mem:test_tls_wss;MODE=MSSQLServer;DATABASE_TO_LOWER=TRUE;DB_CLOSE_DELAY=-1"
})
class BaoMatTlsTest {

    @LocalServerPort
    private int tlsPort;

    @Autowired
    private MaHoaDuLieuAes maHoaDuLieuAes;

    @Autowired
    private PhongDAO phongDAO;

    private SSLContext taoSslContextTinCayKeystore() throws Exception {
        KeyStore ks = KeyStore.getInstance("PKCS12");
        try (InputStream is = getClass().getResourceAsStream("/keystore/cotyphu-tls.p12")) {
            ks.load(is, "CoTyPhu@2026Tls".toCharArray());
        }
        TrustManagerFactory tmf = TrustManagerFactory.getInstance(TrustManagerFactory.getDefaultAlgorithm());
        tmf.init(ks);
        SSLContext ctx = SSLContext.getInstance("TLSv1.3");
        ctx.init(null, tmf.getTrustManagers(), null);
        return ctx;
    }

    @Test
    void xacMinhMaHoaHttpsVaWssTrenTls13VaChongHaCapOrigin() throws Exception {
        SSLContext sslContext = taoSslContextTinCayKeystore();
        var mapper = new ObjectMapper();

        try (HttpClient client = HttpClient.newBuilder().sslContext(sslContext).build()) {
            // 1. Kiểm tra HTTPS đàm phán TLSv1.3, bật HSTS và cờ Cookie Secure + HttpOnly
            HttpRequest regReq = HttpRequest.newBuilder(URI.create("https://localhost:" + tlsPort + "/api/tai-khoan/dang-ky"))
                    .header("Content-Type", "application/json")
                    .POST(HttpRequest.BodyPublishers.ofString("""
                            {"tenDangNhap":"tls_typhu","matKhau":"baomat123","hoTen":"Tỷ Phú TLS","email":"tls@cotyphu.vn"}
                            """))
                    .build();
            HttpResponse<String> regRes = client.send(regReq, HttpResponse.BodyHandlers.ofString());
            assertEquals(200, regRes.statusCode());
            assertEquals("TLSv1.3", regRes.sslSession().orElseThrow().getProtocol());
            assertTrue(regRes.headers().firstValue("Strict-Transport-Security").orElse("").contains("max-age="));
            assertEquals("nosniff", regRes.headers().firstValue("X-Content-Type-Options").orElse(""));
            String setCookie = String.join(";", regRes.headers().allValues("Set-Cookie")).toLowerCase();
            assertTrue(setCookie.contains("secure") && setCookie.contains("httponly"));

            String wsToken = mapper.readTree(regRes.body()).path("wsToken").asText();
            assertTrue(!wsToken.isBlank());

            // 2. Kiểm tra WebSocket Secure (wss://) truyền nhận PING -> PONG được mã hóa qua TLS 1.3
            CompletableFuture<String> pongFuture = new CompletableFuture<>();
            WebSocket ws = client.newWebSocketBuilder()
                    .header("Origin", "https://localhost:" + tlsPort)
                    .buildAsync(
                            URI.create("wss://localhost:" + tlsPort + "/ws/cotyphu?wsToken=" + wsToken),
                            new WebSocket.Listener() {
                                @Override
                                public CompletionStage<?> onText(WebSocket webSocket, CharSequence data, boolean last) {
                                    pongFuture.complete(data.toString());
                                    return WebSocket.Listener.super.onText(webSocket, data, last);
                                }
                            })
                    .join();

            ws.sendText("{\"loai\":\"PING\"}", true).join();
            String pongRaw = pongFuture.get(5, TimeUnit.SECONDS);
            assertEquals("PONG", mapper.readTree(pongRaw).path("loai").asText());
            ws.sendClose(WebSocket.NORMAL_CLOSURE, "done").join();

            // 3. Chống tấn công hạ cấp giao thức: từ chối bắt tay wss:// nếu Origin là http:// không mã hóa
            CompletionException ex = assertThrows(CompletionException.class, () ->
                    client.newWebSocketBuilder()
                            .header("Origin", "http://localhost:" + tlsPort)
                            .buildAsync(
                                    URI.create("wss://localhost:" + tlsPort + "/ws/cotyphu?wsToken=" + wsToken),
                                    new WebSocket.Listener() {})
                            .join()
            );
            WebSocketHandshakeException hsEx = assertInstanceOf(WebSocketHandshakeException.class, ex.getCause());
            assertEquals(403, hsEx.getResponse().statusCode());
        }
    }

    @Test
    void xacMinhMaHoaDuLieuAes256GcmChoMatKhauPhongVaToken() throws Exception {
        // 1. Kiểm tra trực tiếp Cipher AES/GCM/NoPadding (IV ngẫu nhiên & chống sửa đổi thẻ xác thực GCM)
        String secretText = "DiSanVietNam@2026";
        String c1 = maHoaDuLieuAes.maHoa(secretText);
        String c2 = maHoaDuLieuAes.maHoa(secretText);
        assertTrue(c1.startsWith(MaHoaDuLieuAes.PREFIX_AES));
        assertNotEquals(c1, c2);
        assertEquals(secretText, maHoaDuLieuAes.giaiMa(c1));
        assertTrue(maHoaDuLieuAes.xacMinhChuoiBaoMat(secretText, c2));
        assertFalse(maHoaDuLieuAes.xacMinhChuoiBaoMat("SaiMatKhau", c2));

        char lastChar = c1.charAt(c1.length() - 1);
        String tampered = c1.substring(0, c1.length() - 1) + (lastChar == 'A' ? 'B' : 'A');
        assertThrows(IllegalArgumentException.class, () -> maHoaDuLieuAes.giaiMa(tampered));

        // 2. Kiểm tra mật khẩu phòng lưu trong CSDL ở dạng bản mã AES-256-GCM và xác minh khi tham gia phòng qua HTTPS
        SSLContext sslContext = taoSslContextTinCayKeystore();
        var mapper = new ObjectMapper();
        try (HttpClient client = HttpClient.newBuilder().sslContext(sslContext).build()) {
            var hostRes = client.send(HttpRequest.newBuilder(URI.create("https://localhost:" + tlsPort + "/api/tai-khoan/dang-ky"))
                    .header("Content-Type", "application/json")
                    .POST(HttpRequest.BodyPublishers.ofString("""
                            {"tenDangNhap":"aes_host","matKhau":"baomat123","hoTen":"Chủ Phòng AES","email":"host@cotyphu.vn"}
                            """)).build(), HttpResponse.BodyHandlers.ofString());
            String hostToken = mapper.readTree(hostRes.body()).path("wsToken").asText();

            var guestRes = client.send(HttpRequest.newBuilder(URI.create("https://localhost:" + tlsPort + "/api/tai-khoan/dang-ky"))
                    .header("Content-Type", "application/json")
                    .POST(HttpRequest.BodyPublishers.ofString("""
                            {"tenDangNhap":"aes_guest","matKhau":"baomat123","hoTen":"Khách AES","email":"guest@cotyphu.vn"}
                            """)).build(), HttpResponse.BodyHandlers.ofString());
            String guestToken = mapper.readTree(guestRes.body()).path("wsToken").asText();

            var createRes = client.send(HttpRequest.newBuilder(URI.create("https://localhost:" + tlsPort + "/api/phong/tao"))
                    .header("Content-Type", "application/json")
                    .header("X-WS-Token", hostToken)
                    .POST(HttpRequest.BodyPublishers.ofString("""
                            {"tenPhong":"Phòng Khóa AES","matKhauPhong":"KhoBau2026","mucCuocXu":0}
                            """)).build(), HttpResponse.BodyHandlers.ofString());
            assertEquals(200, createRes.statusCode());
            String maCode = mapper.readTree(createRes.body()).path("maCode").asText();

            PhongChoi trongDb = phongDAO.timTheoMaCode(maCode).orElseThrow();
            assertNotNull(trongDb.getMatKhauPhong());
            assertTrue(trongDb.getMatKhauPhong().startsWith("AES:"));
            assertNotEquals("KhoBau2026", trongDb.getMatKhauPhong());
            assertEquals("KhoBau2026", maHoaDuLieuAes.giaiMa(trongDb.getMatKhauPhong()));

            var wrongJoin = client.send(HttpRequest.newBuilder(URI.create("https://localhost:" + tlsPort + "/api/phong/" + maCode + "/tham-gia"))
                    .header("Content-Type", "application/json")
                    .header("X-WS-Token", guestToken)
                    .POST(HttpRequest.BodyPublishers.ofString("{\"matKhauPhong\":\"SaiMatKhau\"}")).build(), HttpResponse.BodyHandlers.ofString());
            assertEquals(403, wrongJoin.statusCode());

            var rightJoin = client.send(HttpRequest.newBuilder(URI.create("https://localhost:" + tlsPort + "/api/phong/" + maCode + "/tham-gia"))
                    .header("Content-Type", "application/json")
                    .header("X-WS-Token", guestToken)
                    .POST(HttpRequest.BodyPublishers.ofString("{\"matKhauPhong\":\"KhoBau2026\"}")).build(), HttpResponse.BodyHandlers.ofString());
            assertEquals(200, rightJoin.statusCode());
        }
    }
}
