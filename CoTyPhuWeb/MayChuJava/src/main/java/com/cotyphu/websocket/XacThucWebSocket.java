package com.cotyphu.websocket;

import com.cotyphu.controller.TaiKhoanController;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpSession;
import org.springframework.stereotype.Component;

import java.security.SecureRandom;
import java.time.Instant;
import java.util.Base64;
import java.util.Comparator;
import java.util.Map;
import java.util.concurrent.ConcurrentHashMap;

@Component
public class XacThucWebSocket {

    public static final String ATTR_MA_TAI_KHOAN = "ws_ma_tai_khoan";
    public static final String ATTR_WS_TOKEN = "ws_token";
    public static final String ATTR_CLIENT_IP = "ws_client_ip";
    public static final String HEADER_WS_TOKEN = "X-WS-Token";
    private static final long TOKEN_TTL_SECONDS = 24 * 60 * 60L;
    private static final int PRUNE_THRESHOLD = 1000;
    private static final int MAX_ACTIVE_TOKENS = 10_000;

    private final SecureRandom random = new SecureRandom();
    private final Map<String, TokenEntry> tokens = new ConcurrentHashMap<>();

    public String capToken(int maTaiKhoan) {
        long now = Instant.now().getEpochSecond();
        if (tokens.size() >= PRUNE_THRESHOLD) {
            tokens.entrySet().removeIf(e -> e.getValue().hetHan(now));
        }
        if (tokens.size() >= MAX_ACTIVE_TOKENS) {
            tokens.entrySet().stream()
                    .min(Comparator.comparingLong(e -> e.getValue().expiresAtEpochSec()))
                    .map(Map.Entry::getKey)
                    .ifPresent(tokens::remove);
        }
        byte[] raw = new byte[32];
        random.nextBytes(raw);
        String token = Base64.getUrlEncoder().withoutPadding().encodeToString(raw);
        tokens.put(token, new TokenEntry(maTaiKhoan, now + TOKEN_TTL_SECONDS));
        return token;
    }

    public Integer xacThucToken(String token) {
        if (token == null || token.isBlank() || token.length() > 128) return null;
        TokenEntry entry = tokens.get(token.trim());
        if (entry == null) return null;
        if (entry.hetHan(Instant.now().getEpochSecond())) {
            tokens.remove(token.trim());
            return null;
        }
        return entry.maTaiKhoan();
    }

    public Integer xacThucYeuCauHttp(HttpServletRequest request) {
        if (request == null) return null;
        String headerToken = request.getHeader(HEADER_WS_TOKEN);
        Integer tuToken = xacThucToken(headerToken);
        if (tuToken != null) {
            return tuToken;
        }
        HttpSession session = request.getSession(false);
        if (session != null && session.getAttribute(TaiKhoanController.TAI_KHOAN_PHIEN) instanceof Integer maPhien) {
            return maPhien;
        }
        return null;
    }

    public void thuHoiToken(String token) {
        if (token != null && !token.isBlank()) {
            tokens.remove(token.trim());
        }
    }

    private record TokenEntry(int maTaiKhoan, long expiresAtEpochSec) {
        boolean hetHan(long nowEpochSec) {
            return nowEpochSec >= expiresAtEpochSec;
        }
    }
}
