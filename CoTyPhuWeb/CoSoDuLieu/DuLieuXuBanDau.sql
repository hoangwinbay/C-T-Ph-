-- =====================================================================
-- TỶ PHÚ ĐẤT VIỆT 3D - HÀNH TRÌNH DI SẢN
-- Tệp: DuLieuXuBanDau.sql
-- Mô tả: Tài khoản mẫu và số dư Ví Xu khởi tạo ban đầu
-- Mật khẩu mặc định của các tài khoản mẫu: 123456 (SHA-256: 8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92)
-- =====================================================================

USE CoTyPhuDB;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE ten_dang_nhap = N'soixam')
BEGIN
    INSERT INTO dbo.TaiKhoan (ten_dang_nhap, mat_khau_hash, ho_ten, email, nhan_vat_mac_dinh, so_du_xu, so_tran_thang, so_tran_choi)
    VALUES
    (N'soixam',     N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Sói Xám Đại Gia',    N'soixam@cotyphu.vn',     0, 50000, 12, 18),
    (N'meolaitau',  N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Mèo Lái Tàu',        N'meolaitau@cotyphu.vn',  1, 35000, 8,  15),
    (N'cunvayxanh', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Cún Váy Xanh',       N'cunvayxanh@cotyphu.vn', 2, 28000, 6,  11),
    (N'chobecgie',  N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Chó Becgie Tỷ Phú',  N'chobecgie@cotyphu.vn',  3, 42000, 9,  14);

    INSERT INTO dbo.GiaoDichXu (ma_tai_khoan, loai_giao_dich, so_xu, so_du_sau, ghi_chu)
    SELECT ma_tai_khoan, N'TANG_TAN_THU', so_du_xu, so_du_xu, N'Thưởng Xu khởi tạo tài khoản Tỷ Phú Đất Việt'
    FROM dbo.TaiKhoan;
END
GO
