package com.cotyphu.config;

import jakarta.servlet.FilterChain;
import jakarta.servlet.ServletException;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import org.apache.catalina.connector.Connector;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.boot.web.embedded.tomcat.TomcatServletWebServerFactory;
import org.springframework.boot.web.server.WebServerFactoryCustomizer;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.core.Ordered;
import org.springframework.core.annotation.Order;
import org.springframework.http.HttpStatus;
import org.springframework.web.filter.OncePerRequestFilter;

import java.io.IOException;
import java.net.InetSocketAddress;
import java.net.ServerSocket;

@Configuration
public class CauHinhTls {

    private static final Logger log = LoggerFactory.getLogger(CauHinhTls.class);

    @Value("${server.ssl.enabled:false}")
    private boolean sslEnabled;

    @Value("${server.port:8443}")
    private int httpsPort;

    @Value("${cotyphu.tls.http-redirect-port:8080}")
    private int httpRedirectPort;

    @Bean
    public WebServerFactoryCustomizer<TomcatServletWebServerFactory> boSungCongChuyenHuongHttp() {
        return factory -> {
            if (!sslEnabled || httpRedirectPort <= 0 || httpRedirectPort == httpsPort) {
                return;
            }
            if (!congDangTrong(httpRedirectPort)) {
                log.warn("Cong HTTP chuyen huong {} dang duoc su dung -> chi mo cong HTTPS/WSS {}.", httpRedirectPort, httpsPort);
                return;
            }
            Connector connector = new Connector(TomcatServletWebServerFactory.DEFAULT_PROTOCOL);
            connector.setScheme("http");
            connector.setPort(httpRedirectPort);
            connector.setSecure(false);
            connector.setRedirectPort(httpsPort);
            factory.addAdditionalTomcatConnectors(connector);
            log.info("Da bat cong HTTP {} tu dong chuyen huong sang HTTPS/WSS cong {} (TLS 1.3 / 1.2).", httpRedirectPort, httpsPort);
        };
    }

    @Bean
    @Order(Ordered.HIGHEST_PRECEDENCE)
    public OncePerRequestFilter boLocBaoMatTlsVaHsts() {
        return new OncePerRequestFilter() {
            @Override
            protected void doFilterInternal(HttpServletRequest request,
                                            HttpServletResponse response,
                                            FilterChain filterChain) throws ServletException, IOException {
                response.setHeader("X-Content-Type-Options", "nosniff");
                response.setHeader("X-Frame-Options", "SAMEORIGIN");
                response.setHeader("Referrer-Policy", "strict-origin-when-cross-origin");

                if (sslEnabled && !request.isSecure() && httpsPort > 0) {
                    String host = tachTenMien(request.getHeader("Host"), request.getServerName());
                    StringBuilder target = new StringBuilder("https://")
                            .append(host)
                            .append(':').append(httpsPort)
                            .append(request.getRequestURI());
                    if (request.getQueryString() != null && !request.getQueryString().isBlank()) {
                        target.append('?').append(request.getQueryString());
                    }
                    response.setStatus(HttpStatus.TEMPORARY_REDIRECT.value());
                    response.setHeader("Location", target.toString());
                    return;
                }

                if (request.isSecure()) {
                    response.setHeader("Strict-Transport-Security", "max-age=31536000; includeSubDomains");
                }
                filterChain.doFilter(request, response);
            }
        };
    }

    private boolean congDangTrong(int port) {
        try (ServerSocket socket = new ServerSocket()) {
            socket.setReuseAddress(false);
            socket.bind(new InetSocketAddress(port));
            return true;
        } catch (IOException e) {
            return false;
        }
    }

    private String tachTenMien(String hostHeader, String fallbackServerName) {
        if (hostHeader == null || hostHeader.isBlank()) {
            return fallbackServerName != null ? fallbackServerName : "localhost";
        }
        String trimmed = hostHeader.split(",")[0].trim();
        if (trimmed.startsWith("[")) {
            int end = trimmed.indexOf(']');
            return end > 0 ? trimmed.substring(0, end + 1) : trimmed;
        }
        int colon = trimmed.indexOf(':');
        return colon > 0 ? trimmed.substring(0, colon) : trimmed;
    }
}
