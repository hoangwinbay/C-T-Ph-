package com.cotyphu;

import com.cotyphu.dao.TaiKhoanDAO;
import com.cotyphu.dao.VanChoiDAO;
import com.cotyphu.dao.XuDAO;
import com.cotyphu.game.BanCo;
import com.cotyphu.game.LuatChoi;
import com.cotyphu.model.TaiKhoan;
import com.cotyphu.model.TaiSan;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;

import java.util.HashMap;
import java.util.Map;

import static org.junit.jupiter.api.Assertions.*;

@SpringBootTest(properties = {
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

        assertThrows(IllegalStateException.class, () ->
                xuDAO.thayDoiXu(tk.getMaTaiKhoan(), -999999L, "CUOC_PHONG", "Trừ quá số dư"));
    }
}
