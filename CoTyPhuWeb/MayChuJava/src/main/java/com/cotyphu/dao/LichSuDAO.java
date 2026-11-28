package com.cotyphu.dao;

import com.cotyphu.model.LichSuChoi;
import org.springframework.jdbc.core.JdbcTemplate;
import org.springframework.jdbc.core.RowMapper;
import org.springframework.stereotype.Repository;

import java.sql.PreparedStatement;
import java.sql.Timestamp;
import java.sql.Types;
import java.util.List;

@Repository
public class LichSuDAO {

    private final JdbcTemplate jdbc;

    public LichSuDAO(JdbcTemplate jdbc) {
        this.jdbc = jdbc;
    }

    private final RowMapper<LichSuChoi> mapper = (rs, rowNum) -> {
        LichSuChoi ls = new LichSuChoi();
        ls.setMaLichSu(rs.getInt("ma_lich_su"));
        int van = rs.getInt("ma_van");
        if (!rs.wasNull()) ls.setMaVan(van);
        int phong = rs.getInt("ma_phong");
        if (!rs.wasNull()) ls.setMaPhong(phong);
        int tk = rs.getInt("ma_tai_khoan");
        if (!rs.wasNull()) ls.setMaTaiKhoan(tk);
        ls.setTenPhong(rs.getString("ten_phong"));
        ls.setTenNguoiChoi(rs.getString("ten_nguoi_choi"));
        ls.setNhanVat(rs.getInt("nhan_vat"));
        ls.setHangChungCuoc(rs.getInt("hang_chung_cuoc"));
        ls.setTaiSanCuoiTran(rs.getInt("tai_san_cuoi_tran"));
        ls.setXuThayDoi(rs.getLong("xu_thay_doi"));
        ls.setKetQua(rs.getString("ket_qua"));
        ls.setLyDo(rs.getString("ly_do"));
        Timestamp ts = rs.getTimestamp("thoi_gian_ghi");
        if (ts != null) ls.setThoiGianGhi(ts.toLocalDateTime());
        return ls;
    };

    public void ghiLichSu(LichSuChoi ls) {
        jdbc.update(con -> {
            PreparedStatement ps = con.prepareStatement(
                    "INSERT INTO LichSuChoi (ma_van, ma_phong, ma_tai_khoan, ten_phong, ten_nguoi_choi, nhan_vat, hang_chung_cuoc, tai_san_cuoi_tran, xu_thay_doi, ket_qua, ly_do) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)");
            if (ls.getMaVan() != null) ps.setInt(1, ls.getMaVan()); else ps.setNull(1, Types.INTEGER);
            if (ls.getMaPhong() != null) ps.setInt(2, ls.getMaPhong()); else ps.setNull(2, Types.INTEGER);
            if (ls.getMaTaiKhoan() != null) ps.setInt(3, ls.getMaTaiKhoan()); else ps.setNull(3, Types.INTEGER);
            ps.setString(4, ls.getTenPhong());
            ps.setString(5, ls.getTenNguoiChoi());
            ps.setInt(6, ls.getNhanVat());
            ps.setInt(7, ls.getHangChungCuoc());
            ps.setInt(8, ls.getTaiSanCuoiTran());
            ps.setLong(9, ls.getXuThayDoi());
            ps.setString(10, ls.getKetQua());
            ps.setString(11, ls.getLyDo());
            return ps;
        });
    }

    public List<LichSuChoi> layTheoTaiKhoan(int maTaiKhoan, int gioiHan) {
        int limit = Math.max(1, Math.min(100, gioiHan));
        return jdbc.query(
                "SELECT * FROM LichSuChoi WHERE ma_tai_khoan = ? ORDER BY ma_lich_su DESC OFFSET 0 ROWS FETCH NEXT ? ROWS ONLY",
                mapper, maTaiKhoan, limit);
    }

    public List<LichSuChoi> layLichSuToanMayChu(int gioiHan) {
        int limit = Math.max(1, Math.min(100, gioiHan));
        return jdbc.query(
                "SELECT * FROM LichSuChoi ORDER BY ma_lich_su DESC OFFSET 0 ROWS FETCH NEXT ? ROWS ONLY",
                mapper, limit);
    }
}
