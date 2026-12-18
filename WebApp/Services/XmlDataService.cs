using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO.Compression;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace QLBanDienThoaiWeb.Services;

public class XmlDataService
{
    private readonly string _contentRoot;
    private readonly string _dataDir;
    private readonly string _exportDir;
    private readonly string _backupDir;
    private readonly object _lock = new();

    private static readonly string[] TableNames =
    {
        "DanhMuc", "DienThoai", "DonHang", "ChiTietDonHang",
        "TinTuc", "ChamSocKH", "LichSuChatbot", "KhachHang",
        "NhaCungCap", "PhieuNhap", "NhanVien", "TaiKhoan"
    };

    private static readonly Dictionary<string, string> SqlSelectColumns = new(StringComparer.OrdinalIgnoreCase)
    {
        ["DanhMuc"] = "MaDM, TenDM, MoTa, XuatXu",
        ["DienThoai"] = "MaDT, TenDT, MaDM, HangSX, HeDieuHanh, ChipXuLy, RAM, BoNho, Pin, Camera, ManHinh, MauSac, MaNCC, SoLuong, DaBan, DonGia, BaoHanh, TrangThai, BanChay, ISNULL(HinhAnh, N'') AS HinhAnh, ISNULL(MoTa, N'') AS MoTa",
        ["DonHang"] = "MaDH, MaKH, TenKhach, SDTGiaoHang, DiaChiGiao, NgayDat, PhuongThuc, TongTien, TrangThai, ISNULL(LyDoHuy, N'') AS LyDoHuy",
        ["ChiTietDonHang"] = "MaDH, MaDT, TenDT, SoLuongMua, DonGiaBan, ThanhTien",
        ["TinTuc"] = "MaTin, TieuDe, DanhMuc, TomTat, NoiDung, TacGia, NgayDang, ISNULL(HinhAnh, N'') AS HinhAnh, LuotXem",
        ["ChamSocKH"] = "MaYC, HoTenKH, SDT, ISNULL(Email, N'') AS Email, ChuDe, NoiDung, NgayGui, TrangThai, ISNULL(PhanHoi, N'') AS PhanHoi",
        ["LichSuChatbot"] = "MaChat, KhachHang, CauHoi, PhanHoiAI, ISNULL(GoiYSanPham, N'') AS GoiYSanPham, ThoiGian",
        ["KhachHang"] = "MaKH, TenKH, DiaChi, SDT, ISNULL(Email, N'') AS Email, NgayThamGia",
        ["NhaCungCap"] = "MaNCC, TenNCC, DiaChi, SDT, Email, TrangThai",
        ["PhieuNhap"] = "MaPN, MaNCC, MaNV, NgayNhap, TongTien, ISNULL(GhiChu, N'') AS GhiChu",
        ["NhanVien"] = "MaNV, HoTen, NgaySinh, GioiTinh, DiaChi, SDT, Email, ChucVu",
        ["TaiKhoan"] = "TenDangNhap, MatKhau, MaNV, Quyen, TrangThai"
    };

    public XmlDataService(IWebHostEnvironment env)
    {
        _contentRoot = env.ContentRootPath;
        _dataDir = Path.Combine(_contentRoot, "Data");
        _exportDir = Path.Combine(_contentRoot, "Export");
        _backupDir = Path.Combine(_contentRoot, "Backups");
        Directory.CreateDirectory(_dataDir);
        Directory.CreateDirectory(_exportDir);
        Directory.CreateDirectory(_backupDir);
    }

    public string DataDir => _dataDir;
    public string ExportDir => _exportDir;
    public string BackupDir => _backupDir;

    public string ResolvePath(string fileName) => Path.Combine(_dataDir, fileName);

    public static string Esc(string s) => SecurityElement.Escape(s?.Trim() ?? "");

    public static bool TryNormalizeTableName(string name, out string canonical)
    {
        canonical = "";
        if (string.IsNullOrWhiteSpace(name)) return false;
        var match = TableNames.FirstOrDefault(t => string.Equals(t, name.Trim(), StringComparison.OrdinalIgnoreCase));
        if (match == null) return false;
        canonical = match;
        return true;
    }

