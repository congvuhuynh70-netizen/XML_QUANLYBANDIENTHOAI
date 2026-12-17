using System.Text;
using System.Text.Json;
using System.Xml;
using QLBanDienThoaiWeb.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<XmlDataService>();
builder.Services.AddSingleton<AiAndSearchService>();

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

// ==================== 1. STOREFRONT & SEARCH ALGORITHMS API ====================

app.MapGet("/api/init", (XmlDataService xml) =>
{
    var categories = xml.LoadRecords("DanhMuc.xml", "DanhMuc");
    var phones = xml.LoadRecords("DienThoai.xml", "DienThoai");
    var news = xml.LoadRecords("TinTuc.xml", "TinTuc");
    var orders = xml.LoadRecords("DonHang.xml", "DonHang");
    var details = xml.LoadRecords("ChiTietDonHang.xml", "ChiTietDonHang");
    var cskh = xml.LoadRecords("ChamSocKH.xml", "ChamSocKH");
    var chats = xml.LoadRecords("LichSuChatbot.xml", "LichSuChatbot");
    var suppliers = xml.LoadRecords("NhaCungCap.xml", "NhaCungCap");
    var imports = xml.LoadRecords("PhieuNhap.xml", "PhieuNhap");
    var staff = xml.LoadRecords("NhanVien.xml", "NhanVien");
    var customers = xml.LoadRecords("KhachHang.xml", "KhachHang");
    var accounts = xml.LoadRecords("TaiKhoan.xml", "TaiKhoan");

    return Results.Ok(new
    {
        categories,
        phones,
        news,
        orders,
        orderDetails = details,
        cskh,
        chats,
        suppliers,
        imports,
        staff,
        customers,
        accounts
    });
});

app.MapGet("/api/search", (string q, string algo, string brand, string mode, long? maxPrice, AiAndSearchService search) =>
{
    return Results.Ok(search.SearchProducts(q ?? "", algo ?? "hybrid_ai", brand ?? "", mode ?? "all", maxPrice ?? 0));
});

// ==================== 2. AI CHATBOT ADVISOR API ====================

app.MapPost("/api/chatbot", async (HttpRequest req, AiAndSearchService ai) =>
{
    using var doc = await JsonDocument.ParseAsync(req.Body);
    string msg = doc.RootElement.TryGetProperty("message", out var m) ? m.GetString() : "";
    string user = doc.RootElement.TryGetProperty("customer", out var c) ? c.GetString() : "Khách trực tuyến";
    if (string.IsNullOrWhiteSpace(msg))
        return Results.BadRequest(new { error = "Vui lòng nhập nội dung câu hỏi" });

    return Results.Ok(ai.AskAiChatbot(msg, user));
});

// ==================== 3. ONLINE ORDER PLACEMENT & CANCELLATION ====================

