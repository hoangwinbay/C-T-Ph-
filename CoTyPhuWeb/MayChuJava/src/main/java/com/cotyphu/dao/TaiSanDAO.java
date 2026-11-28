package com.cotyphu.dao;

import com.cotyphu.model.TaiSan;
import org.springframework.jdbc.core.JdbcTemplate;
import org.springframework.jdbc.core.RowMapper;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class TaiSanDAO {

    private final JdbcTemplate jdbc;

    public TaiSanDAO(JdbcTemplate jdbc) {
        this.jdbc = jdbc;
    }

    private final RowMapper<TaiSan> mapper = (rs, rowNum) -> {
        TaiSan ts = new TaiSan();
        ts.setMaTaiSan(rs.getInt("ma_tai_san"));
        ts.setMaVan(rs.getInt("ma_van"));
        ts.setMaO(rs.getInt("ma_o"));
        ts.setViTriGheSoHuu(rs.getInt("vi_tri_ghe_so_huu"));
        ts.setCapCongTrinh(rs.getInt("cap_cong_trinh"));
        ts.setTongGiaTri(rs.getInt("tong_gia_tri"));
        ts.setHeSoLeHoi(rs.getInt("he_so_le_hoi"));
        ts.setCoKhien(rs.getBoolean("co_khien"));
        ts.setSoLuotCupDien(rs.getInt("so_luot_cup_dien"));
        return ts;
    };

    public List<TaiSan> layTaiSanTheoVan(int maVan) {
        return jdbc.query("SELECT * FROM TaiSan WHERE ma_van = ? ORDER BY ma_o ASC", mapper, maVan);
    }

    public void luuHoacCapNhatTaiSan(TaiSan ts) {
        Integer count = jdbc.queryForObject(
                "SELECT COUNT(*) FROM TaiSan WHERE ma_van = ? AND ma_o = ?",
                Integer.class, ts.getMaVan(), ts.getMaO());
        if (count != null && count > 0) {
            jdbc.update(
                    "UPDATE TaiSan SET vi_tri_ghe_so_huu = ?, cap_cong_trinh = ?, tong_gia_tri = ?, he_so_le_hoi = ?, co_khien = ?, so_luot_cup_dien = ? WHERE ma_van = ? AND ma_o = ?",
                    ts.getViTriGheSoHuu(), ts.getCapCongTrinh(), ts.getTongGiaTri(), ts.getHeSoLeHoi(),
                    ts.isCoKhien(), ts.getSoLuotCupDien(), ts.getMaVan(), ts.getMaO());
        } else {
            jdbc.update(
                    "INSERT INTO TaiSan (ma_van, ma_o, vi_tri_ghe_so_huu, cap_cong_trinh, tong_gia_tri, he_so_le_hoi, co_khien, so_luot_cup_dien) VALUES (?, ?, ?, ?, ?, ?, ?, ?)",
                    ts.getMaVan(), ts.getMaO(), ts.getViTriGheSoHuu(), ts.getCapCongTrinh(), ts.getTongGiaTri(),
                    ts.getHeSoLeHoi(), ts.isCoKhien(), ts.getSoLuotCupDien());
        }
    }

    public void xoaTaiSan(int maVan, int maO) {
        jdbc.update("DELETE FROM TaiSan WHERE ma_van = ? AND ma_o = ?", maVan, maO);
    }
}
