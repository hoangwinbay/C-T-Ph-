package com.cotyphu.dao;

import org.springframework.jdbc.core.JdbcTemplate;
import org.springframework.stereotype.Repository;

import java.sql.Timestamp;
import java.util.HashMap;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

@Repository
public class BanBeDAO {

    private final JdbcTemplate jdbc;

    public BanBeDAO(JdbcTemplate jdbc) {
        this.jdbc = jdbc;
    }

    public Map<String, Object> layTongQuanBanBe(int maTaiKhoan) {
        List<Map<String, Object>> banBe = jdbc.query(
                """
                SELECT b.ma_ket_ban, t.ma_tai_khoan, t.ten_dang_nhap, t.ho_ten, t.nhan_vat_mac_dinh
                FROM BanBe b
                JOIN TaiKhoan t ON t.ma_tai_khoan = CASE WHEN b.ma_nguoi_gui = ? THEN b.ma_nguoi_nhan ELSE b.ma_nguoi_gui END
                WHERE b.trang_thai = 'BAN_BE' AND (b.ma_nguoi_gui = ? OR b.ma_nguoi_nhan = ?)
                ORDER BY t.ho_ten
                """,
                (rs, rowNum) -> {
                    Map<String, Object> item = new LinkedHashMap<>();
                    item.put("maKetBan", rs.getInt("ma_ket_ban"));
                    item.put("maTaiKhoan", rs.getInt("ma_tai_khoan"));
                    item.put("tenDangNhap", rs.getString("ten_dang_nhap"));
                    item.put("hoTen", rs.getString("ho_ten"));
                    item.put("nhanVatMacDinh", rs.getInt("nhan_vat_mac_dinh"));
                    return item;
                },
                maTaiKhoan, maTaiKhoan, maTaiKhoan
        );

        List<Map<String, Object>> loiMoiKetBan = jdbc.query(
                """
                SELECT b.ma_ket_ban, t.ma_tai_khoan, t.ten_dang_nhap, t.ho_ten, t.nhan_vat_mac_dinh
                FROM BanBe b
                JOIN TaiKhoan t ON t.ma_tai_khoan = b.ma_nguoi_gui
                WHERE b.trang_thai = 'CHO' AND b.ma_nguoi_nhan = ?
                ORDER BY b.ngay_tao DESC
                """,
                (rs, rowNum) -> {
                    Map<String, Object> item = new LinkedHashMap<>();
                    item.put("maKetBan", rs.getInt("ma_ket_ban"));
                    item.put("maTaiKhoan", rs.getInt("ma_tai_khoan"));
                    item.put("tenDangNhap", rs.getString("ten_dang_nhap"));
                    item.put("hoTen", rs.getString("ho_ten"));
                    item.put("nhanVatMacDinh", rs.getInt("nhan_vat_mac_dinh"));
                    return item;
                },
                maTaiKhoan
        );

        List<Map<String, Object>> daGui = jdbc.query(
                """
                SELECT b.ma_ket_ban, t.ma_tai_khoan, t.ten_dang_nhap, t.ho_ten, t.nhan_vat_mac_dinh
                FROM BanBe b
                JOIN TaiKhoan t ON t.ma_tai_khoan = b.ma_nguoi_nhan
                WHERE b.trang_thai = 'CHO' AND b.ma_nguoi_gui = ?
                ORDER BY b.ngay_tao DESC
                """,
                (rs, rowNum) -> {
                    Map<String, Object> item = new LinkedHashMap<>();
                    item.put("maKetBan", rs.getInt("ma_ket_ban"));
                    item.put("maTaiKhoan", rs.getInt("ma_tai_khoan"));
                    item.put("tenDangNhap", rs.getString("ten_dang_nhap"));
                    item.put("hoTen", rs.getString("ho_ten"));
                    item.put("nhanVatMacDinh", rs.getInt("nhan_vat_mac_dinh"));
                    return item;
                },
                maTaiKhoan
        );

        Map<String, Object> out = new LinkedHashMap<>();
        out.put("banBe", banBe);
        out.put("loiMoiKetBan", loiMoiKetBan);
        out.put("daGui", daGui);
        return out;
    }

