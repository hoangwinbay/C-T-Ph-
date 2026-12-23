package com.cotyphu.dao;

import com.cotyphu.config.MaHoaDuLieuAes;
import com.cotyphu.model.NguoiChoi;
import com.cotyphu.model.PhongChoi;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.jdbc.core.JdbcTemplate;
import org.springframework.jdbc.core.RowMapper;
import org.springframework.jdbc.support.GeneratedKeyHolder;
import org.springframework.jdbc.support.KeyHolder;
import org.springframework.stereotype.Repository;

import java.sql.PreparedStatement;
import java.sql.Timestamp;
import java.sql.Types;
import java.util.HashSet;
import java.util.List;
import java.util.Optional;
import java.util.Set;
import java.util.concurrent.ThreadLocalRandom;

@Repository
public class PhongDAO {

    private static final String[] TEN_NHAN_VAT = {"Sói Xám", "Mèo Lái Tàu", "Cún Váy Xanh", "Chó Becgie", null, null, "Cáo Quạt", "Hươu Cao Cổ", "Lừa Cà Rốt", "Ếch Rapper"};

    private final JdbcTemplate jdbc;

    private final TaiKhoanDAO taiKhoanDAO;

    private final MaHoaDuLieuAes maHoaDuLieuAes;

    public PhongDAO(JdbcTemplate jdbc, TaiKhoanDAO taiKhoanDAO) {
        this(jdbc, taiKhoanDAO, new MaHoaDuLieuAes());
    }

    @Autowired
    public PhongDAO(JdbcTemplate jdbc, TaiKhoanDAO taiKhoanDAO, MaHoaDuLieuAes maHoaDuLieuAes) {
        this.jdbc = jdbc;
        this.taiKhoanDAO = taiKhoanDAO;
        this.maHoaDuLieuAes = maHoaDuLieuAes;
    }

    private final RowMapper<PhongChoi> phongMapper = (rs, rowNum) -> {
        PhongChoi p = new PhongChoi();
        p.setMaPhong(rs.getInt("ma_phong"));
        p.setMaCode(rs.getString("ma_code"));
        p.setTenPhong(rs.getString("ten_phong"));
        p.setMatKhauPhong(rs.getString("mat_khau_phong"));
        int chu = rs.getInt("ma_chu_phong");
        if (!rs.wasNull()) p.setMaChuPhong(chu);
        p.setTenChuPhong(rs.getString("ten_chu_phong"));
        p.setSoNguoiToiDa(rs.getInt("so_nguoi_toi_da"));
        p.setMucCuocXu(rs.getLong("muc_cuoc_xu"));
        p.setVonKhoiDiem(rs.getInt("von_khoi_diem"));
        p.setThoiGianTranPhut(rs.getInt("thoi_gian_tran_phut"));
        p.setChoPhepBot(rs.getBoolean("cho_phep_bot"));
        p.setCongBo(rs.getObject("cong_bo") == null || rs.getBoolean("cong_bo"));
        p.setCheDoChoi(rs.getString("che_do_choi"));
        p.setTrangThai(rs.getString("trang_thai"));
        Timestamp ts = rs.getTimestamp("ngay_tao");
        if (ts != null) p.setNgayTao(ts.toLocalDateTime());
        return p;
    };

    private final RowMapper<NguoiChoi> nguoiChoiMapper = (rs, rowNum) -> {
        NguoiChoi nc = new NguoiChoi();
        nc.setMaNguoiChoi(rs.getInt("ma_nguoi_choi"));
        nc.setMaPhong(rs.getInt("ma_phong"));
        int tk = rs.getInt("ma_tai_khoan");
        if (!rs.wasNull()) nc.setMaTaiKhoan(tk);
        nc.setTenHienThi(rs.getString("ten_hien_thi"));
        nc.setLaBot(rs.getBoolean("la_bot"));
        nc.setViTriGhe(rs.getInt("vi_tri_ghe"));
        nc.setNhanVat(rs.getInt("nhan_vat"));
        nc.setSanSang(rs.getBoolean("san_sang"));
        nc.setTienMat(rs.getInt("tien_mat"));
        nc.setViTriO(rs.getInt("vi_tri_o"));
        nc.setTrongTu(rs.getBoolean("trong_tu"));
        nc.setSoLuotTu(rs.getInt("so_luot_tu"));
        nc.setTheRaTu(rs.getInt("the_ra_tu"));
        nc.setDaPhaSan(rs.getBoolean("da_pha_san"));
        nc.setAnhDaiDien(rs.getString("anh_dai_dien"));
        return nc;
    };

