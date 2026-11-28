package com.cotyphu.websocket;

import org.springframework.context.annotation.Configuration;
import org.springframework.web.socket.config.annotation.EnableWebSocket;
import org.springframework.web.socket.config.annotation.WebSocketConfigurer;
import org.springframework.web.socket.config.annotation.WebSocketHandlerRegistry;

@Configuration
@EnableWebSocket
public class CauHinhWebSocket implements WebSocketConfigurer {

    private final XuLyWebSocket xuLyWebSocket;

    public CauHinhWebSocket(XuLyWebSocket xuLyWebSocket) {
        this.xuLyWebSocket = xuLyWebSocket;
    }

    @Override
    public void registerWebSocketHandlers(WebSocketHandlerRegistry registry) {
        registry.addHandler(xuLyWebSocket, "/ws/cotyphu")
                .setAllowedOrigins("*");
    }
}
