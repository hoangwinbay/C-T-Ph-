package com.cotyphu.game;

import com.cotyphu.dao.LichSuDAO;
import com.cotyphu.dao.PhongDAO;
import com.cotyphu.dao.TaiKhoanDAO;
import com.cotyphu.dao.VanChoiDAO;
import com.cotyphu.dao.XuDAO;
import com.cotyphu.model.LichSuChoi;
import com.cotyphu.model.NguoiChoi;
import com.cotyphu.model.PhongChoi;
import com.cotyphu.model.VanChoi;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import java.util.ArrayList;
import java.util.Comparator;
import java.util.HashMap;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;
import java.util.concurrent.ConcurrentHashMap;

@Service
public class QuanLyLuotChoi {

    private final PhongDAO phongDAO;
    private final VanChoiDAO vanChoiDAO;
    private final TaiKhoanDAO taiKhoanDAO;
    private final XuDAO xuDAO;
    private final LichSuDAO lichSuDAO;
    private final XucXac xucXac = new XucXac();
    private final LuatChoi luatChoi = new LuatChoi();

    // Luu ban sao trang thai van choi truc tuyen de dong bo cho nguoi vao lai phong
    private final Map<String, Map<String, Object>> trangThaiPhongCache = new ConcurrentHashMap<>();
    private final Map<String, Long> trangThaiSeqCache = new ConcurrentHashMap<>();
    private final Map<String, Object> khoaPhongCache = new ConcurrentHashMap<>();
    private final Map<Integer, Boolean> vanDaKetThucSet = new ConcurrentHashMap<>();

    public record KetQuaDongBo(boolean hopLe, long seq, Map<String, Object> trangThaiHienTai) {}

    public QuanLyLuotChoi(PhongDAO phongDAO, VanChoiDAO vanChoiDAO, TaiKhoanDAO taiKhoanDAO,
                          XuDAO xuDAO, LichSuDAO lichSuDAO) {
        this.phongDAO = phongDAO;
        this.vanChoiDAO = vanChoiDAO;
        this.taiKhoanDAO = taiKhoanDAO;
        this.xuDAO = xuDAO;
        this.lichSuDAO = lichSuDAO;
    }

    public XucXac getXucXac() { return xucXac; }
    public LuatChoi getLuatChoi() { return luatChoi; }

    @Transactional
    public Map<String, Object> batDauVanChoi(String maCode, boolean tuDongThemBot) {
        PhongChoi phong = phongDAO.timTheoMaCode(maCode)
                .orElseThrow(() -> new IllegalArgumentException("Không tìm thấy phòng " + maCode));

        if ("DANG_CHOI".equalsIgnoreCase(phong.getTrangThai())) {
            VanChoi dangChay = vanChoiDAO.timVanDangChayTheoPhong(phong.getMaPhong()).orElse(null);
            Map<String, Object> res = new HashMap<>();
            res.put("phong", phong);
            res.put("vanChoi", dangChay);
            res.put("trangThaiDongBo", trangThaiPhongCache.get(phong.getMaCode().toUpperCase()));
            return res;
        }

        if (tuDongThemBot || (phong.isChoPhepBot() && phong.getSoNguoiHienTai() < 2)) {
            int mucTieu = Math.max(2, phong.getSoNguoiToiDa());
            phongDAO.lapDayBotDenSoLuong(phong, mucTieu);
            phong = phongDAO.timTheoMaCode(maCode).orElseThrow();
        }

        if (phong.getSoNguoiHienTai() < 2) {
            throw new IllegalStateException("Cần tối thiểu 2 người chơi (hoặc bật thêm Máy) để bắt đầu!");
        }

        // Tru cuoc Xu cua nguoi choi that (neu mucCuocXu > 0)
        long cuoc = phong.getMucCuocXu();
        if (cuoc > 0) {
            for (NguoiChoi nc : phong.getDanhSachNguoiChoi()) {
                if (!nc.isLaBot() && nc.getMaTaiKhoan() != null) {
                    xuDAO.thayDoiXu(nc.getMaTaiKhoan(), -cuoc, "CUOC_PHONG",
                            "Đặt cược vào phòng " + phong.getMaCode() + " (" + phong.getTenPhong() + ")");
                }
            }
        }

        phongDAO.capNhatTrangThaiPhong(phong.getMaPhong(), "DANG_CHOI");
        VanChoi van = vanChoiDAO.taoVanMoi(phong.getMaPhong(), phong.getThoiGianTranPhut() * 60);
        PhongChoi capNhat = phongDAO.timTheoMaCode(maCode).orElseThrow();

        String codeKey = capNhat.getMaCode().toUpperCase();
        trangThaiPhongCache.remove(codeKey);
        trangThaiSeqCache.remove(codeKey);

        Map<String, Object> payload = new HashMap<>();
        payload.put("phong", capNhat);
        payload.put("vanChoi", van);
        return payload;
    }

