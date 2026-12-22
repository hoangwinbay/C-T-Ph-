package com.cotyphu.websocket;

import com.cotyphu.dao.PhongDAO;
import com.cotyphu.game.QuanLyLuotChoi;
import com.cotyphu.model.PhongChoi;
import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;
import org.springframework.web.socket.CloseStatus;
import org.springframework.web.socket.TextMessage;
import org.springframework.web.socket.WebSocketSession;
import org.springframework.web.socket.handler.TextWebSocketHandler;

import jakarta.annotation.PreDestroy;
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
import java.util.concurrent.Executors;
import java.util.concurrent.ScheduledExecutorService;
import java.util.concurrent.TimeUnit;

@Component
public class XuLyWebSocket extends TextWebSocketHandler {

    private static final Logger log = LoggerFactory.getLogger(XuLyWebSocket.class);
    private static final int MAX_PAYLOAD_CHARS = 65_536;
    private static final int MAX_MSGS_PER_SEC = 30;
    private static final int MAX_AUDIO_PER_SEC = 80;
    private static final Set<String> ALLOWED_VOICE_ACTIONS = Set.of(
            "AUDIO", "JOIN", "OFFER", "ANSWER", "ICE", "MUTE", "LEAVE"
    );

    private final ObjectMapper objectMapper;
    private final PhongDAO phongDAO;
    private final QuanLyLuotChoi quanLyLuotChoi;

    private final Map<String, Set<WebSocketSession>> kenhPhong = new ConcurrentHashMap<>();
    private final Map<String, String> phienToiPhong = new ConcurrentHashMap<>();
    private final Map<String, Integer> phienToiTaiKhoan = new ConcurrentHashMap<>();
    private final Map<String, long[]> gioiHanTinNhan = new ConcurrentHashMap<>();
    private final Map<String, long[]> gioiHanAudio = new ConcurrentHashMap<>();
    private final Map<String, Long> voiceAudioCount = new ConcurrentHashMap<>();
    private final ScheduledExecutorService donPhongScheduler = Executors.newSingleThreadScheduledExecutor(r -> {
        Thread t = new Thread(r, "ws-room-cleanup");
        t.setDaemon(true);
        return t;
    });

    @PreDestroy
    public void dongTaiNguyen() {
        donPhongScheduler.shutdownNow();
    }

    public XuLyWebSocket(ObjectMapper objectMapper, PhongDAO phongDAO, QuanLyLuotChoi quanLyLuotChoi) {
        this.objectMapper = objectMapper;
        this.phongDAO = phongDAO;
        this.quanLyLuotChoi = quanLyLuotChoi;
    }

    @Override
    public void afterConnectionEstablished(WebSocketSession session) throws Exception {
        // Chỉ tin danh tính đã xác thực ở HandshakeInterceptor (wsToken hoặc HttpSession).
        Object attrTk = session.getAttributes() != null
                ? session.getAttributes().get(XacThucWebSocket.ATTR_MA_TAI_KHOAN)
                : null;
        if (!(attrTk instanceof Integer maTk)) {
            log.warn("WS_CLOSE_UNAUTH session={}", session.getId());
            dongPhienKhongHopLe(session, "Chua xac thuc");
            return;
        }
        phienToiTaiKhoan.put(session.getId(), maTk);

        Map<String, String> query = tachThamSoQuery(session.getUri());
        String maCode = query.get("phong");
        if (maCode != null && !maCode.isBlank()) {
            String code = maCode.trim().toUpperCase();
            if (!quanLyLuotChoi.laThanhVienPhong(code, maTk)) {
                log.warn("WS_REJECT_JOIN phong={} tk={}", code, maTk);
                dongPhienKhongHopLe(session, "Khong phai thanh vien phong");
                return;
            }
            ganPhienVaoPhong(session, code);
            guiTrangThaiHienTaiChoPhien(session, code);
        }
    }

