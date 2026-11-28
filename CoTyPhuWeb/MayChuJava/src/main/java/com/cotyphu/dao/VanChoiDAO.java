package com.cotyphu.dao;

import com.cotyphu.model.DiaDanh;
import com.cotyphu.model.VanChoi;
import org.springframework.jdbc.core.JdbcTemplate;
import org.springframework.jdbc.core.RowMapper;
import org.springframework.jdbc.support.GeneratedKeyHolder;
import org.springframework.jdbc.support.KeyHolder;
import org.springframework.stereotype.Repository;

import java.sql.PreparedStatement;
import java.sql.Timestamp;
import java.sql.Types;
import java.util.List;
import java.util.Optional;

@Repository
public class VanChoiDAO {

    private final JdbcTemplate jdbc;

    public VanChoiDAO(JdbcTemplate jdbc) {
        this.jdbc = jdbc;
    }

    private final RowMapper<VanChoi> vanMapper = (rs, rowNum) -> {
        VanChoi v = new VanChoi();
        v.setMaVan(rs.getInt("ma_van"));
        v.setMaPhong(rs.getInt("ma_phong"));
        v.setLuotHienTai(rs.getInt("luot_hien_tai"));
        v.setTongSoLuot(rs.getInt("tong_so_luot"));
        v.setThoiGianConLaiGiay(rs.getInt("thoi_gian_con_lai_giay"));
        v.setTrangThai(rs.getString("trang_thai"));
        int thang = rs.getInt("ma_nguoi_thang");
        if (!rs.wasNull()) v.setMaNguoiThang(thang);
        v.setTenNguoiThang(rs.getString("ten_nguoi_thang"));
        v.setLyDoThang(rs.getString("ly_do_thang"));
        Timestamp bd = rs.getTimestamp("thoi_gian_bat_dau");
        if (bd != null) v.setThoiGianBatDau(bd.toLocalDateTime());
        Timestamp kt = rs.getTimestamp("thoi_gian_ket_thuc");
        if (kt != null) v.setThoiGianKetThuc(kt.toLocalDateTime());
        return v;
    };

    private final RowMapper<DiaDanh> diaDanhMapper = (rs, rowNum) -> {
        DiaDanh d = new DiaDanh();
        d.setMaO(rs.getInt("ma_o"));
        d.setTenDiaDanh(rs.getString("ten_dia_danh"));
        d.setLoaiO(rs.getString("loai_o"));
        d.setNhomMau(rs.getString("nhom_mau"));
        d.setMaMauHex(rs.getString("ma_mau_hex"));
        d.setCanhBanCo(rs.getString("canh_ban_co"));
        d.setGiaMua(rs.getInt("gia_mua"));
        d.setTienThueCoBan(rs.getInt("tien_thue_co_ban"));
        d.setTienThueBoMau(rs.getInt("tien_thue_bo_mau"));
        d.setTienThueKhachSan(rs.getInt("tien_thue_khach_san"));
        d.setBieuTuong(rs.getString("bieu_tuong"));
        d.setMoTa(rs.getString("mo_ta"));
        return d;
    };

    public List<DiaDanh> layTatCaDiaDanh() {
        return jdbc.query("SELECT * FROM DiaDanh ORDER BY ma_o ASC", diaDanhMapper);
    }

    public VanChoi taoVanMoi(int maPhong, int thoiGianGiay) {
        KeyHolder kh = new GeneratedKeyHolder();
        jdbc.update(con -> {
            PreparedStatement ps = con.prepareStatement(
                    "INSERT INTO VanChoi (ma_phong, luot_hien_tai, tong_so_luot, thoi_gian_con_lai_giay, trang_thai) VALUES (?, 0, 0, ?, 'DANG_DIEN_RA')",
                    new String[]{"ma_van"});
            ps.setInt(1, maPhong);
            ps.setInt(2, thoiGianGiay);
            return ps;
        }, kh);

        Number key = kh.getKey();
        if (key != null) {
            return timTheoMa(key.intValue()).orElseThrow();
        }
        return timVanDangChayTheoPhong(maPhong).orElseThrow();
    }

    public Optional<VanChoi> timTheoMa(int maVan) {
        List<VanChoi> list = jdbc.query("SELECT * FROM VanChoi WHERE ma_van = ?", vanMapper, maVan);
        return list.stream().findFirst();
    }

    public Optional<VanChoi> timVanDangChayTheoPhong(int maPhong) {
        List<VanChoi> list = jdbc.query(
                "SELECT * FROM VanChoi WHERE ma_phong = ? ORDER BY ma_van DESC OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY",
                vanMapper, maPhong);
        return list.stream().findFirst();
    }

    public void capNhatTienDoVan(int maVan, int luotHienTai, int tongSoLuot, int thoiGianConLaiGiay) {
        jdbc.update(
                "UPDATE VanChoi SET luot_hien_tai = ?, tong_so_luot = ?, thoi_gian_con_lai_giay = ? WHERE ma_van = ?",
                luotHienTai, tongSoLuot, thoiGianConLaiGiay, maVan);
    }

    public void ketThucVan(int maVan, Integer maNguoiThang, String tenNguoiThang, String lyDoThang, int tongSoLuot) {
        jdbc.update(con -> {
            PreparedStatement ps = con.prepareStatement(
                    "UPDATE VanChoi SET trang_thai = 'HOAN_THANH', ma_nguoi_thang = ?, ten_nguoi_thang = ?, ly_do_thang = ?, tong_so_luot = ?, thoi_gian_ket_thuc = CURRENT_TIMESTAMP WHERE ma_van = ?");
            if (maNguoiThang != null) ps.setInt(1, maNguoiThang); else ps.setNull(1, Types.INTEGER);
            ps.setString(2, tenNguoiThang);
            ps.setString(3, lyDoThang);
            ps.setInt(4, tongSoLuot);
            ps.setInt(5, maVan);
            return ps;
        });
    }
}
