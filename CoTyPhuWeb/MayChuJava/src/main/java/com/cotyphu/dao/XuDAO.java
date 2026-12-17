package com.cotyphu.dao;

import com.cotyphu.model.GiaoDichXu;
import org.springframework.jdbc.core.JdbcTemplate;
import org.springframework.jdbc.core.RowMapper;
import org.springframework.stereotype.Repository;
import org.springframework.transaction.annotation.Transactional;

import java.sql.Date;
import java.sql.Timestamp;
import java.time.LocalDate;
import java.util.List;

@Repository
public class XuDAO {

    private final JdbcTemplate jdbc;

    public XuDAO(JdbcTemplate jdbc) {
        this.jdbc = jdbc;
    }

    private final RowMapper<GiaoDichXu> mapper = (rs, rowNum) -> {
        GiaoDichXu gd = new GiaoDichXu();
        gd.setMaGiaoDich(rs.getInt("ma_giao_dich"));
        gd.setMaTaiKhoan(rs.getInt("ma_tai_khoan"));
        gd.setLoaiGiaoDich(rs.getString("loai_giao_dich"));
        gd.setSoXu(rs.getLong("so_xu"));
        gd.setSoDuSau(rs.getLong("so_du_sau"));
        gd.setGhiChu(rs.getString("ghi_chu"));
        Timestamp ts = rs.getTimestamp("thoi_gian");
        if (ts != null) gd.setThoiGian(ts.toLocalDateTime());
        return gd;
    };

    public long laySoDuXu(int maTaiKhoan) {
        Long xu = jdbc.queryForObject("SELECT so_du_xu FROM TaiKhoan WHERE ma_tai_khoan = ?", Long.class, maTaiKhoan);
        return xu != null ? xu : 0L;
    }

    @Transactional
    public long thayDoiXu(int maTaiKhoan, long soXuThayDoi, String loaiGiaoDich, String ghiChu) {
        int updated = jdbc.update(
                "UPDATE TaiKhoan SET so_du_xu = so_du_xu + ? WHERE ma_tai_khoan = ? AND so_du_xu + ? >= 0",
                soXuThayDoi, maTaiKhoan, soXuThayDoi);
        if (updated == 0) {
            throw new IllegalStateException("Số dư Xu không đủ để thực hiện giao dịch");
        }
        long soDuMoi = laySoDuXu(maTaiKhoan);
        jdbc.update(
                "INSERT INTO GiaoDichXu (ma_tai_khoan, loai_giao_dich, so_xu, so_du_sau, ghi_chu) VALUES (?, ?, ?, ?, ?)",
                maTaiKhoan, loaiGiaoDich, soXuThayDoi, soDuMoi, ghiChu);
        return soDuMoi;
    }

    @Transactional
    public long diemDanhHangNgay(int maTaiKhoan) {
        LocalDate homNay = LocalDate.now();
        Date ngayCu = jdbc.queryForObject("SELECT ngay_diem_danh FROM TaiKhoan WHERE ma_tai_khoan = ?", Date.class, maTaiKhoan);
        if (ngayCu != null && homNay.equals(ngayCu.toLocalDate())) {
            throw new IllegalStateException("Hôm nay bạn đã nhận thưởng điểm danh rồi!");
        }
        long thuong = 5000L;
        jdbc.update("UPDATE TaiKhoan SET ngay_diem_danh = ? WHERE ma_tai_khoan = ?", Date.valueOf(homNay), maTaiKhoan);
        return thayDoiXu(maTaiKhoan, thuong, "DIEM_DANH", "Điểm danh hằng ngày nhận +5,000 Xu");
    }

    public record NhanVatCuaHang(int id, String ten, long giaXu) {}

    public List<NhanVatCuaHang> layNhanVatCuaHang() {
        return jdbc.query("SELECT ma_nhan_vat, ten_nhan_vat, gia_xu FROM NhanVatCuaHang ORDER BY ma_nhan_vat",
                (rs, row) -> new NhanVatCuaHang(rs.getInt(1), rs.getString(2), rs.getLong(3)));
    }

    @Transactional
    public long muaNhanVat(int maTaiKhoan, int nhanVat) {
        var item = jdbc.query("SELECT ten_nhan_vat, gia_xu FROM NhanVatCuaHang WHERE ma_nhan_vat = ?",
                (rs, row) -> new NhanVatCuaHang(nhanVat, rs.getString(1), rs.getLong(2)), nhanVat)
                .stream().findFirst().orElseThrow(() -> new IllegalArgumentException("Nhân vật không có trong cửa hàng."));
        // Lock the wallet row before reading ownership, including concurrent purchases by the same account.
        if (jdbc.update("UPDATE TaiKhoan SET so_du_xu = so_du_xu WHERE ma_tai_khoan = ?", maTaiKhoan) == 0) {
            throw new IllegalArgumentException("Không tìm thấy tài khoản.");
        }
        var soHuu = TaiKhoanDAO.parseNhanVatSoHuu(jdbc.queryForObject(
                "SELECT nhan_vat_so_huu FROM TaiKhoan WHERE ma_tai_khoan = ?", String.class, maTaiKhoan));
        if (soHuu.contains(nhanVat)) {
            throw new IllegalStateException("Bạn đã sở hữu nhân vật này rồi!");
        }
        long soDuMoi = thayDoiXu(maTaiKhoan, -item.giaXu(), "MUA_NHAN_VAT", "Mua nhân vật " + item.ten());
        soHuu.add(nhanVat);
        jdbc.update("UPDATE TaiKhoan SET nhan_vat_so_huu = ? WHERE ma_tai_khoan = ?",
                TaiKhoanDAO.formatNhanVatSoHuu(soHuu), maTaiKhoan);
        return soDuMoi;
    }

    public List<GiaoDichXu> layLichSuGiaoDich(int maTaiKhoan, int gioiHan) {
        int limit = Math.max(1, Math.min(100, gioiHan));
        return jdbc.query(
                "SELECT * FROM GiaoDichXu WHERE ma_tai_khoan = ? ORDER BY ma_giao_dich DESC OFFSET 0 ROWS FETCH NEXT ? ROWS ONLY",
                mapper, maTaiKhoan, limit);
    }
}
