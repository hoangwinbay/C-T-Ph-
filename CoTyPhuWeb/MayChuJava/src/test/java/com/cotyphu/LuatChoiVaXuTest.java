package com.cotyphu;

import com.cotyphu.config.CauHinhCoSoDuLieu;
import com.cotyphu.dao.PhongDAO;
import com.cotyphu.dao.TaiKhoanDAO;
import com.cotyphu.dao.VanChoiDAO;
import com.cotyphu.dao.XuDAO;
import com.cotyphu.game.BanCo;
import com.cotyphu.game.LuatChoi;
import com.cotyphu.game.QuanLyLuotChoi;
import com.cotyphu.model.PhongChoi;
import com.cotyphu.model.TaiKhoan;
import com.cotyphu.model.TaiSan;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

import static org.junit.jupiter.api.Assertions.*;

@SpringBootTest(properties = {
        "cotyphu.db.postgres.url=",
        "cotyphu.db.mssql.url=jdbc:sqlserver://127.0.0.1:1;loginTimeout=1",
        "cotyphu.db.h2.url=jdbc:h2:mem:test_cotyphu;MODE=MSSQLServer;DATABASE_TO_LOWER=TRUE;DB_CLOSE_DELAY=-1"
})
class LuatChoiVaXuTest {

    @Autowired
    private VanChoiDAO vanChoiDAO;

    @Autowired
    private TaiKhoanDAO taiKhoanDAO;

    @Autowired
    private XuDAO xuDAO;

    @Autowired
    private PhongDAO phongDAO;

    @Autowired
    private QuanLyLuotChoi quanLyLuotChoi;

    @Test
    void kiemTra40DiaDanhVaTinhTienThueDocQuyen() {
        BanCo banCo = new BanCo(vanChoiDAO.layTatCaDiaDanh());
        assertEquals(40, banCo.getDanhSachO().size());

        LuatChoi luat = new LuatChoi();
        Map<Integer, TaiSan> soHuu = new HashMap<>();

        // So huu tron bo Nhom 1 (o 1, 3, 4) -> tien thue x2
        for (int idx : new int[]{1, 3, 4}) {
            TaiSan ts = new TaiSan();
            ts.setMaO(idx);
            ts.setViTriGheSoHuu(0);
            ts.setCapCongTrinh(0);
            ts.setTongGiaTri(banCo.layO(idx).getGiaMua());
            soHuu.put(idx, ts);
        }

        // Van Mieu P0 = 500 -> thue co ban 50 -> du bo mau x2 = 100
        assertEquals(100, luat.tinhTienThue(banCo, 1, soHuu));

        // So huu du 4 Danh Thang Tim -> Thang Dot Tu
        for (int idx : BanCo.O_DANH_THANG_TIM) {
            TaiSan ts = new TaiSan();
            ts.setMaO(idx);
            ts.setViTriGheSoHuu(0);
            soHuu.put(idx, ts);
        }
        assertEquals("ĐỘC QUYỀN 4 DANH THẮNG TÍM", luat.kiemTraDieuKienThangDotTu(banCo, 0, soHuu));
    }

    @Test
    void kiemTraChongAmSoDuViXuVaMaHoaMatKhau() {
        TaiKhoan tk = taiKhoanDAO.dangKy("test_typhu", "matkhau123", "Tỷ Phú Kiểm Thử", "test@cotyphu.vn", 2);
        assertEquals(25000L, tk.getSoDuXu());
        assertNotEquals("matkhau123", tk.getMatKhauHash());

        long sauTru = xuDAO.thayDoiXu(tk.getMaTaiKhoan(), -5000L, "CUOC_PHONG", "Trừ cược thử nghiệm");
        assertEquals(20000L, sauTru);

        String sampleDataUrl = "data:image/jpeg;base64,/9j/4AAQ";
        taiKhoanDAO.capNhatAnhDaiDien(tk.getMaTaiKhoan(), sampleDataUrl);
        assertEquals(sampleDataUrl, taiKhoanDAO.timTheoMa(tk.getMaTaiKhoan()).orElseThrow().getAnhDaiDien());

        assertThrows(IllegalStateException.class, () ->
                xuDAO.thayDoiXu(tk.getMaTaiKhoan(), -999999L, "CUOC_PHONG", "Trừ quá số dư"));
    }