    private Object layKhoaPhong(String code) {
        return khoaPhongCache.computeIfAbsent(code, k -> new Object());
    }

    private int timGheHienTai(PhongChoi phong, Map<String, Object> snap) {
        if (snap != null && snap.get("currentPlayerIndex") instanceof Number n) {
            return n.intValue();
        }
        return phong.getDanhSachNguoiChoi().stream()
                .mapToInt(NguoiChoi::getViTriGhe)
                .min()
                .orElse(0);
    }

    private Integer timMaTaiKhoanDieuPhoiBot(PhongChoi phong, Map<String, Object> snap) {
        Set<Integer> bankruptSeats = new HashSet<>();
        if (snap != null && snap.get("players") instanceof List<?> playersList) {
            for (Object item : playersList) {
                if (item instanceof Map<?, ?> m && Boolean.TRUE.equals(m.get("isBankrupt"))
                        && m.get("index") instanceof Number idx) {
                    bankruptSeats.add(idx.intValue());
                }
            }
        }
        for (NguoiChoi nc : phong.getDanhSachNguoiChoi()) {
            if (!nc.isLaBot() && nc.getMaTaiKhoan() != null && !bankruptSeats.contains(nc.getViTriGhe())) {
                return nc.getMaTaiKhoan();
            }
        }
        for (NguoiChoi nc : phong.getDanhSachNguoiChoi()) {
            if (!nc.isLaBot() && nc.getMaTaiKhoan() != null) {
                return nc.getMaTaiKhoan();
            }
        }
        return null;
    }

    private boolean laNguoiDieuKhienGheHopLe(PhongChoi phong, Map<String, Object> snap, Integer maTaiKhoan, int seat) {
        NguoiChoi gheTarget = null;
        for (NguoiChoi nc : phong.getDanhSachNguoiChoi()) {
            if (nc.getViTriGhe() == seat) {
                gheTarget = nc;
                break;
            }
        }
        if (gheTarget == null) return false;
        if (gheTarget.isLaBot()) {
            Integer coord = timMaTaiKhoanDieuPhoiBot(phong, snap);
            return maTaiKhoan != null && maTaiKhoan.equals(coord);
        }
        return gheTarget.getMaTaiKhoan() == null || gheTarget.getMaTaiKhoan().equals(maTaiKhoan);
    }

    public boolean kiemTraQuyenHanhDong(String maCode, Integer maTaiKhoan, Integer requestedSeat) {
        if (maCode == null || maCode.isBlank()) return false;
        String code = maCode.trim().toUpperCase();
        synchronized (layKhoaPhong(code)) {
            PhongChoi phong = phongDAO.timTheoMaCode(code).orElse(null);
            if (phong == null) return false;
            Map<String, Object> snap = trangThaiPhongCache.get(code);
            int currentSeat = timGheHienTai(phong, snap);
            if (requestedSeat != null && requestedSeat != currentSeat) {
                return false;
            }
            return laNguoiDieuKhienGheHopLe(phong, snap, maTaiKhoan, currentSeat);
        }
    }

    public boolean laThanhVienPhong(String maCode, Integer maTaiKhoan) {
        if (maCode == null || maCode.isBlank() || maTaiKhoan == null) return false;
        PhongChoi phong = phongDAO.timTheoMaCode(maCode.trim().toUpperCase()).orElse(null);
        if (phong == null) return false;
        return phong.getDanhSachNguoiChoi().stream()
                .anyMatch(nc -> !nc.isLaBot() && maTaiKhoan.equals(nc.getMaTaiKhoan()));
    }

    public boolean laChuPhongHieuLuc(PhongChoi phong, Integer maTaiKhoan) {
        if (phong == null || maTaiKhoan == null) return false;
        if (phong.getMaChuPhong() != null) {
            return phong.getMaChuPhong().equals(maTaiKhoan);
        }
        return phong.getDanhSachNguoiChoi().stream()
                .filter(nc -> !nc.isLaBot() && nc.getMaTaiKhoan() != null)
                .map(NguoiChoi::getMaTaiKhoan)
                .findFirst()
                .map(maTaiKhoan::equals)
                .orElse(false);
    }

