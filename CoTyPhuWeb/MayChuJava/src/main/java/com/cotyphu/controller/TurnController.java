package com.cotyphu.controller;

import com.cotyphu.dao.PhongDAO;
import com.cotyphu.websocket.XacThucWebSocket;
import jakarta.servlet.http.HttpServletRequest;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.http.CacheControl;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import javax.crypto.Mac;
import javax.crypto.spec.SecretKeySpec;
import java.security.GeneralSecurityException;
import java.time.Instant;
import java.util.Base64;
import java.util.Map;

import static java.nio.charset.StandardCharsets.UTF_8;

@RestController
public class TurnController {
    private final PhongDAO rooms;
    private final XacThucWebSocket xacThucWebSocket;
    private final String urls;
    private final String secret;

    public TurnController(PhongDAO rooms,
                          XacThucWebSocket xacThucWebSocket,
                          @Value("${TURN_URLS:}") String urls,
                          @Value("${TURN_SECRET:}") String secret) {
        this.rooms = rooms;
        this.xacThucWebSocket = xacThucWebSocket;
        this.urls = urls.trim();
        this.secret = secret;
    }

    @GetMapping("/api/phong/{code}/turn")
    public ResponseEntity<?> credentials(@PathVariable String code, HttpServletRequest request)
            throws GeneralSecurityException {
        if (urls.isEmpty() || secret.isBlank()) return ResponseEntity.noContent().build();
        Integer user = xacThucWebSocket.xacThucYeuCauHttp(request);
        if (user == null || rooms.timTheoMaCode(code).stream()
                .flatMap(room -> room.getDanhSachNguoiChoi().stream())
                .noneMatch(player -> !player.isLaBot() && user.equals(player.getMaTaiKhoan()))) {
            return ResponseEntity.status(403).build();
        }

        // TURN REST credentials expire after two hours.
        String username = (Instant.now().getEpochSecond() + 7200) + ":" + user;
        Mac mac = Mac.getInstance("HmacSHA1");
        mac.init(new SecretKeySpec(secret.getBytes(UTF_8), "HmacSHA1"));
        String credential = Base64.getEncoder().encodeToString(mac.doFinal(username.getBytes(UTF_8)));
        return ResponseEntity.ok().cacheControl(CacheControl.noStore())
                .body(Map.of("urls", urls.split("\\s*,\\s*"), "username", username, "credential", credential));
    }
}