    @Test
    void kiemTraChuyenDoiDatabaseUrlPostgres() {
        String[] uriCfg = CauHinhCoSoDuLieu.parsePostgresConfig(
                "postgresql://user1:pass%40123@ep-demo.neon.tech:5432/neondb?sslmode=require", "", "");
        assertEquals("jdbc:postgresql://ep-demo.neon.tech:5432/neondb?sslmode=require", uriCfg[0]);
        assertEquals("user1", uriCfg[1]);
        assertEquals("pass@123", uriCfg[2]);

        String[] jdbcCfg = CauHinhCoSoDuLieu.parsePostgresConfig(
                "jdbc:postgresql://localhost:5432/cotyphu", "postgres", "secret");
        assertEquals("jdbc:postgresql://localhost:5432/cotyphu", jdbcCfg[0]);
        assertEquals("postgres", jdbcCfg[1]);
        assertEquals("secret", jdbcCfg[2]);
    }

    @Autowired
    private CauHinhCoSoDuLieu cauHinhCoSoDuLieu;

    @Autowired
    private org.springframework.jdbc.core.JdbcTemplate jdbc;

    @Autowired
    private org.springframework.transaction.PlatformTransactionManager transactionManager;

    @Test
    void xoaNhanVatCuMaKhongThayDoiSoDu() throws Exception {
        TaiKhoan tk = taiKhoanDAO.dangKy("test_shop_nv", "matkhau123", "Chu Shop Test", "shop@cotyphu.vn", 0);
        int ma = tk.getMaTaiKhoan();
        jdbc.update("UPDATE TaiKhoan SET nhan_vat_mac_dinh = 4, nhan_vat_so_huu = '0,1,2,3,4,5' WHERE ma_tai_khoan = ?", ma);
        for (int id : List.of(4, 5)) {
            jdbc.update("DELETE FROM AmThanhNhanVat WHERE ma_nhan_vat = ?", id);
            jdbc.update("INSERT INTO AmThanhNhanVat VALUES (?, 'legacy', 'hop', 'land')", id);
        }

        cauHinhCoSoDuLieu.khoiTaoDuLieuBanDau(jdbc, transactionManager).run();
        cauHinhCoSoDuLieu.khoiTaoDuLieuBanDau(jdbc, transactionManager).run();

        assertEquals("0,1,2,3", jdbc.queryForObject("SELECT nhan_vat_so_huu FROM TaiKhoan WHERE ma_tai_khoan = ?", String.class, ma));
        assertEquals(0, taiKhoanDAO.timTheoMa(ma).orElseThrow().getNhanVatMacDinh());
        for (int id : List.of(4, 5)) {
            assertFalse(taiKhoanDAO.layTatCaAmThanhNhanVat().containsKey(id));
            assertThrows(IllegalArgumentException.class, () -> xuDAO.muaNhanVat(ma, id));
        }
        assertEquals(tk.getSoDuXu(), taiKhoanDAO.timTheoMa(ma).orElseThrow().getSoDuXu());
    }

