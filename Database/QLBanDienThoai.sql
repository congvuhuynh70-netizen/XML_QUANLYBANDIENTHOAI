-- ============================================================================
-- ĐỒ ÁN CUỐI KỲ HỌC PHẦN: CÔNG NGHỆ XML
-- ĐỀ TÀI: XÂY DỰNG WEBSITE QUẢN LÝ & BÁN ĐIỆN THOẠI DI ĐỘNG TRỰC TUYẾN ỨNG DỤNG XML & AI
-- TRƯỜNG ĐẠI HỌC SƯ PHẠM KỸ THUẬT - ĐẠI HỌC ĐÀ NẴNG
-- SINH VIÊN THỰC HIỆN:
--   1. Phạm Hữu Nguyên - 23115053122327 (TK)
--   2. Huỳnh Công Vũ   - 2415053122151
-- ============================================================================

USE master;
GO

IF DB_ID(N'QLBanDienThoaiWeb') IS NOT NULL
BEGIN
    ALTER DATABASE QLBanDienThoaiWeb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QLBanDienThoaiWeb;
END
GO

CREATE DATABASE QLBanDienThoaiWeb;
GO

USE QLBanDienThoaiWeb;
GO

-- 1. BẢNG DANH MỤC HÃNG SẢN XUẤT
CREATE TABLE DanhMuc (
    MaDM    NVARCHAR(10)  NOT NULL PRIMARY KEY,
    TenDM   NVARCHAR(100) NOT NULL,
    MoTa    NVARCHAR(250) NOT NULL,
    XuatXu  NVARCHAR(80)  NOT NULL
);
GO

-- 2. BẢNG NHÂN VIÊN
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

-- 3. BẢNG TÀI KHOẢN HỆ THỐNG
CREATE TABLE TaiKhoan (
    TenDangNhap NVARCHAR(50) NOT NULL PRIMARY KEY,
    MatKhau     NVARCHAR(50) NOT NULL,
    MaNV        NVARCHAR(10) NOT NULL,
    Quyen       NVARCHAR(30) NOT NULL,
    TrangThai   NVARCHAR(30) NOT NULL,
    CONSTRAINT FK_TaiKhoan_NhanVien FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);
GO

-- 4. BẢNG NHÀ CUNG CẤP
CREATE TABLE NhaCungCap (
    MaNCC     NVARCHAR(10)  NOT NULL PRIMARY KEY,
    TenNCC    NVARCHAR(150) NOT NULL,
    DiaChi    NVARCHAR(200) NOT NULL,
    SDT       NVARCHAR(15)  NOT NULL,
    Email     NVARCHAR(100) NOT NULL,
    TrangThai NVARCHAR(30)  NOT NULL
);
GO

-- 5. BẢNG KHÁCH HÀNG
CREATE TABLE KhachHang (
    MaKH        NVARCHAR(10)  NOT NULL PRIMARY KEY,
    TenKH       NVARCHAR(100) NOT NULL,
    DiaChi      NVARCHAR(200) NOT NULL,
    SDT         NVARCHAR(15)  NOT NULL,
    Email       NVARCHAR(100) NULL,
    NgayThamGia NVARCHAR(20)  NOT NULL
);
GO

-- 6. BẢNG ĐIỆN THOẠI DI ĐỘNG (CÓ ĐÁNH DẤU SẢN PHẨM BÁN CHẠY, ĐANG BÁN, CẤU HÌNH CHI TIẾT)
CREATE TABLE DienThoai (
    MaDT       NVARCHAR(10)  NOT NULL PRIMARY KEY,
    TenDT      NVARCHAR(150) NOT NULL,
    MaDM       NVARCHAR(10)  NOT NULL,
    HangSX     NVARCHAR(50)  NOT NULL,
    HeDieuHanh NVARCHAR(40)  NOT NULL,
    ChipXuLy   NVARCHAR(60)  NOT NULL,
    RAM        NVARCHAR(20)  NOT NULL,
    BoNho      NVARCHAR(20)  NOT NULL,
    Pin        NVARCHAR(30)  NOT NULL,
    Camera     NVARCHAR(60)  NOT NULL,
    ManHinh    NVARCHAR(60)  NOT NULL,
    MauSac     NVARCHAR(50)  NOT NULL,
    MaNCC      NVARCHAR(10)  NOT NULL,
    SoLuong    INT           NOT NULL CHECK (SoLuong >= 0),
    DaBan      INT           NOT NULL DEFAULT 0,
    DonGia     BIGINT        NOT NULL CHECK (DonGia >= 0),
    BaoHanh    NVARCHAR(30)  NOT NULL,
    TrangThai  NVARCHAR(40)  NOT NULL,
    BanChay    NVARCHAR(10)  NOT NULL,
    HinhAnh    NVARCHAR(150) NULL,
    MoTa       NVARCHAR(500) NULL,
    CONSTRAINT FK_DienThoai_DanhMuc    FOREIGN KEY (MaDM)  REFERENCES DanhMuc(MaDM),
    CONSTRAINT FK_DienThoai_NhaCungCap FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC)
);
GO

