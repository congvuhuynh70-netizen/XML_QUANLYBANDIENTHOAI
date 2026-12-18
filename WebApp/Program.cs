using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Xml;
using QLBanDienThoaiWeb.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<XmlDataService>();
builder.Services.AddSingleton<AiAndSearchService>();

var adminSessions = new ConcurrentDictionary<string, string>(StringComparer.Ordinal);

bool IsAdminAuthorized(HttpRequest req)
{
    if (!req.Headers.TryGetValue("X-Admin-Token", out var tokenVals)) return false;
    string token = tokenVals.ToString().Trim();
    return !string.IsNullOrEmpty(token) && adminSessions.ContainsKey(token);
}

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
    var accounts = xml.LoadRecords("TaiKhoan.xml", "TaiKhoan")
        .Select(a => new Dictionary<string, string>
        {
            ["TenDangNhap"] = a.GetValueOrDefault("TenDangNhap", ""),
            ["MaNV"] = a.GetValueOrDefault("MaNV", ""),
            ["Quyen"] = a.GetValueOrDefault("Quyen", ""),
            ["TrangThai"] = a.GetValueOrDefault("TrangThai", "")
        })
        .ToList();

    return Results.Ok(new
    {
        dataDir = xml.DataDir,
        exportDir = xml.ExportDir,
        backupDir = xml.BackupDir,
        backups = xml.ListBackups(),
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
    string msg = doc.RootElement.TryGetProperty("message", out var m) ? m.GetString() ?? "" : "";
    string user = doc.RootElement.TryGetProperty("customer", out var c) ? c.GetString() ?? "Khách trực tuyến" : "Khách trực tuyến";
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
    string phuongThuc = root.TryGetProperty("phuongThuc", out var pt) ? pt.GetString() ?? "Thanh toán khi nhận (COD)" : "Thanh toán khi nhận (COD)";

    if (string.IsNullOrEmpty(tenKhach) || string.IsNullOrEmpty(sdt) || string.IsNullOrEmpty(diaChi))
        return Results.BadRequest(new { error = "Vui lòng điền đầy đủ Họ tên, Số điện thoại và Địa chỉ nhận hàng!" });

    var itemsEl = root.GetProperty("items");
    if (itemsEl.GetArrayLength() == 0)
        return Results.BadRequest(new { error = "Giỏ hàng đang trống!" });

    // Aggregate quantities per MaDT and validate stock before mutating XML
    var requestedQty = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
    foreach (var item in itemsEl.EnumerateArray())
    {
        string maDT = item.GetProperty("maDT").GetString()?.Trim() ?? "";
        int sl = item.GetProperty("qty").GetInt32();
        if (string.IsNullOrEmpty(maDT) || sl <= 0) continue;
        requestedQty[maDT] = requestedQty.GetValueOrDefault(maDT, 0) + sl;
    }

    if (requestedQty.Count == 0)
        return Results.BadRequest(new { error = "Danh sách sản phẩm đặt mua không hợp lệ!" });

    var phones = xml.LoadRecords("DienThoai.xml", "DienThoai");
    var phoneMap = phones.ToDictionary(p => p.GetValueOrDefault("MaDT", ""), p => p, StringComparer.OrdinalIgnoreCase);

    foreach (var (maDT, sl) in requestedQty)
    {
        if (!phoneMap.TryGetValue(maDT, out var phone))
            return Results.BadRequest(new { error = $"Không tìm thấy mã sản phẩm {maDT}!" });

        int.TryParse(phone.GetValueOrDefault("SoLuong"), out int ton);
        if (sl > ton)
            return Results.BadRequest(new { error = $"Sản phẩm {phone.GetValueOrDefault("TenDT")} chỉ còn {ton} máy trong kho!" });
    }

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

    foreach (var (maDT, sl) in requestedQty)
    {
        var phone = phoneMap[maDT];
        long.TryParse(phone.GetValueOrDefault("DonGia"), out long gia);
        int.TryParse(phone.GetValueOrDefault("SoLuong"), out int ton);
        int.TryParse(phone.GetValueOrDefault("DaBan"), out int daBan);

        long thanhTien = gia * sl;
        tongTien += thanhTien;

        xml.AppendElement("ChiTietDonHang.xml", "ChiTietDonHang", new Dictionary<string, string>
        {
            ["MaDH"] = maDH,
            ["MaDT"] = maDT,
            ["TenDT"] = phone.GetValueOrDefault("TenDT", ""),
            ["SoLuongMua"] = sl.ToString(),
            ["DonGiaBan"] = gia.ToString(),
            ["ThanhTien"] = thanhTien.ToString()
        });

        xml.PatchElement("DienThoai.xml", "DienThoai", "MaDT", maDT, new Dictionary<string, string>
        {
            ["SoLuong"] = (ton - sl).ToString(),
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
    string lyDo = doc.RootElement.TryGetProperty("lyDo", out var l) ? l.GetString() ?? "" : "Khách yêu cầu hủy trực tuyến";

    var orders = xml.LoadRecords("DonHang.xml", "DonHang");
    var ord = orders.FirstOrDefault(o => string.Equals(o.GetValueOrDefault("MaDH"), maDH, StringComparison.OrdinalIgnoreCase));
    if (ord == null) return Results.NotFound(new { error = "Không tìm thấy mã đơn hàng!" });

    string tt = ord.GetValueOrDefault("TrangThai", "");
    if (tt == "Đã hủy") return Results.BadRequest(new { error = "Đơn hàng này đã được hủy trước đó!" });
    if (tt == "Hoàn thành") return Results.BadRequest(new { error = "Đơn hàng đã giao hoàn tất, không thể hủy trực tuyến!" });

    // Group quantities by MaDT and restore both SoLuong and DaBan accurately
    var details = xml.LoadRecords("ChiTietDonHang.xml", "ChiTietDonHang")
        .Where(d => string.Equals(d.GetValueOrDefault("MaDH"), maDH, StringComparison.OrdinalIgnoreCase))
        .GroupBy(d => d.GetValueOrDefault("MaDT", ""), StringComparer.OrdinalIgnoreCase)
        .ToDictionary(
            g => g.Key,
            g => g.Sum(x => int.TryParse(x.GetValueOrDefault("SoLuongMua"), out int n) ? n : 0),
            StringComparer.OrdinalIgnoreCase);

    var phones = xml.LoadRecords("DienThoai.xml", "DienThoai");
    foreach (var (maDT, slMua) in details)
    {
        if (slMua <= 0) continue;
        var ph = phones.FirstOrDefault(p => string.Equals(p.GetValueOrDefault("MaDT"), maDT, StringComparison.OrdinalIgnoreCase));
        if (ph == null) continue;

        int.TryParse(ph.GetValueOrDefault("SoLuong"), out int ton);
        int.TryParse(ph.GetValueOrDefault("DaBan"), out int daBan);
        xml.PatchElement("DienThoai.xml", "DienThoai", "MaDT", maDT, new Dictionary<string, string>
        {
            ["SoLuong"] = (ton + slMua).ToString(),
            ["DaBan"] = Math.Max(0, daBan - slMua).ToString()
        });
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
    if (!IsAdminAuthorized(req)) return Results.Unauthorized();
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
        ["Email"] = r.TryGetProperty("email", out var em) ? em.GetString() ?? "" : "",
        ["ChuDe"] = r.GetProperty("chuDe").GetString() ?? "Tư vấn mua hàng",
        ["NoiDung"] = r.GetProperty("noiDung").GetString() ?? "",
        ["NgayGui"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
        ["TrangThai"] = "Chờ xử lý",
        ["PhanHoi"] = ""
    });
    return Results.Ok(new { success = true, maYC, message = $"Đã gửi yêu cầu hỗ trợ {maYC}! Bộ phận CSKH sẽ phản hồi sớm nhất." });
});

app.MapPost("/api/cskh/{maYC}/reply", async (string maYC, HttpRequest req, XmlDataService xml) =>
{
    if (!IsAdminAuthorized(req)) return Results.Unauthorized();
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
                                    && a.GetValueOrDefault("MatKhau") == p
                                    && a.GetValueOrDefault("TrangThai", "Hoạt động") != "Đã khóa");
    if (acc == null)
        return Results.Unauthorized();

    var staff = xml.LoadRecords("NhanVien.xml", "NhanVien")
        .FirstOrDefault(s => s.GetValueOrDefault("MaNV") == acc.GetValueOrDefault("MaNV"));

    string token = Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
    string username = acc.GetValueOrDefault("TenDangNhap", u);
    adminSessions[token] = username;

    return Results.Ok(new
    {
        username,
        maNV = acc.GetValueOrDefault("MaNV"),
        hoTen = staff?.GetValueOrDefault("HoTen") ?? username,
        quyen = acc.GetValueOrDefault("Quyen"),
        token
    });
});

app.MapPost("/api/admin/phones", async (HttpRequest req, XmlDataService xml) =>
{
    if (!IsAdminAuthorized(req)) return Results.Unauthorized();
    var fields = await JsonSerializer.DeserializeAsync<Dictionary<string, string>>(req.Body);
    if (fields == null) return Results.BadRequest();

    string maDT = fields.GetValueOrDefault("MaDT")?.Trim() ?? "";
    if (string.IsNullOrEmpty(maDT))
    {
        maDT = xml.NextId("DT", "DienThoai.xml", "DienThoai", "MaDT");
    }

    var old = xml.LoadRecords("DienThoai.xml", "DienThoai")
        .FirstOrDefault(x => string.Equals(x.GetValueOrDefault("MaDT"), maDT, StringComparison.OrdinalIgnoreCase));

    string Pick(string key, string fallback)
    {
        if (fields.TryGetValue(key, out string val) && !string.IsNullOrWhiteSpace(val))
            return val.Trim();
        if (old != null && old.TryGetValue(key, out string oldVal) && !string.IsNullOrWhiteSpace(oldVal))
            return oldVal;
        return fallback;
    }

    string hangSx = Pick("HangSX", "Apple");
    string defaultOs = string.Equals(hangSx, "Apple", StringComparison.OrdinalIgnoreCase) ? "iOS 18" : "Android 14";

    var ordered = new Dictionary<string, string>
    {
        ["MaDT"] = maDT,
        ["TenDT"] = Pick("TenDT", ""),
        ["MaDM"] = Pick("MaDM", "DM01"),
        ["HangSX"] = hangSx,
        ["HeDieuHanh"] = Pick("HeDieuHanh", defaultOs),
        ["ChipXuLy"] = Pick("ChipXuLy", "Apple A18 Pro"),
        ["RAM"] = Pick("RAM", "8GB"),
        ["BoNho"] = Pick("BoNho", "256GB"),
        ["Pin"] = Pick("Pin", "5000 mAh"),
        ["Camera"] = Pick("Camera", "50MP OIS"),
        ["ManHinh"] = Pick("ManHinh", "6.7\" OLED 120Hz"),
        ["MauSac"] = Pick("MauSac", "Đen Titan"),
        ["MaNCC"] = Pick("MaNCC", "NCC001"),
        ["SoLuong"] = Pick("SoLuong", "15"),
        ["DaBan"] = Pick("DaBan", "0"),
        ["DonGia"] = Pick("DonGia", "19990000"),
        ["BaoHanh"] = Pick("BaoHanh", "12 tháng"),
        ["TrangThai"] = Pick("TrangThai", "Đang bán"),
        ["BanChay"] = Pick("BanChay", "Có"),
        ["HinhAnh"] = Pick("HinhAnh", "iphone16promax.png"),
        ["MoTa"] = Pick("MoTa", "Sản phẩm chính hãng bảo hành toàn quốc.")
    };

    if (old != null)
        xml.UpdateElement("DienThoai.xml", "DienThoai", "MaDT", old["MaDT"], ordered);
    else
        xml.AppendElement("DienThoai.xml", "DienThoai", ordered);

    return Results.Ok(new { success = true, maDT });
});

app.MapDelete("/api/admin/phones/{maDT}", (string maDT, HttpRequest req, XmlDataService xml) =>
{
    if (!IsAdminAuthorized(req)) return Results.Unauthorized();
    xml.DeleteElements("DienThoai.xml", "DienThoai", "MaDT", maDT);
    return Results.Ok(new { success = true });
});

app.MapPost("/api/admin/news", async (HttpRequest req, XmlDataService xml) =>
{
    if (!IsAdminAuthorized(req)) return Results.Unauthorized();
    var f = await JsonSerializer.DeserializeAsync<Dictionary<string, string>>(req.Body);
    if (f == null) return Results.BadRequest();

    string maTin = string.IsNullOrWhiteSpace(f.GetValueOrDefault("MaTin"))
        ? xml.NextId("TT", "TinTuc.xml", "TinTuc", "MaTin")
        : f["MaTin"].Trim();

    var old = xml.LoadRecords("TinTuc.xml", "TinTuc")
        .FirstOrDefault(x => string.Equals(x.GetValueOrDefault("MaTin"), maTin, StringComparison.OrdinalIgnoreCase));

    var ordered = new Dictionary<string, string>
    {
        ["MaTin"] = maTin,
        ["TieuDe"] = f.GetValueOrDefault("TieuDe", old?.GetValueOrDefault("TieuDe") ?? ""),
        ["DanhMuc"] = f.GetValueOrDefault("DanhMuc", old?.GetValueOrDefault("DanhMuc") ?? "Công nghệ XML"),
        ["TomTat"] = f.GetValueOrDefault("TomTat", old?.GetValueOrDefault("TomTat") ?? ""),
        ["NoiDung"] = f.GetValueOrDefault("NoiDung", old?.GetValueOrDefault("NoiDung") ?? ""),
        ["TacGia"] = f.GetValueOrDefault("TacGia", old?.GetValueOrDefault("TacGia") ?? "Phạm Hữu Nguyên"),
        ["NgayDang"] = old?.GetValueOrDefault("NgayDang") ?? DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
        ["HinhAnh"] = f.GetValueOrDefault("HinhAnh", old?.GetValueOrDefault("HinhAnh") ?? "iphone16promax.png"),
        ["LuotXem"] = f.GetValueOrDefault("LuotXem", old?.GetValueOrDefault("LuotXem") ?? "120")
    };

    if (old != null)
        xml.UpdateElement("TinTuc.xml", "TinTuc", "MaTin", old["MaTin"], ordered);
    else
        xml.AppendElement("TinTuc.xml", "TinTuc", ordered);

    return Results.Ok(new { success = true, maTin });
});

app.MapDelete("/api/admin/news/{maTin}", (string maTin, HttpRequest req, XmlDataService xml) =>
{
    if (!IsAdminAuthorized(req)) return Results.Unauthorized();
    xml.DeleteElements("TinTuc.xml", "TinTuc", "MaTin", maTin);
    return Results.Ok(new { success = true });
});

// ==================== 6. XML / XSD / XSLT / RSS 2.0 / WEB SERVICE ENDPOINTS ====================

app.MapGet("/api/xml/validate-all", (XmlDataService xml) => Results.Ok(xml.ValidateAll12Schemas()));

app.MapGet("/api/xml/backups", (XmlDataService xml) => Results.Ok(xml.ListBackups()));

app.MapPost("/api/xml/backup", (HttpRequest req, XmlDataService xml) =>
{
    if (!IsAdminAuthorized(req)) return Results.Unauthorized();
    var (fileName, fullPath, sizeBytes, createdAt) = xml.CreateBackupSnapshot("Manual");
    return Results.Ok(new
    {
        success = true,
        fileName,
        fullPath,
        sizeKb = Math.Round(sizeBytes / 1024.0, 1),
        createdAt,
        message = $"Đã sao lưu toàn bộ 12 tệp XML & XSD vào {fileName}!",
        backups = xml.ListBackups()
    });
});

app.MapGet("/api/xml/backup/{fileName}", (string fileName, XmlDataService xml) =>
{
    string path = xml.GetSafeBackupFilePath(fileName);
    if (string.IsNullOrEmpty(path)) return Results.NotFound("Không tìm thấy bản sao lưu!");
    return Results.File(File.ReadAllBytes(path), "application/zip", Path.GetFileName(path));
});

app.MapPost("/api/xml/restore", async (HttpRequest req, XmlDataService xml) =>
{
    if (!IsAdminAuthorized(req)) return Results.Unauthorized();
    using var doc = await JsonDocument.ParseAsync(req.Body);
    string fileName = doc.RootElement.TryGetProperty("fileName", out var f) ? f.GetString() ?? "" : "";
    var (ok, msg) = xml.RestoreBackupSnapshot(fileName);
    if (!ok) return Results.BadRequest(new { error = msg });
    return Results.Ok(new { success = true, message = msg });
});

app.MapPost("/api/xml/sync-sql", async (HttpRequest req, XmlDataService xml) =>
{
    if (!IsAdminAuthorized(req)) return Results.Unauthorized();
    string srv = "";
    if (req.ContentLength > 0)
    {
        using var doc = await JsonDocument.ParseAsync(req.Body);
        if (doc.RootElement.TryGetProperty("server", out var s)) srv = s.GetString() ?? "";
    }
    var (ok, serverUsed, msg, sqlPreview) = xml.SyncXmlToSqlServer(srv);
    return Results.Ok(new { executedOnSql = ok, serverUsed, message = msg, sqlPreview });
});

app.MapPost("/api/xml/sql-to-xml", async (HttpRequest req, XmlDataService xml) =>
{
    if (!IsAdminAuthorized(req)) return Results.Unauthorized();
    string srv = "";
    if (req.ContentLength > 0)
    {
        using var doc = await JsonDocument.ParseAsync(req.Body);
        if (doc.RootElement.TryGetProperty("server", out var s)) srv = s.GetString() ?? "";
    }
    var (ok, serverUsed, msg, xmlPreview) = xml.SyncSqlToXmlFiles(srv);
    return Results.Ok(new { success = ok, serverUsed, message = msg, sqlPreview = xmlPreview });
});

app.MapGet("/api/export/xml/{name}", (string name, XmlDataService xml) =>
{
    if (!XmlDataService.TryNormalizeTableName(name, out string safeName))
        return Results.NotFound();
    var (content, _) = xml.ExportTableXml(safeName);
    byte[] bytes = Encoding.UTF8.GetBytes(content);
    return Results.File(bytes, "application/xml; charset=utf-8", $"{safeName}.xml");
});

app.MapGet("/api/export/xslt-html/{name}", (string name, string filter, XmlDataService xml) =>
{
    if (!XmlDataService.TryNormalizeTableName(name, out string safeName))
        return Results.NotFound();
    var (html, _) = xml.ExportXsltReportHtml(safeName, filter ?? "");
    byte[] bytes = Encoding.UTF8.GetBytes(html);
    return Results.File(bytes, "text/html; charset=utf-8", $"BaoCao_{safeName}.html");
});

app.MapGet("/api/export/invoice-html/{maDH}", (string maDH, int? download, XmlDataService xml) =>
{
    var (found, _, html, _, _) = xml.ExportOrderInvoice(maDH);
    if (!found) return Results.NotFound("Không tìm thấy đơn hàng!");
    if (download == 1)
        return Results.File(Encoding.UTF8.GetBytes(html), "text/html; charset=utf-8", $"HoaDon_{maDH}.html");
    return Results.Content(html, "text/html; charset=utf-8");
});

app.MapGet("/api/export/invoice-xml/{maDH}", (string maDH, XmlDataService xml) =>
{
    var (found, invXml, _, _, _) = xml.ExportOrderInvoice(maDH);
    if (!found) return Results.NotFound("Không tìm thấy đơn hàng!");
    return Results.File(Encoding.UTF8.GetBytes(invXml), "application/xml; charset=utf-8", $"HoaDon_{maDH}.xml");
});

app.MapGet("/xslt/{name}", (string name, string filter, XmlDataService xml) =>
{
    if (!XmlDataService.TryNormalizeTableName(name, out string safeName))
        return Results.NotFound();
    string html = xml.TransformXsltToHtml(safeName, filter ?? "");
    return Results.Content(html, "text/html; charset=utf-8");
});

app.MapGet("/api/xml/raw/{name}", (string name, XmlDataService xml) =>
{
    if (!XmlDataService.TryNormalizeTableName(name, out string safeName))
        return Results.NotFound();
    string p = xml.ResolvePath($"{safeName}.xml");
    if (!File.Exists(p)) return Results.NotFound();
    return Results.Content(File.ReadAllText(p, Encoding.UTF8), "application/xml; charset=utf-8");
});

app.MapGet("/rss.xml", (HttpRequest req, XmlDataService xml) =>
{
    string baseUrl = $"{req.Scheme}://{req.Host}";
    return Results.Content(xml.GenerateRssFeedXml(baseUrl), "application/rss+xml; charset=utf-8");
});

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
