package com.cotyphu.websocket;

import com.cotyphu.controller.TaiKhoanController;
import jakarta.servlet.http.HttpSession;
import jakarta.websocket.server.ServerContainer;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.boot.web.servlet.ServletContextInitializer;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.http.HttpHeaders;
import org.springframework.http.HttpStatus;
import org.springframework.http.server.ServerHttpRequest;
import org.springframework.http.server.ServerHttpResponse;
import org.springframework.http.server.ServletServerHttpRequest;
import org.springframework.web.socket.WebSocketHandler;
import org.springframework.web.socket.config.annotation.EnableWebSocket;
import org.springframework.web.socket.config.annotation.WebSocketConfigurer;
import org.springframework.web.socket.config.annotation.WebSocketHandlerRegistry;
import org.springframework.web.socket.server.HandshakeInterceptor;

import java.net.URI;
import java.net.URLDecoder;
import java.nio.charset.StandardCharsets;
import java.util.Arrays;
import java.util.Locale;
import java.util.Map;
import java.util.Set;
import java.util.stream.Collectors;

@Configuration
@EnableWebSocket
public class CauHinhWebSocket implements WebSocketConfigurer {

    private static final Logger log = LoggerFactory.getLogger(CauHinhWebSocket.class);
    private static final int MAX_BUFFER_BYTES = 64 * 1024;
    private static final long MAX_IDLE_TIMEOUT_MS = 180_000L;

    private final XuLyWebSocket xuLyWebSocket;
    private final XacThucWebSocket xacThucWebSocket;
    private final Set<String> extraAllowedOrigins;

    public CauHinhWebSocket(XuLyWebSocket xuLyWebSocket,
                            XacThucWebSocket xacThucWebSocket,
                            @Value("${cotyphu.ws.allowed-origins:}") String allowedOriginsCsv) {
        this.xuLyWebSocket = xuLyWebSocket;
        this.xacThucWebSocket = xacThucWebSocket;
        this.extraAllowedOrigins = Arrays.stream(allowedOriginsCsv.split(","))
                .map(String::trim)
                .filter(s -> !s.isEmpty())
                .map(s -> s.toLowerCase(Locale.ROOT))
                .collect(Collectors.toUnmodifiableSet());
    }

    @Bean
    public ServletContextInitializer webSocketBufferInitializer() {
        return servletContext -> {
            Object attr = servletContext.getAttribute(ServerContainer.class.getName());
            if (attr instanceof ServerContainer container) {
                container.setDefaultMaxTextMessageBufferSize(MAX_BUFFER_BYTES);
                container.setDefaultMaxBinaryMessageBufferSize(MAX_BUFFER_BYTES);
                container.setDefaultMaxSessionIdleTimeout(MAX_IDLE_TIMEOUT_MS);
            }
        };
    }

    @Override
    public void registerWebSocketHandlers(WebSocketHandlerRegistry registry) {
        registry.addHandler(xuLyWebSocket, "/ws/cotyphu")
                // Kiểm tra Origin động, hạn ngạch kết nối và xác thực người dùng chặt chẽ trong HandshakeInterceptor.
                .setAllowedOriginPatterns("*")
                .addInterceptors(new XacThucHandshakeInterceptor());
    }

    private class XacThucHandshakeInterceptor implements HandshakeInterceptor {
        @Override
        public boolean beforeHandshake(ServerHttpRequest request, ServerHttpResponse response,
                                       WebSocketHandler wsHandler, Map<String, Object> attributes) {
            if (!originHopLe(request)) {
                log.warn("WS_REJECT_ORIGIN origin={} host={}",
                        request.getHeaders().getOrigin(),
                        request.getHeaders().getFirst(HttpHeaders.HOST));
                response.setStatusCode(HttpStatus.FORBIDDEN);
                return false;
            }

            String[] tokenUsedHolder = new String[1];
            Integer maTk = xacThucDanhTinh(request, tokenUsedHolder);
            if (maTk == null) {
                log.warn("WS_REJECT_UNAUTH uri={}", request.getURI().getPath());
                response.setStatusCode(HttpStatus.UNAUTHORIZED);
                return false;
            }

            String clientIp = layDiaChiIp(request);
            if (!xuLyWebSocket.choPhepMoKetNoiMoi(maTk, clientIp)) {
                log.warn("WS_REJECT_CONN_LIMIT tk={} ip={}", maTk, clientIp);
                response.setStatusCode(HttpStatus.TOO_MANY_REQUESTS);
                return false;
            }

            attributes.put(XacThucWebSocket.ATTR_MA_TAI_KHOAN, maTk);
            attributes.put(XacThucWebSocket.ATTR_CLIENT_IP, clientIp);
            if (tokenUsedHolder[0] != null) {
                attributes.put(XacThucWebSocket.ATTR_WS_TOKEN, tokenUsedHolder[0]);
            }
            return true;
        }

