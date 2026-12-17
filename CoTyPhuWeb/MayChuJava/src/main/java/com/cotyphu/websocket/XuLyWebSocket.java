package com.cotyphu.websocket;

import com.cotyphu.dao.PhongDAO;
import com.cotyphu.game.QuanLyLuotChoi;
import com.cotyphu.model.PhongChoi;
import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.springframework.stereotype.Component;
import org.springframework.web.socket.CloseStatus;
import org.springframework.web.socket.TextMessage;
import org.springframework.web.socket.WebSocketSession;
import org.springframework.web.socket.handler.TextWebSocketHandler;

import java.net.URI;
import java.net.URLDecoder;
import java.nio.charset.StandardCharsets;
import java.time.LocalTime;
import java.time.format.DateTimeFormatter;
import java.util.HashMap;
import java.util.Map;
import java.util.Optional;
import java.util.Set;
import java.util.concurrent.ConcurrentHashMap;

@Component
public class XuLyWebSocket extends TextWebSocketHandler {

    private final ObjectMapper objectMapper;
    private final PhongDAO phongDAO;
    private final QuanLyLuotChoi quanLyLuotChoi;

    private final Map<String, Set<WebSocketSession>> kenhPhong = new ConcurrentHashMap<>();
    private final Map<String, String> phienToiPhong = new ConcurrentHashMap<>();
    private final Map<String, Integer> phienToiTaiKhoan = new ConcurrentHashMap<>();

    public XuLyWebSocket(ObjectMapper objectMapper, PhongDAO phongDAO, QuanLyLuotChoi quanLyLuotChoi) {
        this.objectMapper = objectMapper;
        this.phongDAO = phongDAO;
        this.quanLyLuotChoi = quanLyLuotChoi;
    }

    @Override
    public void afterConnectionEstablished(WebSocketSession session) throws Exception {
        Map<String, String> query = tachThamSoQuery(session.getUri());
        Integer maTk = parseIntOrNull(query.get("maTaiKhoan"));
        if (maTk != null) {
            phienToiTaiKhoan.put(session.getId(), maTk);
        }
        String maCode = query.get("phong");
        if (maCode != null && !maCode.isBlank()) {
            ganPhienVaoPhong(session, maCode);
            guiTrangThaiHienTaiChoPhien(session, maCode);
        }
    }