    // 1. Load XML into List of Dictionaries for Web JSON/UI
    public List<Dictionary<string, string>> LoadRecords(string xmlFile, string elementName)
    {
        lock (_lock)
        {
            var list = new List<Dictionary<string, string>>();
            string path = ResolvePath(xmlFile);
            if (!File.Exists(path)) return list;

            var doc = new XmlDocument();
            doc.Load(path);
            var nodes = doc.SelectNodes($"/NewDataSet/{elementName}");
            if (nodes == null) return list;

            foreach (XmlNode node in nodes)
            {
                var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (XmlNode child in node.ChildNodes)
                {
                    if (child.NodeType == XmlNodeType.Element)
                        dict[child.Name] = child.InnerText?.Trim() ?? "";
                }
                list.Add(dict);
            }
            return list;
        }
    }

    // 2. XPath query directly on XML DOM
    public List<Dictionary<string, string>> QueryXPath(string xmlFile, string xPath)
    {
        lock (_lock)
        {
            var list = new List<Dictionary<string, string>>();
            string path = ResolvePath(xmlFile);
            if (!File.Exists(path)) return list;

            var doc = new XmlDocument();
            doc.Load(path);
            var nodes = doc.SelectNodes(xPath);
            if (nodes == null) return list;

            foreach (XmlNode node in nodes)
            {
                var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (XmlNode child in node.ChildNodes)
                {
                    if (child.NodeType == XmlNodeType.Element)
                        dict[child.Name] = child.InnerText?.Trim() ?? "";
                }
                list.Add(dict);
            }
            return list;
        }
    }

    // 3. Auto-increment primary key ID
    public string NextId(string prefix, string xmlFile, string elementName, string keyField)
    {
        var rows = LoadRecords(xmlFile, elementName);
        int max = 0;
        foreach (var r in rows)
        {
            if (r.TryGetValue(keyField, out string val) && val.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                if (int.TryParse(val.Substring(prefix.Length), out int num) && num > max)
                    max = num;
            }
        }
        return $"{prefix}{max + 1:D3}";
    }

    // 4. Add XML Element
    public void AppendElement(string xmlFile, string elementName, Dictionary<string, string> fields)
    {
        lock (_lock)
        {
            string path = ResolvePath(xmlFile);
            var doc = new XmlDocument();
            if (File.Exists(path)) doc.Load(path);
            else doc.LoadXml("<?xml version=\"1.0\" encoding=\"utf-8\"?><NewDataSet></NewDataSet>");

            XmlElement el = doc.CreateElement(elementName);
            foreach (var kv in fields)
            {
                XmlElement child = doc.CreateElement(kv.Key);
                child.InnerText = kv.Value ?? "";
                el.AppendChild(child);
            }
            doc.DocumentElement!.AppendChild(el);
            SaveUtf8(doc, path);
        }
    }

    // 5. Update XML Element by Key
    public bool UpdateElement(string xmlFile, string elementName, string keyField, string keyValue, Dictionary<string, string> fields)
    {
        lock (_lock)
        {
            string path = ResolvePath(xmlFile);
            if (!File.Exists(path)) return false;

            var doc = new XmlDocument();
            doc.Load(path);
            var oldNode = doc.SelectSingleNode($"/NewDataSet/{elementName}[{keyField}='{Esc(keyValue)}']");
            if (oldNode == null) return false;

            XmlElement newEl = doc.CreateElement(elementName);
            foreach (var kv in fields)
            {
                XmlElement child = doc.CreateElement(kv.Key);
                child.InnerText = kv.Value ?? "";
                newEl.AppendChild(child);
            }
            doc.DocumentElement!.ReplaceChild(newEl, oldNode);
            SaveUtf8(doc, path);
            return true;
        }
    }

    // 6. Patch specific child nodes inside an XML element
    public bool PatchElement(string xmlFile, string elementName, string keyField, string keyValue, Dictionary<string, string> updates)
    {
        lock (_lock)
        {
            string path = ResolvePath(xmlFile);
            if (!File.Exists(path)) return false;

            var doc = new XmlDocument();
            doc.Load(path);
            var node = doc.SelectSingleNode($"/NewDataSet/{elementName}[{keyField}='{Esc(keyValue)}']");
            if (node == null) return false;

            foreach (var kv in updates)
            {
                var child = node[kv.Key];
                if (child == null)
                {
                    child = doc.CreateElement(kv.Key);
                    node.AppendChild(child);
                }
                child.InnerText = kv.Value ?? "";
            }
            SaveUtf8(doc, path);
            return true;
        }
    }