    public boolean kiemTraQuyenKetThucVan(String maCode, Integer maTaiKhoan, Integer viTriGheThang) {
        if (maCode == null || maCode.isBlank() || maTaiKhoan == null) return false;
        String code = maCode.trim().toUpperCase();
        synchronized (layKhoaPhong(code)) {
            PhongChoi phong = phongDAO.timTheoMaCode(code).orElse(null);
            if (phong == null) return false;
            boolean laThanhVien = phong.getDanhSachNguoiChoi().stream()
                    .anyMatch(nc -> !nc.isLaBot() && maTaiKhoan.equals(nc.getMaTaiKhoan()));
            if (!laThanhVien) return false;

            Map<String, Object> snap = trangThaiPhongCache.get(code);
            int currentSeat = timGheHienTai(phong, snap);
            if (laNguoiDieuKhienGheHopLe(phong, snap, maTaiKhoan, currentSeat)) {
                return true;
            }
            Integer botCoord = timMaTaiKhoanDieuPhoiBot(phong, snap);
            if (maTaiKhoan.equals(botCoord)) {
                return true;
            }
            if (viTriGheThang != null && kiemTraQuyenSoHuuGhe(code, maTaiKhoan, viTriGheThang) && snap != null) {
                if (snap.get("players") instanceof List<?> rawPlayers) {
                    long aliveCount = rawPlayers.stream()
                            .filter(item -> item instanceof Map<?, ?> m && !Boolean.TRUE.equals(m.get("isBankrupt")))
                            .count();
                    return aliveCount <= 1;
                }
            }
            return false;
        }
    }

    public boolean kiemTraQuyenSoHuuGhe(String maCode, Integer maTaiKhoan, int seat) {
        if (maCode == null || maCode.isBlank()) return false;
        String code = maCode.trim().toUpperCase();
        PhongChoi phong = phongDAO.timTheoMaCode(code).orElse(null);
        if (phong == null) return false;
        for (NguoiChoi nc : phong.getDanhSachNguoiChoi()) {
            if (!nc.isLaBot() && nc.getViTriGhe() == seat) {
                return nc.getMaTaiKhoan() == null || nc.getMaTaiKhoan().equals(maTaiKhoan);
            }
        }
        return false;
    }

    public KetQuaDongBo xacThucVaCapNhatTrangThai(String maCode, Integer maTaiKhoan, Integer expectedSeat,
                                                  Map<String, Object> incomingSnap) {
        if (maCode == null || maCode.isBlank()) {
            return new KetQuaDongBo(false, 0L, null);
        }
        String code = maCode.trim().toUpperCase();
        synchronized (layKhoaPhong(code)) {
            PhongChoi phong = phongDAO.timTheoMaCode(code).orElse(null);
            Map<String, Object> currentSnap = trangThaiPhongCache.get(code);
            long curSeq = trangThaiSeqCache.getOrDefault(code, 0L);
            if (phong == null || incomingSnap == null) {
                return new KetQuaDongBo(false, curSeq, currentSnap);
            }
            int currentSeat = timGheHienTai(phong, currentSnap);
            if (expectedSeat != null && expectedSeat != currentSeat) {
                return new KetQuaDongBo(false, curSeq, currentSnap);
            }
            if (!laNguoiDieuKhienGheHopLe(phong, currentSnap, maTaiKhoan, currentSeat)) {
                return new KetQuaDongBo(false, curSeq, currentSnap);
            }
            Map<String, Object> copy = new HashMap<>(incomingSnap);
            long nextSeq = curSeq + 1L;
            copy.put("seq", nextSeq);
            trangThaiSeqCache.put(code, nextSeq);
            trangThaiPhongCache.put(code, copy);
            return new KetQuaDongBo(true, nextSeq, copy);
        }
    }