    public List<Map<String, Object>> timNguoiChoi(String tuKhoa, int maTaiKhoan) {
        String q = tuKhoa == null ? "" : tuKhoa.trim().toLowerCase();
        if (q.isEmpty()) {
            return List.of();
        }
        String pattern = "%" + q + "%";

        List<Map<String, Object>> matches = jdbc.query(
                """
                SELECT ma_tai_khoan, ten_dang_nhap, ho_ten, nhan_vat_mac_dinh
                FROM TaiKhoan
                WHERE ma_tai_khoan <> ? AND trang_thai = 'HOAT_DONG'
                  AND (LOWER(ten_dang_nhap) LIKE ? OR LOWER(ho_ten) LIKE ?)
                ORDER BY ho_ten
                """,
                (rs, rowNum) -> {
                    Map<String, Object> item = new LinkedHashMap<>();
                    item.put("maTaiKhoan", rs.getInt("ma_tai_khoan"));
                    item.put("tenDangNhap", rs.getString("ten_dang_nhap"));
                    item.put("hoTen", rs.getString("ho_ten"));
                    item.put("nhanVatMacDinh", rs.getInt("nhan_vat_mac_dinh"));
                    return item;
                },
                maTaiKhoan, pattern, pattern
        ).stream().limit(10).toList();

        Map<Integer, String> relMap = new HashMap<>();
        jdbc.query(
                "SELECT ma_nguoi_gui, ma_nguoi_nhan, trang_thai FROM BanBe WHERE ma_nguoi_gui = ? OR ma_nguoi_nhan = ?",
                rs -> {
                    int gui = rs.getInt("ma_nguoi_gui");
                    int nhan = rs.getInt("ma_nguoi_nhan");
                    String tt = rs.getString("trang_thai");
                    int other = gui == maTaiKhoan ? nhan : gui;
                    if ("BAN_BE".equalsIgnoreCase(tt)) {
                        relMap.put(other, "BAN_BE");
                    } else if (gui == maTaiKhoan) {
                        relMap.put(other, "DA_GUI");
                    } else {
                        relMap.put(other, "CHO_DUYET");
                    }
                },
                maTaiKhoan, maTaiKhoan
        );

        for (Map<String, Object> item : matches) {
            int id = (Integer) item.get("maTaiKhoan");
            item.put("quanHe", relMap.getOrDefault(id, "CHUA_KET_BAN"));
        }
        return matches;
    }

    public String guiLoiMoiKetBan(int maNguoiGui, int maNguoiNhan) {
        if (maNguoiGui <= 0 || maNguoiNhan <= 0) {
            throw new IllegalArgumentException("Thông tin tài khoản không hợp lệ.");
        }
        if (maNguoiGui == maNguoiNhan) {
            throw new IllegalArgumentException("Không thể tự kết bạn với chính mình.");
        }

        Integer countGui = jdbc.queryForObject("SELECT COUNT(*) FROM TaiKhoan WHERE ma_tai_khoan = ?", Integer.class, maNguoiGui);
        Integer countNhan = jdbc.queryForObject("SELECT COUNT(*) FROM TaiKhoan WHERE ma_tai_khoan = ?", Integer.class, maNguoiNhan);
        if (countGui == null || countGui == 0 || countNhan == null || countNhan == 0) {
            throw new IllegalArgumentException("Không tìm thấy tài khoản người chơi.");
        }

        List<Map<String, Object>> existing = jdbc.queryForList(
                "SELECT ma_ket_ban, ma_nguoi_gui, trang_thai FROM BanBe WHERE (ma_nguoi_gui = ? AND ma_nguoi_nhan = ?) OR (ma_nguoi_gui = ? AND ma_nguoi_nhan = ?)",
                maNguoiGui, maNguoiNhan, maNguoiNhan, maNguoiGui
        );

        if (!existing.isEmpty()) {
            Map<String, Object> row = existing.get(0);
            int maKetBan = ((Number) row.get("ma_ket_ban")).intValue();
            int guiId = ((Number) row.get("ma_nguoi_gui")).intValue();
            String trangThai = String.valueOf(row.get("trang_thai"));

            if ("BAN_BE".equalsIgnoreCase(trangThai)) {
                throw new IllegalStateException("Hai bạn đã là bạn bè.");
            }
            if (guiId == maNguoiGui) {
                throw new IllegalStateException("Bạn đã gửi lời mời kết bạn trước đó.");
            }
            jdbc.update("UPDATE BanBe SET trang_thai = 'BAN_BE' WHERE ma_ket_ban = ?", maKetBan);
            return "Đã chấp nhận lời mời và trở thành bạn bè!";
        }

        jdbc.update("INSERT INTO BanBe (ma_nguoi_gui, ma_nguoi_nhan, trang_thai) VALUES (?, ?, 'CHO')", maNguoiGui, maNguoiNhan);
        return "Đã gửi lời mời kết bạn!";
    }