-- 7. BẢNG ĐƠN HÀNG TRỰC TUYẾN (HỖ TRỢ ĐẶT MUA & HỦY ĐƠN HÀNG TRỰC TUYẾN)
CREATE TABLE DonHang (
    MaDH        NVARCHAR(10)  NOT NULL PRIMARY KEY,
    MaKH        NVARCHAR(10)  NOT NULL,
    TenKhach    NVARCHAR(100) NOT NULL,
    SDTGiaoHang NVARCHAR(15)  NOT NULL,
    DiaChiGiao  NVARCHAR(250) NOT NULL,
    NgayDat     NVARCHAR(25)  NOT NULL,
    PhuongThuc  NVARCHAR(60)  NOT NULL,
    TongTien    BIGINT        NOT NULL DEFAULT 0,
    TrangThai   NVARCHAR(50)  NOT NULL,
    LyDoHuy     NVARCHAR(250) NULL,
    CONSTRAINT FK_DonHang_KhachHang FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
);
GO

-- 8. BẢNG CHI TIẾT ĐƠN HÀNG
CREATE TABLE ChiTietDonHang (
    MaDH       NVARCHAR(10)  NOT NULL,
    MaDT       NVARCHAR(10)  NOT NULL,
    TenDT      NVARCHAR(150) NOT NULL,
    SoLuongMua INT           NOT NULL CHECK (SoLuongMua > 0),
    DonGiaBan  BIGINT        NOT NULL CHECK (DonGiaBan >= 0),
    ThanhTien  BIGINT        NOT NULL CHECK (ThanhTien >= 0),
    CONSTRAINT PK_ChiTietDonHang PRIMARY KEY (MaDH, MaDT),
    CONSTRAINT FK_CTDH_DonHang   FOREIGN KEY (MaDH) REFERENCES DonHang(MaDH) ON DELETE CASCADE,
    CONSTRAINT FK_CTDH_DienThoai FOREIGN KEY (MaDT) REFERENCES DienThoai(MaDT)
);
GO

-- 9. BẢNG PHIẾU NHẬP KHO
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

-- 10. BẢNG TIN TỨC CÔNG NGHỆ (PHỤC VỤ RSS FEED 2.0 XML)
CREATE TABLE TinTuc (
    MaTin     NVARCHAR(10)  NOT NULL PRIMARY KEY,
    TieuDe    NVARCHAR(200) NOT NULL,
    DanhMuc   NVARCHAR(60)  NOT NULL,
    TomTat    NVARCHAR(400) NOT NULL,
    NoiDung   NVARCHAR(MAX) NOT NULL,
    TacGia    NVARCHAR(80)  NOT NULL,
    NgayDang  NVARCHAR(25)  NOT NULL,
    HinhAnh   NVARCHAR(150) NULL,
    LuotXem   INT           NOT NULL DEFAULT 0
);
GO