    @Override
    protected void handleTextMessage(WebSocketSession session, TextMessage message) throws Exception {
        Integer maTk = phienToiTaiKhoan.get(session.getId());
        if (maTk == null) {
            dongPhienKhongHopLe(session, "Chua xac thuc");
            return;
        }

        String raw = message.getPayload();
        if (raw == null || raw.length() > MAX_PAYLOAD_CHARS) {
            log.warn("WS_DROP_SIZE session={} tk={} len={}", session.getId(), maTk, raw == null ? 0 : raw.length());
            return;
        }

        Map<String, Object> msg;
        try {
            msg = objectMapper.readValue(raw, new TypeReference<>() {});
        } catch (Exception e) {
            log.debug("WS_DROP_BAD_JSON session={} tk={}", session.getId(), maTk);
            return;
        }
        if (msg == null) return;

        String loai = msg.get("loai") instanceof String s ? s : "";
        boolean isAudio = "VOICE_SIGNAL".equals(loai) && "AUDIO".equals(msg.get("action"));
        if (!kiemTraRateLimit(session.getId(), isAudio)) {
            log.warn("WS_RATE_LIMIT session={} tk={} loai={}", session.getId(), maTk, loai);
            return;
        }

        if ("DANG_KY_PHONG".equals(loai)) {
            String requested = msg.get("maCode") instanceof String s ? s.trim().toUpperCase() : "";
            if (requested.isEmpty() || requested.length() > 24) return;
            if (!quanLyLuotChoi.laThanhVienPhong(requested, maTk)) {
                log.warn("WS_REJECT_SUBSCRIBE phong={} tk={}", requested, maTk);
                dongPhienKhongHopLe(session, "Khong phai thanh vien phong");
                return;
            }
            String cu = phienToiPhong.get(session.getId());
            ganPhienVaoPhong(session, requested);
            if (!requested.equals(cu)) {
                guiTrangThaiHienTaiChoPhien(session, requested);
            }
            return;
        }

        // Luôn dùng mã phòng đã xác minh gắn với phiên, không tin maCode trong payload.
        String maCode = phienToiPhong.get(session.getId());
        if (maCode == null || maCode.isEmpty()) return;

        switch (loai) {
            case "CHAT_PHONG" -> {
                String noiDung = msg.get("noiDung") instanceof String s ? s.trim() : "";
                if (noiDung.isEmpty()) return;
                if (noiDung.length() > 200) noiDung = noiDung.substring(0, 200);
                String nguoiGui = msg.get("nguoiGui") instanceof String s ? s.trim() : "Người chơi";
                if (nguoiGui.isEmpty()) nguoiGui = "Người chơi";
                if (nguoiGui.length() > 60) nguoiGui = nguoiGui.substring(0, 60);
                Map<String, Object> payload = new HashMap<>();
                payload.put("loai", "CHAT_PHONG");
                payload.put("maCode", maCode);
                payload.put("nguoiGui", nguoiGui);
                payload.put("nhanVat", msg.get("nhanVat") instanceof Number n ? n.intValue() : 0);
                if (msg.get("viTriGhe") instanceof Number g) payload.put("viTriGhe", g.intValue());
                payload.put("noiDung", noiDung);
                payload.put("thoiGian", LocalTime.now().format(DateTimeFormatter.ofPattern("HH:mm")));
                phatThongDiepPhong(maCode, payload, null);
            }
            case "CAP_NHAT_THIET_LAP" -> {
                Optional<PhongChoi> opt = phongDAO.timTheoMaCode(maCode);
                if (opt.isEmpty() || !maTk.equals(opt.get().getMaChuPhong())) {
                    return;
                }
                if (!(msg.get("cauHinh") instanceof Map<?, ?> cfg)) return;
                Map<String, Object> outMsg = new HashMap<>();
                outMsg.put("loai", "CAP_NHAT_THIET_LAP");
                outMsg.put("maCode", maCode);
                outMsg.put("cauHinh", cfg);
                phatThongDiepPhong(maCode, outMsg, session.getId());
            }
            case "TUNG_XUC_XAC" -> {
                Integer seat = msg.get("viTriGhe") instanceof Number n ? n.intValue() : null;
                if (seat == null || !quanLyLuotChoi.kiemTraQuyenHanhDong(maCode, maTk, seat)) {
                    guiTrangThaiHienTaiChoPhien(session, maCode);
                    return;
                }
                int[] kq = quanLyLuotChoi.getXucXac().tungHaiXucXac();
                Map<String, Object> payload = new HashMap<>();
                payload.put("loai", "TUNG_XUC_XAC");
                payload.put("maCode", maCode);
                payload.put("viTriGhe", seat);
                payload.put("xucXac1", kq[0]);
                payload.put("xucXac2", kq[1]);
                phatThongDiepPhong(maCode, payload, null);
            }
            case "DONG_BO_DI_CHUYEN" -> {
                Integer seat = msg.get("viTriGhe") instanceof Number n ? n.intValue() : null;
                if (seat == null || !quanLyLuotChoi.kiemTraQuyenHanhDong(maCode, maTk, seat)) {
                    guiTrangThaiHienTaiChoPhien(session, maCode);
                    return;
                }
                Map<String, Object> outMsg = new HashMap<>(msg);
                outMsg.put("maCode", maCode);
                outMsg.put("maTaiKhoan", maTk);
                phatThongDiepPhong(maCode, outMsg, session.getId());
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
                    outMsg.put("maCode", maCode);
                    outMsg.put("maTaiKhoan", maTk);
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
                Map<String, Object> outMsg = new HashMap<>(msg);
                outMsg.put("maCode", maCode);
                outMsg.put("maTaiKhoan", maTk);
                phatThongDiepPhong(maCode, outMsg, session.getId());
            }
            case "NGUOI_CHOI_THOAT_TRAN" -> {
                Integer seat = msg.get("viTriGhe") instanceof Number n ? n.intValue() : null;
                if (seat == null || !quanLyLuotChoi.kiemTraQuyenSoHuuGhe(maCode, maTk, seat)) {
                    return;
                }
                Map<String, Object> updatedSnap = quanLyLuotChoi.ghiNhanThoatTranTrongCache(maCode, seat);
                Map<String, Object> outMsg = new HashMap<>(msg);
                outMsg.put("maCode", maCode);
                outMsg.put("maTaiKhoan", maTk);
                if (updatedSnap != null) {
                    outMsg.put("trangThaiDongBo", updatedSnap);
                }
                phatThongDiepPhong(maCode, outMsg, session.getId());
            }
            case "KET_THUC_VAN" -> {
                if (!quanLyLuotChoi.laThanhVienPhong(maCode, maTk)) {
                    return;
                }
                Map<String, Object> outMsg = new HashMap<>(msg);
                outMsg.put("maCode", maCode);
                outMsg.put("maTaiKhoan", maTk);
                phatThongDiepPhong(maCode, outMsg, session.getId());
            }
            case "VOICE_SIGNAL" -> {
                String action = msg.get("action") instanceof String s ? s : "";
                if (!ALLOWED_VOICE_ACTIONS.contains(action)) return;
                String from = msg.get("from") instanceof String s ? s : "";
                if (from.isEmpty() || from.length() > 64) return;
                if ("AUDIO".equals(action)) {
                    String data = msg.get("d") instanceof String s ? s : "";
                    if (data.isEmpty() || data.length() > 6000) return;
                    int sr = msg.get("sr") instanceof Number n ? n.intValue() : 16000;
                    if (sr < 8000 || sr > 48000) return;
                    long count = voiceAudioCount.merge(from, 1L, Long::sum);
                    if (count == 1 || count % 100 == 0) {
                        Set<WebSocketSession> peersInRoom = kenhPhong.get(maCode);
                        int recipients = peersInRoom == null ? 0 : Math.max(0, peersInRoom.size() - 1);
                        log.info("VOICE_AUDIO phong={} tk={} from={} goi={} nguoiNhan={}", maCode, maTk, from, count, recipients);
                    }
                    phatThongDiepPhong(maCode, Map.of(
                            "loai", "VOICE_SIGNAL",
                            "action", "AUDIO",
                            "maCode", maCode,
                            "from", from,
                            "sr", sr,
                            "d", data
                    ), session.getId());
                    return;
                }
                if ("JOIN".equals(action)) {
                    log.info("VOICE_JOIN phong={} tk={} from={} to={}", maCode, maTk, from, msg.get("to"));
                }
                Map<String, Object> outMsg = new HashMap<>(msg);
                outMsg.put("maCode", maCode);
                outMsg.remove("maTaiKhoan");
                phatThongDiepPhong(maCode, outMsg, session.getId());
            }
            case "DONG_BO_VAN_CHOI", "XAC_NHAN_DONG_BO", "CAP_NHAT_PHONG", "BAT_DAU_VAN" -> {
                /* Chỉ máy chủ gửi. */
            }
            default -> log.debug("WS_DROP_UNKNOWN phong={} tk={} loai={}", maCode, maTk, loai);
        }
    }

