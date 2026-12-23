package com.cotyphu.controller;

import com.cotyphu.dao.PhongDAO;
import com.cotyphu.dao.VanChoiDAO;
import com.cotyphu.game.QuanLyLuotChoi;
import com.cotyphu.model.PhongChoi;
import com.cotyphu.model.VanChoi;
import com.cotyphu.websocket.XacThucWebSocket;
import com.cotyphu.websocket.XuLyWebSocket;
import jakarta.servlet.http.HttpServletRequest;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.Optional;

@RestController
@RequestMapping("/api/van-choi")
public class VanChoiController {

    private final QuanLyLuotChoi quanLyLuotChoi;
    private final PhongDAO phongDAO;
    private final VanChoiDAO vanChoiDAO;
    private final XacThucWebSocket xacThucWebSocket;
    private final XuLyWebSocket xuLyWebSocket;

    public VanChoiController(QuanLyLuotChoi quanLyLuotChoi,
                             PhongDAO phongDAO,
                             VanChoiDAO vanChoiDAO,
                             XacThucWebSocket xacThucWebSocket,
                             XuLyWebSocket xuLyWebSocket) {
        this.quanLyLuotChoi = quanLyLuotChoi;
        this.phongDAO = phongDAO;
        this.vanChoiDAO = vanChoiDAO;
        this.xacThucWebSocket = xacThucWebSocket;
        this.xuLyWebSocket = xuLyWebSocket;
    }

    @PostMapping("/bat-dau")
    public ResponseEntity<?> batDauVan(@RequestBody Map<String, Object> body, HttpServletRequest request) {
        Integer maPhien = xacThucWebSocket.xacThucYeuCauHttp(request);
        if (maPhien == null) {
            return ResponseEntity.status(HttpStatus.UNAUTHORIZED).body(Map.of("loi", "Chưa xác thực phiên đăng nhập."));
        }
        String maCode = String.valueOf(body.getOrDefault("maCode", "")).trim();
        if (!quanLyLuotChoi.laThanhVienPhong(maCode, maPhien)) {
            return ResponseEntity.status(HttpStatus.FORBIDDEN).body(Map.of("loi", "Chỉ thành viên trong phòng mới có thể bắt đầu ván!"));
        }
        boolean tuDongThemBot = Boolean.TRUE.equals(body.get("tuDongThemBot"));
        try {
            Map<String, Object> kq = quanLyLuotChoi.batDauVanChoi(maCode, tuDongThemBot);
            PhongChoi phong = (PhongChoi) kq.get("phong");
            PhongChoi safe = XuLyWebSocket.anMatKhauPhong(phong);
            kq.put("phong", safe);

            xuLyWebSocket.phatThongDiepPhong(maCode, Map.of(
                    "loai", "BAT_DAU_VAN",
                    "maCode", phong.getMaCode(),
                    "phong", safe,
                    "vanChoi", kq.get("vanChoi")
            ), null);
            return ResponseEntity.ok(kq);
        } catch (Exception e) {
            return ResponseEntity.badRequest().body(Map.of("loi", e.getMessage()));
        }
    }

    @GetMapping("/phong/{maCode}")
    public ResponseEntity<?> layThongTinVanTheoPhong(@PathVariable String maCode, HttpServletRequest request) {
        Integer maPhien = xacThucWebSocket.xacThucYeuCauHttp(request);
        if (maPhien == null) {
            return ResponseEntity.status(HttpStatus.UNAUTHORIZED).body(Map.of("loi", "Chưa xác thực phiên đăng nhập."));
        }
        Optional<PhongChoi> opt = phongDAO.timTheoMaCode(maCode);
        if (opt.isEmpty()) {
            return ResponseEntity.status(HttpStatus.NOT_FOUND).body(Map.of("loi", "Không tìm thấy phòng " + maCode));
        }
        PhongChoi phong = opt.get();
        if (!quanLyLuotChoi.laThanhVienPhong(maCode, maPhien)) {
            return ResponseEntity.status(HttpStatus.FORBIDDEN).body(Map.of("loi", "Bạn không phải thành viên của phòng này."));
        }
        VanChoi van = vanChoiDAO.timVanDangChayTheoPhong(phong.getMaPhong()).orElse(null);
        Map<String, Object> res = new HashMap<>();
        res.put("phong", XuLyWebSocket.anMatKhauPhong(phong));
        res.put("vanChoi", van);
        res.put("trangThaiDongBo", quanLyLuotChoi.layBanSaoTrangThai(maCode));
        return ResponseEntity.ok(res);
    }

