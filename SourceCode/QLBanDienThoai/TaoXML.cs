using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace QLBanDienThoai
{
    /// <summary>
    /// Lớp xử lý trung tâm các nghiệp vụ XML, XSD, XSLT, XPath và đồng bộ SQL Server.
    /// Đề tài: Ứng dụng XML trong Quản Lý Bán Điện Thoại Di Động
    /// Nhóm thực hiện: Phạm Hữu Nguyên (23115053122327) - Huỳnh Công Vũ (2415053122151)
    /// </summary>
    public class TaoXML
    {
        public string StrCon { get; set; } =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QLBanDienThoai;Integrated Security=True;Connect Timeout=5";

        public string DataFolder
        {
            get
            {
                string dir = Path.Combine(Application.StartupPath, "Data");
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                return dir;
            }
        }

        public string ReportsFolder
        {
            get
            {
                string dir = Path.Combine(Application.StartupPath, "Reports");
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                return dir;
            }
        }

        public string ResolveXmlPath(string fileXML)
        {
            if (Path.IsPathRooted(fileXML)) return fileXML;
            return Path.Combine(DataFolder, fileXML);
        }

        // 1. Tạo file XML từ bảng trong SQL Server (Database -> XML)
        public void taoXML(string sql, string bang, string fileXML)
        {
            using (SqlConnection con = new SqlConnection(StrCon))
            {
                con.Open();
                SqlDataAdapter ad = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable(bang);
                ad.Fill(dt);

                DataSet ds = new DataSet("NewDataSet");
                ds.Tables.Add(dt);

                string fullPath = ResolveXmlPath(fileXML);
                XmlWriterSettings settings = new XmlWriterSettings
                {
                    Encoding = new UTF8Encoding(false),
                    Indent = true
                };
                using (XmlWriter writer = XmlWriter.Create(fullPath, settings))
                {
                    ds.WriteXml(writer, XmlWriteMode.IgnoreSchema);
                }
            }
        }

        // Đồng bộ toàn bộ 10 bảng từ SQL Server sang file XML
        public void DongBoSQLSangXML()
        {
            taoXML("SELECT * FROM NhanVien", "NhanVien", "NhanVien.xml");
            taoXML("SELECT * FROM TaiKhoan", "TaiKhoan", "TaiKhoan.xml");
            taoXML("SELECT * FROM NhaCungCap", "NhaCungCap", "NhaCungCap.xml");
            taoXML("SELECT * FROM KhachHang", "KhachHang", "KhachHang.xml");
            taoXML("SELECT * FROM DienThoai", "DienThoai", "DienThoai.xml");
            taoXML("SELECT * FROM PhieuNhap", "PhieuNhap", "PhieuNhap.xml");
            taoXML("SELECT * FROM ChiTietPhieuNhap", "ChiTietPhieuNhap", "ChiTietPhieuNhap.xml");
            taoXML("SELECT * FROM HoaDon", "HoaDon", "HoaDon.xml");
            taoXML("SELECT * FROM ChiTietHoaDon", "ChiTietHoaDon", "ChiTietHoaDon.xml");
            taoXML("SELECT * FROM ChamCong", "ChamCong", "ChamCong.xml");
        }

        // 2. Đọc dữ liệu từ file XML lên DataTable để hiển thị trên DataGridView
        public DataTable loadDataGridView(string fileXML)
        {
            DataTable dt = new DataTable();
            string filePath = ResolveXmlPath(fileXML);
            if (!File.Exists(filePath))
            {
                return dt;
            }

            DataSet ds = new DataSet();
            string xsdName = Path.ChangeExtension(filePath, ".xsd");
            if (File.Exists(xsdName))
            {
                ds.ReadXmlSchema(xsdName);
            }

            using (FileStream fsReadXML = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                ds.ReadXml(fsReadXML);
            }

            if (ds.Tables.Count > 0)
            {
                dt = ds.Tables[0];
            }
            return dt;
        }

        // 3. Thêm nút phần tử mới vào file XML bằng XmlDocument & XmlDocumentFragment
        public void Them(string fileXML, string xmlNodeContent)
        {
            string fullPath = ResolveXmlPath(fileXML);
            XmlDocument doc = new XmlDocument();
            doc.Load(fullPath);

            XmlDocumentFragment docFrag = doc.CreateDocumentFragment();
            docFrag.InnerXml = xmlNodeContent;

            XmlNode root = doc.DocumentElement;
            root.AppendChild(docFrag);
            SaveXmlUtf8(doc, fullPath);
        }

        // 4. Sửa nút phần tử trong file XML theo biểu thức XPath
        public void Sua(string fileXML, string xPath, string innerXmlMoi, string tenBang)
        {
            string fullPath = ResolveXmlPath(fileXML);
            XmlDocument doc = new XmlDocument();
            doc.Load(fullPath);

            XmlElement root = doc.DocumentElement;
            XmlNode oldNode = root.SelectSingleNode(xPath);
            if (oldNode == null)
            {
                throw new InvalidOperationException("Không tìm thấy bản ghi cần cập nhật trong XML.");
            }

            XmlElement newNode = doc.CreateElement(tenBang);
            newNode.InnerXml = innerXmlMoi;
            root.ReplaceChild(newNode, oldNode);
            SaveXmlUtf8(doc, fullPath);
        }

        // 5. Xóa nút phần tử trong file XML theo biểu thức XPath
        public void Xoa(string fileXML, string xPath)
        {
            string fullPath = ResolveXmlPath(fileXML);
            XmlDocument doc = new XmlDocument();
            doc.Load(fullPath);

            XmlNodeList nodes = doc.DocumentElement.SelectNodes(xPath);
            if (nodes != null)
            {
                foreach (XmlNode n in nodes)
                {
                    n.ParentNode.RemoveChild(n);
                }
            }
            SaveXmlUtf8(doc, fullPath);
        }

        private void SaveXmlUtf8(XmlDocument doc, string fullPath)
        {
            XmlWriterSettings settings = new XmlWriterSettings
            {
                Encoding = new UTF8Encoding(false),
                Indent = true
            };
            using (XmlWriter writer = XmlWriter.Create(fullPath, settings))
            {
                doc.Save(writer);
            }
        }

        // 6. Tìm kiếm dữ liệu trên file XML bằng XPath
        public DataTable TimKiemXPath(string fileXML, string xPath)
        {
            DataTable schemaTable = loadDataGridView(fileXML).Clone();
            string fullPath = ResolveXmlPath(fileXML);
            if (!File.Exists(fullPath)) return schemaTable;

            XmlDocument xDoc = new XmlDocument();
            xDoc.Load(fullPath);

            XmlNodeList nodes = xDoc.SelectNodes(xPath);
            if (nodes == null || nodes.Count == 0) return schemaTable;

            foreach (XmlNode node in nodes)
            {
                DataRow row = schemaTable.NewRow();
                foreach (DataColumn col in schemaTable.Columns)
                {
                    XmlNode child = node.SelectSingleNode(col.ColumnName);
                    if (child != null && !string.IsNullOrEmpty(child.InnerText))
                    {
                        row[col.ColumnName] = Convert.ChangeType(child.InnerText.Trim(), col.DataType);
                    }
                }
                schemaTable.Rows.Add(row);
            }
            return schemaTable;
        }

        // 7. Kiểm tra tính hợp lệ của file XML đối với lược đồ XSD
        public bool KiemTraHopLeXSD(string fileXML, string fileXSD, out string thongBao)
        {
            string xmlPath = ResolveXmlPath(fileXML);
            string xsdPath = ResolveXmlPath(fileXSD);

            if (!File.Exists(xmlPath))
            {
                thongBao = $"Không tìm thấy tệp XML: {fileXML}";
                return false;
            }
            if (!File.Exists(xsdPath))
            {
                thongBao = $"Không tìm thấy lược đồ XSD: {fileXSD}";
                return false;
            }

            List<string> errors = new List<string>();
            XmlReaderSettings settings = new XmlReaderSettings
            {
                ValidationType = ValidationType.Schema
            };
            settings.Schemas.Add(null, xsdPath);
            settings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
            settings.ValidationEventHandler += (sender, args) =>
            {
                errors.Add($"Dòng {args.Exception.LineNumber}: {args.Message}");
            };

            try
            {
                int elementCount = 0;
                using (XmlReader reader = XmlReader.Create(xmlPath, settings))
                {
                    while (reader.Read())
                    {
                        if (reader.NodeType == XmlNodeType.Element && reader.Depth == 1)
                        {
                            elementCount++;
                        }
                    }
                }

                if (errors.Count == 0)
                {
                    thongBao = $"Hợp lệ 100% theo lược đồ {fileXSD} ({elementCount} bản ghi).";
                    return true;
                }
                thongBao = string.Join(Environment.NewLine, errors);
                return false;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi cú pháp XML: " + ex.Message;
                return false;
            }
        }

        // 8. Lấy giá trị cột B khi biết giá trị cột A
        public string LayGiaTri(string fileXML, string truongA, string giaTriA, string truongB)
        {
            DataTable dt = loadDataGridView(fileXML);
            foreach (DataRow row in dt.Rows)
            {
                if (string.Equals(row[truongA]?.ToString().Trim(), giaTriA?.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return row[truongB]?.ToString() ?? string.Empty;
                }
            }
            return string.Empty;
        }

        // 9. Kiểm tra trùng mã khóa chính
        public bool KiemTraTonTai(string fileXML, string truongKiemTra, string giaTriKiemTra)
        {
            DataTable dt = loadDataGridView(fileXML);
            foreach (DataRow row in dt.Rows)
            {
                if (string.Equals(row[truongKiemTra]?.ToString().Trim(), giaTriKiemTra?.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        // 10. Sinh mã tự động tăng (VD: DT011, HD006, KH007, NV006)
        public string TaoMaTuDong(string tienTo, string fileXML, string tenCot)
        {
            DataTable dt = loadDataGridView(fileXML);
            int maxNum = 0;
            foreach (DataRow row in dt.Rows)
            {
                string val = row[tenCot]?.ToString().Trim() ?? "";
                if (val.StartsWith(tienTo, StringComparison.OrdinalIgnoreCase))
                {
                    string numPart = val.Substring(tienTo.Length);
                    if (int.TryParse(numPart, out int n) && n > maxNum)
                    {
                        maxNum = n;
                    }
                }
            }
            return string.Format("{0}{1:D3}", tienTo, maxNum + 1);
        }

        // 11. Các phương thức cập nhật dữ liệu từ XML về SQL Server Database
        public void ExecuteNonQuery(string sql, SqlParameter[] parameters = null)
        {
            using (SqlConnection con = new SqlConnection(StrCon))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void CapNhapTungBang(string tenBang, string fileXML, SqlConnection con, SqlTransaction tran)
        {
            DataTable table = loadDataGridView(fileXML);
            if (table.Columns.Count == 0) return;

            List<string> colNames = new List<string>();
            List<string> paramNames = new List<string>();
            for (int c = 0; c < table.Columns.Count; c++)
            {
                colNames.Add(table.Columns[c].ColumnName);
                paramNames.Add("@p" + c);
            }

            string sql = $"INSERT INTO {tenBang} ({string.Join(", ", colNames)}) VALUES ({string.Join(", ", paramNames)})";
            foreach (DataRow row in table.Rows)
            {
                using (SqlCommand cmd = new SqlCommand(sql, con, tran))
                {
                    for (int c = 0; c < table.Columns.Count; c++)
                    {
                        object val = row[c] ?? DBNull.Value;
                        cmd.Parameters.AddWithValue("@p" + c, val);
                    }
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void CapNhatToanBoXMLSangDatabase()
        {
            using (SqlConnection con = new SqlConnection(StrCon))
            {
                con.Open();
                using (SqlTransaction tran = con.BeginTransaction())
                {
                    try
                    {
                        string[] deleteOrder =
                        {
                            "ChamCong", "ChiTietHoaDon", "HoaDon", "ChiTietPhieuNhap", "PhieuNhap",
                            "DienThoai", "KhachHang", "NhaCungCap", "TaiKhoan", "NhanVien"
                        };
                        foreach (string tbl in deleteOrder)
                        {
                            using (SqlCommand delCmd = new SqlCommand("DELETE FROM " + tbl, con, tran))
                            {
                                delCmd.ExecuteNonQuery();
                            }
                        }

                        CapNhapTungBang("NhanVien", "NhanVien.xml", con, tran);
                        CapNhapTungBang("TaiKhoan", "TaiKhoan.xml", con, tran);
                        CapNhapTungBang("NhaCungCap", "NhaCungCap.xml", con, tran);
                        CapNhapTungBang("KhachHang", "KhachHang.xml", con, tran);
                        CapNhapTungBang("DienThoai", "DienThoai.xml", con, tran);
                        CapNhapTungBang("PhieuNhap", "PhieuNhap.xml", con, tran);
                        CapNhapTungBang("ChiTietPhieuNhap", "ChiTietPhieuNhap.xml", con, tran);
                        CapNhapTungBang("HoaDon", "HoaDon.xml", con, tran);
                        CapNhapTungBang("ChiTietHoaDon", "ChiTietHoaDon.xml", con, tran);
                        CapNhapTungBang("ChamCong", "ChamCong.xml", con, tran);

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        // 12. Biến đổi XML bằng XSLT sang HTML và hiển thị lên Trình duyệt Web
        public string TimKiemXSLT(string data, string tenFileXMLKhongDuoi, string tenFileXSLTKhongDuoi, bool moTrinhDuyet = true)
        {
            string xmlPath = ResolveXmlPath(tenFileXMLKhongDuoi + ".xml");
            string xsltPath = ResolveXmlPath(tenFileXSLTKhongDuoi + ".xslt");
            string htmlPath = Path.Combine(ReportsFolder, tenFileXMLKhongDuoi + "_BaoCao.html");

            XslCompiledTransform xslt = new XslCompiledTransform();
            xslt.Load(xsltPath);

            XsltArgumentList argList = new XsltArgumentList();
            argList.AddParam("Data", "", data ?? "");

            XmlWriterSettings writerSettings = new XmlWriterSettings
            {
                Encoding = new UTF8Encoding(false),
                Indent = true,
                OmitXmlDeclaration = true
            };

            using (StreamWriter sw = new StreamWriter(htmlPath, false, new UTF8Encoding(false)))
            {
                xslt.Transform(new XPathDocument(xmlPath), argList, sw);
            }

            if (moTrinhDuyet)
            {
                Process.Start(new ProcessStartInfo(htmlPath) { UseShellExecute = true });
            }

            return htmlPath;
        }

        public static string EscapeXml(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return System.Security.SecurityElement.Escape(value.Trim());
        }
    }
}
