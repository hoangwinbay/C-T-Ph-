package com.cotyphu;

import com.fasterxml.jackson.databind.ObjectMapper;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.params.ParameterizedTest;
import org.junit.jupiter.params.provider.ValueSource;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.boot.test.web.server.LocalServerPort;

import java.net.CookieManager;
import java.net.URI;
import java.net.http.HttpClient;
import java.net.http.HttpRequest;
import java.net.http.HttpResponse;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertTrue;

@SpringBootTest(webEnvironment = SpringBootTest.WebEnvironment.RANDOM_PORT, properties = {
        "server.ssl.enabled=false",
        "cotyphu.tls.http-redirect-port=0",
        "cotyphu.db.postgres.url=",
        "cotyphu.db.mssql.url=",
        "cotyphu.db.h2.url=jdbc:h2:mem:test_trang_dang_nhap;MODE=MSSQLServer;DATABASE_TO_LOWER=TRUE;DB_CLOSE_DELAY=-1"
})
class TrangDangNhapTest {
    @LocalServerPort
    private int port;

    @ParameterizedTest
    @ValueSource(strings = {"/", "/index.html"})
    void traTrangDangNhapKhongCanChuyenHuong(String path) throws Exception {
        HttpRequest request = HttpRequest.newBuilder(URI.create("http://localhost:" + port + path)).build();
        try (HttpClient client = HttpClient.newBuilder().followRedirects(HttpClient.Redirect.NEVER).build()) {
            HttpResponse<String> response = client.send(request, HttpResponse.BodyHandlers.ofString());
            assertEquals(200, response.statusCode());
            assertTrue(response.headers().firstValue("Content-Type").orElse("").startsWith("text/html"));
            assertTrue(response.body().contains("id=\"form-dang-nhap\""));
        }
    }

    @Test
    void chiPhienDungTaiKhoanMoiDuocMuaNhanVat() throws Exception {
        var json = new ObjectMapper();
        try (HttpClient client = HttpClient.newBuilder().cookieHandler(new CookieManager()).build()) {
            var catalog = json.readTree(client.send(HttpRequest.newBuilder(uri("/api/xu/cua-hang-nhan-vat")).build(),
                    HttpResponse.BodyHandlers.ofString()).body());
            assertEquals(4, catalog.size());
            for (int i = 0; i < catalog.size(); i++) {
                assertEquals(6 + i, catalog.get(i).path("id").asInt());
                assertEquals(20000, catalog.get(i).path("giaXu").asInt());
            }
            assertEquals(401, post(client, "/api/xu/mua-nhan-vat", "{\"maTaiKhoan\":1,\"nhanVat\":6}").statusCode());
            var dangKy = post(client, "/api/tai-khoan/dang-ky", """
                    {"tenDangNhap":"test_http_shop","matKhau":"test_shop_pw","hoTen":"Shop Test","email":"test_http_shop@example.test"}
                    """);
            assertEquals(200, dangKy.statusCode());
            int ma = json.readTree(dangKy.body()).path("maTaiKhoan").asInt();
            assertEquals(403, post(client, "/api/xu/mua-nhan-vat", "{\"maTaiKhoan\":" + (ma + 1) + ",\"nhanVat\":6}").statusCode());
            String body = "{\"maTaiKhoan\":" + ma + ",\"nhanVat\":6}";
            var mua = post(client, "/api/xu/mua-nhan-vat", body);
            assertEquals(200, mua.statusCode());
            assertEquals(5000, json.readTree(mua.body()).path("soDuXu").asInt());
            assertEquals(204, post(client, "/api/tai-khoan/dang-xuat", "{}").statusCode());
            assertEquals(401, post(client, "/api/xu/mua-nhan-vat", body).statusCode());
        }
    }

    private URI uri(String path) {
        return URI.create("http://localhost:" + port + path);
    }

    private HttpResponse<String> post(HttpClient client, String path, String body) throws Exception {
        return client.send(HttpRequest.newBuilder(uri(path)).header("Content-Type", "application/json")
                .POST(HttpRequest.BodyPublishers.ofString(body)).build(), HttpResponse.BodyHandlers.ofString());
    }
}
