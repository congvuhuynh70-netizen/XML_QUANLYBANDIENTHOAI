# ỨNG DỤNG XML TRONG QUẢN LÝ BÁN ĐIỆN THOẠI DI ĐỘNG

> **Đồ án môn học:** Công Nghệ XML  
> **Trường:** Trường Đại học Sư phạm Kỹ thuật - Đại học Đà Nẵng (UTE - UDN)  
> **Giảng viên hướng dẫn:** ThS. Đỗ Ngọc Sơn  

## Thông tin nhóm sinh viên thực hiện

| STT | Họ và tên sinh viên | Mã số sinh viên | Vai trò |
|:---:|---------------------|-----------------|---------|
| 1 | **Phạm Hữu Nguyên** | `23115053122327` | Thành viên (TK) |
| 2 | **Huỳnh Công Vũ** | `2415053122151` | Thành viên |

---

## Trọn bộ hồ sơ nộp bài (Gộp chung 1 Link duy nhất)

Toàn bộ 4 thành phần nộp bài theo đúng quy định đã được đóng gói sẵn trong thư mục [`BaiNop_TronBo/`](./BaiNop_TronBo) và tại trang [**GitHub Releases (v1.0)**](https://github.com/congvuhuynh70-netizen/XML_QUANLYBANDIENTHOAI/releases/tag/v1.0):

1. **Source Code nén RAR (`source code.rar`):** [`BaiNop_TronBo/source_code.rar`](./BaiNop_TronBo/source_code.rar)
2. **File Cơ sở dữ liệu SQL Server (`file csdl`):** [`BaiNop_TronBo/QLBanDienThoai.sql`](./BaiNop_TronBo/QLBanDienThoai.sql)
3. **Video Demo phần mềm (`video demo`):** [`BaiNop_TronBo/Video_Demo_QLBanDienThoai.mp4`](./BaiNop_TronBo/Video_Demo_QLBanDienThoai.mp4)
4. **Báo cáo Word chuẩn mẫu ĐH SPKT (`báo cáo word`):** [`BaiNop_TronBo/BaoCao_UngDungXML_QuanLyBanDienThoaiDiDong.docx`](./BaiNop_TronBo/BaoCao_UngDungXML_QuanLyBanDienThoaiDiDong.docx)

---

## Đáp ứng đầy đủ các tiêu chí kỹ thuật môn Công Nghệ XML

- **Cơ sở dữ liệu SQL Server (`QLBanDienThoai`):** Thiết kế chuẩn hóa 6 bảng (`NhanVien`, `TaiKhoan`, `KhachHang`, `DienThoai`, `HoaDon`, `ChiTietHoaDon`) có đầy đủ khóa chính (PK), khóa ngoại (FK) và dữ liệu mẫu thực tế.
- **Lược đồ XML Schema (`XSD`):** Gồm 6 tệp `.xsd` (`DienThoai.xsd`, `NhanVien.xsd`, `KhachHang.xsd`, `TaiKhoan.xsd`, `HoaDon.xsd`, `ChiTietHoaDon.xsd`) kiểm định chặt chẽ cấu trúc, kiểu dữ liệu (`xs:string`, `xs:int`, `xs:long`) và ràng buộc khóa duy nhất (`xs:unique`).
- **Tập tin dữ liệu `XML`:** Gồm 6 tệp `.xml` mã hóa chuẩn UTF-8 hỗ trợ đầy đủ tiếng Việt.
- **Biến đổi báo cáo `XSLT` hiển thị Trình duyệt Web:** Gồm 6 tệp `.xslt` sử dụng `XslCompiledTransform` nhận tham số lọc động (`<xsl:param name="Data"/>`) để kết xuất trang báo cáo HTML thẩm mỹ mở trực tiếp trên trình duyệt Web.
- **Nghiệp vụ trên Windows Forms (`C# .NET Framework 4.8`):**
  - Đăng nhập & phân quyền người dùng (`Quản lý` / `Nhân viên`) từ `TaiKhoan.xml`.
  - Bảng điều khiển trung tâm (Dashboard) tổng hợp thời gian thực số dòng máy, tổng tồn kho, khách hàng và doanh thu từ XML.
  - Thêm, Sửa, Xóa trực tiếp trên cây DOM XML (`XmlDocument`, `XmlDocumentFragment`).
  - Tìm kiếm đa điều kiện bằng biểu thức truy vấn `XPath`.
  - Đồng bộ hai chiều: Xuất `SQL Server -> XML` và Cập nhật ngược `XML -> SQL Server` qua `SqlTransaction`.
  - Kiểm tra tính hợp lệ (`Validation`) của toàn bộ 6 tệp XML với lược đồ XSD tương ứng.

---

## Cấu trúc thư mục dự án

```text
XML_QUANLYBANDIENTHOAI/
├── BaiNop_TronBo/                                      # Thư mục gộp đủ 4 file nộp bài chuẩn
│   ├── source_code.rar                                 # 1. Source code nén RAR
│   ├── QLBanDienThoai.sql                              # 2. File kịch bản CSDL SQL Server
│   ├── Video_Demo_QLBanDienThoai.mp4                   # 3. Video demo hoạt động phần mềm
│   └── BaoCao_UngDungXML_QuanLyBanDienThoaiDiDong.docx # 4. Báo cáo Word hoàn chỉnh
├── Database/
│   └── QLBanDienThoai.sql
├── BaoCao/
│   └── BaoCao_UngDungXML_QuanLyBanDienThoaiDiDong.docx
├── VideoDemo/
│   └── Video_Demo_QLBanDienThoai.mp4
└── SourceCode/
    ├── QLBanDienThoai.sln
    └── QLBanDienThoai/
        ├── TaoXML.cs                                   # Lớp hạt nhân xử lý XML, XSD, XPath, XSLT, SQL
        ├── frmDangNhap.cs                              # Form Đăng nhập hệ thống
        ├── frmMain.cs                                  # Form Trang chủ & Điều hướng
        ├── frmDienThoai.cs                             # Form Quản lý Điện thoại di động
        ├── frmHoaDon.cs                                # Form Quản lý Hóa đơn & Chi tiết bán hàng
        ├── frmKhachHang.cs                             # Form Quản lý Khách hàng
        ├── frmNhanVien.cs                              # Form Quản lý Nhân viên
        ├── frmTaiKhoan.cs                              # Form Quản lý Tài khoản & Phân quyền
        ├── frmTimKiemXSLT.cs                           # Form Tìm kiếm & Hiển thị báo cáo Web bằng XSLT
        ├── frmDongBoCSDL.cs                            # Form Đồng bộ SQL <-> XML & Kiểm định XSD
        └── Data/                                       # Bộ 6 file .xml, 6 file .xsd và 6 file .xslt
```

---

## Hướng dẫn cài đặt và chạy chương trình

1. **Chạy ngay trực tiếp trên dữ liệu XML (không bắt buộc cài SQL Server):**
   - Mở `SourceCode/QLBanDienThoai.sln` bằng **Visual Studio 2019 / 2022** (hoặc chạy `dotnet build` -> mở `QLBanDienThoai.exe`).
   - Đăng nhập với tài khoản Quản lý:
     - **Tên đăng nhập:** `admin` (hoặc `nguyenph`, `vuhc`)
     - **Mật khẩu:** `123456`
2. **Kết nối đồng bộ với SQL Server (tùy chọn):**
   - Mở **SQL Server Management Studio (SSMS)** hoặc `sqlcmd`, chạy file `Database/QLBanDienThoai.sql` để tạo CSDL `QLBanDienThoai`.
   - Trong phần mềm, vào mục **Đồng Bộ SQL & XSD**, nhập chuỗi kết nối SQL Server của máy và nhấn **Xuất SQL Server -> XML** hoặc **Cập nhật XML -> SQL Server**.
