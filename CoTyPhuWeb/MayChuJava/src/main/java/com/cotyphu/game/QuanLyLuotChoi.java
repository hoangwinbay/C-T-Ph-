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

import java.util.Comparator;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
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
    private final Map<Integer, Boolean> vanDaKetThucSet = new ConcurrentHashMap<>();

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

        Map<String, Object> payload = new HashMap<>();
        payload.put("phong", capNhat);
        payload.put("vanChoi", van);
        return payload;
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
            return Map.of("daGhiNhan", true, "maVan", van.getMaVan());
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
        trangThaiPhongCache.remove(maCode.toUpperCase());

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
