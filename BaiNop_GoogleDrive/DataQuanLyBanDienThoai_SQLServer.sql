-- ============================================================================
-- ĐỒ ÁN CUỐI KỲ HỌC PHẦN: CÔNG NGHỆ XML
-- ĐỀ TÀI: ỨNG DỤNG CÔNG NGHỆ XML TRONG QUẢN LÝ BÁN ĐIỆN THOẠI DI ĐỘNG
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
    Email     NVARCHAR(100) NOT NULL,
    ChucVu    NVARCHAR(50)  NOT NULL
);
GO

-- 2. BẢNG TÀI KHOẢN
CREATE TABLE TaiKhoan (
    TenDangNhap NVARCHAR(50) NOT NULL PRIMARY KEY,
    MatKhau     NVARCHAR(50) NOT NULL,
    MaNV        NVARCHAR(10) NOT NULL,
    Quyen       NVARCHAR(30) NOT NULL,
    TrangThai   NVARCHAR(30) NOT NULL,
    CONSTRAINT FK_TaiKhoan_NhanVien FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
        ON UPDATE CASCADE ON DELETE CASCADE
);
GO

-- 3. BẢNG NHÀ CUNG CẤP
CREATE TABLE NhaCungCap (
    MaNCC     NVARCHAR(10)  NOT NULL PRIMARY KEY,
    TenNCC    NVARCHAR(150) NOT NULL,
    DiaChi    NVARCHAR(200) NOT NULL,
    SDT       NVARCHAR(15)  NOT NULL,
    Email     NVARCHAR(100) NOT NULL,
    TrangThai NVARCHAR(30)  NOT NULL
);
GO

-- 4. BẢNG KHÁCH HÀNG
CREATE TABLE KhachHang (
    MaKH        NVARCHAR(10)  NOT NULL PRIMARY KEY,
    TenKH       NVARCHAR(100) NOT NULL,
    DiaChi      NVARCHAR(200) NOT NULL,
    SDT         NVARCHAR(15)  NOT NULL,
    Email       NVARCHAR(100) NULL,
    NgayThamGia NVARCHAR(20)  NOT NULL
);
GO

-- 5. BẢNG ĐIỆN THOẠI DI ĐỘNG
CREATE TABLE DienThoai (
    MaDT       NVARCHAR(10)  NOT NULL PRIMARY KEY,
    TenDT      NVARCHAR(150) NOT NULL,
    HangSX     NVARCHAR(50)  NOT NULL,
    HeDieuHanh NVARCHAR(40)  NOT NULL,
    ChipXuLy   NVARCHAR(60)  NOT NULL,
    RAM        NVARCHAR(20)  NOT NULL,
    BoNho      NVARCHAR(20)  NOT NULL,
    MauSac     NVARCHAR(50)  NOT NULL,
    MaNCC      NVARCHAR(10)  NOT NULL,
    SoLuong    INT           NOT NULL CHECK (SoLuong >= 0),
    DonGia     BIGINT        NOT NULL CHECK (DonGia >= 0),
    BaoHanh    NVARCHAR(30)  NOT NULL,
    HinhAnh    NVARCHAR(150) NULL,
    CONSTRAINT FK_DienThoai_NhaCungCap FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC)
);
GO

-- 6. BẢNG PHIẾU NHẬP HÀNG
CREATE TABLE PhieuNhap (
    MaPN     NVARCHAR(10)  NOT NULL PRIMARY KEY,
    MaNCC    NVARCHAR(10)  NOT NULL,
    MaNV     NVARCHAR(10)  NOT NULL,
    NgayNhap NVARCHAR(20)  NOT NULL,
    TongTien BIGINT        NOT NULL DEFAULT 0,
    GhiChu   NVARCHAR(200) NULL,
    CONSTRAINT FK_PhieuNhap_NhaCungCap FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC),
    CONSTRAINT FK_PhieuNhap_NhanVien   FOREIGN KEY (MaNV)  REFERENCES NhanVien(MaNV)
);
GO

