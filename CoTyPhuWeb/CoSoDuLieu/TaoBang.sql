-- =====================================================================
-- TỶ PHÚ ĐẤT VIỆT 3D - HÀNH TRÌNH DI SẢN
-- Tệp: TaoBang.sql
-- Mô tả: Khởi tạo trọn bộ 12 bảng dữ liệu chuẩn hóa khớp 100% với tầng Model/DAO Java
-- Thứ tự chạy: 1. TaoCoSoDuLieu.sql -> 2. TaoBang.sql -> 3. DuLieuDiaDanh.sql -> 4. DuLieuXuBanDau.sql
-- =====================================================================

USE CoTyPhuDB;
GO

-- Xóa các bảng cũ theo đúng thứ tự phụ thuộc khóa ngoại (bảng con trước, bảng cha sau)
IF OBJECT_ID(N'dbo.NhanVatCuaHang', N'U') IS NOT NULL DROP TABLE dbo.NhanVatCuaHang;
IF OBJECT_ID(N'dbo.AmThanhNhanVat', N'U') IS NOT NULL DROP TABLE dbo.AmThanhNhanVat;
IF OBJECT_ID(N'dbo.LoiMoiPhong', N'U')    IS NOT NULL DROP TABLE dbo.LoiMoiPhong;
IF OBJECT_ID(N'dbo.BanBe', N'U')          IS NOT NULL DROP TABLE dbo.BanBe;
IF OBJECT_ID(N'dbo.LichSuChoi', N'U')     IS NOT NULL DROP TABLE dbo.LichSuChoi;
IF OBJECT_ID(N'dbo.TaiSan', N'U')         IS NOT NULL DROP TABLE dbo.TaiSan;
IF OBJECT_ID(N'dbo.VanChoi', N'U')        IS NOT NULL DROP TABLE dbo.VanChoi;
IF OBJECT_ID(N'dbo.NguoiChoi', N'U')      IS NOT NULL DROP TABLE dbo.NguoiChoi;
IF OBJECT_ID(N'dbo.PhongChoi', N'U')      IS NOT NULL DROP TABLE dbo.PhongChoi;
IF OBJECT_ID(N'dbo.GiaoDichXu', N'U')     IS NOT NULL DROP TABLE dbo.GiaoDichXu;
IF OBJECT_ID(N'dbo.DiaDanh', N'U')        IS NOT NULL DROP TABLE dbo.DiaDanh;
IF OBJECT_ID(N'dbo.TaiKhoan', N'U')       IS NOT NULL DROP TABLE dbo.TaiKhoan;
GO

-- 1. Bảng Tài Khoản Người Dùng
CREATE TABLE dbo.TaiKhoan (
    ma_tai_khoan       INT IDENTITY(1,1) PRIMARY KEY,
    ten_dang_nhap      NVARCHAR(50)  NOT NULL UNIQUE,
    mat_khau_hash      NVARCHAR(255) NOT NULL,
    ho_ten             NVARCHAR(100) NOT NULL,
    email              NVARCHAR(120) NULL,
    nhan_vat_mac_dinh  INT           NOT NULL DEFAULT 0,
    nhan_vat_so_huu    NVARCHAR(100) NOT NULL DEFAULT N'0,1,2,3',
    anh_dai_dien       NVARCHAR(MAX) NULL,
    so_du_xu           BIGINT        NOT NULL DEFAULT 25000 CHECK (so_du_xu >= 0),
    so_tran_thang      INT           NOT NULL DEFAULT 0,
    so_tran_choi       INT           NOT NULL DEFAULT 0,
    ngay_diem_danh     DATE          NULL,
    trang_thai         NVARCHAR(20)  NOT NULL DEFAULT N'HOAT_DONG',
    ngay_tao           DATETIME2     NOT NULL DEFAULT SYSDATETIME()
);

-- 2. Bảng 40 Ô Địa Danh Bàn Cờ Việt Nam
CREATE TABLE dbo.DiaDanh (
    ma_o                  INT           PRIMARY KEY,
    ten_dia_danh          NVARCHAR(120) NOT NULL,
    loai_o                NVARCHAR(30)  NOT NULL,
    nhom_mau              NVARCHAR(40)  NULL,
    ma_mau_hex            NVARCHAR(16)  NULL,
    canh_ban_co           NVARCHAR(20)  NOT NULL,
    gia_mua               INT           NOT NULL DEFAULT 0,
    tien_thue_co_ban      INT           NOT NULL DEFAULT 0,
    tien_thue_bo_mau      INT           NOT NULL DEFAULT 0,
    tien_thue_khach_san   INT           NOT NULL DEFAULT 0,
    bieu_tuong            NVARCHAR(16)  NULL,
    mo_ta                 NVARCHAR(300) NULL
);