-- 11. BẢNG CHĂM SÓC KHÁCH HÀNG & LIÊN HỆ BẢO HÀNH
CREATE TABLE ChamSocKH (
    MaYC      NVARCHAR(10)  NOT NULL PRIMARY KEY,
    HoTenKH   NVARCHAR(100) NOT NULL,
    SDT       NVARCHAR(15)  NOT NULL,
    Email     NVARCHAR(100) NULL,
    ChuDe     NVARCHAR(120) NOT NULL,
    NoiDung   NVARCHAR(500) NOT NULL,
    NgayGui   NVARCHAR(25)  NOT NULL,
    TrangThai NVARCHAR(50)  NOT NULL,
    PhanHoi   NVARCHAR(400) NULL
);
GO

-- 12. BẢNG LỊCH SỬ TƯ VẤN AI CHATBOT
CREATE TABLE LichSuChatbot (
    MaChat     NVARCHAR(12)  NOT NULL PRIMARY KEY,
    KhachHang  NVARCHAR(80)  NOT NULL,
    CauHoi     NVARCHAR(400) NOT NULL,
    PhanHoiAI  NVARCHAR(800) NOT NULL,
    GoiYSanPham NVARCHAR(150) NULL,
    ThoiGian   NVARCHAR(25)  NOT NULL
);
GO

-- ============================================================================
-- DỮ LIỆU MẪU KHỞI TẠO
-- ============================================================================

INSERT INTO DanhMuc (MaDM, TenDM, MoTa, XuatXu) VALUES
(N'DM01', N'Apple iPhone',   N'Dòng điện thoại cao cấp chạy hệ điều hành iOS bảo mật, mượt mà', N'Hoa Kỳ'),
(N'DM02', N'Samsung Galaxy', N'Hệ sinh thái Galaxy AI tiên phong, màn hình Dynamic AMOLED 2X',  N'Hàn Quốc'),
(N'DM03', N'Xiaomi Series',  N'Hiệu năng vượt trội tầm giá, camera Leica và sạc siêu nhanh',     N'Trung Quốc'),
(N'DM04', N'OPPO Flagship',  N'Thiết kế thời thượng, nhiếp ảnh chân dung Hasselblad AI',        N'Trung Quốc'),
(N'DM05', N'Vivo & Realme',  N'Pin bền bỉ, sạc nhanh SuperVOOC và màn hình 120Hz sắc nét',      N'Trung Quốc');
GO

INSERT INTO NhanVien VALUES
(N'NV001', N'Phạm Hữu Nguyên',     N'2005-03-15', N'Nam', N'48 Cao Thắng, Hải Châu, Đà Nẵng',           N'0905123456', N'phamhuunguyen@ute.udn.vn', N'Quản trị viên trưởng'),
(N'NV002', N'Huỳnh Công Vũ',       N'2006-07-22', N'Nam', N'120 Nguyễn Lương Bằng, Liên Chiểu, Đà Nẵng', N'0914234567', N'huynhcongvu@ute.udn.vn',   N'Quản lý kỹ thuật & AI'),
(N'NV003', N'Nguyễn Thị Minh Anh', N'2003-11-08', N'Nữ',  N'56 Lê Duẩn, Hải Châu, Đà Nẵng',             N'0935345678', N'minhanh.cskh@utemobile.vn', N'Chuyên viên CSKH'),
(N'NV004', N'Trần Quốc Bảo',       N'2002-05-19', N'Nam', N'215 Điện Biên Phủ, Thanh Khê, Đà Nẵng',     N'0988456789', N'quocbao.sale@utemobile.vn', N'Nhân viên xử lý đơn');
GO

INSERT INTO TaiKhoan VALUES
(N'admin',    N'123456', N'NV001', N'Quản lý',   N'Hoạt động'),
(N'nguyenph', N'123456', N'NV001', N'Quản lý',   N'Hoạt động'),
(N'vuhc',     N'123456', N'NV002', N'Quản lý',   N'Hoạt động'),
(N'minhanh',  N'123456', N'NV003', N'Nhân viên', N'Hoạt động');
GO

