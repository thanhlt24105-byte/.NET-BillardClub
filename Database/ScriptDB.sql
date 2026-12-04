/* BilliardsDB - chạy toàn bộ file trong SSMS (F5) */
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
IF DB_ID(N'BilliardsDB') IS NULL CREATE DATABASE BilliardsDB;
GO
USE BilliardsDB;
GO
IF OBJECT_ID(N'dbo.BanBida') IS NOT NULL
BEGIN
    RAISERROR(N'CSDL đã có bảng. Muốn tạo lại, hãy tự xóa database BilliardsDB rồi chạy lại script.', 16, 1);
    SET NOEXEC ON;
END
GO
CREATE TABLE BanBida (
    MaBan int IDENTITY(1,1) PRIMARY KEY,
    TenBan nvarchar(50) NOT NULL,
    LoaiBan nvarchar(30),
    GiaTheoGio decimal(18,2) NOT NULL CHECK (GiaTheoGio >= 0),
    TrangThai nvarchar(20) NOT NULL DEFAULT N'Trống'
        CHECK (TrangThai IN (N'Trống', N'Đang chơi', N'Bảo trì'))
);
CREATE TABLE MenuDichVu (
    MaDV int IDENTITY(1,1) PRIMARY KEY,
    TenDV nvarchar(100) NOT NULL,
    LoaiDV nvarchar(30),
    DonGia decimal(18,2) NOT NULL CHECK (DonGia >= 0),
    TonKho int NOT NULL DEFAULT 0 CHECK (TonKho >= 0)
);
CREATE TABLE HoaDon (
    MaHD int IDENTITY(1,1) PRIMARY KEY,
    MaBan int NOT NULL FOREIGN KEY REFERENCES BanBida(MaBan),
    GioBatDau datetime NOT NULL,
    GioKetThuc datetime NULL,
    TienGioChoi decimal(18,2) NOT NULL DEFAULT 0,
    TienDichVu decimal(18,2) NOT NULL DEFAULT 0,
    GiamGia decimal(18,2) NOT NULL DEFAULT 0,
    TrangThai bit NOT NULL DEFAULT 0
);
CREATE TABLE ChiTietHoaDon (
    MaHD int NOT NULL FOREIGN KEY REFERENCES HoaDon(MaHD),
    MaDV int NOT NULL FOREIGN KEY REFERENCES MenuDichVu(MaDV),
    SoLuong int NOT NULL CHECK (SoLuong > 0),
    DonGia decimal(18,2) NOT NULL,
    PRIMARY KEY (MaHD, MaDV)
);
/* Mỗi bàn chỉ có tối đa 1 hóa đơn đang mở */
CREATE UNIQUE INDEX UX_HoaDon_BanDangMo ON HoaDon(MaBan) WHERE TrangThai = 0;
GO
INSERT INTO BanBida (TenBan, LoaiBan, GiaTheoGio, TrangThai) VALUES
(N'Bàn Lỗ 01', N'Pool (Lỗ)', 60000, N'Trống'),
(N'Bàn Lỗ 02', N'Pool (Lỗ)', 60000, N'Trống'),
(N'Bàn Lỗ 03', N'Pool (Lỗ)', 60000, N'Trống'),
(N'Bàn Carom 01', N'Carom (Phăng)', 80000, N'Trống'),
(N'Bàn Carom 02', N'Carom (Phăng)', 80000, N'Trống'),
(N'Bàn Snooker VIP 01', N'Snooker', 120000, N'Trống'),
(N'Bàn Snooker VIP 02', N'Snooker', 120000, N'Bảo trì'),
(N'Bàn Lỗ 04', N'Pool (Lỗ)', 60000, N'Trống');

INSERT INTO MenuDichVu (TenDV, LoaiDV, DonGia, TonKho) VALUES
(N'Nước tăng lực Sting', N'Đồ uống', 15000, 48),
(N'Nước suối', N'Đồ uống', 10000, 60),
(N'Coca Cola', N'Đồ uống', 15000, 8),
(N'Cà phê sữa', N'Đồ uống', 20000, 30),
(N'Mì xào bò', N'Đồ ăn', 35000, 6),
(N'Khoai tây chiên', N'Đồ ăn', 25000, 20),
(N'Xúc xích', N'Đồ ăn', 12000, 10),
(N'Thuê gậy Carbon', N'Phụ kiện', 30000, 0),
(N'Phấn bida', N'Phụ kiện', 5000, 0);
GO
/* Hóa đơn mẫu đã thanh toán trong 7 ngày gần đây */
DECLARE @i int = 0, @ma int, @ban int, @bd datetime, @phut int;
WHILE @i < 28
BEGIN
    SET @ban = (@i % 6) + 1;
    SET @phut = 45 + (@i % 5) * 15;
    SET @bd = DATEADD(HOUR, CASE @i % 4 WHEN 0 THEN 9 WHEN 1 THEN 14 WHEN 2 THEN 19 ELSE 21 END,
              CAST(DATEADD(DAY, -(@i / 4) - 1, CAST(GETDATE() AS date)) AS datetime));

    INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TrangThai)
    SELECT MaBan, @bd, DATEADD(MINUTE, @phut, @bd), GiaTheoGio * @phut / 60, 1
    FROM BanBida WHERE MaBan = @ban;
    SET @ma = SCOPE_IDENTITY();

    INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia)
    SELECT @ma, MaDV, 1 + @i % 3, DonGia FROM MenuDichVu WHERE MaDV IN ((@i % 7) + 1, (@i % 2) + 1 + 7);

    UPDATE HoaDon SET TienDichVu =
        (SELECT SUM(SoLuong * DonGia) FROM ChiTietHoaDon WHERE MaHD = @ma)
    WHERE MaHD = @ma;
    SET @i += 1;
END
GO
SET NOEXEC OFF;
GO