-- 7. BẢNG CHI TIẾT PHIẾU NHẬP
CREATE TABLE ChiTietPhieuNhap (
    MaPN        NVARCHAR(10) NOT NULL,
    MaDT        NVARCHAR(10) NOT NULL,
    SoLuongNhap INT          NOT NULL CHECK (SoLuongNhap > 0),
    DonGiaNhap  BIGINT       NOT NULL CHECK (DonGiaNhap >= 0),
    ThanhTien   BIGINT       NOT NULL CHECK (ThanhTien >= 0),
    CONSTRAINT PK_ChiTietPhieuNhap PRIMARY KEY (MaPN, MaDT),
    CONSTRAINT FK_CTPN_PhieuNhap   FOREIGN KEY (MaPN) REFERENCES PhieuNhap(MaPN)
        ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT FK_CTPN_DienThoai   FOREIGN KEY (MaDT) REFERENCES DienThoai(MaDT)
);
GO

-- 8. BẢNG HÓA ĐƠN BÁN HÀNG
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

-- 9. BẢNG CHI TIẾT HÓA ĐƠN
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

-- 10. BẢNG CHẤM CÔNG NHÂN VIÊN
CREATE TABLE ChamCong (
    MaCC     NVARCHAR(10)  NOT NULL PRIMARY KEY,
    MaNV     NVARCHAR(10)  NOT NULL,
    Ngay     INT           NOT NULL,
    Thang    INT           NOT NULL,
    Nam      INT           NOT NULL,
    CaLam    NVARCHAR(50)  NOT NULL,
    GhiChu   NVARCHAR(150) NULL,
    CONSTRAINT FK_ChamCong_NhanVien FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
        ON UPDATE CASCADE ON DELETE CASCADE
);
GO

-- ============================================================================
-- DỮ LIỆU MẪU KHỞI TẠO (CHUẨN HÓA ĐẦY ĐỦ 10 BẢNG)
-- ============================================================================

INSERT INTO NhanVien (MaNV, HoTen, NgaySinh, GioiTinh, DiaChi, SDT, Email, ChucVu) VALUES
(N'NV001', N'Phạm Hữu Nguyên',     N'2005-03-15', N'Nam', N'48 Cao Thắng, Hải Châu, Đà Nẵng',           N'0905123456', N'phamhuunguyen@ute.udn.vn', N'Quản lý cửa hàng'),
(N'NV002', N'Huỳnh Công Vũ',       N'2006-07-22', N'Nam', N'120 Nguyễn Lương Bằng, Liên Chiểu, Đà Nẵng', N'0914234567', N'huynhcongvu@ute.udn.vn',   N'Quản lý kỹ thuật'),
(N'NV003', N'Nguyễn Thị Minh Anh', N'2003-11-08', N'Nữ',  N'56 Lê Duẩn, Hải Châu, Đà Nẵng',             N'0935345678', N'minhanh.sale@utemobile.vn', N'Nhân viên bán hàng'),
(N'NV004', N'Trần Quốc Bảo',       N'2002-05-19', N'Nam', N'215 Điện Biên Phủ, Thanh Khê, Đà Nẵng',     N'0988456789', N'quocbao.sale@utemobile.vn', N'Nhân viên bán hàng'),
(N'NV005', N'Lê Hoàng Thảo Vy',    N'2004-09-30', N'Nữ',  N'88 Ngũ Hành Sơn, Đà Nẵng',                  N'0977567890', N'thaovy.cash@utemobile.vn',  N'Nhân viên thu ngân');
GO

INSERT INTO TaiKhoan (TenDangNhap, MatKhau, MaNV, Quyen, TrangThai) VALUES
(N'admin',    N'123456', N'NV001', N'Quản lý',   N'Hoạt động'),
(N'nguyenph', N'123456', N'NV001', N'Quản lý',   N'Hoạt động'),
(N'vuhc',     N'123456', N'NV002', N'Quản lý',   N'Hoạt động'),
(N'minhanh',  N'123456', N'NV003', N'Nhân viên', N'Hoạt động'),
(N'quocbao',  N'123456', N'NV004', N'Nhân viên', N'Hoạt động');
GO

