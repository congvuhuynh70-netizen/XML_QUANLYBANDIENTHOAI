-- ============================================================================
-- ĐỒ ÁN MÔN HỌC: CÔNG NGHỆ XML
-- ĐỀ TÀI: ỨNG DỤNG XML TRONG QUẢN LÝ BÁN ĐIỆN THOẠI DI ĐỘNG
-- TRƯỜNG ĐẠI HỌC SƯ PHẠM KỸ THUẬT - ĐẠI HỌC ĐÀ NẴNG
-- SINH VIÊN THỰC HIỆN:
--   1. Phạm Hữu Nguyên - 23115053122327 (TK)
--   2. Huỳnh Công Vũ   - 2415053122151
-- ============================================================================

USE master;
GO

IF DB_ID(N'QLBanDienThoai') IS NOT NULL
BEGIN
    ALTER DATABASE QLBanDienThoai SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QLBanDienThoai;
END
GO

CREATE DATABASE QLBanDienThoai;
GO

USE QLBanDienThoai;
GO

-- 1. BẢNG NHÂN VIÊN
CREATE TABLE NhanVien (
    MaNV      NVARCHAR(10)  NOT NULL PRIMARY KEY,
    HoTen     NVARCHAR(100) NOT NULL,
    NgaySinh  NVARCHAR(20)  NOT NULL,
    GioiTinh  NVARCHAR(10)  NOT NULL,
    DiaChi    NVARCHAR(200) NOT NULL,
    SDT       NVARCHAR(15)  NOT NULL,
    ChucVu    NVARCHAR(50)  NOT NULL
);
GO

-- 2. BẢNG TÀI KHOẢN
CREATE TABLE TaiKhoan (
    TenDangNhap NVARCHAR(50) NOT NULL PRIMARY KEY,
    MatKhau     NVARCHAR(50) NOT NULL,
    MaNV        NVARCHAR(10) NOT NULL,
    Quyen       NVARCHAR(30) NOT NULL,
    CONSTRAINT FK_TaiKhoan_NhanVien FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
        ON UPDATE CASCADE ON DELETE CASCADE
);
GO

-- 3. BẢNG KHÁCH HÀNG
CREATE TABLE KhachHang (
    MaKH   NVARCHAR(10)  NOT NULL PRIMARY KEY,
    TenKH  NVARCHAR(100) NOT NULL,
    DiaChi NVARCHAR(200) NOT NULL,
    SDT    NVARCHAR(15)  NOT NULL,
    Email  NVARCHAR(100) NULL
);
GO

-- 4. BẢNG ĐIỆN THOẠI
CREATE TABLE DienThoai (
    MaDT    NVARCHAR(10)  NOT NULL PRIMARY KEY,
    TenDT   NVARCHAR(150) NOT NULL,
    HangSX  NVARCHAR(50)  NOT NULL,
    RAM     NVARCHAR(20)  NOT NULL,
    BoNho   NVARCHAR(20)  NOT NULL,
    MauSac  NVARCHAR(50)  NOT NULL,
    SoLuong INT           NOT NULL CHECK (SoLuong >= 0),
    DonGia  BIGINT        NOT NULL CHECK (DonGia >= 0),
    BaoHanh NVARCHAR(30)  NOT NULL
);
GO

-- 5. BẢNG HÓA ĐƠN
CREATE TABLE HoaDon (
    MaHD     NVARCHAR(10)  NOT NULL PRIMARY KEY,
    MaNV     NVARCHAR(10)  NOT NULL,
    MaKH     NVARCHAR(10)  NOT NULL,
    NgayLap  NVARCHAR(20)  NOT NULL,
    TongTien BIGINT        NOT NULL DEFAULT 0,
    GhiChu   NVARCHAR(200) NULL,
    CONSTRAINT FK_HoaDon_NhanVien  FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
    CONSTRAINT FK_HoaDon_KhachHang FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
);
GO

-- 6. BẢNG CHI TIẾT HÓA ĐƠN
CREATE TABLE ChiTietHoaDon (
    MaHD       NVARCHAR(10) NOT NULL,
    MaDT       NVARCHAR(10) NOT NULL,
    SoLuongMua INT          NOT NULL CHECK (SoLuongMua > 0),
    DonGiaBan  BIGINT       NOT NULL CHECK (DonGiaBan >= 0),
    ThanhTien  BIGINT       NOT NULL CHECK (ThanhTien >= 0),
    CONSTRAINT PK_ChiTietHoaDon PRIMARY KEY (MaHD, MaDT),
    CONSTRAINT FK_CTHD_HoaDon    FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD)
        ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT FK_CTHD_DienThoai FOREIGN KEY (MaDT) REFERENCES DienThoai(MaDT)
);
GO

-- ============================================================================
-- DỮ LIỆU MẪU KHỞI TẠO
-- ============================================================================

INSERT INTO NhanVien (MaNV, HoTen, NgaySinh, GioiTinh, DiaChi, SDT, ChucVu) VALUES
(N'NV001', N'Phạm Hữu Nguyên', N'2005-03-15', N'Nam', N'48 Cao Thắng, Hải Châu, Đà Nẵng', N'0905123456', N'Quản lý cửa hàng'),
(N'NV002', N'Huỳnh Công Vũ',   N'2006-07-22', N'Nam', N'120 Nguyễn Lương Bằng, Liên Chiểu, Đà Nẵng', N'0914234567', N'Quản lý kỹ thuật'),
(N'NV003', N'Nguyễn Thị Minh Anh', N'2003-11-08', N'Nữ', N'56 Lê Duẩn, Hải Châu, Đà Nẵng', N'0935345678', N'Nhân viên bán hàng'),
(N'NV004', N'Trần Quốc Bảo',   N'2002-05-19', N'Nam', N'215 Điện Biên Phủ, Thanh Khê, Đà Nẵng', N'0988456789', N'Nhân viên bán hàng'),
(N'NV005', N'Lê Hoàng Thảo Vy', N'2004-09-30', N'Nữ', N'88 Ngũ Hành Sơn, Đà Nẵng', N'0977567890', N'Nhân viên thu ngân');
GO