    @Override
    protected void handleTextMessage(WebSocketSession session, TextMessage message) throws Exception {
        Map<String, Object> msg = objectMapper.readValue(message.getPayload(), new TypeReference<>() {});
        String loai = String.valueOf(msg.getOrDefault("loai", ""));
        String maCode = String.valueOf(msg.getOrDefault("maCode", phienToiPhong.getOrDefault(session.getId(), ""))).trim().toUpperCase();

        if (maCode.isEmpty()) return;

        Integer maTkMsg = msg.get("maTaiKhoan") instanceof Number n ? n.intValue() : null;
        if (maTkMsg != null) {
            phienToiTaiKhoan.putIfAbsent(session.getId(), maTkMsg);
        }
        Integer maTk = phienToiTaiKhoan.getOrDefault(session.getId(), maTkMsg);

        switch (loai) {
            case "DANG_KY_PHONG" -> {
                String cu = phienToiPhong.get(session.getId());
                ganPhienVaoPhong(session, maCode);
                if (!maCode.equals(cu)) {
                    guiTrangThaiHienTaiChoPhien(session, maCode);
                }
            }
            case "CHAT_PHONG" -> {
                String noiDung = String.valueOf(msg.getOrDefault("noiDung", "")).trim();
                if (noiDung.isEmpty()) return;
                if (noiDung.length() > 200) noiDung = noiDung.substring(0, 200);
                Map<String, Object> payload = new HashMap<>();
                payload.put("loai", "CHAT_PHONG");
                payload.put("maCode", maCode);
                payload.put("nguoiGui", String.valueOf(msg.getOrDefault("nguoiGui", "Người chơi")));
                payload.put("nhanVat", msg.getOrDefault("nhanVat", 0));
                if (msg.get("viTriGhe") != null) payload.put("viTriGhe", msg.get("viTriGhe"));
                payload.put("noiDung", noiDung);
                payload.put("thoiGian", LocalTime.now().format(DateTimeFormatter.ofPattern("HH:mm")));
                phatThongDiepPhong(maCode, payload, null);
            }
            case "TUNG_XUC_XAC" -> {
                Integer seat = msg.get("viTriGhe") instanceof Number n ? n.intValue() : null;
                if (seat != null && !quanLyLuotChoi.kiemTraQuyenHanhDong(maCode, maTk, seat)) {
                    guiTrangThaiHienTaiChoPhien(session, maCode);
                    return;
                }
                int[] kq = quanLyLuotChoi.getXucXac().tungHaiXucXac();
                Map<String, Object> payload = new HashMap<>();
                payload.put("loai", "TUNG_XUC_XAC");
                payload.put("maCode", maCode);
                payload.put("viTriGhe", msg.getOrDefault("viTriGhe", 0));
                payload.put("xucXac1", kq[0]);
                payload.put("xucXac2", kq[1]);
                phatThongDiepPhong(maCode, payload, null);
            }
            case "DONG_BO_DI_CHUYEN" -> {
                Integer seat = msg.get("viTriGhe") instanceof Number n ? n.intValue() : null;
                if (!quanLyLuotChoi.kiemTraQuyenHanhDong(maCode, maTk, seat)) {
                    guiTrangThaiHienTaiChoPhien(session, maCode);
                    return;
                }
                phatThongDiepPhong(maCode, msg, session.getId());
            }
            case "SU_KIEN_BAN_CO" -> {
                Integer expectedSeat = msg.get("expectedSeat") instanceof Number n ? n.intValue()
                        : (msg.get("nguoiGuiGhe") instanceof Number n2 ? n2.intValue() : null);
                Object snap = msg.get("trangThaiDongBo");
                if (snap instanceof Map<?, ?> mapSnap) {
                    @SuppressWarnings("unchecked")
                    Map<String, Object> castSnap = (Map<String, Object>) mapSnap;
                    QuanLyLuotChoi.KetQuaDongBo kq = quanLyLuotChoi.xacThucVaCapNhatTrangThai(
                            maCode, maTk, expectedSeat, castSnap);
                    if (!kq.hopLe()) {
                        if (kq.trangThaiHienTai() != null) {
                            guiMotPhien(session, Map.of(
                                    "loai", "DONG_BO_VAN_CHOI",
                                    "hieuChinh", true,
                                    "maCode", maCode,
                                    "trangThaiDongBo", kq.trangThaiHienTai()
                            ));
                        }
                        return;
                    }
                    Map<String, Object> outMsg = new HashMap<>(msg);
                    outMsg.put("trangThaiDongBo", kq.trangThaiHienTai());
                    outMsg.put("seq", kq.seq());
                    phatThongDiepPhong(maCode, outMsg, session.getId());
                    guiMotPhien(session, Map.of(
                            "loai", "XAC_NHAN_DONG_BO",
                            "maCode", maCode,
                            "seq", kq.seq()
                    ));
                    return;
                }
                phatThongDiepPhong(maCode, msg, session.getId());
            }
            case "NGUOI_CHOI_THOAT_TRAN" -> {
                Integer seat = msg.get("viTriGhe") instanceof Number n ? n.intValue() : null;
                if (seat == null || !quanLyLuotChoi.kiemTraQuyenSoHuuGhe(maCode, maTk, seat)) {
                    return;
                }
                Map<String, Object> updatedSnap = quanLyLuotChoi.ghiNhanThoatTranTrongCache(maCode, seat);
                Map<String, Object> outMsg = new HashMap<>(msg);
                if (updatedSnap != null) {
                    outMsg.put("trangThaiDongBo", updatedSnap);
                }
                phatThongDiepPhong(maCode, outMsg, session.getId());
            }
            case "KET_THUC_VAN" -> {
                if (!quanLyLuotChoi.laThanhVienPhong(maCode, maTk)) {
                    return;
                }
                phatThongDiepPhong(maCode, msg, session.getId());
            }
            case "DONG_BO_VAN_CHOI", "XAC_NHAN_DONG_BO" -> { /* Chỉ máy chủ gửi. */ }
            default -> phatThongDiepPhong(maCode, msg, session.getId());
        }
    }

    @Override
    public void afterConnectionClosed(WebSocketSession session, CloseStatus status) {
        phienToiTaiKhoan.remove(session.getId());
        String maCode = phienToiPhong.remove(session.getId());
        if (maCode != null) {
            Set<WebSocketSession> set = kenhPhong.get(maCode);
            if (set != null) {
                set.remove(session);
                if (set.isEmpty()) kenhPhong.remove(maCode);
            }
        }
    }

    private Integer parseIntOrNull(String raw) {
        if (raw == null || raw.isBlank()) return null;
        try {
            return Integer.valueOf(raw.trim());
        } catch (NumberFormatException e) {
            return null;
        }
    }

