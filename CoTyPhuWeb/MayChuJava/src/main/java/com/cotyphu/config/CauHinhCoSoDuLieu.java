package com.cotyphu.config;

import com.zaxxer.hikari.HikariConfig;
import com.zaxxer.hikari.HikariDataSource;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.boot.CommandLineRunner;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.jdbc.core.JdbcTemplate;
import org.springframework.transaction.PlatformTransactionManager;
import org.springframework.transaction.support.TransactionTemplate;

import javax.sql.DataSource;
import java.net.URI;
import java.net.URLDecoder;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;
import java.sql.Connection;
import java.sql.DriverManager;
import java.util.Arrays;
import java.util.stream.Collectors;

@Configuration
public class CauHinhCoSoDuLieu {

    private static final Logger log = LoggerFactory.getLogger(CauHinhCoSoDuLieu.class);

    @Value("${cotyphu.db.postgres.url:}")
    private String postgresUrl;

    @Value("${cotyphu.db.postgres.username:}")
    private String postgresUser;

    @Value("${cotyphu.db.postgres.password:}")
    private String postgresPass;

    @Value("${cotyphu.db.mssql.url}")
    private String mssqlUrl;

    @Value("${cotyphu.db.mssql.username}")
    private String mssqlUser;

    @Value("${cotyphu.db.mssql.password}")
    private String mssqlPass;

    @Value("${cotyphu.db.h2.url}")
    private String h2Url;

    @Value("${cotyphu.db.h2.username:sa}")
    private String h2User;

    @Value("${cotyphu.db.h2.password:}")
    private String h2Pass;

    private boolean usingMssql = false;

    @Bean
    public DataSource dataSource() {
        HikariConfig cfg = new HikariConfig();
        if (postgresUrl != null && !postgresUrl.isBlank()) {
            usingMssql = false;
            String[] pg = parsePostgresConfig(postgresUrl, postgresUser, postgresPass);
            cfg.setJdbcUrl(pg[0]);
            if (pg[1] != null && !pg[1].isBlank()) cfg.setUsername(pg[1]);
            if (pg[2] != null && !pg[2].isBlank()) cfg.setPassword(pg[2]);
            cfg.setDriverClassName("org.postgresql.Driver");
            log.info("Da ket noi toi PostgreSQL ben vung qua DATABASE_URL.");
        } else if (canConnectMssql()) {
            usingMssql = true;
            cfg.setJdbcUrl(mssqlUrl);
            cfg.setUsername(mssqlUser);
            cfg.setPassword(mssqlPass);
            cfg.setDriverClassName("com.microsoft.sqlserver.jdbc.SQLServerDriver");
            log.info("Da ket noi thanh cong toi Microsoft SQL Server (CoTyPhuDB).");
        } else {
            usingMssql = false;
            diChuyenDuLieuH2CuNeuCan(h2Url);
            cfg.setJdbcUrl(h2Url);
            cfg.setUsername(h2User);
            cfg.setPassword(h2Pass);
            cfg.setDriverClassName("org.h2.Driver");
            log.info("Su dung CSDL H2 ben vung co dinh tai {}.", h2Url);
        }
        cfg.setMaximumPoolSize(10);
        return new HikariDataSource(cfg);
    }

    public static String[] parsePostgresConfig(String rawUrl, String fallbackUser, String fallbackPass) {
        String trimmed = rawUrl == null ? "" : rawUrl.trim();
        if (trimmed.startsWith("jdbc:postgresql://")) {
            return new String[]{trimmed, fallbackUser, fallbackPass};
        }
        if (trimmed.startsWith("postgres://") || trimmed.startsWith("postgresql://")) {
            URI uri = URI.create(trimmed);
            String user = fallbackUser;
            String pass = fallbackPass;
            String userInfo = uri.getRawUserInfo();
            if (userInfo != null && !userInfo.isBlank()) {
                int colon = userInfo.indexOf(':');
                if (colon >= 0) {
                    user = URLDecoder.decode(userInfo.substring(0, colon), StandardCharsets.UTF_8);
                    pass = URLDecoder.decode(userInfo.substring(colon + 1), StandardCharsets.UTF_8);
                } else {
                    user = URLDecoder.decode(userInfo, StandardCharsets.UTF_8);
                }
            }
            StringBuilder jdbc = new StringBuilder("jdbc:postgresql://").append(uri.getHost());
            if (uri.getPort() > 0) jdbc.append(':').append(uri.getPort());
            jdbc.append(uri.getRawPath() == null || uri.getRawPath().isEmpty() ? "/" : uri.getRawPath());
            if (uri.getRawQuery() != null && !uri.getRawQuery().isBlank()) {
                jdbc.append('?').append(uri.getRawQuery());
            }
            return new String[]{jdbc.toString(), user, pass};
        }
        return new String[]{trimmed, fallbackUser, fallbackPass};
    }