INSERT INTO NhaCungCap VALUES
(N'NCC001', N'Apple Việt Nam TNHH',             N'Ngôi Nhà Đức, Quận 1, TP. Hồ Chí Minh', N'0283823456', N'supply@apple.vn',         N'Đang hợp tác'),
(N'NCC002', N'Samsung Electronics Việt Nam',    N'KCN Yên Phong, Bắc Ninh',               N'0222369888', N'b2b@samsung.vn',          N'Đang hợp tác'),
(N'NCC003', N'Digiworld Distribution (Xiaomi)', N'195 Nguyễn Thái Bình, Quận 1, TP.HCM',  N'0283929000', N'xiaomi@digiworld.com.vn', N'Đang hợp tác'),
(N'NCC004', N'OPPO Việt Nam Chính Hãng',        N'27 Nguyễn Lương Bằng, Quận 7, TP.HCM',  N'0285413555', N'partner@oppomobile.vn',   N'Đang hợp tác'),
(N'NCC005', N'FPT Synnex Distribution',         N'17 Duy Tân, Cầu Giấy, Hà Nội',          N'0247300666', N'mobile@synnexfpt.com',    N'Đang hợp tác');
GO

INSERT INTO KhachHang VALUES
(N'KH001', N'Nguyễn Văn Hùng',   N'32 Hàm Nghi, Thanh Khê, Đà Nẵng',       N'0905888111', N'hungnv.dn@gmail.com',      N'2026-08-12'),
(N'KH002', N'Trần Thị Thu Hà',   N'104 Nguyễn Văn Linh, Hải Châu, Đà Nẵng', N'0913777222', N'thuha.tran@gmail.com',     N'2026-09-05'),
(N'KH003', N'Lê Minh Tuấn',      N'19 Hoàng Diệu, Hải Châu, Đà Nẵng',      N'0935666333', N'minhtuan.le@gmail.com',    N'2026-10-18'),
(N'KH004', N'Phạm Thị Ngọc Mai', N'75 Phan Châu Trinh, Đà Nẵng',           N'0982555444', N'ngocmai.pham@gmail.com',   N'2026-11-02'),
(N'KH005', N'Đặng Quốc Khánh',   N'210 Tôn Đức Thắng, Liên Chiểu, Đà Nẵng', N'0979444555', N'quockhanh.dang@gmail.com', N'2026-11-20');
GO