    private void ganPhienVaoPhong(WebSocketSession session, String maCodeRaw) {
        String code = maCodeRaw.trim().toUpperCase();
        String cu = phienToiPhong.put(session.getId(), code);
        if (cu != null && !cu.equals(code)) {
            Set<WebSocketSession> setCu = kenhPhong.get(cu);
            if (setCu != null) setCu.remove(session);
        }
        kenhPhong.computeIfAbsent(code, k -> ConcurrentHashMap.newKeySet()).add(session);
    }

    private void guiTrangThaiHienTaiChoPhien(WebSocketSession session, String maCodeRaw) {
        String code = maCodeRaw.trim().toUpperCase();
        Optional<PhongChoi> opt = phongDAO.timTheoMaCode(code);
        if (opt.isPresent()) {
            PhongChoi p = anMatKhauPhong(opt.get());
            guiMotPhien(session, Map.of("loai", "CAP_NHAT_PHONG", "maCode", code, "phong", p));
        }
        Map<String, Object> snap = quanLyLuotChoi.layBanSaoTrangThai(code);
        if (snap != null) {
            guiMotPhien(session, Map.of("loai", "DONG_BO_VAN_CHOI", "maCode", code, "trangThaiDongBo", snap));
        }
    }

    public void phatCapNhatPhong(PhongChoi phong) {
        if (phong == null || phong.getMaCode() == null) return;
        PhongChoi safe = anMatKhauPhong(phong);
        phatThongDiepPhong(phong.getMaCode(), Map.of(
                "loai", "CAP_NHAT_PHONG",
                "maCode", phong.getMaCode().toUpperCase(),
                "phong", safe
        ), null);
    }

    public void phatThongDiepPhong(String maCodeRaw, Map<String, Object> payload, String boQuaSessionId) {
        if (maCodeRaw == null) return;
        String code = maCodeRaw.trim().toUpperCase();
        Set<WebSocketSession> sessions = kenhPhong.get(code);
        if (sessions == null || sessions.isEmpty()) return;

        try {
            TextMessage textMsg = new TextMessage(objectMapper.writeValueAsString(payload));
            for (WebSocketSession s : sessions) {
                if (boQuaSessionId != null && boQuaSessionId.equals(s.getId())) continue;
                if (s.isOpen()) {
                    synchronized (s) {
                        s.sendMessage(textMsg);
                    }
                }
            }
        } catch (Exception ignored) {
        }
    }

    private void guiMotPhien(WebSocketSession s, Map<String, Object> payload) {
        try {
            if (s.isOpen()) {
                TextMessage textMsg = new TextMessage(objectMapper.writeValueAsString(payload));
                synchronized (s) {
                    s.sendMessage(textMsg);
                }
            }
        } catch (Exception ignored) {
        }
    }

    public static PhongChoi anMatKhauPhong(PhongChoi goc) {
        PhongChoi copy = new PhongChoi();
        copy.setMaPhong(goc.getMaPhong());
        copy.setMaCode(goc.getMaCode());
        copy.setTenPhong(goc.getTenPhong());
        copy.setCoMatKhau(goc.isCoMatKhau());
        copy.setMatKhauPhong(null);
        copy.setMaChuPhong(goc.getMaChuPhong());
        copy.setTenChuPhong(goc.getTenChuPhong());
        copy.setSoNguoiToiDa(goc.getSoNguoiToiDa());
        copy.setMucCuocXu(goc.getMucCuocXu());
        copy.setVonKhoiDiem(goc.getVonKhoiDiem());
        copy.setThoiGianTranPhut(goc.getThoiGianTranPhut());
        copy.setChoPhepBot(goc.isChoPhepBot());
        copy.setTrangThai(goc.getTrangThai());
        copy.setNgayTao(goc.getNgayTao());
        copy.setDanhSachNguoiChoi(goc.getDanhSachNguoiChoi());
        return copy;
    }

    private Map<String, String> tachThamSoQuery(URI uri) {
        Map<String, String> res = new HashMap<>();
        if (uri == null || uri.getRawQuery() == null) return res;
        for (String pair : uri.getRawQuery().split("&")) {
            int idx = pair.indexOf('=');
            if (idx > 0) {
                String k = URLDecoder.decode(pair.substring(0, idx), StandardCharsets.UTF_8);
                String v = URLDecoder.decode(pair.substring(idx + 1), StandardCharsets.UTF_8);
                res.put(k, v);
            }
        }
        return res;
    }
}