INSERT INTO NhaCungCap (MaNCC, TenNCC, DiaChi, SDT, Email, TrangThai) VALUES
(N'NCC001', N'Apple Việt Nam TNHH',          N'Ngôi Nhà Đức, Quận 1, TP. Hồ Chí Minh', N'0283823456', N'supply@apple.vn',          N'Đang hợp tác'),
(N'NCC002', N'Samsung Electronics Việt Nam', N'KCN Yên Phong, Bắc Ninh',               N'0222369888', N'b2b@samsung.vn',           N'Đang hợp tác'),
(N'NCC003', N'Digiworld Distribution (Xiaomi)', N'195 Nguyễn Thái Bình, Quận 1, TP.HCM', N'0283929000', N'xiaomi@digiworld.com.vn',  N'Đang hợp tác'),
(N'NCC004', N'OPPO Việt Nam Chính Hãng',     N'27 Nguyễn Lương Bằng, Quận 7, TP.HCM',  N'0285413555', N'partner@oppomobile.vn',    N'Đang hợp tác'),
(N'NCC005', N'FPT Synnex Distribution',      N'17 Duy Tân, Cầu Giấy, Hà Nội',          N'0247300666', N'mobile@synnexfpt.com',     N'Đang hợp tác');
GO

INSERT INTO KhachHang (MaKH, TenKH, DiaChi, SDT, Email, NgayThamGia) VALUES
(N'KH001', N'Nguyễn Văn Hùng',   N'32 Hàm Nghi, Thanh Khê, Đà Nẵng',         N'0905888111', N'hungnv.dn@gmail.com',      N'2026-08-12'),
(N'KH002', N'Trần Thị Thu Hà',   N'104 Nguyễn Văn Linh, Hải Châu, Đà Nẵng',   N'0913777222', N'thuha.tran@gmail.com',     N'2026-09-05'),
(N'KH003', N'Lê Minh Tuấn',      N'19 Hoàng Diệu, Hải Châu, Đà Nẵng',        N'0935666333', N'minhtuan.le@gmail.com',    N'2026-10-18'),
(N'KH004', N'Phạm Thị Ngọc Mai', N'75 Phan Châu Trinh, Đà Nẵng',             N'0982555444', N'ngocmai.pham@gmail.com',   N'2026-11-02'),
(N'KH005', N'Đặng Quốc Khánh',   N'210 Tôn Đức Thắng, Liên Chiểu, Đà Nẵng',   N'0979444555', N'quockhanh.dang@gmail.com', N'2026-11-20'),
(N'KH006', N'Võ Hoàng Long',     N'42 Ngô Quyền, Sơn Trà, Đà Nẵng',          N'0905333666', N'hoanglong.vo@gmail.com',   N'2026-12-01');
GO