    private void diChuyenDuLieuH2CuNeuCan(String h2JdbcUrl) {
        if (h2JdbcUrl == null || !h2JdbcUrl.startsWith("jdbc:h2:file:")) return;
        try {
            String rawPath = h2JdbcUrl.substring("jdbc:h2:file:".length());
            int semi = rawPath.indexOf(';');
            String basePath = semi >= 0 ? rawPath.substring(0, semi) : rawPath;
            Path targetMvDb = Paths.get(basePath + ".mv.db").toAbsolutePath().normalize();
            if (targetMvDb.getParent() != null) {
                Files.createDirectories(targetMvDb.getParent());
            }
            if (Files.exists(targetMvDb)) return;

            Path[] legacyCandidates = new Path[]{
                    Paths.get("./data/cotyphu_db.mv.db").toAbsolutePath().normalize(),
                    Paths.get("CoTyPhuWeb/MayChuJava/data/cotyphu_db.mv.db").toAbsolutePath().normalize()
            };
            for (Path legacy : legacyCandidates) {
                if (Files.exists(legacy) && !legacy.equals(targetMvDb)) {
                    Files.copy(legacy, targetMvDb);
                    log.info("Da di chuyen du lieu H2 cu tu {} sang thu muc co dinh {}.", legacy, targetMvDb);
                    break;
                }
            }
        } catch (Exception e) {
            log.warn("Khong the kiem tra/di chuyen du lieu H2 cu: {}", e.getMessage());
        }
    }

    private boolean canConnectMssql() {
        try {
            Class.forName("com.microsoft.sqlserver.jdbc.SQLServerDriver");
            try (Connection conn = DriverManager.getConnection(mssqlUrl, mssqlUser, mssqlPass)) {
                return conn != null && !conn.isClosed();
            }
        } catch (Exception ignored) {
            return false;
        }
    }

    @Bean
    public CommandLineRunner khoiTaoDuLieuBanDau(JdbcTemplate jdbc, PlatformTransactionManager transactionManager) {
        return args -> {
            if (!usingMssql) {
                taoBangChoH2(jdbc);
            }
            boSungCotAnhDaiDienNeuThieu(jdbc);
            napDuLieuDiaDanhNeuTrong(jdbc);
            napTaiKhoanMauNeuTrong(jdbc);
            taoBangAmThanhNhanVatNeuThieu(jdbc);
            damBaoHaiPhongBotCho(jdbc);
            String taoCuaHang = "(ma_nhan_vat INT PRIMARY KEY, ten_nhan_vat %s(100) NOT NULL, gia_xu BIGINT NOT NULL CHECK (gia_xu > 0))";
            if (usingMssql) {
                jdbc.execute("IF OBJECT_ID('NhanVatCuaHang', 'U') IS NULL CREATE TABLE NhanVatCuaHang " + taoCuaHang.formatted("NVARCHAR"));
            } else {
                jdbc.execute("CREATE TABLE IF NOT EXISTS NhanVatCuaHang " + taoCuaHang.formatted("VARCHAR"));
            }
            new TransactionTemplate(transactionManager).executeWithoutResult(status -> {
                xoaNhanVatDaNgung(jdbc);
                napNhanVatCuaHang(jdbc);
            });
        };
    }

    private void damBaoHaiPhongBotCho(JdbcTemplate jdbc) {
        if (usingMssql) return;
        try {
            // Chi dong phong cho cu du thua, giu nguyen phong dang choi.
            Integer soBotDon = jdbc.queryForObject(
                    "SELECT COUNT(*) FROM PhongChoi WHERE trang_thai = 'CHO' AND cong_bo = TRUE AND che_do_choi = 'DON' AND ma_code = 'VNBOT1'", Integer.class);
            Integer soBotDoi = jdbc.queryForObject(
                    "SELECT COUNT(*) FROM PhongChoi WHERE trang_thai = 'CHO' AND cong_bo = TRUE AND che_do_choi = 'DOI' AND ma_code = 'VNBOT2'", Integer.class);
            if ((soBotDon == null || soBotDon == 0) && (soBotDoi == null || soBotDoi == 0)) {
                jdbc.update("UPDATE PhongChoi SET trang_thai = 'KET_THUC' WHERE trang_thai = 'CHO' AND ma_code NOT IN ('VNBOT1', 'VNBOT2')");
            }
            if (soBotDon == null || soBotDon == 0) {
                jdbc.update("DELETE FROM NguoiChoi WHERE ma_phong IN (SELECT ma_phong FROM PhongChoi WHERE ma_code = 'VNBOT1')");
                jdbc.update("DELETE FROM PhongChoi WHERE ma_code = 'VNBOT1'");
                taoMotPhongBotCho(jdbc, "VNBOT1", "Phòng Đấu Đơn", "DON", 0);
            }
            if (soBotDoi == null || soBotDoi == 0) {
                jdbc.update("DELETE FROM NguoiChoi WHERE ma_phong IN (SELECT ma_phong FROM PhongChoi WHERE ma_code = 'VNBOT2')");
                jdbc.update("DELETE FROM PhongChoi WHERE ma_code = 'VNBOT2'");
                taoMotPhongBotCho(jdbc, "VNBOT2", "Phòng Đấu Đội", "DOI", 1);
            }
        } catch (Exception e) {
            log.warn("Khong the tao phong bot cho: {}", e.getMessage());
        }
    }