    @Test
    void muaNhanVatChiTruXuMotLanVaLuuQuyenSoHuu() {
        int ma = taiKhoanDAO.dangKy("test_new_shop", "matkhau123", "Shop Test", "newshop@cotyphu.vn", 0).getMaTaiKhoan();
        assertFalse(taiKhoanDAO.daSoHuuNhanVat(ma, 6));
        assertEquals(5000L, xuDAO.muaNhanVat(ma, 6));
        assertThrows(IllegalStateException.class, () -> xuDAO.muaNhanVat(ma, 6));
        assertThrows(IllegalStateException.class, () -> xuDAO.muaNhanVat(ma, 7));
        assertEquals(List.of(0, 1, 2, 3, 6), taiKhoanDAO.timTheoMa(ma).orElseThrow().getNhanVatSoHuu());
        assertEquals(5000L, xuDAO.laySoDuXu(ma));
        assertEquals(1, xuDAO.layLichSuGiaoDich(ma, 20).stream().filter(g -> "MUA_NHAN_VAT".equals(g.getLoaiGiaoDich())).count());
        taiKhoanDAO.capNhatNhanVat(ma, 6);
        assertEquals(6, taiKhoanDAO.timTheoMa(ma).orElseThrow().getNhanVatMacDinh());
    }

    @Test
    void haiGiaoDichCungLucKhongTruXuHaiLan() throws Exception {
        int ma = taiKhoanDAO.dangKy("test_concurrent_shop", "matkhau123", "Shop Test", "concurrent@cotyphu.vn", 0).getMaTaiKhoan();
        xuDAO.thayDoiXu(ma, 20000L, "NAP_XU", "Test concurrent purchase");
        var barrier = new java.util.concurrent.CyclicBarrier(2);
        java.util.concurrent.Callable<Boolean> mua = () -> {
            barrier.await(5, java.util.concurrent.TimeUnit.SECONDS);
            try {
                xuDAO.muaNhanVat(ma, 9);
                return true;
            } catch (IllegalStateException e) {
                return false;
            }
        };
        try (var threads = java.util.concurrent.Executors.newFixedThreadPool(2)) {
            var first = threads.submit(mua);
            var second = threads.submit(mua);
            assertNotEquals(first.get(10, java.util.concurrent.TimeUnit.SECONDS), second.get(10, java.util.concurrent.TimeUnit.SECONDS));
        }
        assertEquals(25000L, xuDAO.laySoDuXu(ma));
        assertEquals(List.of(0, 1, 2, 3, 9), taiKhoanDAO.timTheoMa(ma).orElseThrow().getNhanVatSoHuu());
    }

