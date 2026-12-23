package com.cotyphu.websocket;

import com.cotyphu.dao.PhongDAO;
import com.cotyphu.game.QuanLyLuotChoi;
import com.cotyphu.model.NguoiChoi;
import com.cotyphu.model.PhongChoi;
import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;
import jakarta.annotation.PreDestroy;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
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
import java.util.LinkedHashMap;
import java.util.Map;
import java.util.Optional;
import java.util.Set;
import java.util.concurrent.ConcurrentHashMap;
import java.util.concurrent.Executors;
import java.util.concurrent.ScheduledExecutorService;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.AtomicInteger;
import java.util.regex.Pattern;

@Component
public class XuLyWebSocket extends TextWebSocketHandler {

    private static final Logger log = LoggerFactory.getLogger(XuLyWebSocket.class);
    private static final int MAX_PAYLOAD_CHARS = 65_536;
    private static final int MAX_SDP_CHARS = 24_576;
    private static final int MAX_ICE_CHARS = 2_048;
    private static final int MAX_MSGS_PER_SEC = 30;
    private static final int MAX_AUDIO_PER_SEC = 80;
    private static final int MAX_RATE_VIOLATIONS = 5;
    private static final int MAX_SESSIONS_PER_ACCOUNT = 8;
    private static final int MAX_SESSIONS_PER_IP = 24;
    private static final Pattern SAFE_PEER_ID = Pattern.compile("^[A-Za-z0-9_-]{2,64}$");
    private static final Pattern CTRL_CHARS = Pattern.compile("[\\p{Cntrl}&&[^\\n\\t]]");
    private static final Set<String> ALLOWED_VOICE_ACTIONS = Set.of(
            "AUDIO", "JOIN", "OFFER", "ANSWER", "ICE", "MUTE", "LEAVE"
    );

    private final ObjectMapper objectMapper;
    private final PhongDAO phongDAO;
    private final QuanLyLuotChoi quanLyLuotChoi;

    private final Map<String, WebSocketSession> tatCaPhien = new ConcurrentHashMap<>();
    private final Map<String, Set<WebSocketSession>> kenhPhong = new ConcurrentHashMap<>();
    private final Map<String, String> phienToiPhong = new ConcurrentHashMap<>();
    private final Map<String, Integer> phienToiTaiKhoan = new ConcurrentHashMap<>();
    private final Map<String, String> phienToiVoicePeer = new ConcurrentHashMap<>();
    private final Map<String, long[]> gioiHanTinNhan = new ConcurrentHashMap<>();
    private final Map<String, long[]> gioiHanAudio = new ConcurrentHashMap<>();
    private final Map<String, AtomicInteger> viPhamRateLimit = new ConcurrentHashMap<>();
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