    private void taoMotPhongBotCho(JdbcTemplate jdbc, String code, String tenPhong, String cheDo, int nhanVatBot) {
        jdbc.update(
                "INSERT INTO PhongChoi (ma_code, ten_phong, ma_chu_phong, ten_chu_phong, so_nguoi_toi_da, muc_cuoc_xu, von_khoi_diem, thoi_gian_tran_phut, cho_phep_bot, cong_bo, che_do_choi, trang_thai) VALUES (?, ?, NULL, 'Máy Bot', 4, 0, 15000, 20, TRUE, TRUE, ?, 'CHO')",
                code, tenPhong, cheDo);
        Integer maPhong = jdbc.queryForObject("SELECT ma_phong FROM PhongChoi WHERE ma_code = ?", Integer.class, code);
        if (maPhong != null) {
            String tenBot = nhanVatBot == 0 ? "Máy • Sói Xám" : "Máy • Mèo Lái Tàu";
            jdbc.update(
                    "INSERT INTO NguoiChoi (ma_phong, ma_tai_khoan, ten_hien_thi, la_bot, vi_tri_ghe, nhan_vat, san_sang, tien_mat) VALUES (?, NULL, ?, TRUE, 0, ?, TRUE, 15000)",
                    maPhong, tenBot, nhanVatBot);
        }
    }

    private void boSungCotAnhDaiDienNeuThieu(JdbcTemplate jdbc) {
        try {
            if (usingMssql) {
                jdbc.execute("IF COL_LENGTH('TaiKhoan', 'anh_dai_dien') IS NULL ALTER TABLE TaiKhoan ADD anh_dai_dien NVARCHAR(MAX)");
                jdbc.execute("IF COL_LENGTH('TaiKhoan', 'nhan_vat_so_huu') IS NULL ALTER TABLE TaiKhoan ADD nhan_vat_so_huu NVARCHAR(100) NOT NULL DEFAULT N'0,1,2,3'");
                jdbc.execute("IF COL_LENGTH('PhongChoi', 'cong_bo') IS NULL ALTER TABLE PhongChoi ADD cong_bo BIT NOT NULL DEFAULT 1");
                jdbc.execute("IF COL_LENGTH('PhongChoi', 'che_do_choi') IS NULL ALTER TABLE PhongChoi ADD che_do_choi NVARCHAR(16) NOT NULL DEFAULT N'DON'");
                jdbc.execute("ALTER TABLE PhongChoi ALTER COLUMN mat_khau_phong NVARCHAR(255) NULL");
            } else {
                jdbc.execute("ALTER TABLE TaiKhoan ADD COLUMN IF NOT EXISTS anh_dai_dien TEXT");
                jdbc.execute("ALTER TABLE TaiKhoan ADD COLUMN IF NOT EXISTS nhan_vat_so_huu VARCHAR(100) DEFAULT '0,1,2,3'");
                jdbc.update("UPDATE TaiKhoan SET nhan_vat_so_huu = '0,1,2,3' WHERE nhan_vat_so_huu IS NULL OR nhan_vat_so_huu = ''");
                jdbc.execute("ALTER TABLE PhongChoi ADD COLUMN IF NOT EXISTS cong_bo BOOLEAN DEFAULT TRUE");
                jdbc.execute("ALTER TABLE PhongChoi ADD COLUMN IF NOT EXISTS che_do_choi VARCHAR(16) DEFAULT 'DON'");
                if (postgresUrl != null && !postgresUrl.isBlank()) {
                    jdbc.execute("ALTER TABLE PhongChoi ALTER COLUMN mat_khau_phong TYPE VARCHAR(255)");
                } else {
                    jdbc.execute("ALTER TABLE PhongChoi ALTER COLUMN mat_khau_phong VARCHAR(255)");
                }
                jdbc.update("UPDATE PhongChoi SET cong_bo = TRUE WHERE cong_bo IS NULL");
                jdbc.update("UPDATE PhongChoi SET che_do_choi = 'DON' WHERE che_do_choi IS NULL OR che_do_choi = ''");
                jdbc.update("UPDATE PhongChoi SET che_do_choi = 'DOI', ten_phong = 'Phòng Đấu Đội' WHERE LOWER(ten_phong) LIKE '%đội%' OR LOWER(ten_phong) LIKE '%2v2%'");
                jdbc.update("UPDATE PhongChoi SET che_do_choi = 'DON', ten_phong = 'Phòng Đấu Đơn' WHERE che_do_choi <> 'DOI'");
            }
        } catch (Exception e) {
            log.warn("Bo sung cot anh_dai_dien: {}", e.getMessage());
        }
    }

