# Website Quản Lý và Bán Điện Thoại Di Động (XML & AI)

Đồ án học phần **Công nghệ XML** — Trường Đại học Sư phạm Kỹ thuật, Đại học Đà Nẵng.

## Sinh viên thực hiện
- **Phạm Hữu Nguyên** — `23115053122327` (TK)
- **Huỳnh Công Vũ** — `2415053122151`

## Chức năng chính
- **Bán hàng trực tuyến:** Danh mục theo hãng, lọc sản phẩm bán chạy / đang bán, xem cấu hình chi tiết, giỏ hàng, đặt mua và hủy đơn hàng trực tuyến (tự động cập nhật tồn kho XML).
- **Tìm kiếm & AI:** Hỗ trợ 3 chế độ tìm kiếm trên dữ liệu XML (*AI TF-IDF*, *Fuzzy Levenshtein chịu lỗi gõ sai*, *XPath 1.0*), Trợ lý AI tư vấn chọn máy và so sánh cấu hình.
- **Tin tức & Hỗ trợ:** Tin tức công nghệ kèm RSS 2.0 (`/rss.xml`), XML Web Service (`/webservice/products.xml`) và gửi yêu cầu chăm sóc khách hàng.
- **Quản trị dữ liệu XML:** CRUD sản phẩm/đơn hàng/tin tức, kiểm định 12 lược đồ XSD, xem 12 báo cáo XSLT trực tuyến và đồng bộ SQL Server ↔ XML.

## Cấu trúc dự án
- `WebApp/` — Mã nguồn ASP.NET Core 8.0, giao diện Web và bộ 12 tệp `.xml`, `.xsd`, `.xslt` trong `WebApp/Data/`.
- `Database/QLBanDienThoai.sql` — Kịch bản tạo CSDL SQL Server (12 bảng).

## Cách chạy nhanh
1. Chạy trực tiếp file `WebApp/ChayWebsite.bat` (hoặc `dotnet run --project WebApp/QLBanDienThoaiWeb.csproj --urls "http://localhost:5188"`).
2. Truy cập `http://localhost:5188`.
3. Tài khoản quản trị: `admin` / `123456`.
