-- =====================================================================
-- TỶ PHÚ ĐẤT VIỆT 3D - HÀNH TRÌNH DI SẢN
-- Tệp: TaoCoSoDuLieu.sql
-- Hệ quản trị: Microsoft SQL Server (tương thích SQL Server 2019/2022)
-- =====================================================================

USE master;
GO

IF DB_ID(N'CoTyPhuDB') IS NULL
BEGIN
    CREATE DATABASE CoTyPhuDB
    COLLATE Vietnamese_CI_AS;
END
GO

ALTER DATABASE CoTyPhuDB SET READ_COMMITTED_SNAPSHOT ON;
GO

USE CoTyPhuDB;
GO