app.MapPost("/api/orders", async (HttpRequest req, XmlDataService xml) =>
{
    using var doc = await JsonDocument.ParseAsync(req.Body);
    var root = doc.RootElement;
    string tenKhach = root.GetProperty("tenKhach").GetString()?.Trim() ?? "";
    string sdt = root.GetProperty("sdt").GetString()?.Trim() ?? "";
    string diaChi = root.GetProperty("diaChi").GetString()?.Trim() ?? "";
    string phuongThuc = root.TryGetProperty("phuongThuc", out var pt) ? pt.GetString() : "Thanh toán khi nhận (COD)";

    if (string.IsNullOrEmpty(tenKhach) || string.IsNullOrEmpty(sdt) || string.IsNullOrEmpty(diaChi))
        return Results.BadRequest(new { error = "Vui lòng điền đầy đủ Họ tên, Số điện thoại và Địa chỉ nhận hàng!" });

    var items = root.GetProperty("items");
    if (items.GetArrayLength() == 0)
        return Results.BadRequest(new { error = "Giỏ hàng đang trống!" });

    // Ensure customer exists or create in KhachHang.xml
    var customers = xml.LoadRecords("KhachHang.xml", "KhachHang");
    var existKh = customers.FirstOrDefault(k => k.GetValueOrDefault("SDT") == sdt);
    string maKH;
    if (existKh != null)
    {
        maKH = existKh["MaKH"];
    }
    else
    {
        maKH = xml.NextId("KH", "KhachHang.xml", "KhachHang", "MaKH");
        xml.AppendElement("KhachHang.xml", "KhachHang", new Dictionary<string, string>
        {
            ["MaKH"] = maKH,
            ["TenKH"] = tenKhach,
            ["DiaChi"] = diaChi,
            ["SDT"] = sdt,
            ["Email"] = $"{sdt}@khachhang.vn",
            ["NgayThamGia"] = DateTime.Now.ToString("yyyy-MM-dd")
        });
    }

    string maDH = xml.NextId("DH", "DonHang.xml", "DonHang", "MaDH");
    long tongTien = 0;
    var phones = xml.LoadRecords("DienThoai.xml", "DienThoai");

    foreach (var item in items.EnumerateArray())
    {
        string maDT = item.GetProperty("maDT").GetString() ?? "";
        int sl = item.GetProperty("qty").GetInt32();
        var phone = phones.FirstOrDefault(p => p.GetValueOrDefault("MaDT") == maDT);
        if (phone == null || sl <= 0) continue;

        long.TryParse(phone.GetValueOrDefault("DonGia"), out long gia);
        int.TryParse(phone.GetValueOrDefault("SoLuong"), out int ton);
        int.TryParse(phone.GetValueOrDefault("DaBan"), out int daBan);

        long thanhTien = gia * sl;
        tongTien += thanhTien;

        xml.AppendElement("ChiTietDonHang.xml", "ChiTietDonHang", new Dictionary<string, string>
        {
            ["MaDH"] = maDH,
            ["MaDT"] = maDT,
            ["TenDT"] = phone.GetValueOrDefault("TenDT"),
            ["SoLuongMua"] = sl.ToString(),
            ["DonGiaBan"] = gia.ToString(),
            ["ThanhTien"] = thanhTien.ToString()
        });

        // Deduct stock & increase sold count in DienThoai.xml
        xml.PatchElement("DienThoai.xml", "DienThoai", "MaDT", maDT, new Dictionary<string, string>
        {
            ["SoLuong"] = Math.Max(0, ton - sl).ToString(),
            ["DaBan"] = (daBan + sl).ToString()
        });
    }

    xml.AppendElement("DonHang.xml", "DonHang", new Dictionary<string, string>
    {
        ["MaDH"] = maDH,
        ["MaKH"] = maKH,
        ["TenKhach"] = tenKhach,
        ["SDTGiaoHang"] = sdt,
        ["DiaChiGiao"] = diaChi,
        ["NgayDat"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
        ["PhuongThuc"] = phuongThuc,
        ["TongTien"] = tongTien.ToString(),
        ["TrangThai"] = "Chờ xác nhận",
        ["LyDoHuy"] = ""
    });

    return Results.Ok(new { success = true, maDH, tongTien, message = $"Đặt hàng trực tuyến thành công! Mã đơn hàng của bạn là {maDH}." });
});

app.MapPost("/api/orders/{maDH}/cancel", async (string maDH, HttpRequest req, XmlDataService xml) =>
{
    using var doc = await JsonDocument.ParseAsync(req.Body);
    string lyDo = doc.RootElement.TryGetProperty("lyDo", out var l) ? l.GetString() : "Khách yêu cầu hủy trực tuyến";

    var orders = xml.LoadRecords("DonHang.xml", "DonHang");
    var ord = orders.FirstOrDefault(o => string.Equals(o.GetValueOrDefault("MaDH"), maDH, StringComparison.OrdinalIgnoreCase));
    if (ord == null) return Results.NotFound(new { error = "Không tìm thấy mã đơn hàng!" });

    string tt = ord.GetValueOrDefault("TrangThai");
    if (tt == "Đã hủy") return Results.BadRequest(new { error = "Đơn hàng này đã được hủy trước đó!" });
    if (tt == "Hoàn thành") return Results.BadRequest(new { error = "Đơn hàng đã giao hoàn tất, không thể hủy trực tuyến!" });

    // Restore stock to DienThoai.xml
    var details = xml.LoadRecords("ChiTietDonHang.xml", "ChiTietDonHang")
        .Where(d => string.Equals(d.GetValueOrDefault("MaDH"), maDH, StringComparison.OrdinalIgnoreCase));
    var phones = xml.LoadRecords("DienThoai.xml", "DienThoai");

    foreach (var d in details)
    {
        string maDT = d.GetValueOrDefault("MaDT");
        int.TryParse(d.GetValueOrDefault("SoLuongMua"), out int slMua);
        var ph = phones.FirstOrDefault(p => p.GetValueOrDefault("MaDT") == maDT);
        if (ph != null && slMua > 0)
        {
            int.TryParse(ph.GetValueOrDefault("SoLuong"), out int ton);
            xml.PatchElement("DienThoai.xml", "DienThoai", "MaDT", maDT, new Dictionary<string, string>
            {
                ["SoLuong"] = (ton + slMua).ToString()
            });
        }
    }

    xml.PatchElement("DonHang.xml", "DonHang", "MaDH", maDH, new Dictionary<string, string>
    {
        ["TrangThai"] = "Đã hủy",
        ["LyDoHuy"] = string.IsNullOrWhiteSpace(lyDo) ? "Khách hủy đơn trực tuyến" : lyDo
    });

    return Results.Ok(new { success = true, message = $"Đã hủy đơn hàng {maDH} và hoàn lại số lượng tồn kho vào DienThoai.xml!" });
});

app.MapPost("/api/orders/{maDH}/status", async (string maDH, HttpRequest req, XmlDataService xml) =>
{
    using var doc = await JsonDocument.ParseAsync(req.Body);
    string status = doc.RootElement.GetProperty("trangThai").GetString() ?? "Đang giao";
    xml.PatchElement("DonHang.xml", "DonHang", "MaDH", maDH, new Dictionary<string, string>
    {
        ["TrangThai"] = status
    });
    return Results.Ok(new { success = true });
});

// ==================== 4. CUSTOMER CARE (CSKH) & NEWS MANAGEMENT ====================

app.MapPost("/api/cskh", async (HttpRequest req, XmlDataService xml) =>
{
    using var doc = await JsonDocument.ParseAsync(req.Body);
    var r = doc.RootElement;
    string maYC = xml.NextId("YC", "ChamSocKH.xml", "ChamSocKH", "MaYC");
    xml.AppendElement("ChamSocKH.xml", "ChamSocKH", new Dictionary<string, string>
    {
        ["MaYC"] = maYC,
        ["HoTenKH"] = r.GetProperty("hoTen").GetString() ?? "",
        ["SDT"] = r.GetProperty("sdt").GetString() ?? "",
        ["Email"] = r.TryGetProperty("email", out var em) ? em.GetString() : "",
        ["ChuDe"] = r.GetProperty("chuDe").GetString() ?? "Tư vấn mua hàng",
        ["NoiDung"] = r.GetProperty("noiDung").GetString() ?? "",
        ["NgayGui"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
        ["TrangThai"] = "Chờ xử lý",
        ["PhanHoi"] = ""
    });
    return Results.Ok(new { success = true, maYC, message = $"Đã gửi yêu cầu hỗ trợ {maYC}! Bộ phận CSKH UTE Mobile sẽ phản hồi sớm nhất." });
});

app.MapPost("/api/cskh/{maYC}/reply", async (string maYC, HttpRequest req, XmlDataService xml) =>
{
    using var doc = await JsonDocument.ParseAsync(req.Body);
    string phanHoi = doc.RootElement.GetProperty("phanHoi").GetString() ?? "";
    xml.PatchElement("ChamSocKH.xml", "ChamSocKH", "MaYC", maYC, new Dictionary<string, string>
    {
        ["TrangThai"] = "Đã phản hồi",
        ["PhanHoi"] = phanHoi
    });
    return Results.Ok(new { success = true });
});

// ==================== 5. ADMIN LOGIN & GENERIC XML CRUD ====================

app.MapPost("/api/login", async (HttpRequest req, XmlDataService xml) =>
{
    using var doc = await JsonDocument.ParseAsync(req.Body);
    string u = doc.RootElement.GetProperty("username").GetString()?.Trim() ?? "";
    string p = doc.RootElement.GetProperty("password").GetString()?.Trim() ?? "";

    var accs = xml.LoadRecords("TaiKhoan.xml", "TaiKhoan");
    var acc = accs.FirstOrDefault(a => string.Equals(a.GetValueOrDefault("TenDangNhap"), u, StringComparison.OrdinalIgnoreCase)
                                    && a.GetValueOrDefault("MatKhau") == p);
    if (acc == null)
        return Results.Unauthorized();

    var staff = xml.LoadRecords("NhanVien.xml", "NhanVien")
        .FirstOrDefault(s => s.GetValueOrDefault("MaNV") == acc.GetValueOrDefault("MaNV"));

    return Results.Ok(new
    {
        username = acc.GetValueOrDefault("TenDangNhap"),
        maNV = acc.GetValueOrDefault("MaNV"),
        hoTen = staff?.GetValueOrDefault("HoTen") ?? u,
        quyen = acc.GetValueOrDefault("Quyen")
    });
});

app.MapPost("/api/admin/phones", async (HttpRequest req, XmlDataService xml) =>
{
    var fields = await JsonSerializer.DeserializeAsync<Dictionary<string, string>>(req.Body);
    if (fields == null) return Results.BadRequest();

    string maDT = fields.GetValueOrDefault("MaDT")?.Trim();
    if (string.IsNullOrEmpty(maDT))
    {
        maDT = xml.NextId("DT", "DienThoai.xml", "DienThoai", "MaDT");
        fields["MaDT"] = maDT;
    }

    var ordered = new Dictionary<string, string>
    {
        ["MaDT"] = maDT,
        ["TenDT"] = fields.GetValueOrDefault("TenDT", ""),
        ["MaDM"] = fields.GetValueOrDefault("MaDM", "DM01"),
        ["HangSX"] = fields.GetValueOrDefault("HangSX", "Apple"),
        ["HeDieuHanh"] = fields.GetValueOrDefault("HeDieuHanh", "iOS 18"),
        ["ChipXuLy"] = fields.GetValueOrDefault("ChipXuLy", "Apple A18 Pro"),
        ["RAM"] = fields.GetValueOrDefault("RAM", "8GB"),
        ["BoNho"] = fields.GetValueOrDefault("BoNho", "256GB"),
        ["Pin"] = fields.GetValueOrDefault("Pin", "5000 mAh"),
        ["Camera"] = fields.GetValueOrDefault("Camera", "50MP AI"),
        ["ManHinh"] = fields.GetValueOrDefault("ManHinh", "6.7\" OLED 120Hz"),
        ["MauSac"] = fields.GetValueOrDefault("MauSac", "Đen Titan"),
        ["MaNCC"] = fields.GetValueOrDefault("MaNCC", "NCC001"),
        ["SoLuong"] = fields.GetValueOrDefault("SoLuong", "15"),
        ["DaBan"] = fields.GetValueOrDefault("DaBan", "0"),
        ["DonGia"] = fields.GetValueOrDefault("DonGia", "19990000"),
        ["BaoHanh"] = fields.GetValueOrDefault("BaoHanh", "12 tháng"),
        ["TrangThai"] = fields.GetValueOrDefault("TrangThai", "Đang bán"),
        ["BanChay"] = fields.GetValueOrDefault("BanChay", "Có"),
        ["HinhAnh"] = fields.GetValueOrDefault("HinhAnh", "iphone16promax.png"),
        ["MoTa"] = fields.GetValueOrDefault("MoTa", "Sản phẩm chính hãng bảo hành toàn quốc.")
    };

    var existing = xml.LoadRecords("DienThoai.xml", "DienThoai").Any(x => x.GetValueOrDefault("MaDT") == maDT);
    if (existing)
        xml.UpdateElement("DienThoai.xml", "DienThoai", "MaDT", maDT, ordered);
    else
        xml.AppendElement("DienThoai.xml", "DienThoai", ordered);

    return Results.Ok(new { success = true, maDT });
});

app.MapDelete("/api/admin/phones/{maDT}", (string maDT, XmlDataService xml) =>
{
    xml.DeleteElements("DienThoai.xml", "DienThoai", "MaDT", maDT);
    return Results.Ok(new { success = true });
});

app.MapPost("/api/admin/news", async (HttpRequest req, XmlDataService xml) =>
{
    var f = await JsonSerializer.DeserializeAsync<Dictionary<string, string>>(req.Body);
    string maTin = string.IsNullOrWhiteSpace(f?.GetValueOrDefault("MaTin"))
        ? xml.NextId("TT", "TinTuc.xml", "TinTuc", "MaTin")
        : f["MaTin"].Trim();

    var ordered = new Dictionary<string, string>
    {
        ["MaTin"] = maTin,
        ["TieuDe"] = f.GetValueOrDefault("TieuDe", ""),
        ["DanhMuc"] = f.GetValueOrDefault("DanhMuc", "Công nghệ XML"),
        ["TomTat"] = f.GetValueOrDefault("TomTat", ""),
        ["NoiDung"] = f.GetValueOrDefault("NoiDung", ""),
        ["TacGia"] = f.GetValueOrDefault("TacGia", "Phạm Hữu Nguyên"),
        ["NgayDang"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
        ["HinhAnh"] = f.GetValueOrDefault("HinhAnh", "iphone16promax.png"),
        ["LuotXem"] = f.GetValueOrDefault("LuotXem", "120")
    };

    if (xml.LoadRecords("TinTuc.xml", "TinTuc").Any(x => x.GetValueOrDefault("MaTin") == maTin))
        xml.UpdateElement("TinTuc.xml", "TinTuc", "MaTin", maTin, ordered);
    else
        xml.AppendElement("TinTuc.xml", "TinTuc", ordered);

    return Results.Ok(new { success = true, maTin });
});

app.MapDelete("/api/admin/news/{maTin}", (string maTin, XmlDataService xml) =>
{
    xml.DeleteElements("TinTuc.xml", "TinTuc", "MaTin", maTin);
    return Results.Ok(new { success = true });
});

// ==================== 6. XML / XSD / XSLT / RSS 2.0 / WEB SERVICE ENDPOINTS ====================

app.MapGet("/api/xml/validate-all", (XmlDataService xml) => Results.Ok(xml.ValidateAll12Schemas()));

app.MapPost("/api/xml/sync-sql", (XmlDataService xml) =>
{
    var (ok, msg, sqlPreview) = xml.SyncXmlToSqlServer();
    return Results.Ok(new { executedOnLocalDb = ok, message = msg, sqlPreview });
});

app.MapGet("/xslt/{name}", (string name, string filter, XmlDataService xml) =>
{
    string html = xml.TransformXsltToHtml(name, filter ?? "");
    return Results.Content(html, "text/html; charset=utf-8");
});

app.MapGet("/api/xml/raw/{name}", (string name, XmlDataService xml) =>
{
    string p = xml.ResolvePath($"{name}.xml");
    if (!File.Exists(p)) return Results.NotFound();
    return Results.Content(File.ReadAllText(p, Encoding.UTF8), "application/xml; charset=utf-8");
});

app.MapGet("/rss.xml", (HttpRequest req, XmlDataService xml) =>
{
    string baseUrl = $"{req.Scheme}://{req.Host}";
    return Results.Content(xml.GenerateRssFeedXml(baseUrl), "application/rss+xml; charset=utf-8");
});

// RESTful XML Web Service Endpoint (mô tả ứng dụng Web Service trả về chuẩn XML)
app.MapGet("/webservice/products.xml", (string brand, XmlDataService xml) =>
{
    string xp = string.IsNullOrWhiteSpace(brand)
        ? "/NewDataSet/DienThoai"
        : $"/NewDataSet/DienThoai[HangSX='{XmlDataService.Esc(brand)}']";
    var items = xml.QueryXPath("DienThoai.xml", xp);

    var sb = new StringBuilder();
    using (var xw = XmlWriter.Create(sb, new XmlWriterSettings { Indent = true, Encoding = Encoding.UTF8 }))
    {
        xw.WriteStartDocument();
        xw.WriteStartElement("UTEMobileWebService");
        xw.WriteAttributeString("provider", "Pham Huu Nguyen (23115053122327) - Huynh Cong Vu (2415053122151)");
        xw.WriteAttributeString("count", items.Count.ToString());
        foreach (var it in items)
        {
            xw.WriteStartElement("DienThoai");
            foreach (var kv in it) xw.WriteElementString(kv.Key, kv.Value);
            xw.WriteEndElement();
        }
        xw.WriteEndElement();
        xw.WriteEndDocument();
    }
    return Results.Content(sb.ToString(), "application/xml; charset=utf-8");
});

app.Run();