    private String sinhMaCode() {
        String chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        for (int attempt = 0; attempt < 20; attempt++) {
            StringBuilder sb = new StringBuilder("VN");
            for (int i = 0; i < 4; i++) {
                sb.append(chars.charAt(ThreadLocalRandom.current().nextInt(chars.length())));
            }
            Integer c = jdbc.queryForObject("SELECT COUNT(*) FROM PhongChoi WHERE ma_code = ?", Integer.class, sb.toString());
            if (c == null || c == 0) return sb.toString();
        }
        return "VN" + (1000 + ThreadLocalRandom.current().nextInt(9000));
    }

    public List<NguoiChoi> layNguoiChoiTrongPhong(int maPhong) {
        return jdbc.query(
                "SELECT nc.*, tk.anh_dai_dien FROM NguoiChoi nc LEFT JOIN TaiKhoan tk ON tk.ma_tai_khoan = nc.ma_tai_khoan WHERE nc.ma_phong = ? ORDER BY nc.vi_tri_ghe ASC",
                nguoiChoiMapper, maPhong);
    }

    public List<PhongChoi> layDanhSachPhongHoatDong() {
        List<PhongChoi> list = jdbc.query(
                "SELECT * FROM PhongChoi WHERE trang_thai = 'CHO' AND cong_bo = TRUE ORDER BY ngay_tao DESC OFFSET 0 ROWS FETCH NEXT 30 ROWS ONLY",
                phongMapper);
        for (PhongChoi p : list) {
            p.setDanhSachNguoiChoi(layNguoiChoiTrongPhong(p.getMaPhong()));
        }
        return list;
    }

    public Optional<PhongChoi> timTheoMaCode(String maCode) {
        if (maCode == null || maCode.isBlank()) return Optional.empty();
        List<PhongChoi> list = jdbc.query("SELECT * FROM PhongChoi WHERE UPPER(ma_code) = UPPER(?)", phongMapper, maCode.trim());
        if (list.isEmpty()) return Optional.empty();
        PhongChoi p = list.get(0);
        p.setDanhSachNguoiChoi(layNguoiChoiTrongPhong(p.getMaPhong()));
        return Optional.of(p);
    }

    public PhongChoi taoPhong(Integer maChuPhong, String tenChuPhong, String tenPhong, String matKhau,
                              int soNguoiToiDa, long mucCuocXu, int vonKhoiDiem, int thoiGianPhut,
                              boolean choPhepBot, int nhanVatChuPhong) {
        return taoPhong(maChuPhong, tenChuPhong, tenPhong, matKhau, soNguoiToiDa, mucCuocXu,
                vonKhoiDiem, thoiGianPhut, choPhepBot, nhanVatChuPhong, true, "DON");
    }