INSERT INTO DienThoai VALUES
(N'DT001', N'iPhone 16 Pro Max 256GB',   N'DM01', N'Apple',   N'iOS 18',      N'Apple A18 Pro',      N'8GB',  N'256GB', N'4685 mAh', N'48MP Fusion + 48MP Ultra', N'6.9" Super Retina XDR', N'Titan Tự Nhiên', N'NCC001', 25, 142, 34990000, N'12 tháng', N'Đang bán', N'Có',    N'iphone16promax.png', N'Siêu phẩm flagship Apple khung Titan cấp 5, nút Camera Control và Apple Intelligence.'),
(N'DT002', N'iPhone 16 Plus 128GB',      N'DM01', N'Apple',   N'iOS 18',      N'Apple A18 Bionic',   N'8GB',  N'128GB', N'4674 mAh', N'48MP + 12MP Ultra Wide',  N'6.7" OLED Super Retina', N'Xanh Lưu Ly',    N'NCC001', 18,  86, 25990000, N'12 tháng', N'Đang bán', N'Có',    N'iphone16plus.png',   N'Màn hình lớn 6.7 inch, thời lượng pin vượt trội cùng hiệu năng chip A18 mạnh mẽ.'),
(N'DT003', N'Samsung Galaxy S24 Ultra',  N'DM02', N'Samsung', N'Android 14',  N'Snapdragon 8 Gen 3', N'12GB', N'256GB', N'5000 mAh', N'200MP + Zoom quang 5x',   N'6.8" Dynamic AMOLED 2X', N'Xám Titan',      N'NCC002', 20, 128, 29990000, N'12 tháng', N'Đang bán', N'Có',    N's24ultra.jpg',       N'Quyền năng Galaxy AI dịch thuật trực tiếp, bút S-Pen tích hợp và camera 200MP mắt thần bóng đêm.'),
(N'DT004', N'Samsung Galaxy Z Flip6 5G', N'DM02', N'Samsung', N'Android 14',  N'Snapdragon 8 Gen 3', N'12GB', N'256GB', N'4000 mAh', N'50MP FlexCam AI + 12MP',  N'6.7" Foldable AMOLED',   N'Xanh Mint',      N'NCC002', 12,  54, 26990000, N'12 tháng', N'Đang bán', N'Không', N'zflip6.png',         N'Điện thoại gập thời trang nhỏ gọn, màn hình phụ FlexWindow thông minh tích hợp AI.'),
(N'DT005', N'Xiaomi 14T Pro 5G 512GB',   N'DM03', N'Xiaomi',  N'HyperOS',     N'Dimensity 9300+',    N'12GB', N'512GB', N'5000 mAh', N'50MP Leica Summilux',     N'6.67" AMOLED 144Hz',     N'Đen Titan',      N'NCC003', 30, 115, 16990000, N'18 tháng', N'Đang bán', N'Có',    N'xiaomi14tpro.jpg',   N'Hệ thống ống kính quang học Leica danh tiếng, màn hình 144Hz siêu mượt và sạc nhanh 120W.'),
(N'DT006', N'OPPO Find X8 5G 512GB',     N'DM04', N'OPPO',    N'ColorOS 15',  N'Dimensity 9400',     N'16GB', N'512GB', N'5630 mAh', N'3 Camera 50MP Hasselblad', N'6.59" AMOLED 120Hz',    N'Xám Tinh Tú',    N'NCC004', 15,  73, 22990000, N'12 tháng', N'Đang bán', N'Có',    N'oppofindx8.jpg',     N'Vi xử lý 3nm Dimensity 9400 cực mạnh, pin Silicon-Carbon 5630mAh và camera Hasselblad.'),
(N'DT007', N'Vivo V40 5G ZEISS',         N'DM05', N'Vivo',    N'Funtouch 14', N'Snapdragon 7 Gen 3', N'12GB', N'256GB', N'5500 mAh', N'50MP Chân dung ZEISS',    N'6.78" AMOLED Cong 3D',   N'Bạc Cầu Vồng',   N'NCC005', 22,  49, 12990000, N'12 tháng', N'Đang bán', N'Không', N'vivov40.png',        N'Chuyên gia chân dung vòng sáng Aura hợp tác cùng ZEISS, thân máy siêu mỏng pin 5500mAh.'),
(N'DT008', N'iPhone 15 128GB VN/A',      N'DM01', N'Apple',   N'iOS 17',      N'Apple A16 Bionic',   N'6GB',  N'128GB', N'3349 mAh', N'48MP Main + 2x Telephoto', N'6.1" Dynamic Island',   N'Hồng Nhạt',      N'NCC001', 28, 164, 19490000, N'12 tháng', N'Đang bán', N'Có',    N'iphone15.png',       N'Thiết kế Dynamic Island hiện đại, cổng sạc USB-C tiện lợi và mặt lưng kính pha màu sang trọng.'),
(N'DT009', N'Samsung Galaxy A55 5G',     N'DM02', N'Samsung', N'Android 14',  N'Exynos 1480 8 nhân', N'8GB',  N'128GB', N'5000 mAh', N'50MP OIS chống rung',     N'6.6" Super AMOLED 120Hz', N'Tím Lilac',     N'NCC002', 35, 190,  9690000, N'12 tháng', N'Đang bán', N'Có',    N'galaxya55.jpeg',     N'Vua phân khúc tầm trung khung kim loại cao cấp, kháng nước IP67 và bảo mật Samsung Knox.'),
(N'DT010', N'Realme 13 Pro+ 5G',         N'DM05', N'Realme',  N'Realme UI 5', N'Snapdragon 7s Gen 2', N'12GB', N'256GB', N'5200 mAh', N'50MP Sony LYT-701 Periscope', N'6.7" OLED 120Hz',   N'Vàng Monet',     N'NCC005', 16,  38, 11490000, N'12 tháng', N'Đang bán', N'Không', N'realme13pro.png',    N'Cảm biến tiềm vọng Sony siêu zoom AI cùng ngôn ngữ thiết kế lấy cảm hứng từ danh họa Monet.');
GO