    private void taoBangChoH2(JdbcTemplate jdbc) {
        jdbc.execute("""
            CREATE TABLE IF NOT EXISTS TaiKhoan (
                ma_tai_khoan INT GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                ten_dang_nhap VARCHAR(50) NOT NULL UNIQUE,
                mat_khau_hash VARCHAR(255) NOT NULL,
                ho_ten VARCHAR(100) NOT NULL,
                email VARCHAR(120),
                nhan_vat_mac_dinh INT NOT NULL DEFAULT 0,
                nhan_vat_so_huu VARCHAR(100) NOT NULL DEFAULT '0,1,2,3',
                anh_dai_dien TEXT,
                so_du_xu BIGINT NOT NULL DEFAULT 20000,
                so_tran_thang INT NOT NULL DEFAULT 0,
                so_tran_choi INT NOT NULL DEFAULT 0,
                ngay_diem_danh DATE,
                trang_thai VARCHAR(20) NOT NULL DEFAULT 'HOAT_DONG',
                ngay_tao TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
            )
            """);

        jdbc.execute("""
            CREATE TABLE IF NOT EXISTS DiaDanh (
                ma_o INT PRIMARY KEY,
                ten_dia_danh VARCHAR(120) NOT NULL,
                loai_o VARCHAR(30) NOT NULL,
                nhom_mau VARCHAR(40),
                ma_mau_hex VARCHAR(16),
                canh_ban_co VARCHAR(20) NOT NULL,
                gia_mua INT NOT NULL DEFAULT 0,
                tien_thue_co_ban INT NOT NULL DEFAULT 0,
                tien_thue_bo_mau INT NOT NULL DEFAULT 0,
                tien_thue_khach_san INT NOT NULL DEFAULT 0,
                bieu_tuong VARCHAR(16),
                mo_ta VARCHAR(300)
            )
            """);

        jdbc.execute("""
            CREATE TABLE IF NOT EXISTS PhongChoi (
                ma_phong INT GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                ma_code VARCHAR(12) NOT NULL UNIQUE,
                ten_phong VARCHAR(100) NOT NULL,
                mat_khau_phong VARCHAR(255),
                ma_chu_phong INT,
                ten_chu_phong VARCHAR(100) NOT NULL,
                so_nguoi_toi_da INT NOT NULL DEFAULT 4,
                muc_cuoc_xu BIGINT NOT NULL DEFAULT 1000,
                von_khoi_diem INT NOT NULL DEFAULT 15000,
                thoi_gian_tran_phut INT NOT NULL DEFAULT 20,
                cho_phep_bot BOOLEAN NOT NULL DEFAULT TRUE,
                cong_bo BOOLEAN NOT NULL DEFAULT TRUE,
                che_do_choi VARCHAR(16) NOT NULL DEFAULT 'DON',
                trang_thai VARCHAR(20) NOT NULL DEFAULT 'CHO',
                ngay_tao TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
            )
            """);

        jdbc.execute("""
            CREATE TABLE IF NOT EXISTS NguoiChoi (
                ma_nguoi_choi INT GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                ma_phong INT NOT NULL,
                ma_tai_khoan INT,
                ten_hien_thi VARCHAR(100) NOT NULL,
                la_bot BOOLEAN NOT NULL DEFAULT FALSE,
                vi_tri_ghe INT NOT NULL,
                nhan_vat INT NOT NULL DEFAULT 0,
                san_sang BOOLEAN NOT NULL DEFAULT TRUE,
                tien_mat INT NOT NULL DEFAULT 15000,
                vi_tri_o INT NOT NULL DEFAULT 0,
                trong_tu BOOLEAN NOT NULL DEFAULT FALSE,
                so_luot_tu INT NOT NULL DEFAULT 0,
                the_ra_tu INT NOT NULL DEFAULT 0,
                da_pha_san BOOLEAN NOT NULL DEFAULT FALSE
            )
            """);

        jdbc.execute("""
            CREATE TABLE IF NOT EXISTS VanChoi (
                ma_van INT GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                ma_phong INT NOT NULL,
                luot_hien_tai INT NOT NULL DEFAULT 0,
                tong_so_luot INT NOT NULL DEFAULT 0,
                thoi_gian_con_lai_giay INT NOT NULL DEFAULT 1200,
                trang_thai VARCHAR(25) NOT NULL DEFAULT 'DANG_DIEN_RA',
                ma_nguoi_thang INT,
                ten_nguoi_thang VARCHAR(100),
                ly_do_thang VARCHAR(200),
                thoi_gian_bat_dau TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
                thoi_gian_ket_thuc TIMESTAMP
            )
            """);

        jdbc.execute("""
            CREATE TABLE IF NOT EXISTS TaiSan (
                ma_tai_san INT GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                ma_van INT NOT NULL,
                ma_o INT NOT NULL,
                vi_tri_ghe_so_huu INT NOT NULL,
                cap_cong_trinh INT NOT NULL DEFAULT 0,
                tong_gia_tri INT NOT NULL DEFAULT 0,
                he_so_le_hoi INT NOT NULL DEFAULT 1,
                co_khien BOOLEAN NOT NULL DEFAULT FALSE,
                so_luot_cup_dien INT NOT NULL DEFAULT 0
            )
            """);

        jdbc.execute("""
            CREATE TABLE IF NOT EXISTS GiaoDichXu (
                ma_giao_dich INT GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                ma_tai_khoan INT NOT NULL,
                loai_giao_dich VARCHAR(30) NOT NULL,
                so_xu BIGINT NOT NULL,
                so_du_sau BIGINT NOT NULL,
                ghi_chu VARCHAR(255),
                thoi_gian TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
            )
            """);

        jdbc.execute("""
            CREATE TABLE IF NOT EXISTS LichSuChoi (
                ma_lich_su INT GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                ma_van INT,
                ma_phong INT,
                ma_tai_khoan INT,
                ten_phong VARCHAR(100) NOT NULL,
                ten_nguoi_choi VARCHAR(100) NOT NULL,
                nhan_vat INT NOT NULL DEFAULT 0,
                hang_chung_cuoc INT NOT NULL DEFAULT 1,
                tai_san_cuoi_tran INT NOT NULL DEFAULT 0,
                xu_thay_doi BIGINT NOT NULL DEFAULT 0,
                ket_qua VARCHAR(20) NOT NULL,
                ly_do VARCHAR(200),
                thoi_gian_ghi TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
            )
            """);

        jdbc.execute("""
            CREATE TABLE IF NOT EXISTS BanBe (
                ma_ket_ban INT GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                ma_nguoi_gui INT NOT NULL,
                ma_nguoi_nhan INT NOT NULL,
                trang_thai VARCHAR(20) NOT NULL DEFAULT 'CHO',
                ngay_tao TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
            )
            """);

        jdbc.execute("""
            CREATE TABLE IF NOT EXISTS LoiMoiPhong (
                ma_loi_moi INT GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                ma_nguoi_moi INT NOT NULL,
                ten_nguoi_moi VARCHAR(100) NOT NULL,
                ma_nguoi_nhan INT NOT NULL,
                ma_code VARCHAR(12) NOT NULL,
                loai_phong VARCHAR(20) NOT NULL DEFAULT 'DON',
                trang_thai VARCHAR(20) NOT NULL DEFAULT 'CHO',
                ngay_tao TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
            )
            """);

        jdbc.execute("""
            CREATE TABLE IF NOT EXISTS AmThanhNhanVat (
                ma_nhan_vat INT PRIMARY KEY,
                ten_nhan_vat VARCHAR(100) NOT NULL,
                am_thanh_nhay TEXT NOT NULL,
                am_thanh_dap_dat TEXT NOT NULL
            )
            """);
    }