-- 3. Bảng Phòng Chơi (Hỗ trợ Đấu Đơn 'DON' & Đấu Đội 2v2 'DOI')
CREATE TABLE dbo.PhongChoi (
    ma_phong             INT IDENTITY(1,1) PRIMARY KEY,
    ma_code              NVARCHAR(12)  NOT NULL UNIQUE,
    ten_phong            NVARCHAR(100) NOT NULL,
    mat_khau_phong       NVARCHAR(60)  NULL,
    ma_chu_phong         INT           NULL REFERENCES dbo.TaiKhoan(ma_tai_khoan),
    ten_chu_phong        NVARCHAR(100) NOT NULL,
    so_nguoi_toi_da      INT           NOT NULL DEFAULT 4 CHECK (so_nguoi_toi_da BETWEEN 2 AND 4),
    muc_cuoc_xu          BIGINT        NOT NULL DEFAULT 1000 CHECK (muc_cuoc_xu >= 0),
    von_khoi_diem        INT           NOT NULL DEFAULT 15000,
    thoi_gian_tran_phut  INT           NOT NULL DEFAULT 20,
    cho_phep_bot         BIT           NOT NULL DEFAULT 1,
    cong_bo              BIT           NOT NULL DEFAULT 1,
    che_do_choi          NVARCHAR(16)  NOT NULL DEFAULT N'DON',
    trang_thai           NVARCHAR(20)  NOT NULL DEFAULT N'CHO',
    ngay_tao             DATETIME2     NOT NULL DEFAULT SYSDATETIME()
);

-- 4. Bảng Người Chơi Trong Phòng / Bàn Cờ
CREATE TABLE dbo.NguoiChoi (
    ma_nguoi_choi   INT IDENTITY(1,1) PRIMARY KEY,
    ma_phong        INT           NOT NULL REFERENCES dbo.PhongChoi(ma_phong) ON DELETE CASCADE,
    ma_tai_khoan    INT           NULL REFERENCES dbo.TaiKhoan(ma_tai_khoan),
    ten_hien_thi    NVARCHAR(100) NOT NULL,
    la_bot          BIT           NOT NULL DEFAULT 0,
    vi_tri_ghe      INT           NOT NULL CHECK (vi_tri_ghe BETWEEN 0 AND 3),
    nhan_vat        INT           NOT NULL DEFAULT 0,
    san_sang        BIT           NOT NULL DEFAULT 1,
    tien_mat        INT           NOT NULL DEFAULT 15000,
    vi_tri_o        INT           NOT NULL DEFAULT 0,
    trong_tu        BIT           NOT NULL DEFAULT 0,
    so_luot_tu      INT           NOT NULL DEFAULT 0,
    the_ra_tu       INT           NOT NULL DEFAULT 0,
    da_pha_san      BIT           NOT NULL DEFAULT 0
);

-- 5. Bảng Ván Chơi
CREATE TABLE dbo.VanChoi (
    ma_van                  INT IDENTITY(1,1) PRIMARY KEY,
    ma_phong                INT           NOT NULL REFERENCES dbo.PhongChoi(ma_phong) ON DELETE CASCADE,
    luot_hien_tai           INT           NOT NULL DEFAULT 0,
    tong_so_luot            INT           NOT NULL DEFAULT 0,
    thoi_gian_con_lai_giay  INT           NOT NULL DEFAULT 1200,
    trang_thai              NVARCHAR(25)  NOT NULL DEFAULT N'DANG_DIEN_RA',
    ma_nguoi_thang          INT           NULL REFERENCES dbo.TaiKhoan(ma_tai_khoan),
    ten_nguoi_thang         NVARCHAR(100) NULL,
    ly_do_thang             NVARCHAR(200) NULL,
    thoi_gian_bat_dau       DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    thoi_gian_ket_thuc      DATETIME2     NULL
);

-- 6. Bảng Tài Sản Sở Hữu Trong Ván Chơi
CREATE TABLE dbo.TaiSan (
    ma_tai_san          INT IDENTITY(1,1) PRIMARY KEY,
    ma_van              INT NOT NULL REFERENCES dbo.VanChoi(ma_van) ON DELETE CASCADE,
    ma_o                INT NOT NULL REFERENCES dbo.DiaDanh(ma_o),
    vi_tri_ghe_so_huu   INT NOT NULL,
    cap_cong_trinh      INT NOT NULL DEFAULT 0,
    tong_gia_tri        INT NOT NULL DEFAULT 0,
    he_so_le_hoi        INT NOT NULL DEFAULT 1,
    co_khien            BIT NOT NULL DEFAULT 0,
    so_luot_cup_dien    INT NOT NULL DEFAULT 0
);