INSERT INTO DonHang VALUES
(N'DH001', N'KH001', N'Nguyễn Văn Hùng',   N'0905888111', N'32 Hàm Nghi, Thanh Khê, Đà Nẵng',       N'2026-12-10 09:30', N'Chuyển khoản QR Ngân hàng', 51980000, N'Hoàn thành',   N''),
(N'DH002', N'KH002', N'Trần Thị Thu Hà',   N'0913777222', N'104 Nguyễn Văn Linh, Hải Châu, Đà Nẵng', N'2026-12-12 14:15', N'Thanh toán khi nhận (COD)', 29990000, N'Đang giao',    N''),
(N'DH003', N'KH003', N'Lê Minh Tuấn',      N'0935666333', N'19 Hoàng Diệu, Hải Châu, Đà Nẵng',      N'2026-12-15 16:40', N'Chuyển khoản QR Ngân hàng', 42480000, N'Chờ xác nhận', N''),
(N'DH004', N'KH004', N'Phạm Thị Ngọc Mai', N'0982555444', N'75 Phan Châu Trinh, Đà Nẵng',           N'2026-12-16 10:20', N'Thanh toán khi nhận (COD)', 25990000, N'Đã hủy',       N'Khách đổi sang nâng cấp bản iPhone 16 Pro Max'),
(N'DH005', N'KH005', N'Đặng Quốc Khánh',   N'0979444555', N'210 Tôn Đức Thắng, Liên Chiểu, Đà Nẵng', N'2026-12-17 08:45', N'Trả góp 0% qua thẻ tín dụng', 44680000, N'Chờ xác nhận', N'');
GO

INSERT INTO ChiTietDonHang VALUES
(N'DH001', N'DT001', N'iPhone 16 Pro Max 256GB',  1, 34990000, 34990000),
(N'DH001', N'DT005', N'Xiaomi 14T Pro 5G 512GB',  1, 16990000, 16990000),
(N'DH002', N'DT003', N'Samsung Galaxy S24 Ultra', 1, 29990000, 29990000),
(N'DH003', N'DT006', N'OPPO Find X8 5G 512GB',    1, 22990000, 22990000),
(N'DH003', N'DT008', N'iPhone 15 128GB VN/A',     1, 19490000, 19490000),
(N'DH004', N'DT002', N'iPhone 16 Plus 128GB',     1, 25990000, 25990000),
(N'DH005', N'DT001', N'iPhone 16 Pro Max 256GB',  1, 34990000, 34990000),
(N'DH005', N'DT009', N'Samsung Galaxy A55 5G',    1,  9690000,  9690000);
GO

INSERT INTO PhieuNhap VALUES
(N'PN001', N'NCC001', N'NV001', N'2026-11-10', 465000000, N'Nhập lô iPhone 16 Series chính hãng VN/A'),
(N'PN002', N'NCC002', N'NV002', N'2026-11-15', 385000000, N'Nhập lô Samsung Galaxy S24 Ultra & A55 5G'),
(N'PN003', N'NCC003', N'NV001', N'2026-11-22', 210000000, N'Nhập lô Xiaomi 14T Pro 5G bản 512GB');
GO