    @Override
    public void afterConnectionClosed(WebSocketSession session, CloseStatus status) {
        gioiHanTinNhan.remove(session.getId());
        gioiHanAudio.remove(session.getId());
        Integer maTk = phienToiTaiKhoan.remove(session.getId());
        String maCode = phienToiPhong.remove(session.getId());
        if (maCode != null) {
            Set<WebSocketSession> set = kenhPhong.get(maCode);
            if (set != null) {
                set.remove(session);
                if (set.isEmpty()) kenhPhong.remove(maCode);
            }
            if (maTk != null) {
                // Chờ 5s tránh kick nhầm khi người chơi F5 hoặc chuyển sang màn bàn cờ.
                donPhongScheduler.schedule(() -> xoaNguoiChoiNeuMatKetNoi(maCode, maTk), 5, TimeUnit.SECONDS);
            }
        }
    }

    private void xoaNguoiChoiNeuMatKetNoi(String maCode, Integer maTk) {
        try {
            if (coPhienMoTrongPhong(maCode, maTk)) return;
            Optional<PhongChoi> opt = phongDAO.timTheoMaCode(maCode);
            if (opt.isEmpty()) return;
            PhongChoi phong = opt.get();
            if (!"CHO".equalsIgnoreCase(phong.getTrangThai())) return;
            boolean conTrongPhong = phong.getDanhSachNguoiChoi().stream()
                    .anyMatch(n -> !n.isLaBot() && maTk.equals(n.getMaTaiKhoan()));
            if (!conTrongPhong) return;

            phongDAO.roiPhong(phong.getMaPhong(), maTk, null);
            log.info("WS_DISCONNECT_LEAVE phong={} tk={}", maCode, maTk);
            phongDAO.timTheoMaCode(maCode).ifPresent(this::phatCapNhatPhong);
        } catch (Exception e) {
            log.warn("Khong the tu dong xoa nguoi choi mat ket noi phong={} tk={}", maCode, maTk, e);
        }
    }