    @Test
    void kiemTraPhanQuyenLuotNguoiVaBotVaThoatTran() {
        TaiKhoan tkA = taiKhoanDAO.dangKy("turn_user_a", "matkhau123", "Người Chơi A", "turna@cotyphu.vn", 0);
        TaiKhoan tkB = taiKhoanDAO.dangKy("turn_user_b", "matkhau123", "Người Chơi B", "turnb@cotyphu.vn", 1);

        PhongChoi phong = phongDAO.taoPhong(tkA.getMaTaiKhoan(), tkA.getHoTen(), "Phòng Test Lượt",
                null, 4, 0L, 15000, 20, true, 0);
        phongDAO.themNguoiChoiVaoPhong(phong.getMaPhong(), tkB.getMaTaiKhoan(), tkB.getHoTen(), false, 1, 15000);
        quanLyLuotChoi.batDauVanChoi(phong.getMaCode(), true);

        String code = phong.getMaCode();
        // Ghế 0 thuộc tkA, ghế 1 thuộc tkB, ghế 2 và 3 là Bot
        assertTrue(quanLyLuotChoi.kiemTraQuyenHanhDong(code, tkA.getMaTaiKhoan(), 0));
        assertFalse(quanLyLuotChoi.kiemTraQuyenHanhDong(code, tkB.getMaTaiKhoan(), 0));
        assertFalse(quanLyLuotChoi.kiemTraQuyenHanhDong(code, tkB.getMaTaiKhoan(), 1));

        List<Map<String, Object>> playersState = new ArrayList<>();
        for (int i = 0; i < 4; i++) {
            Map<String, Object> pm = new HashMap<>();
            pm.put("index", i);
            pm.put("currentTileIndex", 0);
            pm.put("money", 15000);
            pm.put("properties", List.of());
            pm.put("isBankrupt", false);
            playersState.add(pm);
        }

        // tkB không thể gửi snapshot khi đang là lượt ghế 0
        Map<String, Object> snapTo1 = new HashMap<>();
        snapTo1.put("currentPlayerIndex", 1);
        snapTo1.put("players", playersState);
        assertFalse(quanLyLuotChoi.xacThucVaCapNhatTrangThai(code, tkB.getMaTaiKhoan(), 0, snapTo1).hopLe());

        // tkA gửi snapshot hợp lệ chuyển lượt từ 0 -> 1
        QuanLyLuotChoi.KetQuaDongBo kq1 = quanLyLuotChoi.xacThucVaCapNhatTrangThai(code, tkA.getMaTaiKhoan(), 0, snapTo1);
        assertTrue(kq1.hopLe());
        assertEquals(1L, kq1.seq());

        // Snapshot cũ (expectedSeat = 0) bị từ chối
        assertFalse(quanLyLuotChoi.xacThucVaCapNhatTrangThai(code, tkA.getMaTaiKhoan(), 0, snapTo1).hopLe());

        // tkB gửi snapshot chuyển lượt từ 1 -> 2 (lượt Bot)
        Map<String, Object> snapTo2 = new HashMap<>();
        snapTo2.put("currentPlayerIndex", 2);
        snapTo2.put("players", playersState);
        QuanLyLuotChoi.KetQuaDongBo kq2 = quanLyLuotChoi.xacThucVaCapNhatTrangThai(code, tkB.getMaTaiKhoan(), 1, snapTo2);
        assertTrue(kq2.hopLe());
        assertEquals(2L, kq2.seq());

        // Trên lượt Bot (ghế 2): chỉ người điều phối Bot (tkA) có quyền, tkB không có quyền
        assertTrue(quanLyLuotChoi.kiemTraQuyenHanhDong(code, tkA.getMaTaiKhoan(), 2));
        assertFalse(quanLyLuotChoi.kiemTraQuyenHanhDong(code, tkB.getMaTaiKhoan(), 2));

        // tkA thoát trận -> ghế 0 phá sản và quyền điều phối Bot chuyển sang tkB
        Map<String, Object> afterExit = quanLyLuotChoi.ghiNhanThoatTranTrongCache(code, 0);
        assertNotNull(afterExit);
        assertTrue(quanLyLuotChoi.kiemTraQuyenHanhDong(code, tkB.getMaTaiKhoan(), 2));
        assertFalse(quanLyLuotChoi.kiemTraQuyenHanhDong(code, tkA.getMaTaiKhoan(), 2));

        // Kiểm tra thành viên phòng & chống ghi nhận trùng lặp khi kết thúc ván
        assertTrue(quanLyLuotChoi.laThanhVienPhong(code, tkA.getMaTaiKhoan()));
        assertTrue(quanLyLuotChoi.laThanhVienPhong(code, tkB.getMaTaiKhoan()));
        assertFalse(quanLyLuotChoi.laThanhVienPhong(code, -999));

        Map<String, Object> ketThuc1 = quanLyLuotChoi.ketThucVaTraoThuong(code, 1, "CHIẾN THẮNG ĐỘT TỬ!", 12, List.of());
        assertEquals(Boolean.TRUE, ketThuc1.get("daGhiNhan"));
        assertNotEquals(Boolean.TRUE, ketThuc1.get("daTrungLap"));

        Map<String, Object> ketThuc2 = quanLyLuotChoi.ketThucVaTraoThuong(code, 1, "CHIẾN THẮNG ĐỘT TỬ!", 12, List.of());
        assertEquals(Boolean.TRUE, ketThuc2.get("daGhiNhan"));
        assertEquals(Boolean.TRUE, ketThuc2.get("daTrungLap"));
    }
}