    public PhongChoi taoPhong(Integer maChuPhong, String tenChuPhong, String tenPhong, String matKhau,
                              int soNguoiToiDa, long mucCuocXu, int vonKhoiDiem, int thoiGianPhut,
                              boolean choPhepBot, int nhanVatChuPhong, boolean congBo, String cheDoChoi) {
        String code = sinhMaCode();
        String cheDo = "DOI".equalsIgnoreCase(cheDoChoi) ? "DOI" : "DON";
        int maxP = "DOI".equals(cheDo) ? 4 : Math.max(2, Math.min(4, soNguoiToiDa));
        long cuoc = Math.max(0L, mucCuocXu);
        int von = Math.max(5000, Math.min(50000, vonKhoiDiem));
        int phut = Math.max(5, Math.min(60, thoiGianPhut));

        KeyHolder kh = new GeneratedKeyHolder();
        jdbc.update(con -> {
            PreparedStatement ps = con.prepareStatement(
                    "INSERT INTO PhongChoi (ma_code, ten_phong, mat_khau_phong, ma_chu_phong, ten_chu_phong, so_nguoi_toi_da, muc_cuoc_xu, von_khoi_diem, thoi_gian_tran_phut, cho_phep_bot, cong_bo, che_do_choi, trang_thai) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, 'CHO')",
                    new String[]{"ma_phong"});
            ps.setString(1, code);
            ps.setString(2, (tenPhong == null || tenPhong.isBlank()) ? ("DOI".equals(cheDo) ? "Phòng Đấu Đội" : "Phòng Đấu Đơn") : tenPhong.trim());
            String matKhauMaHoa = (matKhau == null || matKhau.isBlank()) ? null : maHoaDuLieuAes.maHoa(matKhau.trim());
            ps.setString(3, matKhauMaHoa);
            if (maChuPhong != null) ps.setInt(4, maChuPhong); else ps.setNull(4, Types.INTEGER);
            ps.setString(5, tenChuPhong);
            ps.setInt(6, maxP);
            ps.setLong(7, cuoc);
            ps.setInt(8, von);
            ps.setInt(9, phut);
            ps.setBoolean(10, choPhepBot);
            ps.setBoolean(11, congBo);
            ps.setString(12, cheDo);
            return ps;
        }, kh);

        Number key = kh.getKey();
        int maPhong = key != null ? key.intValue() : timTheoMaCode(code).map(PhongChoi::getMaPhong).orElseThrow();
        themNguoiChoiVaoPhong(maPhong, maChuPhong, tenChuPhong, false, nhanVatChuPhong, von);
        return timTheoMaCode(code).orElseThrow();
    }

    public NguoiChoi themNguoiChoiVaoPhong(int maPhong, Integer maTaiKhoan, String tenHienThi, boolean laBot, int nhanVatUuTien, int vonKhoiDiem) {
        List<NguoiChoi> hienTai = layNguoiChoiTrongPhong(maPhong);
        if (maTaiKhoan != null) {
            for (NguoiChoi nc : hienTai) {
                if (!nc.isLaBot() && maTaiKhoan.equals(nc.getMaTaiKhoan())) {
                    return nc;
                }
            }
        }

        Set<Integer> gheDaCo = new HashSet<>();
        Set<Integer> nhanVatDaCo = new HashSet<>();
        for (NguoiChoi nc : hienTai) {
            gheDaCo.add(nc.getViTriGhe());
            nhanVatDaCo.add(nc.getNhanVat());
        }

        int gheTrong = -1;
        for (int g = 0; g < 4; g++) {
            if (!gheDaCo.contains(g)) {
                gheTrong = g;
                break;
            }
        }
        if (gheTrong < 0) {
            throw new IllegalStateException("Phòng đã đủ người chơi");
        }

        int nhanVat = nhanVatUuTien;
        if (nhanVat < 0 || nhanVat >= TEN_NHAN_VAT.length || TEN_NHAN_VAT[nhanVat] == null
                || (TaiKhoanDAO.nhanVatTraPhi(nhanVat) && (laBot || maTaiKhoan == null || !taiKhoanDAO.daSoHuuNhanVat(maTaiKhoan, nhanVat)))
                || nhanVatDaCo.contains(nhanVat)) {
            nhanVat = gheTrong;
            for (int c = 0; c < 4; c++) {
                if (!nhanVatDaCo.contains(c)) {
                    nhanVat = c;
                    break;
                }
            }
        }

        String ten = (tenHienThi == null || tenHienThi.isBlank())
                ? (laBot ? ("Máy • " + TEN_NHAN_VAT[nhanVat]) : TEN_NHAN_VAT[nhanVat])
                : tenHienThi.trim();

        int gheChon = gheTrong;
        int nvChon = nhanVat;
        jdbc.update(con -> {
            PreparedStatement ps = con.prepareStatement(
                    "INSERT INTO NguoiChoi (ma_phong, ma_tai_khoan, ten_hien_thi, la_bot, vi_tri_ghe, nhan_vat, san_sang, tien_mat) VALUES (?, ?, ?, ?, ?, ?, ?, ?)");
            ps.setInt(1, maPhong);
            if (maTaiKhoan != null) ps.setInt(2, maTaiKhoan); else ps.setNull(2, Types.INTEGER);
            ps.setString(3, ten);
            ps.setBoolean(4, laBot);
            ps.setInt(5, gheChon);
            ps.setInt(6, nvChon);
            ps.setBoolean(7, laBot);
            ps.setInt(8, vonKhoiDiem);
            return ps;
        });

        return layNguoiChoiTrongPhong(maPhong).stream()
                .filter(n -> n.getViTriGhe() == gheChon)
                .findFirst()
                .orElseThrow();
    }

