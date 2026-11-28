package com.cotyphu.dao;

import com.cotyphu.model.TaiKhoan;
import org.springframework.jdbc.core.JdbcTemplate;
import org.springframework.jdbc.core.RowMapper;
import org.springframework.jdbc.support.GeneratedKeyHolder;
import org.springframework.jdbc.support.KeyHolder;
import org.springframework.stereotype.Repository;

import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.sql.Date;
import java.sql.PreparedStatement;
import java.sql.Timestamp;
import java.util.HexFormat;
import java.util.List;
import java.util.Optional;

@Repository
public class TaiKhoanDAO {

    private final JdbcTemplate jdbc;

    public TaiKhoanDAO(JdbcTemplate jdbc) {
        this.jdbc = jdbc;
    }

    private final RowMapper<TaiKhoan> mapper = (rs, rowNum) -> {
        TaiKhoan tk = new TaiKhoan();
        tk.setMaTaiKhoan(rs.getInt("ma_tai_khoan"));
        tk.setTenDangNhap(rs.getString("ten_dang_nhap"));
        tk.setMatKhauHash(rs.getString("mat_khau_hash"));
        tk.setHoTen(rs.getString("ho_ten"));
        tk.setEmail(rs.getString("email"));
        tk.setNhanVatMacDinh(rs.getInt("nhan_vat_mac_dinh"));
        tk.setSoDuXu(rs.getLong("so_du_xu"));
        tk.setSoTranThang(rs.getInt("so_tran_thang"));
        tk.setSoTranChoi(rs.getInt("so_tran_choi"));
        Date dd = rs.getDate("ngay_diem_danh");
        if (dd != null) tk.setNgayDiemDanh(dd.toLocalDate());
        tk.setTrangThai(rs.getString("trang_thai"));
        Timestamp nt = rs.getTimestamp("ngay_tao");
        if (nt != null) tk.setNgayTao(nt.toLocalDateTime());
        return tk;
    };

    public static String bamMatKhau(String rawPassword) {
        try {
            MessageDigest md = MessageDigest.getInstance("SHA-256");
            byte[] digest = md.digest(rawPassword.getBytes(StandardCharsets.UTF_8));
            return HexFormat.of().formatHex(digest);
        } catch (Exception e) {
            throw new IllegalStateException("Khong the ma hoa mat khau", e);
        }
    }

    public Optional<TaiKhoan> timTheoTenDangNhap(String tenDangNhap) {
        List<TaiKhoan> list = jdbc.query(
                "SELECT * FROM TaiKhoan WHERE LOWER(ten_dang_nhap) = LOWER(?)",
                mapper, tenDangNhap);
        return list.stream().findFirst();
    }

    public Optional<TaiKhoan> timTheoMa(int maTaiKhoan) {
        List<TaiKhoan> list = jdbc.query(
                "SELECT * FROM TaiKhoan WHERE ma_tai_khoan = ?",
                mapper, maTaiKhoan);
        return list.stream().findFirst();
    }

    public TaiKhoan dangKy(String tenDangNhap, String matKhau, String hoTen, String email, int nhanVat) {
        String hash = bamMatKhau(matKhau);
        long xuTanThu = 25000L;
        int nv = Math.max(0, Math.min(3, nhanVat));

        KeyHolder kh = new GeneratedKeyHolder();
        jdbc.update(con -> {
            PreparedStatement ps = con.prepareStatement(
                    "INSERT INTO TaiKhoan (ten_dang_nhap, mat_khau_hash, ho_ten, email, nhan_vat_mac_dinh, so_du_xu) VALUES (?, ?, ?, ?, ?, ?)",
                    new String[]{"ma_tai_khoan"});
            ps.setString(1, tenDangNhap.trim());
            ps.setString(2, hash);
            ps.setString(3, (hoTen == null || hoTen.isBlank()) ? tenDangNhap.trim() : hoTen.trim());
            ps.setString(4, (email == null || email.isBlank()) ? null : email.trim());
            ps.setInt(5, nv);
            ps.setLong(6, xuTanThu);
            return ps;
        }, kh);

        Number key = kh.getKey();
        int id = key != null ? key.intValue() : timTheoTenDangNhap(tenDangNhap).map(TaiKhoan::getMaTaiKhoan).orElseThrow();
        jdbc.update(
                "INSERT INTO GiaoDichXu (ma_tai_khoan, loai_giao_dich, so_xu, so_du_sau, ghi_chu) VALUES (?, 'TANG_TAN_THU', ?, ?, ?)",
                id, xuTanThu, xuTanThu, "Quà tặng tân thủ Tỷ Phú Đất Việt (+25,000 Xu)");
        return timTheoMa(id).orElseThrow();
    }

    public Optional<TaiKhoan> xacThucDangNhap(String tenDangNhap, String matKhau) {
        Optional<TaiKhoan> opt = timTheoTenDangNhap(tenDangNhap);
        if (opt.isEmpty()) return Optional.empty();
        TaiKhoan tk = opt.get();
        if (!"HOAT_DONG".equalsIgnoreCase(tk.getTrangThai())) return Optional.empty();
        String hash = bamMatKhau(matKhau);
        if (!hash.equalsIgnoreCase(tk.getMatKhauHash())) return Optional.empty();
        return Optional.of(tk);
    }

    public void capNhatNhanVat(int maTaiKhoan, int nhanVat) {
        int nv = Math.max(0, Math.min(3, nhanVat));
        jdbc.update("UPDATE TaiKhoan SET nhan_vat_mac_dinh = ? WHERE ma_tai_khoan = ?", nv, maTaiKhoan);
    }

    public void capNhatThongKeTranDau(int maTaiKhoan, boolean laNguoiThang) {
        if (laNguoiThang) {
            jdbc.update("UPDATE TaiKhoan SET so_tran_choi = so_tran_choi + 1, so_tran_thang = so_tran_thang + 1 WHERE ma_tai_khoan = ?", maTaiKhoan);
        } else {
            jdbc.update("UPDATE TaiKhoan SET so_tran_choi = so_tran_choi + 1 WHERE ma_tai_khoan = ?", maTaiKhoan);
        }
    }

    public List<TaiKhoan> layBangXepHangTyPhu(int gioiHan) {
        int limit = Math.max(1, Math.min(50, gioiHan));
        return jdbc.query(
                "SELECT * FROM TaiKhoan ORDER BY so_du_xu DESC, so_tran_thang DESC OFFSET 0 ROWS FETCH NEXT ? ROWS ONLY",
                mapper, limit);
    }
}