INSERT INTO TaiKhoan (TenDangNhap, MatKhau, MaNV, Quyen) VALUES
(N'admin',   N'123456', N'NV001', N'Quản lý'),
(N'nguyenph', N'123456', N'NV001', N'Quản lý'),
(N'vuhc',    N'123456', N'NV002', N'Quản lý'),
(N'minhanh', N'123456', N'NV003', N'Nhân viên'),
(N'quocbao', N'123456', N'NV004', N'Nhân viên');
GO

INSERT INTO KhachHang (MaKH, TenKH, DiaChi, SDT, Email) VALUES
(N'KH001', N'Nguyễn Văn Hùng',   N'32 Hàm Nghi, Thanh Khê, Đà Nẵng',      N'0905888111', N'hungnv.dn@gmail.com'),
(N'KH002', N'Trần Thị Thu Hà',   N'104 Nguyễn Văn Linh, Hải Châu, Đà Nẵng', N'0913777222', N'thuha.tran@gmail.com'),
(N'KH003', N'Lê Minh Tuấn',      N'19 Hoàng Diệu, Hải Châu, Đà Nẵng',     N'0935666333', N'minhtuan.le@gmail.com'),
(N'KH004', N'Phạm Thị Ngọc Mai', N'75 Phan Châu Trinh, Đà Nẵng',          N'0982555444', N'ngocmai.pham@gmail.com'),
(N'KH005', N'Đặng Quốc Khánh',   N'210 Tôn Đức Thắng, Liên Chiểu, Đà Nẵng', N'0979444555', N'quockhanh.dang@gmail.com'),
(N'KH006', N'Võ Hoàng Long',     N'42 Ngô Quyền, Sơn Trà, Đà Nẵng',       N'0905333666', N'hoanglong.vo@gmail.com');
GO

INSERT INTO DienThoai (MaDT, TenDT, HangSX, RAM, BoNho, MauSac, SoLuong, DonGia, BaoHanh) VALUES
(N'DT001', N'iPhone 16 Pro Max',        N'Apple',   N'8GB',  N'256GB', N'Titan Tự Nhiên', 25, 34990000, N'12 tháng'),
(N'DT002', N'iPhone 16 Plus',           N'Apple',   N'8GB',  N'128GB', N'Xanh Lưu Ly',    18, 25990000, N'12 tháng'),
(N'DT003', N'Samsung Galaxy S24 Ultra', N'Samsung', N'12GB', N'256GB', N'Xám Titan',      20, 29990000, N'12 tháng'),
(N'DT004', N'Samsung Galaxy Z Flip6',   N'Samsung', N'12GB', N'256GB', N'Xanh Mint',      12, 26990000, N'12 tháng'),
(N'DT005', N'Xiaomi 14T Pro 5G',        N'Xiaomi',  N'12GB', N'512GB', N'Đen Titan',      30, 16990000, N'18 tháng'),
(N'DT006', N'OPPO Find X8 5G',          N'OPPO',    N'16GB', N'512GB', N'Xám Tinh Tú',    15, 22990000, N'12 tháng'),
(N'DT007', N'Vivo V40 5G',              N'Vivo',    N'12GB', N'256GB', N'Bạc Cầu Vồng',   22, 12990000, N'12 tháng'),
(N'DT008', N'iPhone 15',                N'Apple',   N'6GB',  N'128GB', N'Hồng Nhạt',      28, 19490000, N'12 tháng'),
(N'DT009', N'Samsung Galaxy A55 5G',    N'Samsung', N'8GB',  N'128GB', N'Tím Lilac',      35,  9690000, N'12 tháng'),
(N'DT010', N'Realme 13 Pro+ 5G',        N'Realme',  N'12GB', N'256GB', N'Vàng Monet',     16, 11490000, N'12 tháng');
GO

INSERT INTO HoaDon (MaHD, MaNV, MaKH, NgayLap, TongTien, GhiChu) VALUES
(N'HD001', N'NV001', N'KH001', N'2026-11-25', 51980000, N'Thanh toán chuyển khoản Vietcombank'),
(N'HD002', N'NV003', N'KH002', N'2026-11-28', 29990000, N'Thanh toán tiền mặt tại quầy'),
(N'HD003', N'NV002', N'KH003', N'2026-12-02', 42480000, N'Trả thẳng + tặng ốp lưng chính hãng'),
(N'HD004', N'NV004', N'KH004', N'2026-12-05', 25990000, N'Thanh toán quẹt thẻ VISA'),
(N'HD005', N'NV001', N'KH005', N'2026-12-08', 44680000, N'Khách hàng thân thiết giảm phí phụ kiện');
GO

INSERT INTO ChiTietHoaDon (MaHD, MaDT, SoLuongMua, DonGiaBan, ThanhTien) VALUES
(N'HD001', N'DT001', 1, 34990000, 34990000),
(N'HD001', N'DT005', 1, 16990000, 16990000),
(N'HD002', N'DT003', 1, 29990000, 29990000),
(N'HD003', N'DT006', 1, 22990000, 22990000),
(N'HD003', N'DT008', 1, 19490000, 19490000),
(N'HD004', N'DT002', 1, 25990000, 25990000),
(N'HD005', N'DT001', 1, 34990000, 34990000),
(N'HD005', N'DT009', 1,  9690000,  9690000);
GO
