-- =====================================================================
-- TỶ PHÚ ĐẤT VIỆT 3D - HÀNH TRÌNH DI SẢN
-- Tệp: DuLieuXuBanDau.sql
-- Mô tả: Khởi tạo 4 tài khoản mẫu, Ví Xu tân thủ, 4 linh vật cửa hàng
--        và 2 phòng chờ Bot mặc định (Đấu Đơn VNBOT1 & Đấu Đội VNBOT2)
-- Mật khẩu mặc định của các tài khoản mẫu: 123456
-- (SHA-256: 8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92)
-- =====================================================================

USE CoTyPhuDB;
GO

-- 1. Tài khoản mẫu & Ví Xu khởi tạo ban đầu
IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE ten_dang_nhap = N'soixam')
BEGIN
    INSERT INTO dbo.TaiKhoan (ten_dang_nhap, mat_khau_hash, ho_ten, email, nhan_vat_mac_dinh, nhan_vat_so_huu, so_du_xu, so_tran_thang, so_tran_choi)
    VALUES
    (N'soixam',     N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Sói Xám Đại Gia',    N'soixam@cotyphu.vn',     0, N'0,1,2,3', 50000, 12, 18),
    (N'meolaitau',  N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Mèo Lái Tàu',        N'meolaitau@cotyphu.vn',  1, N'0,1,2,3', 35000, 8,  15),
    (N'cunvayxanh', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Cún Váy Xanh',       N'cunvayxanh@cotyphu.vn', 2, N'0,1,2,3', 28000, 6,  11),
    (N'chobecgie',  N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Chó Becgie Tỷ Phú',  N'chobecgie@cotyphu.vn',  3, N'0,1,2,3', 42000, 9,  14);

    INSERT INTO dbo.GiaoDichXu (ma_tai_khoan, loai_giao_dich, so_xu, so_du_sau, ghi_chu)
    SELECT ma_tai_khoan, N'TANG_TAN_THU', so_du_xu, so_du_xu, N'Thưởng Xu khởi tạo tài khoản Tỷ Phú Đất Việt'
    FROM dbo.TaiKhoan;
END
GO

-- 2. Danh mục 4 Linh Vật Trả Phí trong Cửa Hàng (ID 6..9, giá 20,000 Xu)
MERGE dbo.NhanVatCuaHang AS target
USING (VALUES
    (6, N'Cáo Quạt',    CAST(20000 AS BIGINT)),
    (7, N'Hươu Cao Cổ', CAST(20000 AS BIGINT)),
    (8, N'Lừa Cà Rốt',  CAST(20000 AS BIGINT)),
    (9, N'Ếch Rapper',  CAST(20000 AS BIGINT))
) AS src (ma_nhan_vat, ten_nhan_vat, gia_xu)
ON target.ma_nhan_vat = src.ma_nhan_vat
WHEN MATCHED THEN
    UPDATE SET ten_nhan_vat = src.ten_nhan_vat, gia_xu = src.gia_xu
WHEN NOT MATCHED THEN
    INSERT (ma_nhan_vat, ten_nhan_vat, gia_xu)
    VALUES (src.ma_nhan_vat, src.ten_nhan_vat, src.gia_xu);
GO

-- 3. Khởi tạo 2 Phòng Chờ Máy Bot Mặc Định (VNBOT1: Đấu Đơn, VNBOT2: Đấu Đội 2v2)
IF NOT EXISTS (SELECT 1 FROM dbo.PhongChoi WHERE ma_code = N'VNBOT1')
BEGIN
    INSERT INTO dbo.PhongChoi (ma_code, ten_phong, ma_chu_phong, ten_chu_phong, so_nguoi_toi_da, muc_cuoc_xu, von_khoi_diem, thoi_gian_tran_phut, cho_phep_bot, cong_bo, che_do_choi, trang_thai)
    VALUES (N'VNBOT1', N'Phòng Đấu Đơn', NULL, N'Máy Bot', 4, 0, 15000, 20, 1, 1, N'DON', N'CHO');

    INSERT INTO dbo.NguoiChoi (ma_phong, ma_tai_khoan, ten_hien_thi, la_bot, vi_tri_ghe, nhan_vat, san_sang, tien_mat)
    SELECT ma_phong, NULL, N'Máy • Sói Xám', 1, 0, 0, 1, 15000
    FROM dbo.PhongChoi WHERE ma_code = N'VNBOT1';
END

IF NOT EXISTS (SELECT 1 FROM dbo.PhongChoi WHERE ma_code = N'VNBOT2')
BEGIN
    INSERT INTO dbo.PhongChoi (ma_code, ten_phong, ma_chu_phong, ten_chu_phong, so_nguoi_toi_da, muc_cuoc_xu, von_khoi_diem, thoi_gian_tran_phut, cho_phep_bot, cong_bo, che_do_choi, trang_thai)
    VALUES (N'VNBOT2', N'Phòng Đấu Đội', NULL, N'Máy Bot', 4, 0, 15000, 20, 1, 1, N'DOI', N'CHO');

    INSERT INTO dbo.NguoiChoi (ma_phong, ma_tai_khoan, ten_hien_thi, la_bot, vi_tri_ghe, nhan_vat, san_sang, tien_mat)
    SELECT ma_phong, NULL, N'Máy • Mèo Lái Tàu', 1, 0, 1, 1, 15000
    FROM dbo.PhongChoi WHERE ma_code = N'VNBOT2';
END
GO