    @PostMapping("/tung-xuc-xac")
    public ResponseEntity<?> tungXucXac(@RequestBody Map<String, Object> body, HttpServletRequest request) {
        Integer maPhien = xacThucWebSocket.xacThucYeuCauHttp(request);
        if (maPhien == null) {
            return ResponseEntity.status(HttpStatus.UNAUTHORIZED).body(Map.of("loi", "Chưa xác thực phiên đăng nhập."));
        }
        String maCode = String.valueOf(body.getOrDefault("maCode", "")).trim();
        int viTriGhe = ((Number) body.getOrDefault("viTriGhe", 0)).intValue();
        if (maCode.isEmpty() || !quanLyLuotChoi.kiemTraQuyenHanhDong(maCode, maPhien, viTriGhe)) {
            return ResponseEntity.status(HttpStatus.FORBIDDEN).body(Map.of("loi", "Chưa tới lượt hoặc không có quyền tung xúc xắc."));
        }
        int[] d = quanLyLuotChoi.getXucXac().tungHaiXucXac();
        Map<String, Object> payload = Map.of(
                "loai", "TUNG_XUC_XAC",
                "maCode", maCode.toUpperCase(),
                "viTriGhe", viTriGhe,
                "xucXac1", d[0],
                "xucXac2", d[1]
        );
        xuLyWebSocket.phatThongDiepPhong(maCode, payload, null);
        return ResponseEntity.ok(payload);
    }

    @PostMapping("/ket-thuc")
    public ResponseEntity<?> ketThucVan(@RequestBody Map<String, Object> body, HttpServletRequest request) {
        String maCode = String.valueOf(body.getOrDefault("maCode", "")).trim();
        int viTriGheThang = ((Number) body.getOrDefault("viTriGheThang", 0)).intValue();
        String lyDoThang = String.valueOf(body.getOrDefault("lyDoThang", "Chiến thắng chung cuộc"));
        String tag = String.valueOf(body.getOrDefault("tag", "VÔ ĐỊCH BÀN CỜ"));
        String subtitle = String.valueOf(body.getOrDefault("subtitle", ""));
        boolean showLandmarks = Boolean.TRUE.equals(body.get("showLandmarks"));
        int tongSoLuot = ((Number) body.getOrDefault("tongSoLuot", 0)).intValue();

        @SuppressWarnings("unchecked")
        List<Map<String, Object>> ketQuaNguoiChoi = (List<Map<String, Object>>) body.get("ketQuaNguoiChoi");

        if (maCode.isEmpty() || "OFFLINE".equalsIgnoreCase(maCode)) {
            return ResponseEntity.ok(Map.of("daGhiNhan", false, "cheDo", "OFFLINE"));
        }

        Integer maPhien = xacThucWebSocket.xacThucYeuCauHttp(request);
        if (maPhien == null) {
            return ResponseEntity.status(HttpStatus.UNAUTHORIZED).body(Map.of("loi", "Chưa xác thực phiên đăng nhập."));
        }
        if (!quanLyLuotChoi.laThanhVienPhong(maCode, maPhien)) {
            return ResponseEntity.status(HttpStatus.FORBIDDEN).body(Map.of("loi", "Bạn không thuộc phòng chơi này."));
        }

        try {
            Map<String, Object> res = quanLyLuotChoi.ketThucVaTraoThuong(
                    maCode, viTriGheThang, lyDoThang, tongSoLuot, ketQuaNguoiChoi);
            if (!Boolean.TRUE.equals(res.get("daTrungLap"))) {
                Map<String, Object> wsPayload = new HashMap<>();
                wsPayload.put("loai", "KET_THUC_VAN");
                wsPayload.put("maCode", maCode.toUpperCase());
                wsPayload.put("viTriGheThang", viTriGheThang);
                wsPayload.put("lyDoThang", lyDoThang);
                wsPayload.put("title", lyDoThang);
                wsPayload.put("tag", tag);
                wsPayload.put("subtitle", subtitle);
                wsPayload.put("showLandmarks", showLandmarks);
                wsPayload.put("ketQua", res);
                xuLyWebSocket.phatThongDiepPhong(maCode, wsPayload, null);
            }
            return ResponseEntity.ok(res);
        } catch (Exception e) {
            return ResponseEntity.badRequest().body(Map.of("loi", e.getMessage()));
        }
    }
}