INSERT INTO DienThoai (MaDT, TenDT, HangSX, HeDieuHanh, ChipXuLy, RAM, BoNho, MauSac, MaNCC, SoLuong, DonGia, BaoHanh, HinhAnh) VALUES
(N'DT001', N'iPhone 16 Pro Max',        N'Apple',   N'iOS 18',     N'Apple A18 Pro',         N'8GB',  N'256GB', N'Titan Tự Nhiên', N'NCC001', 25, 34990000, N'12 tháng', N'iphone16promax.png'),
(N'DT002', N'iPhone 16 Plus',           N'Apple',   N'iOS 18',     N'Apple A18 Bionic',      N'8GB',  N'128GB', N'Xanh Lưu Ly',    N'NCC001', 18, 25990000, N'12 tháng', N'iphone16plus.png'),
(N'DT003', N'Samsung Galaxy S24 Ultra', N'Samsung', N'Android 14', N'Snapdragon 8 Gen 3',    N'12GB', N'256GB', N'Xám Titan',      N'NCC002', 20, 29990000, N'12 tháng', N's24ultra.jpg'),
(N'DT004', N'Samsung Galaxy Z Flip6',   N'Samsung', N'Android 14', N'Snapdragon 8 Gen 3',    N'12GB', N'256GB', N'Xanh Mint',      N'NCC002', 12, 26990000, N'12 tháng', N'zflip6.png'),
(N'DT005', N'Xiaomi 14T Pro 5G',        N'Xiaomi',  N'HyperOS',    N'Dimensity 9300+',       N'12GB', N'512GB', N'Đen Titan',      N'NCC003', 30, 16990000, N'18 tháng', N'xiaomi14tpro.jpg'),
(N'DT006', N'OPPO Find X8 5G',          N'OPPO',    N'ColorOS 15', N'Dimensity 9400',        N'16GB', N'512GB', N'Xám Tinh Tú',    N'NCC004', 15, 22990000, N'12 tháng', N'oppofindx8.jpg'),
(N'DT007', N'Vivo V40 5G',              N'Vivo',    N'Funtouch 14', N'Snapdragon 7 Gen 3',   N'12GB', N'256GB', N'Bạc Cầu Vồng',   N'NCC005', 22, 12990000, N'12 tháng', N'vivov40.png'),
(N'DT008', N'iPhone 15',                N'Apple',   N'iOS 17',     N'Apple A16 Bionic',      N'6GB',  N'128GB', N'Hồng Nhạt',      N'NCC001', 28, 19490000, N'12 tháng', N'iphone15.png'),
(N'DT009', N'Samsung Galaxy A55 5G',    N'Samsung', N'Android 14', N'Exynos 1480 8 nhân',    N'8GB',  N'128GB', N'Tím Lilac',      N'NCC002', 35,  9690000, N'12 tháng', N'galaxya55.jpeg'),
(N'DT010', N'Realme 13 Pro+ 5G',        N'Realme',  N'Realme UI 5', N'Snapdragon 7s Gen 2',  N'12GB', N'256GB', N'Vàng Monet',     N'NCC005', 16, 11490000, N'12 tháng', N'realme13pro.png');
GO

INSERT INTO PhieuNhap (MaPN, MaNCC, MaNV, NgayNhap, TongTien, GhiChu) VALUES
(N'PN001', N'NCC001', N'NV001', N'2026-11-10', 465000000, N'Nhập lô iPhone 16 Series chính hãng VN/A'),
(N'PN002', N'NCC002', N'NV002', N'2026-11-15', 385000000, N'Nhập lô Samsung Galaxy S24 Ultra & A55 5G'),
(N'PN003', N'NCC003', N'NV001', N'2026-11-22', 210000000, N'Nhập lô Xiaomi 14T Pro 5G bản 512GB'),
(N'PN004', N'NCC004', N'NV002', N'2026-12-01', 185000000, N'Nhập lô OPPO Find X8 5G mới ra mắt');
GO

INSERT INTO ChiTietPhieuNhap (MaPN, MaDT, SoLuongNhap, DonGiaNhap, ThanhTien) VALUES
(N'PN001', N'DT001', 10, 30500000, 305000000),
(N'PN001', N'DT008', 10, 16000000, 160000000),
(N'PN002', N'DT003', 10, 25000000, 250000000),
(N'PN002', N'DT009', 18,  7500000, 135000000),
(N'PN003', N'DT005', 15, 14000000, 210000000),
(N'PN004', N'DT006', 10, 18500000, 185000000);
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

INSERT INTO ChamCong (MaCC, MaNV, Ngay, Thang, Nam, CaLam, GhiChu) VALUES
(N'CC001', N'NV001', 15, 12, 2026, N'Ca sáng (07:30 - 15:30)', N'Đúng giờ'),
(N'CC002', N'NV002', 15, 12, 2026, N'Ca sáng (07:30 - 15:30)', N'Đúng giờ'),
(N'CC003', N'NV003', 16, 12, 2026, N'Ca chiều (14:00 - 21:30)', N'Đúng giờ'),
(N'CC004', N'NV004', 16, 12, 2026, N'Ca chiều (14:00 - 21:30)', N'Đúng giờ'),
(N'CC005', N'NV001', 17, 12, 2026, N'Hành chính (08:00 - 17:30)', N'Trực quản lý cửa hàng');
GO
