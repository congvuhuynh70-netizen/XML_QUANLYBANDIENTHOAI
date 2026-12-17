# Ứng dụng XML & AI trong Website Quản Lý và Bán Điện Thoại Di Động Trực Tuyến

Đồ án cuối kỳ học phần **Công nghệ XML** — Trường Đại học Sư phạm Kỹ thuật, Đại học Đà Nẵng (UTE - UDN).

## 👥 Sinh viên thực hiện
| STT | Họ và tên | Mã số sinh viên | Vai trò |
| :---: | :--- | :---: | :---: |
| 1 | **Phạm Hữu Nguyên** | `23115053122327` | Trưởng nhóm (TK) |
| 2 | **Huỳnh Công Vũ** | `2415053122151` | Thành viên |

---

## 🌟 Kiến trúc Công nghệ & Tính năng nổi bật (Web + XML + AI)

Hệ thống được xây dựng trên nền tảng **ASP.NET Core 8.0 Web API + HTML5/CSS3/JavaScript** kết hợp lưu trữ **100% bằng hệ thống 12 tệp dữ liệu chuẩn XML** (có đồng bộ 2 chiều với **SQL Server 12 bảng**):

1. **Quản lý Danh mục & Sản phẩm chuyên sâu (`DanhMuc.xml`, `DienThoai.xml`)**:
   - Phân loại theo hãng sản xuất, lọc trực tiếp **Sản phẩm bán chạy nhất** (`DaBan >= 25`) và **Sản phẩm đang bán** (`TrangThai = 'Đang bán'`), xem chi tiết thông số kỹ thuật (Chip, RAM, ROM, Pin, Camera) kèm hình ảnh thực tế.
   - Đề xuất sản phẩm tương tự thông minh bằng AI Content-Based Recommendation.
2. **3 Thuật toán Tìm kiếm Sản phẩm trên Website (`AiAndSearchService.cs`)**:
   - **XPath 1.0 DOM Search**: Truy vấn chính xác trên cây `XmlDocument` với `translate()` không phân biệt hoa thường.
   - **Fuzzy Levenshtein Edit-Distance**: Thuật toán quy hoạch động chịu lỗi chính tả tiếng Việt / gõ sai tên máy (ví dụ gõ `"ipone 16"` vẫn khớp `90%` với *iPhone 16 Pro Max*).
   - **AI TF-IDF Weighted Semantic Ranking**: Phân tích ngữ nghĩa nhu cầu tự nhiên (ví dụ `"điện thoại chụp ảnh zoom xa pin trâu dưới 25 triệu"`) để xếp hạng độ phù hợp.
3. **Trợ lý AI Chatbot Tư vấn Khách hàng (`LichSuChatbot.xml`)**:
   - Nhận diện ý định (Intent Detection: tư vấn theo ngân sách, hiệu năng gaming, camera, pin, tra cứu đơn hàng, chính sách bảo hành), gợi ý thẻ điện thoại trực quan và tự động ghi nhật ký hội thoại vào `LichSuChatbot.xml`.
4. **AI So sánh & Chấm điểm Điện thoại Đa tiêu chí**:
   - Tự động chuẩn hóa điểm số Hiệu năng / Pin / Dung lượng / Sức hút thị trường / Giá trị trên tầm giá và đưa ra nhận định AI chọn máy tối ưu.
5. **Giỏ hàng, Đặt mua & Hủy đơn hàng trực tuyến (`DonHang.xml`, `ChiTietDonHang.xml`, `KhachHang.xml`)**:
   - Đặt hàng online tự động trừ `SoLuongTon` và cộng `DaBan` ngay trên `DienThoai.xml`.
   - Tra cứu đơn hàng theo SĐT/Mã đơn và **Hủy đơn hàng trực tuyến** tự động hoàn trả tồn kho XML tức thì.
6. **Quản lý Tin tức Công nghệ, RSS 2.0 Feed & XML Web Service (`TinTuc.xml`)**:
   - Xuất bản chuẩn **RSS 2.0 XML** tại `/rss.xml` và **XML Web Service API** tại `/webservice/products.xml`.
7. **Chăm sóc Khách hàng trực tuyến (`ChamSocKH.xml`)**:
   - Tiếp nhận yêu cầu bảo hành / kỹ thuật / khiếu nại và phản hồi trực tiếp từ trang Quản trị.
8. **Quản trị Hệ thống XML toàn diện (`admin` / `123456`)**:
   - CRUD trực tuyến trên `XmlDocument`, kiểm định **12/12 lược đồ XSD (`XmlSchemaSet`)**, kết xuất trực tiếp **12 báo cáo XSLT (`XslCompiledTransform`)** ngay trên trình duyệt, và đồng bộ 2 chiều **XML ↔ SQL Server**.

---

## 📂 Cấu trúc thư mục dự án

```text
XML_QUANLYBANDIENTHOAI/
├── WebApp/                                   # Mã nguồn Website ASP.NET Core 8.0 + XML + AI
│   ├── ChayWebsite.bat                       # Click đúp khởi chạy nhanh Web Server tại http://localhost:5188
│   ├── QLBanDienThoaiWeb.sln                 # Solution Visual Studio 2022
│   ├── Program.cs                            # REST Endpoints + RSS 2.0 (/rss.xml) + XML Web Service + XSLT
│   ├── Services/
│   │   ├── XmlDataService.cs                 # Xử lý DOM XML, XPath, XSD Validation, XSLT & SQL Sync 12 bảng
│   │   └── AiAndSearchService.cs             # 3 Thuật toán tìm kiếm + AI Chatbot + AI So sánh chấm điểm
│   ├── Data/                                 # 12 tệp .xml + 12 lược đồ .xsd + 12 báo cáo XSLT*.xslt
│   └── wwwroot/                              # Giao diện Web (index.html, css/site.css, js/app.js, images/phones/)
├── Database/
│   └── QLBanDienThoai.sql                    # Kịch bản tạo CSDL SQL Server 12 bảng + dữ liệu mẫu
├── BaoCao/
│   └── BaoCao_UngDungXML_QuanLyBanDienThoaiDiDong.docx
├── VideoDemo/
│   └── Video_Demo_QLBanDienThoai.mp4         # Video Demo Full HD giới thiệu toàn bộ chức năng Website
└── BaiNop_GoogleDrive/                       # Trọn bộ 6 file chuẩn nộp bài cuối kỳ
```

---

## 🚀 Hướng dẫn khởi chạy nhanh

1. **Chạy trực tiếp**: Nhấn đúp vào `WebApp\ChayWebsite.bat` (hoặc chạy `dotnet run --project WebApp/QLBanDienThoaiWeb.csproj --urls "http://localhost:5188"`).
2. Mở trình duyệt tại: `http://localhost:5188`
3. Tài khoản Quản trị Admin:
   - **Username**: `admin` (hoặc `nguyenph`, `vuhc`)
   - **Password**: `123456`