    private void taoBangAmThanhNhanVatNeuThieu(JdbcTemplate jdbc) {
        if (usingMssql) {
            jdbc.execute("""
                IF OBJECT_ID('AmThanhNhanVat', 'U') IS NULL
                CREATE TABLE AmThanhNhanVat (
                    ma_nhan_vat INT PRIMARY KEY,
                    ten_nhan_vat NVARCHAR(100) NOT NULL,
                    am_thanh_nhay NVARCHAR(MAX) NOT NULL,
                    am_thanh_dap_dat NVARCHAR(MAX) NOT NULL
                )
                """);
        }
    }

    private void napNhanVatCuaHang(JdbcTemplate jdbc) {
        String[] ten = {"Cáo Quạt", "Hươu Cao Cổ", "Lừa Cà Rốt", "Ếch Rapper"};
        for (int i = 0; i < ten.length; i++) {
            int id = i + 6;
            jdbc.update("""
                INSERT INTO NhanVatCuaHang (ma_nhan_vat, ten_nhan_vat, gia_xu)
                SELECT ?, ?, ? WHERE NOT EXISTS (SELECT 1 FROM NhanVatCuaHang WHERE ma_nhan_vat = ?)
                """, id, ten[i], 20000L, id);
        }
    }

    private void xoaNhanVatDaNgung(JdbcTemplate jdbc) {
        int amThanh = jdbc.update("DELETE FROM AmThanhNhanVat WHERE ma_nhan_vat IN (4, 5)");
        int macDinh = jdbc.update("UPDATE TaiKhoan SET nhan_vat_mac_dinh = 0 WHERE nhan_vat_mac_dinh IN (4, 5)");
        int phong = jdbc.update("UPDATE NguoiChoi SET nhan_vat = 0 WHERE nhan_vat IN (4, 5)");
        int lichSu = jdbc.update("UPDATE LichSuChoi SET nhan_vat = 0 WHERE nhan_vat IN (4, 5)");
        var soHuuCu = jdbc.queryForList("""
            SELECT ma_tai_khoan, nhan_vat_so_huu FROM TaiKhoan
            WHERE nhan_vat_so_huu LIKE '%4%' OR nhan_vat_so_huu LIKE '%5%'
            """);
        int soHuu = 0;
        for (var row : soHuuCu) {
            String cu = (String) row.get("nhan_vat_so_huu");
            String moi = Arrays.stream(cu.split(",", -1))
                    .filter(id -> !id.trim().equals("4") && !id.trim().equals("5"))
                    .collect(Collectors.joining(","));
            if (!cu.equals(moi)) {
                soHuu += jdbc.update("UPDATE TaiKhoan SET nhan_vat_so_huu = ? WHERE ma_tai_khoan = ?", moi, row.get("ma_tai_khoan"));
            }
        }
        log.info("Da don nhan vat 4/5: am thanh={}, mac dinh={}, nguoi choi={}, lich su={}, so huu={}.", amThanh, macDinh, phong, lichSu, soHuu);
    }