    public boolean choPhepMoKetNoiMoi(Integer maTaiKhoan, String clientIp) {
        if (maTaiKhoan == null) return false;
        int soPhienTk = 0;
        int soPhienIp = 0;
        for (Map.Entry<String, WebSocketSession> entry : tatCaPhien.entrySet()) {
            WebSocketSession s = entry.getValue();
            if (s == null || !s.isOpen()) {
                tatCaPhien.remove(entry.getKey());
                continue;
            }
            Integer tk = phienToiTaiKhoan.get(entry.getKey());
            if (maTaiKhoan.equals(tk)) {
                soPhienTk++;
            }
            if (clientIp != null && !clientIp.isBlank() && !"unknown".equals(clientIp)) {
                Object ipAttr = s.getAttributes() != null ? s.getAttributes().get(XacThucWebSocket.ATTR_CLIENT_IP) : null;
                if (clientIp.equals(ipAttr)) {
                    soPhienIp++;
                }
            }
        }
        return soPhienTk < MAX_SESSIONS_PER_ACCOUNT && soPhienIp < MAX_SESSIONS_PER_IP;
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
        String clientIp = session.getAttributes() != null
                && session.getAttributes().get(XacThucWebSocket.ATTR_CLIENT_IP) instanceof String ip ? ip : null;
        if (!choPhepMoKetNoiMoi(maTk, clientIp)) {
            log.warn("WS_CLOSE_CONN_LIMIT session={} tk={}", session.getId(), maTk);
            dongPhienKhongHopLe(session, "Vuot gioi han ket noi dong thoi");
            return;
        }

        tatCaPhien.put(session.getId(), session);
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
    public void handleTransportError(WebSocketSession session, Throwable exception) {
        log.debug("WS_TRANSPORT_ERR session={} err={}", session.getId(), exception.getMessage());
        try {
            if (session.isOpen()) {
                session.close(CloseStatus.SERVER_ERROR);
            }
        } catch (Exception ignored) {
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
            int viPham = viPhamRateLimit.computeIfAbsent(session.getId(), k -> new AtomicInteger()).incrementAndGet();
            log.warn("WS_RATE_LIMIT session={} tk={} loai={} count={}", session.getId(), maTk, loai, viPham);
            if (viPham >= MAX_RATE_VIOLATIONS) {
                dongPhienKhongHopLe(session, "Vuot gioi han tan suat");
            }
            return;
        }

        if ("PING".equals(loai)) {
            guiMotPhien(session, Map.of("loai", "PONG", "ts", System.currentTimeMillis()));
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
            case "CHAT_PHONG" -> xuLyChatPhong(session, maCode, maTk, msg);
            case "CAP_NHAT_THIET_LAP" -> xuLyCapNhatThietLap(session, maCode, maTk, msg);
            case "TUNG_XUC_XAC" -> {
                Integer seat = msg.get("viTriGhe") instanceof Number n ? n.intValue() : null;
                if (seat == null || seat < 0 || seat >= 4 || !quanLyLuotChoi.kiemTraQuyenHanhDong(maCode, maTk, seat)) {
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
            case "DONG_BO_DI_CHUYEN" -> xuLyDongBoDiChuyen(session, maCode, maTk, msg);
            case "SU_KIEN_BAN_CO" -> xuLySuKienBanCo(session, maCode, maTk, msg);
            case "NGUOI_CHOI_THOAT_TRAN" -> {
                Integer seat = msg.get("viTriGhe") instanceof Number n ? n.intValue() : null;
                if (seat == null || seat < 0 || seat >= 4 || !quanLyLuotChoi.kiemTraQuyenSoHuuGhe(maCode, maTk, seat)) {
                    return;
                }
                Map<String, Object> updatedSnap = quanLyLuotChoi.ghiNhanThoatTranTrongCache(maCode, seat);
                Map<String, Object> outMsg = new LinkedHashMap<>();
                outMsg.put("loai", "NGUOI_CHOI_THOAT_TRAN");
                outMsg.put("maCode", maCode);
                outMsg.put("maTaiKhoan", maTk);
                outMsg.put("viTriGhe", seat);
                if (updatedSnap != null) {
                    outMsg.put("trangThaiDongBo", updatedSnap);
                }
                phatThongDiepPhong(maCode, outMsg, session.getId());
            }
            case "KET_THUC_VAN" -> xuLyKetThucVan(session, maCode, maTk, msg);
            case "VOICE_SIGNAL" -> xuLyVoiceSignal(session, maCode, maTk, msg);
            case "DONG_BO_VAN_CHOI", "XAC_NHAN_DONG_BO", "CAP_NHAT_PHONG", "BAT_DAU_VAN", "PONG" -> {
                /* Chỉ máy chủ gửi. */
            }
            default -> log.debug("WS_DROP_UNKNOWN phong={} tk={} loai={}", maCode, maTk, loai);
        }
    }

    private void xuLyChatPhong(WebSocketSession session, String maCode, Integer maTk, Map<String, Object> msg) {
        String rawNoiDung = msg.get("noiDung") instanceof String s ? s : "";
        String noiDung = CTRL_CHARS.matcher(rawNoiDung).replaceAll("").trim();
        if (noiDung.isEmpty()) return;
        if (noiDung.length() > 200) noiDung = noiDung.substring(0, 200);

        String nguoiGui = "Người chơi";
        int nhanVat = 0;
        Integer viTriGhe = null;

        Optional<PhongChoi> opt = phongDAO.timTheoMaCode(maCode);
        if (opt.isPresent()) {
            Optional<NguoiChoi> thanhVien = opt.get().getDanhSachNguoiChoi().stream()
                    .filter(nc -> !nc.isLaBot() && maTk.equals(nc.getMaTaiKhoan()))
                    .findFirst();
            if (thanhVien.isEmpty()) {
                dongPhienKhongHopLe(session, "Khong phai thanh vien phong");
                return;
            }
            NguoiChoi nc = thanhVien.get();
            if (nc.getTenHienThi() != null && !nc.getTenHienThi().isBlank()) {
                nguoiGui = lamSachChuoi(nc.getTenHienThi(), 60);
            }
            nhanVat = nc.getNhanVat();
            viTriGhe = nc.getViTriGhe();
        } else if (!quanLyLuotChoi.laThanhVienPhong(maCode, maTk)) {
            dongPhienKhongHopLe(session, "Khong phai thanh vien phong");
            return;
        }

        Map<String, Object> payload = new LinkedHashMap<>();
        payload.put("loai", "CHAT_PHONG");
        payload.put("maCode", maCode);
        payload.put("maTaiKhoan", maTk);
        payload.put("nguoiGui", nguoiGui);
        payload.put("nhanVat", nhanVat);
        if (viTriGhe != null) payload.put("viTriGhe", viTriGhe);
        payload.put("noiDung", noiDung);
        payload.put("thoiGian", LocalTime.now().format(DateTimeFormatter.ofPattern("HH:mm")));
        phatThongDiepPhong(maCode, payload, null);
    }

    private void xuLyCapNhatThietLap(WebSocketSession session, String maCode, Integer maTk, Map<String, Object> msg) {
        Optional<PhongChoi> opt = phongDAO.timTheoMaCode(maCode);
        if (opt.isEmpty()) return;
        PhongChoi phong = opt.get();
        if (!"CHO".equalsIgnoreCase(phong.getTrangThai()) || !quanLyLuotChoi.laChuPhongHieuLuc(phong, maTk)) {
            return;
        }
        if (!(msg.get("cauHinh") instanceof Map<?, ?> cfg)) return;

        Map<String, Object> safeCfg = new LinkedHashMap<>();
        if (cfg.get("vonKhoiDiem") instanceof Number n) {
            safeCfg.put("vonKhoiDiem", Math.max(5000, Math.min(50000, n.intValue())));
        }
        if (cfg.get("mucCuocXu") instanceof Number n) {
            safeCfg.put("mucCuocXu", Math.max(0L, Math.min(1_000_000L, n.longValue())));
        }
        if (cfg.get("thoiGianTranPhut") instanceof Number n) {
            safeCfg.put("thoiGianTranPhut", Math.max(5, Math.min(60, n.intValue())));
        }
        if (cfg.get("thoiGianLuotGiay") instanceof Number n) {
            safeCfg.put("thoiGianLuotGiay", Math.max(5, Math.min(120, n.intValue())));
        }
        if (safeCfg.isEmpty()) return;

        Map<String, Object> outMsg = new LinkedHashMap<>();
        outMsg.put("loai", "CAP_NHAT_THIET_LAP");
        outMsg.put("maCode", maCode);
        outMsg.put("cauHinh", safeCfg);
        phatThongDiepPhong(maCode, outMsg, session.getId());
    }

    private void xuLyDongBoDiChuyen(WebSocketSession session, String maCode, Integer maTk, Map<String, Object> msg) {
        Integer seat = msg.get("viTriGhe") instanceof Number n ? n.intValue() : null;
        if (seat == null || seat < 0 || seat >= 4 || !quanLyLuotChoi.kiemTraQuyenHanhDong(maCode, maTk, seat)) {
            guiTrangThaiHienTaiChoPhien(session, maCode);
            return;
        }
        int d1 = msg.get("d1") instanceof Number n ? n.intValue() : 0;
        int d2 = msg.get("d2") instanceof Number n ? n.intValue() : 0;
        if (d1 < 1 || d1 > 6 || d2 < 1 || d2 > 6) {
            return;
        }
        int fromTile = msg.get("fromTile") instanceof Number n ? Math.max(0, Math.min(39, n.intValue())) : 0;
        boolean inJail = Boolean.TRUE.equals(msg.get("inJail"));

        Map<String, Object> outMsg = new LinkedHashMap<>();
        outMsg.put("loai", "DONG_BO_DI_CHUYEN");
        outMsg.put("maCode", maCode);
        outMsg.put("maTaiKhoan", maTk);
        outMsg.put("viTriGhe", seat);
        outMsg.put("fromTile", fromTile);
        outMsg.put("inJail", inJail);
        outMsg.put("d1", d1);
        outMsg.put("d2", d2);
        phatThongDiepPhong(maCode, outMsg, session.getId());
    }

    private void xuLySuKienBanCo(WebSocketSession session, String maCode, Integer maTk, Map<String, Object> msg) {
        Object snap = msg.get("trangThaiDongBo");
        if (!(snap instanceof Map<?, ?> mapSnap)) {
            // Bắt buộc mọi gói SU_KIEN_BAN_CO phải đi kèm snapshot để kiểm định thẩm quyền lượt.
            return;
        }
        Integer expectedSeat = msg.get("expectedSeat") instanceof Number n ? n.intValue()
                : (msg.get("nguoiGuiGhe") instanceof Number n2 ? n2.intValue() : null);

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

        Map<String, Object> outMsg = new LinkedHashMap<>();
        outMsg.put("loai", "SU_KIEN_BAN_CO");
        if (msg.get("suKien") instanceof String sk) {
            outMsg.put("suKien", lamSachChuoi(sk, 40));
        }
        if (expectedSeat != null) {
            outMsg.put("expectedSeat", expectedSeat);
        }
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
    }

    private void xuLyKetThucVan(WebSocketSession session, String maCode, Integer maTk, Map<String, Object> msg) {
        int viTriGheThang = msg.get("viTriGheThang") instanceof Number n ? n.intValue() : -1;
        if (viTriGheThang < 0 || viTriGheThang >= 4
                || !quanLyLuotChoi.kiemTraQuyenKetThucVan(maCode, maTk, viTriGheThang)) {
            log.warn("WS_REJECT_END_MATCH phong={} tk={} gheThang={}", maCode, maTk, viTriGheThang);
            return;
        }

        Map<String, Object> outMsg = new LinkedHashMap<>();
        outMsg.put("loai", "KET_THUC_VAN");
        outMsg.put("maCode", maCode);
        outMsg.put("maTaiKhoan", maTk);
        outMsg.put("viTriGheThang", viTriGheThang);
        outMsg.put("tag", msg.get("tag") instanceof String s ? lamSachChuoi(s, 80) : "VÔ ĐỊCH BÀN CỜ");
        String title = msg.get("title") instanceof String s ? lamSachChuoi(s, 120)
                : (msg.get("lyDoThang") instanceof String s2 ? lamSachChuoi(s2, 120) : "CHIẾN THẮNG!");
        outMsg.put("title", title);
        outMsg.put("lyDoThang", title);
        outMsg.put("subtitle", msg.get("subtitle") instanceof String s ? lamSachChuoi(s, 200) : "");
        outMsg.put("showLandmarks", Boolean.TRUE.equals(msg.get("showLandmarks")));
        Map<String, Object> snapChuan = quanLyLuotChoi.layBanSaoTrangThai(maCode);
        if (snapChuan != null) {
            outMsg.put("trangThaiDongBo", snapChuan);
        }
        // Không bao giờ chuyển tiếp trường "ketQua" từ client để chống giả mạo thông báo thưởng Xu.
        phatThongDiepPhong(maCode, outMsg, session.getId());
    }

    private void xuLyVoiceSignal(WebSocketSession session, String maCode, Integer maTk, Map<String, Object> msg) {
        String action = msg.get("action") instanceof String s ? s : "";
        if (!ALLOWED_VOICE_ACTIONS.contains(action)) return;

        String from = msg.get("from") instanceof String s ? s.trim() : "";
        if (!SAFE_PEER_ID.matcher(from).matches()) return;

        // Khóa cứng mỗi phiên WebSocket chỉ được phép phát dưới đúng một voicePeerId của chính mình.
        if (!xacMinhQuyenSoHuuVoicePeer(session, maCode, from)) {
            log.warn("WS_VOICE_SPOOF phong={} tk={} session={} from={}", maCode, maTk, session.getId(), from);
            return;
        }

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

        Map<String, Object> outMsg = new LinkedHashMap<>();
        outMsg.put("loai", "VOICE_SIGNAL");
        outMsg.put("action", action);
        outMsg.put("maCode", maCode);
        outMsg.put("from", from);

        if (msg.get("to") instanceof String toRaw && !toRaw.isBlank()) {
            String to = toRaw.trim();
            if (!SAFE_PEER_ID.matcher(to).matches()) return;
            outMsg.put("to", to);
        }
        if (msg.get("hasAudio") instanceof Boolean hasAudio) {
            outMsg.put("hasAudio", hasAudio);
        }

        if ("OFFER".equals(action) || "ANSWER".equals(action)) {
            if (!(msg.get("sdp") instanceof Map<?, ?> sdpMap)) return;
            String type = sdpMap.get("type") instanceof String t ? t : "";
            String sdpBody = sdpMap.get("sdp") instanceof String b ? b : "";
            if ((!"offer".equals(type) && !"answer".equals(type))
                    || sdpBody.isEmpty() || sdpBody.length() > MAX_SDP_CHARS) {
                return;
            }
            outMsg.put("sdp", Map.of("type", type, "sdp", sdpBody));
        } else if ("ICE".equals(action)) {
            Object candObj = msg.get("candidate");
            if (candObj == null) return;
            try {
                if (objectMapper.writeValueAsString(candObj).length() > MAX_ICE_CHARS) return;
            } catch (Exception e) {
                return;
            }
            outMsg.put("candidate", candObj);
        }

        if ("JOIN".equals(action)) {
            log.info("VOICE_JOIN phong={} tk={} from={} to={}", maCode, maTk, from, outMsg.get("to"));
        }
        phatThongDiepPhong(maCode, outMsg, session.getId());
    }

    private boolean xacMinhQuyenSoHuuVoicePeer(WebSocketSession session, String maCode, String from) {
        String existing = phienToiVoicePeer.get(session.getId());
        if (existing != null) {
            return existing.equals(from);
        }
        Set<WebSocketSession> peers = kenhPhong.get(maCode);
        if (peers != null) {
            for (WebSocketSession other : peers) {
                if (!other.getId().equals(session.getId()) && other.isOpen()
                        && from.equals(phienToiVoicePeer.get(other.getId()))) {
                    return false;
                }
            }
        }
        String prev = phienToiVoicePeer.putIfAbsent(session.getId(), from);
        return prev == null || prev.equals(from);
    }

    private String lamSachChuoi(String input, int maxLen) {
        if (input == null) return "";
        String cleaned = CTRL_CHARS.matcher(input).replaceAll("").trim();
        return cleaned.length() > maxLen ? cleaned.substring(0, maxLen) : cleaned;
    }

    public void dongPhienTheoToken(String wsToken) {
        if (wsToken == null || wsToken.isBlank()) return;
        String target = wsToken.trim();
        for (WebSocketSession s : tatCaPhien.values()) {
            Object tok = s.getAttributes() != null ? s.getAttributes().get(XacThucWebSocket.ATTR_WS_TOKEN) : null;
            if (target.equals(tok)) {
                dongPhienThuong(s, "Da dang xuat");
            }
        }
    }

    public void dongPhienTrongPhong(String maCodeRaw, Integer maTaiKhoan) {
        if (maCodeRaw == null || maTaiKhoan == null) return;
        String code = maCodeRaw.trim().toUpperCase();
        Set<WebSocketSession> sessions = kenhPhong.get(code);
        if (sessions == null || sessions.isEmpty()) return;
        for (WebSocketSession s : sessions) {
            if (maTaiKhoan.equals(phienToiTaiKhoan.get(s.getId()))) {
                sessions.remove(s);
                phienToiPhong.remove(s.getId());
                dongPhienThuong(s, "Da roi phong");
            }
        }
        if (sessions.isEmpty()) {
            kenhPhong.remove(code);
        }
    }

    @Override
    public void afterConnectionClosed(WebSocketSession session, CloseStatus status) {
        tatCaPhien.remove(session.getId());
        gioiHanTinNhan.remove(session.getId());
        gioiHanAudio.remove(session.getId());
        viPhamRateLimit.remove(session.getId());
        String peerId = phienToiVoicePeer.remove(session.getId());
        if (peerId != null) {
            voiceAudioCount.remove(peerId);
        }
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
        tatCaPhien.remove(session.getId());
        try {
            if (session.isOpen()) {
                session.close(CloseStatus.POLICY_VIOLATION.withReason(lyDo));
            }
        } catch (Exception ignored) {
        }
    }

    private void dongPhienThuong(WebSocketSession session, String lyDo) {
        tatCaPhien.remove(session.getId());
        try {
            if (session.isOpen()) {
                session.close(CloseStatus.NORMAL.withReason(lyDo));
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