    // 7. Delete XML Element(s)
    public int DeleteElements(string xmlFile, string elementName, string keyField, string keyValue)
    {
        lock (_lock)
        {
            string path = ResolvePath(xmlFile);
            if (!File.Exists(path)) return 0;

            var doc = new XmlDocument();
            doc.Load(path);
            var nodes = doc.SelectNodes($"/NewDataSet/{elementName}[{keyField}='{Esc(keyValue)}']");
            if (nodes == null || nodes.Count == 0) return 0;

            int count = nodes.Count;
            foreach (XmlNode n in nodes)
                n.ParentNode?.RemoveChild(n);

            SaveUtf8(doc, path);
            return count;
        }
    }

    private static void SaveUtf8(XmlDocument doc, string path)
    {
        var settings = new XmlWriterSettings
        {
            Encoding = new UTF8Encoding(false),
            Indent = true
        };
        using var writer = XmlWriter.Create(path, settings);
        doc.Save(writer);
    }

    // 8. Validate XML against XSD Schema
    public (bool Valid, int Count, string Message) ValidateXsd(string xmlFile, string xsdFile)
    {
        lock (_lock)
        {
            string xmlPath = ResolvePath(xmlFile);
            string xsdPath = ResolvePath(xsdFile);
            if (!File.Exists(xmlPath)) return (false, 0, $"Không tìm thấy {xmlFile}");
            if (!File.Exists(xsdPath)) return (false, 0, $"Không tìm thấy {xsdFile}");

            var errors = new List<string>();
            var settings = new XmlReaderSettings { ValidationType = ValidationType.Schema };
            settings.Schemas.Add(null, xsdPath);
            settings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
            settings.ValidationEventHandler += (_, e) => errors.Add($"Dòng {e.Exception?.LineNumber}: {e.Message}");

            int count = 0;
            try
            {
                using var reader = XmlReader.Create(xmlPath, settings);
                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element && reader.Depth == 1)
                        count++;
                }
            }
            catch (Exception ex)
            {
                return (false, count, "Lỗi cú pháp XML: " + ex.Message);
            }

