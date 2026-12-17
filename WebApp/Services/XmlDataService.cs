using System.Data;
using System.Diagnostics;
using System.Globalization;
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
    private readonly string _dataDir;
    private readonly object _lock = new();

    public XmlDataService(IWebHostEnvironment env)
    {
        _dataDir = Path.Combine(env.ContentRootPath, "Data");
        Directory.CreateDirectory(_dataDir);
    }

    public string DataDir => _dataDir;

    public string ResolvePath(string fileName) => Path.Combine(_dataDir, fileName);

    public static string Esc(string s) => SecurityElement.Escape(s?.Trim() ?? "");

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
                    {
                        dict[child.Name] = child.InnerText?.Trim() ?? "";
                    }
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

    // 3. Auto-increment primary key ID (DT011, DH006, YC004, CHAT003...)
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
            if (File.Exists(path))
            {
                doc.Load(path);
            }
            else
            {
                doc.LoadXml("<?xml version=\"1.0\" encoding=\"utf-8\"?><NewDataSet></NewDataSet>");
            }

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
        string[] names =
        {
            "DanhMuc", "DienThoai", "DonHang", "ChiTietDonHang",
            "TinTuc", "ChamSocKH", "LichSuChatbot", "KhachHang",
            "NhaCungCap", "PhieuNhap", "NhanVien", "TaiKhoan"
        };

        var results = new List<object>();
        int idx = 1;
        foreach (string n in names)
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
        lock (_lock)
        {
            string xmlPath = ResolvePath($"{baseName}.xml");
            string xsltPath = ResolvePath($"XSLT{baseName}.xslt");
            if (!File.Exists(xmlPath) || !File.Exists(xsltPath))
                return $"<h3>Không tìm thấy tệp {baseName}.xml hoặc XSLT{baseName}.xslt</h3>";

            var xslt = new XslCompiledTransform();
            xslt.Load(xsltPath);

            var args = new XsltArgumentList();
            args.AddParam("Data", "", filterData ?? "");

            using var sw = new StringWriter();
            xslt.Transform(new XPathDocument(xmlPath), args, sw);
            return sw.ToString();
        }
    }

    // 10. Generate Standard RSS 2.0 XML Feed from TinTuc.xml & DienThoai.xml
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

            xw.WriteElementString("title", "UTE Mobile AI - Tin Tức Công Nghệ & Điện Thoại Mới (RSS 2.0 XML)");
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

            xw.WriteEndElement(); // channel
            xw.WriteEndElement(); // rss
            xw.WriteEndDocument();
        }
        return sb.ToString();
    }

    // 11. Export all 12 XML datasets into a live T-SQL Synchronization Script & optionally execute via sqlcmd
    public (bool ExecutedOnLocalDb, string Message, string SqlPreview) SyncXmlToSqlServer(string serverInstance = @"(localdb)\MSSQLLocalDB")
    {
        var sb = new StringBuilder();
        sb.AppendLine("-- KỊCH BẢN ĐỒNG BỘ DỮ LIỆU TỪ 12 TỆP XML SANG SQL SERVER");
        sb.AppendLine($"-- Thời gian sinh tự động: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine("USE QLBanDienThoaiWeb;");

        string[] deleteOrder =
        {
            "LichSuChatbot", "ChamSocKH", "TinTuc", "PhieuNhap",
            "ChiTietDonHang", "DonHang", "DienThoai", "KhachHang",
            "NhaCungCap", "TaiKhoan", "NhanVien", "DanhMuc"
        };
        foreach (string t in deleteOrder)
            sb.AppendLine($"DELETE FROM {t};");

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
                sb.AppendLine($"INSERT INTO {tbl} ({cols}) VALUES ({vals});");
            }
        }

        string outSqlFile = Path.Combine(_dataDir, "LastSynced_XML_To_SQL.sql");
        File.WriteAllText(outSqlFile, sb.ToString(), Encoding.UTF8);

        // Attempt sqlcmd execution if LocalDB/SQL Server has QLBanDienThoaiWeb
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = "sqlcmd",
                Arguments = $"-S \"{serverInstance}\" -E -i \"{outSqlFile}\" -b",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using var proc = Process.Start(psi);
            if (proc != null && proc.WaitForExit(3500) && proc.ExitCode == 0)
            {
                return (true, $"Đã đồng bộ trực tiếp {totalRows} bản ghi từ 12 tệp XML vào SQL Server ({serverInstance})!", sb.ToString()[..Math.Min(1200, sb.Length)]);
            }
        }
        catch { /* Fallback gracefully when SQL Server instance isn't active */ }

        return (false, $"Đã kết xuất kịch bản đồng bộ {totalRows} bản ghi từ 12 tệp XML ra LastSynced_XML_To_SQL.sql sẵn sàng nạp vào SQL Server!", sb.ToString()[..Math.Min(1200, sb.Length)]);
    }
}