    private void napDuLieuDiaDanhNeuTrong(JdbcTemplate jdbc) {
        Integer count = jdbc.queryForObject("SELECT COUNT(*) FROM DiaDanh", Integer.class);
        if (count != null && count >= 40) return;

        Object[][] tiles = new Object[][]{
            {0, "ĐIỂM XUẤT PHÁT", "start", null, null, "corner", 0, 0, 0, 0, "🚩", "Ô khởi đầu hành trình. Nhận 2 Tỷ mỗi khi đi qua hoặc dừng lại."},
            {1, "Văn Miếu - Quốc Tử Giám", "property", "group1", "#b36b3c", "top", 500, 50, 100, 375, "🏛️", "Trường đại học đầu tiên của Việt Nam tại Thủ đô Hà Nội."},
            {2, "CƠ HỘI", "chance", null, null, "top", 0, 0, 0, 0, "❓", "Rút 1 thẻ Cơ Hội ngẫu nhiên."},
            {3, "Hoàng thành Thăng Long", "property", "group1", "#b36b3c", "top", 900, 90, 180, 675, "🏯", "Quần thể di tích gắn liền với lịch sử kinh thành Thăng Long - Hà Nội."},
            {4, "Chùa Một Cột", "property", "group1", "#b36b3c", "top", 700, 70, 140, 525, "🪷", "Kiến trúc độc đáo hình đóa sen vươn lên giữa hồ nước tại Hà Nội."},
            {5, "Vịnh Hạ Long", "property", "group2", "#5c99b8", "top", 1500, 150, 300, 1125, "⛵", "Di sản Thiên nhiên Thế giới tại Quảng Ninh."},
            {6, "Đền Trần", "property", "group2", "#5c99b8", "top", 1000, 100, 200, 750, "⛩️", "Khu di tích lịch sử văn hóa thờ các vị vua triều Trần."},
            {7, "Tam Đảo", "special", "specialPurple", "#966ec7", "top", 500, 100, 1000, 1000, "💎", "Ô Đặc Biệt Tím (500 Triệu) - Thị trấn mờ sương Vĩnh Phúc."},
            {8, "Phố cổ Hà Nội", "property", "group2", "#5c99b8", "top", 1400, 140, 280, 1050, "🏮", "Khu phố 36 phố phường sầm uất tại Hà Nội."},
            {9, "THUẾ", "tax", null, null, "top", 0, 0, 0, 0, "💸", "Đóng thuế tài sản bằng 10% tổng giá trị hiện có."},
            {10, "NHÀ TÙ CÔN ĐẢO", "jail", null, null, "corner", 0, 50, 0, 0, "⛓️", "Đi ngang qua: Chỉ thăm tù. Bị bắt vào: Chờ xúc xắc đôi hoặc bảo lãnh."},
            {11, "Tràng An", "property", "group3", "#cf6378", "left", 1700, 170, 340, 1275, "🚣", "Quần thể danh thắng Tràng An (Ninh Bình)."},
            {12, "KHÍ VẬN", "fate", null, null, "left", 0, 0, 0, 0, "🔮", "Rút 1 thẻ Khí Vận ngẫu nhiên."},
            {13, "Phong Nha - Kẻ Bàng", "property", "group3", "#cf6378", "left", 1900, 190, 380, 1425, "🦇", "Vương quốc hang động kỳ bí tại Quảng Bình."},
            {14, "Sa Pa", "property", "group3", "#cf6378", "left", 1800, 180, 360, 1350, "🏔️", "Thành phố trong sương dưới chân đỉnh Fansipan."},
            {15, "Thác Pongour", "special", "specialPurple", "#966ec7", "left", 500, 100, 1000, 1000, "💎", "Ô Đặc Biệt Tím (500 Triệu) - Nam thiên đệ nhất thác."},
            {16, "Mù Cang Chải", "property", "group4", "#d88b35", "left", 1600, 160, 320, 1200, "🌾", "Danh thắng ruộng bậc thang kỳ vĩ tại Yên Bái."},
            {17, "DỊCH CHUYỂN", "teleport", null, null, "left", 0, 0, 0, 0, "🌀", "Cổng không gian dịch chuyển ngẫu nhiên trên bản đồ."},
            {18, "Phú Quốc", "property", "group4", "#d88b35", "left", 2200, 220, 440, 1650, "🏝️", "Đảo Ngọc thiên đường du lịch biển tại Kiên Giang."},
            {19, "Hang Sơn Đoòng", "property", "group4", "#d88b35", "left", 2800, 280, 560, 2100, "🌌", "Hang động tự nhiên lớn nhất thế giới."},
            {20, "VÀO TÙ", "go_to_jail", null, null, "corner", 0, 0, 0, 0, "🚨", "Áp giải thẳng tới NHÀ TÙ CÔN ĐẢO (Ô 10)."},
            {21, "Rừng tràm Trà Sư", "property", "group5", "#c95746", "bottom", 1500, 150, 300, 1125, "🌿", "Khu rừng ngập nước tiêu biểu vùng Tây Sông Hậu."},
            {22, "CƠ HỘI", "chance", null, null, "bottom", 0, 0, 0, 0, "❓", "Rút 1 thẻ Cơ Hội ngẫu nhiên."},
            {23, "Chợ Bến Thành", "property", "group5", "#c95746", "bottom", 1700, 170, 340, 1275, "🏪", "Biểu tượng giao thương sầm uất tại TP. Hồ Chí Minh."},
            {24, "Địa đạo Củ Chi", "property", "group5", "#c95746", "bottom", 1600, 160, 320, 1200, "🪖", "Hệ thống phòng thủ trong lòng đất kỳ vĩ."},
            {25, "Mũi Cà Mau", "special", "specialPurple", "#966ec7", "bottom", 500, 100, 1000, 1000, "💎", "Ô Đặc Biệt Tím (500 Triệu) - Điểm cực Nam Tổ quốc."},
            {26, "Bến Nhà Rồng", "property", "group6", "#e0a238", "bottom", 1400, 140, 280, 1050, "🚢", "Di tích lịch sử bên sông Sài Gòn."},
            {27, "LỄ HỘI DI SẢN", "festival", null, null, "bottom", 0, 0, 0, 0, "🎆", "Chọn 1 địa danh của bạn để tổ chức Lễ hội Di sản."},
            {28, "Dinh Độc Lập", "property", "group6", "#e0a238", "bottom", 2000, 200, 400, 1500, "🏛️", "Di tích quốc gia đặc biệt tại TP. Hồ Chí Minh."},
            {29, "Nhà thờ Đức Bà", "property", "group6", "#e0a238", "bottom", 1800, 180, 360, 1350, "⛪", "Công trình kiến trúc cổ kính nổi bật tại Sài Gòn."},
            {30, "SÂN BAY", "airport", null, null, "corner", 0, 0, 0, 0, "✈️", "Bay thẳng đến bất kỳ ô nào trên bàn cờ."},
            {31, "Cố đô Huế", "property", "group7", "#6e9b62", "right", 1600, 160, 320, 1200, "👑", "Quần thể di tích Cố đô Huế - Di sản Văn hóa Thế giới."},
            {32, "KHÍ VẬN", "fate", null, null, "right", 0, 0, 0, 0, "🔮", "Rút 1 thẻ Khí Vận ngẫu nhiên."},
            {33, "Chùa Thiên Mụ", "property", "group7", "#6e9b62", "right", 1000, 100, 200, 750, "🛕", "Ngôi chùa cổ linh thiêng bên dòng sông Hương."},
            {34, "Cầu Tràng Tiền", "property", "group7", "#6e9b62", "right", 1100, 110, 220, 825, "🌉", "Cây cầu lịch sử bắc qua sông Hương."},
            {35, "Bà Nà Hills", "special", "specialPurple", "#966ec7", "right", 500, 100, 1000, 1000, "💎", "Ô Đặc Biệt Tím (500 Triệu) - Đỉnh Núi Chúa Đà Nẵng."},
            {36, "Thánh địa Mỹ Sơn", "property", "group8", "#4f78a8", "right", 1300, 130, 260, 975, "🗿", "Quần thể đền đài Chăm Pa cổ kính tại Quảng Nam."},
            {37, "VẬN RỦI", "misfortune", null, null, "right", 0, 0, 0, 0, "⚡", "Rút 1 thẻ Vận Rủi ngẫu nhiên."},
            {38, "Cầu Rồng Đà Nẵng", "property", "group8", "#4f78a8", "right", 1700, 170, 340, 1275, "🐉", "Biểu tượng hiện đại bắc qua sông Hàn (Đà Nẵng)."},
            {39, "Tháp Chàm", "property", "group8", "#4f78a8", "right", 1300, 130, 260, 975, "🧱", "Kiến trúc đền tháp gạch nung văn hóa Chăm Pa."}
        };

        String sql = "INSERT INTO DiaDanh (ma_o, ten_dia_danh, loai_o, nhom_mau, ma_mau_hex, canh_ban_co, gia_mua, tien_thue_co_ban, tien_thue_bo_mau, tien_thue_khach_san, bieu_tuong, mo_ta) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)";
        for (Object[] t : tiles) {
            jdbc.update(sql, t);
        }
    }