INSERT INTO TinTuc VALUES
(N'TT001', N'Đánh giá chi tiết iPhone 16 Pro Max: Đỉnh cao Titan và Apple Intelligence', N'Đánh giá sản phẩm', N'Trải nghiệm thực tế hiệu năng chip A18 Pro, nút Camera Control và thời lượng pin kỷ lục trên iPhone 16 Pro Max.', N'iPhone 16 Pro Max mang đến màn hình 6.9 inch viền siêu mỏng, khả năng quay video 4K 120fps Dolby Vision chuyên nghiệp cùng hệ thống tản nhiệt mới giúp duy trì hiệu năng chơi game đỉnh cao.', N'Phạm Hữu Nguyên', N'2026-12-14 09:00', N'iphone16promax.png', 1580),
(N'TT002', N'So sánh Galaxy S24 Ultra và OPPO Find X8: Đâu là vua Android AI cuối năm 2026?', N'Tư vấn mua sắm', N'Đặt lên bàn cân hai siêu phẩm Android sở hữu trí tuệ nhân tạo và hệ thống camera zoom quang học ấn tượng nhất hiện nay.', N'Galaxy S24 Ultra nổi bật với bút S-Pen và khung Titan bền bỉ, trong khi OPPO Find X8 gây ấn tượng mạnh với chip Dimensity 9400 3nm cùng viên pin Silicon-Carbon 5630mAh.', N'Huỳnh Công Vũ', N'2026-12-15 14:30', N's24ultra.jpg', 1245),
(N'TT003', N'Top 4 điện thoại 5G dưới 17 triệu đáng mua nhất cho sinh viên công nghệ', N'Khuyến mãi & Tư vấn', N'Gợi ý các mẫu smartphone cấu hình cao, RAM 12GB, sạc siêu nhanh phục vụ học tập và giải trí mượt mà.', N'Xiaomi 14T Pro 5G, Vivo V40 5G, Realme 13 Pro+ và Galaxy A55 5G là 4 lựa chọn sáng giá nhất tại UTE Mobile với ưu đãi giảm thêm 500.000đ cho sinh viên ĐH Đà Nẵng.', N'Phạm Hữu Nguyên', N'2026-12-16 19:15', N'xiaomi14tpro.jpg', 980),
(N'TT004', N'Ứng dụng chuẩn XML & RSS Feed 2.0 trong thương mại điện tử hiện đại', N'Công nghệ XML', N'Cách UTE Mobile chuẩn hóa dữ liệu sản phẩm, đơn hàng và phát hành luồng tin RSS trực tuyến bằng XML/XSD/XSLT.', N'Nhờ kiến trúc XML kết hợp lược đồ XSD và bộ biến đổi XSLT, hệ thống đảm bảo tính toàn vẹn dữ liệu 100% và dễ dàng tích hợp đa nền tảng Web Service.', N'Huỳnh Công Vũ', N'2026-12-17 08:00', N'oppofindx8.jpg', 760);
GO

INSERT INTO ChamSocKH VALUES
(N'YC001', N'Nguyễn Văn Hùng', N'0905888111', N'hungnv.dn@gmail.com',    N'Tư vấn trả góp 0%',      N'Cho mình hỏi thủ tục trả góp iPhone 16 Pro Max qua thẻ tín dụng cần giấy tờ gì?', N'2026-12-15 10:12', N'Đã phản hồi', N'Chào anh Hùng, trả góp qua thẻ tín dụng tại UTE Mobile duyệt online 100% không cần chứng minh thu nhập ạ!'),
(N'YC002', N'Trần Thị Thu Hà', N'0913777222', N'thuha.tran@gmail.com',   N'Chính sách bảo hành',    N'Máy Samsung S24 Ultra mua online có được bảo hành chính hãng toàn quốc không shop?', N'2026-12-16 15:40', N'Đã phản hồi', N'Dạ máy mới nguyên seal chính hãng Samsung VN, kích hoạt bảo hành điện tử 12 tháng toàn quốc ạ!'),
(N'YC003', N'Võ Hoàng Long',   N'0905333666', N'hoanglong.vo@gmail.com', N'Hỗ trợ thu cũ đổi mới',  N'Mình có iPhone 13 muốn lên đời iPhone 16 Plus thì cửa hàng trợ giá bao nhiêu?', N'2026-12-17 11:05', N'Chờ xử lý',   N'');
GO

INSERT INTO LichSuChatbot VALUES
(N'CHAT001', N'Khách truy cập #101', N'Tư vấn điện thoại dưới 18 triệu chụp ảnh đẹp pin trâu', N'Dựa trên ngân sách dưới 18 triệu, AI gợi ý số 1 là Xiaomi 14T Pro 5G (16.990.000đ - ống kính Leica, RAM 12GB/512GB, pin 5000mAh sạc 120W) và Vivo V40 5G ZEISS (12.990.000đ - pin 5500mAh).', N'DT005, DT007', N'2026-12-17 09:20'),
(N'CHAT002', N'Khách truy cập #102', N'So sánh iPhone 16 Pro Max với Samsung S24 Ultra', N'iPhone 16 Pro Max (34.990.000đ) vượt trội về quay video 4K120fps và chip A18 Pro iOS 18; trong khi Galaxy S24 Ultra (29.990.000đ) lợi thế bút S-Pen, RAM 12GB, camera 200MP và tiết kiệm hơn 5 triệu đồng.', N'DT001, DT003', N'2026-12-17 10:45');
GO