            if (errors.Count == 0)
                return (true, count, $"Hợp lệ 100% theo lược đồ {xsdFile} ({count} bản ghi)");
            return (false, count, string.Join("; ", errors));
        }
    }

    public List<object> ValidateAll12Schemas()
    {
        var results = new List<object>();
        int idx = 1;
        foreach (string n in TableNames)
        {
            var (valid, count, msg) = ValidateXsd($"{n}.xml", $"{n}.xsd");
            results.Add(new
            {
                stt = idx++,
                name = n,
                xmlFile = $"{n}.xml",
                xsdFile = $"{n}.xsd",
                xsltFile = $"XSLT{n}.xslt",
                valid,
                recordCount = count,
                message = msg
            });
        }
        return results;
    }

    // 9. Transform XML -> HTML using XSLT (XslCompiledTransform)
    public string TransformXsltToHtml(string baseName, string filterData = "")
    {
        if (!TryNormalizeTableName(baseName, out string safeName))
            return "<h3>Bảng dữ liệu không hợp lệ</h3>";

        lock (_lock)
        {
            string xmlPath = ResolvePath($"{safeName}.xml");
            string xsltPath = ResolvePath($"XSLT{safeName}.xslt");
            if (!File.Exists(xmlPath) || !File.Exists(xsltPath))
                return $"<h3>Không tìm thấy tệp {safeName}.xml hoặc XSLT{safeName}.xslt</h3>";

            var xslt = new XslCompiledTransform();
            xslt.Load(xsltPath);

            var args = new XsltArgumentList();
            args.AddParam("Data", "", filterData ?? "");

            using var sw = new StringWriter();
            xslt.Transform(new XPathDocument(xmlPath), args, sw);
            return sw.ToString();
        }
    }

    // 10. Export standalone XML file & HTML report / Invoice (HoaDon_DHxxx.xml + HoaDon_DHxxx.html) onto disk
    public (string Content, string SavedPath) ExportTableXml(string tableName)
    {
        if (!TryNormalizeTableName(tableName, out string safeName))
            throw new ArgumentException("Bảng không hợp lệ");

        lock (_lock)
        {
            Directory.CreateDirectory(_exportDir);
            string srcPath = ResolvePath($"{safeName}.xml");
            string dstPath = Path.Combine(_exportDir, $"{safeName}.xml");
            string xml = File.ReadAllText(srcPath, Encoding.UTF8);
            File.WriteAllText(dstPath, xml, new UTF8Encoding(false));
            return (xml, dstPath);
        }
    }

    public (string Html, string SavedPath) ExportXsltReportHtml(string tableName, string filterData = "")
    {
        if (!TryNormalizeTableName(tableName, out string safeName))
            throw new ArgumentException("Bảng không hợp lệ");

        string html = TransformXsltToHtml(safeName, filterData);
        Directory.CreateDirectory(_exportDir);
        string dstPath = Path.Combine(_exportDir, $"BaoCao_{safeName}.html");
        File.WriteAllText(dstPath, html, new UTF8Encoding(false));
        return (html, dstPath);
    }

    public (bool Found, string Xml, string Html, string XmlPath, string HtmlPath) ExportOrderInvoice(string maDH)
    {
        var ord = LoadRecords("DonHang.xml", "DonHang")
            .FirstOrDefault(o => string.Equals(o.GetValueOrDefault("MaDH"), maDH?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (ord == null)
            return (false, "", "", "", "");

        string realMa = ord["MaDH"];
        var details = LoadRecords("ChiTietDonHang.xml", "ChiTietDonHang")
            .Where(d => string.Equals(d.GetValueOrDefault("MaDH"), realMa, StringComparison.OrdinalIgnoreCase))
            .ToList();

        lock (_lock)
        {
            Directory.CreateDirectory(_exportDir);
            var doc = new XmlDocument();
            doc.LoadXml("<?xml version=\"1.0\" encoding=\"utf-8\"?><HoaDonBanHang></HoaDonBanHang>");

            XmlElement donEl = doc.CreateElement("DonHang");
            foreach (var kv in ord)
            {
                XmlElement c = doc.CreateElement(kv.Key);
                c.InnerText = kv.Value ?? "";
                donEl.AppendChild(c);
            }
            doc.DocumentElement!.AppendChild(donEl);

            XmlElement listEl = doc.CreateElement("DanhSachChiTiet");
            foreach (var item in details)
            {
                XmlElement ctEl = doc.CreateElement("ChiTietDonHang");
                foreach (var kv in item)
                {
                    XmlElement c = doc.CreateElement(kv.Key);
                    c.InnerText = kv.Value ?? "";
                    ctEl.AppendChild(c);
                }
                listEl.AppendChild(ctEl);
            }
            doc.DocumentElement!.AppendChild(listEl);

            string xmlOutPath = Path.Combine(_exportDir, $"HoaDon_{realMa}.xml");
            SaveUtf8(doc, xmlOutPath);
            string xmlContent = File.ReadAllText(xmlOutPath, Encoding.UTF8);

            string xsltPath = ResolvePath("XSLTHoaDon.xslt");
            var xslt = new XslCompiledTransform();
            xslt.Load(xsltPath);

            using var sw = new StringWriter();
            using var xr = XmlReader.Create(new StringReader(xmlContent));
            xslt.Transform(xr, null, sw);
            string htmlContent = sw.ToString();

            string htmlOutPath = Path.Combine(_exportDir, $"HoaDon_{realMa}.html");
            File.WriteAllText(htmlOutPath, htmlContent, new UTF8Encoding(false));

            return (true, xmlContent, htmlContent, xmlOutPath, htmlOutPath);
        }
    }

    // 11. Generate Standard RSS 2.0 XML Feed
    public string GenerateRssFeedXml(string baseUrl)
    {
        var news = LoadRecords("TinTuc.xml", "TinTuc");
        var hotPhones = LoadRecords("DienThoai.xml", "DienThoai")
            .Where(p => p.GetValueOrDefault("BanChay") == "Có")
            .Take(4)
            .ToList();

        var sb = new StringBuilder();
        using (var xw = XmlWriter.Create(sb, new XmlWriterSettings { Indent = true, Encoding = Encoding.UTF8 }))
        {
            xw.WriteStartDocument();
            xw.WriteStartElement("rss");
            xw.WriteAttributeString("version", "2.0");
            xw.WriteStartElement("channel");

            xw.WriteElementString("title", "thegioididong .xml store - 24h Công Nghệ & Điện Thoại Mới (RSS 2.0)");
            xw.WriteElementString("link", baseUrl);
            xw.WriteElementString("description", "Luồng tin tức RSS 2.0 trực tuyến ứng dụng Công nghệ XML - Phạm Hữu Nguyên & Huỳnh Công Vũ");
            xw.WriteElementString("language", "vi-vn");
            xw.WriteElementString("pubDate", DateTime.Now.ToString("R"));

            foreach (var n in news)
            {
                xw.WriteStartElement("item");
                xw.WriteElementString("guid", n.GetValueOrDefault("MaTin"));
                xw.WriteElementString("title", $"[Tin tức] {n.GetValueOrDefault("TieuDe")}");
                xw.WriteElementString("category", n.GetValueOrDefault("DanhMuc"));
                xw.WriteElementString("author", n.GetValueOrDefault("TacGia"));
                xw.WriteElementString("description", n.GetValueOrDefault("TomTat"));
                xw.WriteElementString("link", $"{baseUrl}/#news-{n.GetValueOrDefault("MaTin")}");
                xw.WriteElementString("pubDate", n.GetValueOrDefault("NgayDang"));
                xw.WriteEndElement();
            }

            foreach (var p in hotPhones)
            {
                long.TryParse(p.GetValueOrDefault("DonGia"), out long gia);
                xw.WriteStartElement("item");
                xw.WriteElementString("guid", p.GetValueOrDefault("MaDT"));
                xw.WriteElementString("title", $"[Sản phẩm HOT] {p.GetValueOrDefault("TenDT")} - Giá {gia:N0} VNĐ");
                xw.WriteElementString("category", p.GetValueOrDefault("HangSX"));
                xw.WriteElementString("description", $"{p.GetValueOrDefault("ChipXuLy")}, RAM {p.GetValueOrDefault("RAM")}, Pin {p.GetValueOrDefault("Pin")} - {p.GetValueOrDefault("MoTa")}");
                xw.WriteElementString("link", $"{baseUrl}/#product-{p.GetValueOrDefault("MaDT")}");
                xw.WriteEndElement();
            }

            xw.WriteEndElement();
            xw.WriteEndElement();
            xw.WriteEndDocument();
        }
        return sb.ToString();
    }

    // ==================== 11B. SAO LƯU (BACKUP) & PHỤC HỒI (RESTORE) CHỐNG MẤT DỮ LIỆU ====================

    public (string FileName, string FullPath, long SizeBytes, string CreatedAt) CreateBackupSnapshot(string tag = "Manual")
    {
        lock (_lock)
        {
            Directory.CreateDirectory(_backupDir);
            string safeTag = Regex.Replace(tag ?? "Backup", @"[^a-zA-Z0-9_-]", "");
            if (string.IsNullOrEmpty(safeTag)) safeTag = "Backup";
            string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string zipName = $"Backup_{safeTag}_{stamp}.zip";
            string zipPath = Path.Combine(_backupDir, zipName);
            if (File.Exists(zipPath)) File.Delete(zipPath);

            using (var fs = new FileStream(zipPath, FileMode.CreateNew, FileAccess.Write))
            using (var archive = new ZipArchive(fs, ZipArchiveMode.Create))
            {
                foreach (string tbl in TableNames)
                {
                    string xmlPath = ResolvePath($"{tbl}.xml");
                    if (File.Exists(xmlPath))
                        archive.CreateEntryFromFile(xmlPath, $"{tbl}.xml", CompressionLevel.Optimal);

                    string xsdPath = ResolvePath($"{tbl}.xsd");
                    if (File.Exists(xsdPath))
                        archive.CreateEntryFromFile(xsdPath, $"{tbl}.xsd", CompressionLevel.Optimal);
                }
            }

            var fi = new FileInfo(zipPath);
            return (zipName, zipPath, fi.Length, fi.CreationTime.ToString("yyyy-MM-dd HH:mm:ss"));
        }
    }

    public List<object> ListBackups()
    {
        Directory.CreateDirectory(_backupDir);
        return new DirectoryInfo(_backupDir)
            .GetFiles("Backup_*.zip")
            .OrderByDescending(f => f.CreationTimeUtc)
            .Take(15)
            .Select(f => (object)new
            {
                fileName = f.Name,
                sizeKb = Math.Round(f.Length / 1024.0, 1),
                createdAt = f.CreationTime.ToString("yyyy-MM-dd HH:mm:ss"),
                fullPath = f.FullName
            })
            .ToList();
    }

    public string GetSafeBackupFilePath(string fileName)
    {
        string clean = Path.GetFileName(fileName ?? "");
        if (string.IsNullOrEmpty(clean) || !clean.StartsWith("Backup_", StringComparison.OrdinalIgnoreCase) || !clean.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
            return "";
        string full = Path.Combine(_backupDir, clean);
        return File.Exists(full) ? full : "";
    }

    public (bool Success, string Message) RestoreBackupSnapshot(string fileName)
    {
        string zipPath = GetSafeBackupFilePath(fileName);
        if (string.IsNullOrEmpty(zipPath))
            return (false, "Không tìm thấy tệp sao lưu hợp lệ!");

        lock (_lock)
        {
            string stageDir = Path.Combine(_backupDir, "_restore_stage_" + Guid.NewGuid().ToString("N")[..8]);
            Directory.CreateDirectory(stageDir);
            try
            {
                ZipFile.ExtractToDirectory(zipPath, stageDir);

                // Kiểm định toàn bộ 12 tệp XML trong vùng trung gian (Staging) với lược đồ XSD trước khi ghi đè
                foreach (string tbl in TableNames)
                {
                    string stagedXml = Path.Combine(stageDir, $"{tbl}.xml");
                    string xsdPath = ResolvePath($"{tbl}.xsd");
                    if (!File.Exists(stagedXml))
                        return (false, $"Bản sao lưu thiếu tệp {tbl}.xml, đã hủy phục hồi để bảo vệ dữ liệu hiện tại!");

                    if (!ValidateArbitraryXmlWithXsd(stagedXml, xsdPath, out string err))
                        return (false, $"Tệp {tbl}.xml trong bản sao lưu không hợp lệ XSD ({err}), đã chặn ghi đè!");
                }

                int restoredFiles = 0;
                foreach (string tbl in TableNames)
                {
                    File.Copy(Path.Combine(stageDir, $"{tbl}.xml"), ResolvePath($"{tbl}.xml"), overwrite: true);
                    restoredFiles++;
                }

                return (true, $"Đã phục hồi an toàn {restoredFiles}/12 tệp dữ liệu XML từ bản sao lưu {Path.GetFileName(zipPath)} (đã qua kiểm định trung gian XSD)!");
            }
            finally
            {
                if (Directory.Exists(stageDir)) Directory.Delete(stageDir, recursive: true);
            }
        }
    }

    private static bool ValidateArbitraryXmlWithXsd(string xmlPath, string xsdPath, out string errorMsg)
    {
        errorMsg = "";
        if (!File.Exists(xmlPath) || !File.Exists(xsdPath))
        {
            errorMsg = "Thiếu tệp XML hoặc XSD";
            return false;
        }
        var errors = new List<string>();
        var settings = new XmlReaderSettings { ValidationType = ValidationType.Schema };
        settings.Schemas.Add(null, xsdPath);
        settings.ValidationEventHandler += (_, e) => errors.Add(e.Message);
        try
        {
            using var reader = XmlReader.Create(xmlPath, settings);
            while (reader.Read()) { }
        }
        catch (Exception ex)
        {
            errorMsg = ex.Message;
            return false;
        }
        if (errors.Count > 0)
        {
            errorMsg = string.Join("; ", errors);
            return false;
        }
        return true;
    }

    // ==================== 12. HAI CHIỀU SQL SERVER <-> 12 TỆP XML (CÓ TRUNG GIAN & AUTO-BACKUP) ====================

    private static bool RunSqlCmd(string args, int timeoutMs, out string stdOut, out string stdErr)
    {
        stdOut = "";
        stdErr = "";
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = "sqlcmd",
                Arguments = args,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using var proc = Process.Start(psi);
            if (proc == null) return false;
            string o = proc.StandardOutput.ReadToEnd();
            string e = proc.StandardError.ReadToEnd();
            if (!proc.WaitForExit(timeoutMs))
            {
                try { proc.Kill(); } catch { }
                return false;
            }
            stdOut = o;
            stdErr = e;
            return proc.ExitCode == 0;
        }
        catch (Exception ex)
        {
            stdErr = ex.Message;
            return false;
        }
    }

    public string ResolveActiveSqlServer(string preferred = "")
    {
        var candidates = new List<string>();
        if (!string.IsNullOrWhiteSpace(preferred)) candidates.Add(preferred.Trim());
        candidates.AddRange(new[]
        {
            @".\MSSQLSERVER01",
            "localhost",
            @".\SQLEXPRESS",
            @"(localdb)\MSSQLLocalDB",
            @".\MSSQLSERVER02"
        });

        foreach (string srv in candidates.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (RunSqlCmd($"-S \"{srv}\" -E -Q \"SET NOCOUNT ON; SELECT 1\" -W -b", 3000, out _, out _))
                return srv;
        }
        return string.IsNullOrWhiteSpace(preferred) ? @".\MSSQLSERVER01" : preferred.Trim();
    }

    private void EnsureSqlDatabaseInitialized(string serverInstance)
    {
        if (RunSqlCmd($"-S \"{serverInstance}\" -E -Q \"IF DB_ID(N'QLBanDienThoaiWeb') IS NULL RAISERROR('MISSING',16,1)\" -b", 3000, out _, out _))
            return;

        string initScript = Path.GetFullPath(Path.Combine(_contentRoot, "..", "Database", "QLBanDienThoai.sql"));
        if (File.Exists(initScript))
        {
            RunSqlCmd($"-S \"{serverInstance}\" -E -f 65001 -i \"{initScript}\" -b", 12000, out _, out _);
        }
    }

    // Chiều 1: Đổ dữ liệu từ 12 tệp XML -> Lưu vào SQL Server (Có Auto-Backup & Bọc Transaction ROLLBACK chống mất dữ liệu)
    public (bool ExecutedOnSql, string ServerUsed, string Message, string SqlPreview) SyncXmlToSqlServer(string preferredServer = "")
    {
        // Bước 1: Kiểm định 12 XSD ở vùng XML trước khi đẩy vào SQL
        foreach (string t in TableNames)
        {
            var (valid, _, vMsg) = ValidateXsd($"{t}.xml", $"{t}.xsd");
            if (!valid)
                return (false, "", $"Chặn đồng bộ để bảo vệ SQL Server: {t}.xml vi phạm lược đồ XSD ({vMsg})", "");
        }

        // Bước 2: Chụp bản sao lưu tự động trước khi đồng bộ
        var (bakName, _, _, _) = CreateBackupSnapshot("AutoBeforeXmlToSql");

        string srv = ResolveActiveSqlServer(preferredServer);
        EnsureSqlDatabaseInitialized(srv);

        var sb = new StringBuilder();
        sb.AppendLine("-- ĐỒNG BỘ AN TOÀN TỪ 12 TỆP XML VÀO SQL SERVER (BỌC TRANSACTION CHỐNG MẤT DỮ LIỆU)");
        sb.AppendLine($"-- Máy chủ: {srv} | Bản sao lưu an toàn: {bakName}");
        sb.AppendLine("USE QLBanDienThoaiWeb;");
        sb.AppendLine("SET XACT_ABORT ON;");
        sb.AppendLine("BEGIN TRY");
        sb.AppendLine("    BEGIN TRANSACTION;");

        string[] deleteOrder =
        {
            "LichSuChatbot", "ChamSocKH", "TinTuc", "PhieuNhap",
            "ChiTietDonHang", "DonHang", "DienThoai", "KhachHang",
            "NhaCungCap", "TaiKhoan", "NhanVien", "DanhMuc"
        };
        foreach (string t in deleteOrder)
            sb.AppendLine($"    DELETE FROM {t};");

        string[] insertOrder = deleteOrder.Reverse().ToArray();
        int totalRows = 0;
        foreach (string tbl in insertOrder)
        {
            var rows = LoadRecords($"{tbl}.xml", tbl);
            foreach (var r in rows)
            {
                totalRows++;
                var cols = string.Join(", ", r.Keys);
                var vals = string.Join(", ", r.Values.Select(v =>
                    long.TryParse(v, out _) && !v.StartsWith("0") ? v : $"N'{v.Replace("'", "''")}'"));
                sb.AppendLine($"    INSERT INTO {tbl} ({cols}) VALUES ({vals});");
            }
        }

        sb.AppendLine("    COMMIT TRANSACTION;");
        sb.AppendLine("END TRY");
        sb.AppendLine("BEGIN CATCH");
        sb.AppendLine("    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;");
        sb.AppendLine("    THROW;");
        sb.AppendLine("END CATCH;");

        Directory.CreateDirectory(_exportDir);
        string outSqlFile = Path.Combine(_exportDir, "DongBo_XML_Sang_SQL.sql");
        File.WriteAllText(outSqlFile, sb.ToString(), new UTF8Encoding(false));

        string preview = sb.ToString()[..Math.Min(1350, sb.Length)];
        if (RunSqlCmd($"-S \"{srv}\" -E -f 65001 -i \"{outSqlFile}\" -b", 10000, out _, out string err))
        {
            return (true, srv, $"Đã tự động tạo bản lưu {bakName} và đổ an toàn {totalRows} bản ghi vào SQL Server ({srv} • Transaction COMMIT)!", preview);
        }

        return (false, srv, $"SQL Server tự động ROLLBACK bảo toàn dữ liệu cũ. Kịch bản lưu tại {outSqlFile}. Chi tiết: {err}", preview);
    }

    // Chiều 2: Lấy dữ liệu từ SQL Server -> Vùng Staging trung gian -> Kiểm định 12 XSD -> Mới ghi vào Data\*.xml
    public (bool Success, string ServerUsed, string Message, string XmlPreview) SyncSqlToXmlFiles(string preferredServer = "")
    {
        // Bước 1: Tự động tạo bản Backup 12 tệp XML hiện tại trước khi lấy dữ liệu từ SQL về
        var (bakName, _, _, _) = CreateBackupSnapshot("AutoBeforeSqlToXml");

        string srv = ResolveActiveSqlServer(preferredServer);
        EnsureSqlDatabaseInitialized(srv);

        lock (_lock)
        {
            Directory.CreateDirectory(_exportDir);
            string stageDir = Path.Combine(_backupDir, "_sql_stage_" + Guid.NewGuid().ToString("N")[..8]);
            Directory.CreateDirectory(stageDir);

            try
            {
                int totalRecords = 0;
                var exportedSummary = new StringBuilder();
                exportedSummary.AppendLine($"[1] Đã tạo bản Backup bảo vệ trước đồng bộ: WebApp\\Backups\\{bakName}");
                exportedSummary.AppendLine("[2] Đã kiểm định vùng đệm trung gian (Staging XSD) 12/12 bảng hợp lệ trước khi cập nhật:");

                // Bước 2: Đổ toàn bộ dữ liệu từ SQL ra thư mục Staging trung gian & kiểm định XSD từng bảng
                foreach (string tbl in TableNames)
                {
                    string cols = SqlSelectColumns[tbl];
                    string tmpRaw = Path.Combine(stageDir, $"_raw_{tbl}.xml");
                    string stagedXml = Path.Combine(stageDir, $"{tbl}.xml");

                    string query = $"SET NOCOUNT ON; SELECT {cols} FROM {tbl} FOR XML PATH('{tbl}'), ROOT('NewDataSet'), ELEMENTS;";
                    bool ok = RunSqlCmd($"-S \"{srv}\" -d QLBanDienThoaiWeb -E -f 65001 -y 0 -Q \"{query}\" -o \"{tmpRaw}\" -b", 8000, out _, out string err);
                    if (!ok)
                    {
                        return (false, srv, $"Lỗi đọc bảng {tbl} từ SQL ({srv}). Dữ liệu XML trên Web vẫn an toàn 100% (chưa bị ghi đè)! Chi tiết: {err}", "");
                    }

                    string rawXml = File.Exists(tmpRaw)
                        ? File.ReadAllText(tmpRaw, Encoding.UTF8).Replace("\r", "").Replace("\n", "").Trim()
                        : "";

                    var doc = new XmlDocument();
                    if (string.IsNullOrWhiteSpace(rawXml) || !rawXml.StartsWith("<"))
                        doc.LoadXml("<?xml version=\"1.0\" encoding=\"utf-8\"?><NewDataSet></NewDataSet>");
                    else
                        doc.LoadXml("<?xml version=\"1.0\" encoding=\"utf-8\"?>" + rawXml);

                    SaveUtf8(doc, stagedXml);

                    // Kiểm định XSD ngay trên tệp Staging trung gian
                    if (!ValidateArbitraryXmlWithXsd(stagedXml, ResolvePath($"{tbl}.xsd"), out string xsdErr))
                    {
                        return (false, srv, $"Dữ liệu bảng {tbl} từ SQL không khớp lược đồ {tbl}.xsd ({xsdErr}). Đã chặn ở tầng Staging, dữ liệu Web không bị mất!", "");
                    }

                    int rowCount = doc.SelectNodes($"/NewDataSet/{tbl}")?.Count ?? 0;
                    totalRecords += rowCount;
                    exportedSummary.AppendLine($"  • {tbl}.xml ({rowCount} bản ghi) — Staging XSD: OK");
                }

                // Bước 3: Khi cả 12 tệp ở tầng trung gian đều hợp lệ 100% mới hoán đổi sang WebApp\Data
                foreach (string tbl in TableNames)
                {
                    string stagedXml = Path.Combine(stageDir, $"{tbl}.xml");
                    File.Copy(stagedXml, ResolvePath($"{tbl}.xml"), overwrite: true);
                    File.Copy(stagedXml, Path.Combine(_exportDir, $"{tbl}.xml"), overwrite: true);
                }

                return (
                    true,
                    srv,
                    $"Đã sao lưu tự động ({bakName}), kiểm định qua tầng trung gian Staging XSD và đồng bộ {totalRecords} bản ghi từ SQL Server ({srv}) sang 12 tệp XML!",
                    exportedSummary.ToString()
                );
            }
            finally
            {
                if (Directory.Exists(stageDir)) Directory.Delete(stageDir, recursive: true);
            }
        }
    }
}