    public void xoaBotCuoiCung(int maPhong) {
        List<NguoiChoi> bots = layNguoiChoiTrongPhong(maPhong).stream().filter(NguoiChoi::isLaBot).toList();
        if (!bots.isEmpty()) {
            NguoiChoi last = bots.get(bots.size() - 1);
            jdbc.update("DELETE FROM NguoiChoi WHERE ma_nguoi_choi = ?", last.getMaNguoiChoi());
        }
    }

    public void roiPhong(int maPhong, Integer maTaiKhoan, Integer viTriGhe) {
        if (maTaiKhoan != null) {
            jdbc.update("DELETE FROM NguoiChoi WHERE ma_phong = ? AND ma_tai_khoan = ?", maPhong, maTaiKhoan);
        } else if (viTriGhe != null) {
            jdbc.update("DELETE FROM NguoiChoi WHERE ma_phong = ? AND vi_tri_ghe = ?", maPhong, viTriGhe);
        }
        List<PhongChoi> info = jdbc.query("SELECT * FROM PhongChoi WHERE ma_phong = ?", phongMapper, maPhong);
        if (info.isEmpty()) return;
        PhongChoi phong = info.get(0);
        boolean dangCho = "CHO".equalsIgnoreCase(phong.getTrangThai());
        boolean laPhongBot = "VNBOT1".equalsIgnoreCase(phong.getMaCode()) || "VNBOT2".equalsIgnoreCase(phong.getMaCode());
        if (laPhongBot && dangCho) return;

        List<NguoiChoi> conLai = layNguoiChoiTrongPhong(maPhong);
        boolean conNguoiThat = conLai.stream().anyMatch(n -> !n.isLaBot());
        if (conLai.isEmpty() || (!dangCho && !conNguoiThat)) {
            jdbc.update("UPDATE PhongChoi SET trang_thai = 'KET_THUC' WHERE ma_phong = ?", maPhong);
        }
    }

    public void capNhatLuaChonNguoiChoi(int maPhong, int viTriGhe, Integer nhanVat, Boolean sanSang) {
        if (nhanVat != null) {
            int nv = nhanVat >= 0 && nhanVat < TEN_NHAN_VAT.length && TEN_NHAN_VAT[nhanVat] != null ? nhanVat : 0;
            jdbc.update("UPDATE NguoiChoi SET nhan_vat = ? WHERE ma_phong = ? AND vi_tri_ghe = ?", nv, maPhong, viTriGhe);
        }
        if (sanSang != null) {
            jdbc.update("UPDATE NguoiChoi SET san_sang = ? WHERE ma_phong = ? AND vi_tri_ghe = ?", sanSang, maPhong, viTriGhe);
        }
    }

    public void lapDayBotDenSoLuong(PhongChoi phong, int soLuongMucTieu) {
        List<NguoiChoi> hienTai = layNguoiChoiTrongPhong(phong.getMaPhong());
        int canThem = Math.min(phong.getSoNguoiToiDa(), soLuongMucTieu) - hienTai.size();
        for (int i = 0; i < canThem; i++) {
            themNguoiChoiVaoPhong(phong.getMaPhong(), null, null, true, -1, phong.getVonKhoiDiem());
        }
    }

    public void capNhatTrangThaiPhong(int maPhong, String trangThai) {
        jdbc.update("UPDATE PhongChoi SET trang_thai = ? WHERE ma_phong = ?", trangThai, maPhong);
    }

    public void capNhatCauHinhPhong(int maPhong, long mucCuocXu, int vonKhoiDiem, int thoiGianPhut) {
        long cuoc = Math.max(0L, mucCuocXu);
        int von = Math.max(5000, Math.min(50000, vonKhoiDiem));
        int phut = Math.max(5, Math.min(60, thoiGianPhut));
        jdbc.update("UPDATE PhongChoi SET muc_cuoc_xu = ?, von_khoi_diem = ?, thoi_gian_tran_phut = ? WHERE ma_phong = ?",
                cuoc, von, phut, maPhong);
        jdbc.update("UPDATE NguoiChoi SET tien_mat = ? WHERE ma_phong = ?", von, maPhong);
    }
}