    public void phanHoiLoiMoi(int maKetBan, int maTaiKhoan, boolean chapNhan) {
        Integer count = jdbc.queryForObject(
                "SELECT COUNT(*) FROM BanBe WHERE ma_ket_ban = ? AND ma_nguoi_nhan = ? AND trang_thai = 'CHO'",
                Integer.class, maKetBan, maTaiKhoan
        );
        if (count == null || count == 0) {
            throw new IllegalArgumentException("Lời mời kết bạn không tồn tại hoặc đã được xử lý.");
        }
        if (chapNhan) {
            jdbc.update("UPDATE BanBe SET trang_thai = 'BAN_BE' WHERE ma_ket_ban = ?", maKetBan);
        } else {
            jdbc.update("DELETE FROM BanBe WHERE ma_ket_ban = ?", maKetBan);
        }
    }

    public void huyKetBan(int maTaiKhoan, int maBanBe) {
        jdbc.update(
                "DELETE FROM BanBe WHERE (ma_nguoi_gui = ? AND ma_nguoi_nhan = ?) OR (ma_nguoi_gui = ? AND ma_nguoi_nhan = ?)",
                maTaiKhoan, maBanBe, maBanBe, maTaiKhoan
        );
    }

    public boolean laBanBe(int a, int b) {
        Integer count = jdbc.queryForObject(
                "SELECT COUNT(*) FROM BanBe WHERE trang_thai = 'BAN_BE' AND ((ma_nguoi_gui = ? AND ma_nguoi_nhan = ?) OR (ma_nguoi_gui = ? AND ma_nguoi_nhan = ?))",
                Integer.class, a, b, b, a
        );
        return count != null && count > 0;
    }

    public void guiLoiMoiPhong(int maNguoiMoi, String tenNguoiMoi, int maNguoiNhan, String maCode, String loaiPhong) {
        String code = maCode == null ? "" : maCode.trim().toUpperCase();
        String loai = "DOI".equalsIgnoreCase(loaiPhong) ? "DOI" : "DON";
        jdbc.update(
                "DELETE FROM LoiMoiPhong WHERE ma_nguoi_moi = ? AND ma_nguoi_nhan = ? AND ma_code = ? AND trang_thai = 'CHO'",
                maNguoiMoi, maNguoiNhan, code
        );
        jdbc.update(
                "INSERT INTO LoiMoiPhong (ma_nguoi_moi, ten_nguoi_moi, ma_nguoi_nhan, ma_code, loai_phong, trang_thai) VALUES (?, ?, ?, ?, ?, 'CHO')",
                maNguoiMoi, tenNguoiMoi, maNguoiNhan, code, loai
        );
    }

    public List<Map<String, Object>> layLoiMoiPhongDangCho(int maTaiKhoan) {
        return jdbc.query(
                """
                SELECT ma_loi_moi, ma_nguoi_moi, ten_nguoi_moi, ma_code, loai_phong, ngay_tao
                FROM LoiMoiPhong
                WHERE ma_nguoi_nhan = ? AND trang_thai = 'CHO'
                ORDER BY ngay_tao DESC
                """,
                (rs, rowNum) -> {
                    Map<String, Object> item = new LinkedHashMap<>();
                    item.put("maLoiMoi", rs.getInt("ma_loi_moi"));
                    item.put("maNguoiMoi", rs.getInt("ma_nguoi_moi"));
                    item.put("tenNguoiMoi", rs.getString("ten_nguoi_moi"));
                    item.put("maCode", rs.getString("ma_code"));
                    item.put("loaiPhong", rs.getString("loai_phong"));
                    Timestamp ts = rs.getTimestamp("ngay_tao");
                    item.put("ngayTao", ts != null ? ts.toLocalDateTime().toString() : null);
                    return item;
                },
                maTaiKhoan
        ).stream().limit(5).toList();
    }

    public void danhDauDaXuLyLoiMoi(int maLoiMoi, int maTaiKhoan) {
        jdbc.update(
                "UPDATE LoiMoiPhong SET trang_thai = 'DA_XU_LY' WHERE ma_loi_moi = ? AND ma_nguoi_nhan = ?",
                maLoiMoi, maTaiKhoan
        );
    }
}