    private void napTaiKhoanMauNeuTrong(JdbcTemplate jdbc) {
        Integer count = jdbc.queryForObject("SELECT COUNT(*) FROM TaiKhoan", Integer.class);
        if (count != null && count > 0) return;

        // Mat khau mac dinh: 123456
        String passHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92";
        Object[][] users = new Object[][]{
            {"soixam", passHash, "Sói Xám Đại Gia", "soixam@cotyphu.vn", 0, 50000L, 12, 18},
            {"meolaitau", passHash, "Mèo Lái Tàu", "meolaitau@cotyphu.vn", 1, 35000L, 8, 15},
            {"cunvayxanh", passHash, "Cún Váy Xanh", "cunvayxanh@cotyphu.vn", 2, 28000L, 6, 11},
            {"chobecgie", passHash, "Chó Becgie Tỷ Phú", "chobecgie@cotyphu.vn", 3, 42000L, 9, 14}
        };

        for (Object[] u : users) {
            jdbc.update("INSERT INTO TaiKhoan (ten_dang_nhap, mat_khau_hash, ho_ten, email, nhan_vat_mac_dinh, so_du_xu, so_tran_thang, so_tran_choi) VALUES (?, ?, ?, ?, ?, ?, ?, ?)", u);
            Integer maTk = jdbc.queryForObject("SELECT ma_tai_khoan FROM TaiKhoan WHERE ten_dang_nhap = ?", Integer.class, u[0]);
            if (maTk != null) {
                jdbc.update("INSERT INTO GiaoDichXu (ma_tai_khoan, loai_giao_dich, so_xu, so_du_sau, ghi_chu) VALUES (?, ?, ?, ?, ?)",
                        maTk, "TANG_TAN_THU", u[5], u[5], "Thưởng Xu khởi tạo tài khoản Tỷ Phú Đất Việt");
            }
        }
    }
}