-- 7. Bảng Giao Dịch Ví Xu
CREATE TABLE dbo.GiaoDichXu (
    ma_giao_dich    INT IDENTITY(1,1) PRIMARY KEY,
    ma_tai_khoan    INT           NOT NULL REFERENCES dbo.TaiKhoan(ma_tai_khoan) ON DELETE CASCADE,
    loai_giao_dich  NVARCHAR(30)  NOT NULL,
    so_xu           BIGINT        NOT NULL,
    so_du_sau       BIGINT        NOT NULL,
    ghi_chu         NVARCHAR(255) NULL,
    thoi_gian       DATETIME2     NOT NULL DEFAULT SYSDATETIME()
);

-- 8. Bảng Lịch Sử Chơi
CREATE TABLE dbo.LichSuChoi (
    ma_lich_su          INT IDENTITY(1,1) PRIMARY KEY,
    ma_van              INT           NULL REFERENCES dbo.VanChoi(ma_van),
    ma_phong            INT           NULL REFERENCES dbo.PhongChoi(ma_phong),
    ma_tai_khoan        INT           NULL REFERENCES dbo.TaiKhoan(ma_tai_khoan),
    ten_phong           NVARCHAR(100) NOT NULL,
    ten_nguoi_choi      NVARCHAR(100) NOT NULL,
    nhan_vat            INT           NOT NULL DEFAULT 0,
    hang_chung_cuoc     INT           NOT NULL DEFAULT 1,
    tai_san_cuoi_tran   INT           NOT NULL DEFAULT 0,
    xu_thay_doi         BIGINT        NOT NULL DEFAULT 0,
    ket_qua             NVARCHAR(20)  NOT NULL,
    ly_do               NVARCHAR(200) NULL,
    thoi_gian_ghi       DATETIME2     NOT NULL DEFAULT SYSDATETIME()
);

-- 9. Bảng Bạn Bè
CREATE TABLE dbo.BanBe (
    ma_ket_ban     INT IDENTITY(1,1) PRIMARY KEY,
    ma_nguoi_gui   INT          NOT NULL REFERENCES dbo.TaiKhoan(ma_tai_khoan),
    ma_nguoi_nhan  INT          NOT NULL REFERENCES dbo.TaiKhoan(ma_tai_khoan),
    trang_thai     NVARCHAR(20) NOT NULL DEFAULT N'CHO',
    ngay_tao       DATETIME2    NOT NULL DEFAULT SYSDATETIME()
);

-- 10. Bảng Lời Mời Vào Phòng
CREATE TABLE dbo.LoiMoiPhong (
    ma_loi_moi     INT IDENTITY(1,1) PRIMARY KEY,
    ma_nguoi_moi   INT           NOT NULL REFERENCES dbo.TaiKhoan(ma_tai_khoan),
    ten_nguoi_moi  NVARCHAR(100) NOT NULL,
    ma_nguoi_nhan  INT           NOT NULL REFERENCES dbo.TaiKhoan(ma_tai_khoan),
    ma_code        NVARCHAR(12)  NOT NULL,
    loai_phong     NVARCHAR(20)  NOT NULL DEFAULT N'DON',
    trang_thai     NVARCHAR(20)  NOT NULL DEFAULT N'CHO',
    ngay_tao       DATETIME2     NOT NULL DEFAULT SYSDATETIME()
);

-- 11. Bảng Âm Thanh Lồng Tiếng Nhân Vật
CREATE TABLE dbo.AmThanhNhanVat (
    ma_nhan_vat      INT           PRIMARY KEY,
    ten_nhan_vat     NVARCHAR(100) NOT NULL,
    am_thanh_nhay    NVARCHAR(MAX) NOT NULL,
    am_thanh_dap_dat NVARCHAR(MAX) NOT NULL
);

-- 12. Bảng Danh Mục Nhân Vật Mở Khóa Trong Cửa Hàng
CREATE TABLE dbo.NhanVatCuaHang (
    ma_nhan_vat   INT           PRIMARY KEY,
    ten_nhan_vat  NVARCHAR(100) NOT NULL,
    gia_xu        BIGINT        NOT NULL CHECK (gia_xu > 0)
);
GO

-- Các chỉ mục tối ưu truy vấn phòng chơi, bạn bè và lịch sử giao dịch
CREATE INDEX IX_PhongChoi_TrangThai_CongBo ON dbo.PhongChoi(trang_thai, cong_bo);
CREATE INDEX IX_NguoiChoi_MaPhong_Ghe      ON dbo.NguoiChoi(ma_phong, vi_tri_ghe);
CREATE INDEX IX_GiaoDichXu_TaiKhoan        ON dbo.GiaoDichXu(ma_tai_khoan, ma_giao_dich DESC);
CREATE INDEX IX_LichSuChoi_TaiKhoan        ON dbo.LichSuChoi(ma_tai_khoan, ma_lich_su DESC);
CREATE INDEX IX_BanBe_CapTaiKhoan          ON dbo.BanBe(ma_nguoi_gui, ma_nguoi_nhan, trang_thai);
CREATE INDEX IX_LoiMoiPhong_NguoiNhan      ON dbo.LoiMoiPhong(ma_nguoi_nhan, trang_thai);
GO