    @SuppressWarnings("unchecked")
    public Map<String, Object> ghiNhanThoatTranTrongCache(String maCode, int viTriGhe) {
        if (maCode == null || maCode.isBlank()) return null;
        String code = maCode.trim().toUpperCase();
        synchronized (layKhoaPhong(code)) {
            Map<String, Object> currentSnap = trangThaiPhongCache.get(code);
            if (currentSnap == null) return null;

            Map<String, Object> copy = new HashMap<>(currentSnap);
            List<Map<String, Object>> newPlayers = new ArrayList<>();
            if (currentSnap.get("players") instanceof List<?> rawPlayers) {
                for (Object item : rawPlayers) {
                    if (item instanceof Map<?, ?> m) {
                        Map<String, Object> pm = new HashMap<>((Map<String, Object>) m);
                        if (pm.get("index") instanceof Number idx && idx.intValue() == viTriGhe) {
                            pm.put("isBankrupt", true);
                            pm.put("money", 0);
                            pm.put("properties", List.of());
                            pm.put("inJail", false);
                            pm.put("jailTurns", 0);
                        }
                        newPlayers.add(pm);
                    }
                }
                copy.put("players", newPlayers);
            }

            if (currentSnap.get("tileOwnership") instanceof List<?> rawOwnership) {
                List<Object> newOwnership = new ArrayList<>(rawOwnership.size());
                List<Object> newShield = currentSnap.get("tileShield") instanceof List<?> s
                        ? new ArrayList<>(s) : null;
                List<Object> newBlackout = currentSnap.get("tileBlackoutTurns") instanceof List<?> b
                        ? new ArrayList<>(b) : null;
                for (int i = 0; i < rawOwnership.size(); i++) {
                    Object entry = rawOwnership.get(i);
                    if (entry instanceof Map<?, ?> om && om.get("owner") instanceof Number own
                            && own.intValue() == viTriGhe) {
                        newOwnership.add(null);
                        if (newShield != null && i < newShield.size()) newShield.set(i, false);
                        if (newBlackout != null && i < newBlackout.size()) newBlackout.set(i, 0);
                    } else {
                        newOwnership.add(entry);
                    }
                }
                copy.put("tileOwnership", newOwnership);
                if (newShield != null) copy.put("tileShield", newShield);
                if (newBlackout != null) copy.put("tileBlackoutTurns", newBlackout);
            }

            int curIdx = copy.get("currentPlayerIndex") instanceof Number n ? n.intValue() : 0;
            if (curIdx == viTriGhe && !newPlayers.isEmpty()) {
                int n = newPlayers.size();
                int nextIdx = curIdx;
                for (int step = 1; step <= n; step++) {
                    int candidate = (curIdx + step) % n;
                    Map<String, Object> pm = newPlayers.stream()
                            .filter(p -> p.get("index") instanceof Number pi && pi.intValue() == candidate)
                            .findFirst()
                            .orElse(null);
                    if (pm != null && !Boolean.TRUE.equals(pm.get("isBankrupt"))) {
                        nextIdx = candidate;
                        break;
                    }
                }
                copy.put("currentPlayerIndex", nextIdx);
            }

            long nextSeq = trangThaiSeqCache.getOrDefault(code, 0L) + 1L;
            copy.put("seq", nextSeq);
            trangThaiSeqCache.put(code, nextSeq);
            trangThaiPhongCache.put(code, copy);
            return copy;
        }
    }

    public void capNhatBanSaoTrangThai(String maCode, Map<String, Object> snapshot) {
        if (maCode != null && snapshot != null) {
            trangThaiPhongCache.put(maCode.toUpperCase(), snapshot);
        }
    }

    public Map<String, Object> layBanSaoTrangThai(String maCode) {
        if (maCode == null) return null;
        return trangThaiPhongCache.get(maCode.toUpperCase());
    }