        @Override
        public void afterHandshake(ServerHttpRequest request, ServerHttpResponse response,
                                   WebSocketHandler wsHandler, Exception exception) {
            // Không cần xử lý thêm.
        }
    }

    private String layDiaChiIp(ServerHttpRequest request) {
        String xff = request.getHeaders().getFirst("X-Forwarded-For");
        if (xff != null && !xff.isBlank()) {
            return xff.split(",")[0].trim();
        }
        if (request.getRemoteAddress() != null && request.getRemoteAddress().getAddress() != null) {
            return request.getRemoteAddress().getAddress().getHostAddress();
        }
        return "unknown";
    }

    private boolean originHopLe(ServerHttpRequest request) {
        String origin = request.getHeaders().getOrigin();
        if (origin == null || origin.isBlank()) {
            // Client không phải trình duyệt (test/CLI) không gửi Origin vẫn phải qua xác thực token/session.
            return true;
        }
        String originNorm = origin.trim().toLowerCase(Locale.ROOT);
        if (extraAllowedOrigins.contains(originNorm)) {
            return true;
        }
        URI originUri;
        try {
            originUri = URI.create(originNorm);
        } catch (IllegalArgumentException e) {
            return false;
        }
        String originHost = originUri.getHost();
        if (originHost == null || originHost.isBlank()) {
            return false;
        }
        if (request instanceof ServletServerHttpRequest servletReq && servletReq.getServletRequest().isSecure()) {
            // Chống tấn công hạ cấp giao thức (Downgrade Attack): kết nối wss:// chỉ chấp nhận Origin https://
            if (!"https".equalsIgnoreCase(originUri.getScheme())) {
                return false;
            }
        }
        String fwdHost = layHostChinh(request.getHeaders().getFirst("X-Forwarded-Host"));
        String reqHost = layHostChinh(request.getHeaders().getFirst(HttpHeaders.HOST));
        return originHost.equalsIgnoreCase(fwdHost) || originHost.equalsIgnoreCase(reqHost);
    }

    private String layHostChinh(String headerVal) {
        if (headerVal == null || headerVal.isBlank()) return "";
        String first = headerVal.split(",")[0].trim();
        if (first.startsWith("[")) {
            int end = first.indexOf(']');
            return end > 0 ? first.substring(0, end + 1) : first;
        }
        int colon = first.indexOf(':');
        return colon > 0 ? first.substring(0, colon) : first;
    }

    private Integer xacThucDanhTinh(ServerHttpRequest request, String[] tokenUsedHolder) {
        // Ưu tiên wsToken do máy chủ cấp theo từng lần đăng nhập (an toàn cho nhiều tab trên cùng trình duyệt).
        String wsToken = layQueryParam(request.getURI(), "wsToken");
        if (wsToken == null || wsToken.isBlank()) {
            wsToken = request.getHeaders().getFirst(XacThucWebSocket.HEADER_WS_TOKEN);
        }
        Integer tkTuToken = xacThucWebSocket.xacThucToken(wsToken);
        if (tkTuToken != null) {
            if (tokenUsedHolder != null) tokenUsedHolder[0] = wsToken.trim();
            return tkTuToken;
        }
        if (request instanceof ServletServerHttpRequest servletReq) {
            HttpSession session = servletReq.getServletRequest().getSession(false);
            if (session != null && session.getAttribute(TaiKhoanController.TAI_KHOAN_PHIEN) instanceof Integer maPhien) {
                return maPhien;
            }
        }
        return null;
    }

    private String layQueryParam(URI uri, String key) {
        if (uri == null || uri.getRawQuery() == null) return null;
        for (String pair : uri.getRawQuery().split("&")) {
            int idx = pair.indexOf('=');
            if (idx > 0) {
                String k = URLDecoder.decode(pair.substring(0, idx), StandardCharsets.UTF_8);
                if (key.equals(k)) {
                    return URLDecoder.decode(pair.substring(idx + 1), StandardCharsets.UTF_8);
                }
            }
        }
        return null;
    }
}