    private boolean coPhienMoTrongPhong(String maCode, Integer maTk) {
        Set<WebSocketSession> sessions = kenhPhong.get(maCode);
        if (sessions == null || sessions.isEmpty()) return false;
        for (WebSocketSession s : sessions) {
            if (s.isOpen() && maTk.equals(phienToiTaiKhoan.get(s.getId()))) {
                return true;
            }
        }
        return false;
    }

    private boolean kiemTraRateLimit(String sessionId, boolean isAudio) {
        Map<String, long[]> map = isAudio ? gioiHanAudio : gioiHanTinNhan;
        int limit = isAudio ? MAX_AUDIO_PER_SEC : MAX_MSGS_PER_SEC;
        long nowSec = System.currentTimeMillis() / 1000L;
        long[] bucket = map.computeIfAbsent(sessionId, k -> new long[]{nowSec, 0L});
        synchronized (bucket) {
            if (bucket[0] != nowSec) {
                bucket[0] = nowSec;
                bucket[1] = 1L;
                return true;
            }
            if (bucket[1] >= limit) {
                return false;
            }
            bucket[1]++;
            return true;
        }
    }

    private void dongPhienKhongHopLe(WebSocketSession session, String lyDo) {
        try {
            if (session.isOpen()) {
                session.close(CloseStatus.POLICY_VIOLATION.withReason(lyDo));
            }
        } catch (Exception ignored) {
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

        TextMessage textMsg;
        try {
            textMsg = new TextMessage(objectMapper.writeValueAsString(payload));
        } catch (Exception ignored) {
            return;
        }
        for (WebSocketSession s : sessions) {
            if (boQuaSessionId != null && boQuaSessionId.equals(s.getId())) continue;
            if (!s.isOpen()) {
                sessions.remove(s);
                continue;
            }
            try {
                synchronized (s) {
                    if (s.isOpen()) s.sendMessage(textMsg);
                }
            } catch (Exception ignored) {
                if (!s.isOpen()) sessions.remove(s);
            }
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
        copy.setCongBo(goc.isCongBo());
        copy.setCheDoChoi(goc.getCheDoChoi());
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