    @Transactional
    public Map<String, Object> ketThucVaTraoThuong(String maCode, int viTriGheThang, String lyDoThang,
                                                   int tongSoLuot, List<Map<String, Object>> ketQuaNguoiChoi) {
        PhongChoi phong = phongDAO.timTheoMaCode(maCode)
                .orElseThrow(() -> new IllegalArgumentException("Không tìm thấy phòng " + maCode));
        VanChoi van = vanChoiDAO.timVanDangChayTheoPhong(phong.getMaPhong())
                .orElseThrow(() -> new IllegalStateException("Không tìm thấy ván chơi của phòng " + maCode));

        if (vanDaKetThucSet.putIfAbsent(van.getMaVan(), Boolean.TRUE) != null || "HOAN_THANH".equalsIgnoreCase(van.getTrangThai())) {
            return Map.of("daGhiNhan", true, "daTrungLap", true, "maVan", van.getMaVan());
        }

        List<NguoiChoi> dsNguoiChoi = phong.getDanhSachNguoiChoi();
        NguoiChoi nguoiThang = dsNguoiChoi.stream()
                .filter(n -> n.getViTriGhe() == viTriGheThang)
                .findFirst()
                .orElse(dsNguoiChoi.isEmpty() ? null : dsNguoiChoi.get(0));

        Integer maTkThang = (nguoiThang != null && !nguoiThang.isLaBot()) ? nguoiThang.getMaTaiKhoan() : null;
        String tenThang = nguoiThang != null ? nguoiThang.getTenHienThi() : "Quán Quân";

        vanChoiDAO.ketThucVan(van.getMaVan(), maTkThang, tenThang, lyDoThang, tongSoLuot);
        phongDAO.capNhatTrangThaiPhong(phong.getMaPhong(), "KET_THUC");
        String codeKey = maCode.toUpperCase();
        trangThaiPhongCache.remove(codeKey);
        trangThaiSeqCache.remove(codeKey);

        long cuoc = phong.getMucCuocXu();
        long quyThuong = Math.max(2000L, cuoc * dsNguoiChoi.size());

        // Trao thuong Xu cho nguoi thang neu la tai khoan that
        if (maTkThang != null) {
            xuDAO.thayDoiXu(maTkThang, quyThuong, "THUONG_THANG",
                    "Chiến thắng ván #" + van.getMaVan() + " phòng " + phong.getMaCode() + " (" + lyDoThang + ")");
        }

        // Xep hang theo ket qua gui len hoac theo danh sach nguoi choi
        Map<Integer, Integer> taiSanMap = new HashMap<>();
        Map<Integer, Boolean> phaSanMap = new HashMap<>();
        if (ketQuaNguoiChoi != null) {
            for (Map<String, Object> item : ketQuaNguoiChoi) {
                int ghe = ((Number) item.getOrDefault("index", 0)).intValue();
                int netWorth = ((Number) item.getOrDefault("netWorth", 0)).intValue();
                boolean bankrupt = Boolean.TRUE.equals(item.get("isBankrupt"));
                taiSanMap.put(ghe, netWorth);
                phaSanMap.put(ghe, bankrupt);
            }
        }

        List<NguoiChoi> xepHang = dsNguoiChoi.stream()
                .sorted(Comparator
                        .<NguoiChoi, Boolean>comparing(n -> n.getViTriGhe() != viTriGheThang)
                        .thenComparing(n -> phaSanMap.getOrDefault(n.getViTriGhe(), false))
                        .thenComparing(Comparator.<NguoiChoi>comparingInt(n -> taiSanMap.getOrDefault(n.getViTriGhe(), n.getTienMat())).reversed()))
                .toList();

        int hang = 1;
        for (NguoiChoi nc : xepHang) {
            boolean thang = (nc.getViTriGhe() == viTriGheThang);
            boolean phaSan = phaSanMap.getOrDefault(nc.getViTriGhe(), false);
            long xuBienDong = thang ? (quyThuong - cuoc) : (-cuoc);
            if (nc.isLaBot()) xuBienDong = 0L;

            if (!nc.isLaBot() && nc.getMaTaiKhoan() != null) {
                taiKhoanDAO.capNhatThongKeTranDau(nc.getMaTaiKhoan(), thang);
            }

            LichSuChoi ls = new LichSuChoi();
            ls.setMaVan(van.getMaVan());
            ls.setMaPhong(phong.getMaPhong());
            ls.setMaTaiKhoan(nc.getMaTaiKhoan());
            ls.setTenPhong(phong.getTenPhong());
            ls.setTenNguoiChoi(nc.getTenHienThi());
            ls.setNhanVat(nc.getNhanVat());
            ls.setHangChungCuoc(hang++);
            ls.setTaiSanCuoiTran(taiSanMap.getOrDefault(nc.getViTriGhe(), nc.getTienMat()));
            ls.setXuThayDoi(xuBienDong);
            ls.setKetQua(thang ? "THANG" : (phaSan ? "PHA_SAN" : "THUA"));
            ls.setLyDo(lyDoThang);
            lichSuDAO.ghiLichSu(ls);
        }

        return Map.of(
                "daGhiNhan", true,
                "maVan", van.getMaVan(),
                "tenNguoiThang", tenThang,
                "quyThuongXu", quyThuong
        );
    }
}
