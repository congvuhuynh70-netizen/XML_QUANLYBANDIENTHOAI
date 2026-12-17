using System;
using System.Data;
using System.Xml;

namespace QLBanDienThoai.Class
{
    /// <summary>
    /// Các lớp nghiệp vụ chuyên biệt theo chuẩn kiến trúc môn học Công nghệ XML (ĐH SPKT - ĐHĐN):
    /// HeThong, DangNhap, DoiMatKhau, DienThoaiClass, NhaCungCapClass, PhieuNhapClass, HoaDonClass, KhachHangClass, NhanVienClass
    /// </summary>
    public class HeThong
    {
        private readonly TaoXML fxml = new TaoXML();

        public void TaoXMLTuSQL(string connStr = null)
        {
            if (!string.IsNullOrWhiteSpace(connStr)) fxml.StrCon = connStr;
            fxml.DongBoSQLSangXML();
        }

        public void CapNhatSQLTuXML(string connStr = null)
        {
            if (!string.IsNullOrWhiteSpace(connStr)) fxml.StrCon = connStr;
            fxml.CapNhatToanBoXMLSangDatabase();
        }
    }

    public class DoiMatKhauClass
    {
        private readonly TaoXML fxml = new TaoXML();

        public bool KiemTraMatKhauCu(string tenDangNhap, string matKhauCu)
        {
            DataTable dt = fxml.loadDataGridView("TaiKhoan.xml");
            foreach (DataRow r in dt.Rows)
            {
                if (string.Equals(r["TenDangNhap"]?.ToString().Trim(), tenDangNhap, StringComparison.OrdinalIgnoreCase)
                    && r["MatKhau"]?.ToString().Trim() == matKhauCu)
                {
                    return true;
                }
            }
            return false;
        }

        public void CapNhatMatKhauMoi(string tenDangNhap, string matKhauMoi)
        {
            string path = fxml.ResolveXmlPath("TaiKhoan.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);
            XmlNode node = doc.SelectSingleNode($"/NewDataSet/TaiKhoan[TenDangNhap='{tenDangNhap}']");
            if (node != null && node["MatKhau"] != null)
            {
                node["MatKhau"].InnerText = matKhauMoi;
                doc.Save(path);
            }
        }
    }

    public class NhaCungCapClass
    {
        private readonly TaoXML fxml = new TaoXML();

        public DataTable TaiDanhSach() => fxml.loadDataGridView("NhaCungCap.xml");

        public bool KiemTraTonTai(string maNCC) => fxml.KiemTraTonTai("NhaCungCap.xml", "MaNCC", maNCC);

        public void ThemNCC(string ma, string ten, string diaChi, string sdt, string email, string trangThai)
        {
            string xml = "<NhaCungCap>" +
                         $"<MaNCC>{TaoXML.EscapeXml(ma)}</MaNCC>" +
                         $"<TenNCC>{TaoXML.EscapeXml(ten)}</TenNCC>" +
                         $"<DiaChi>{TaoXML.EscapeXml(diaChi)}</DiaChi>" +
                         $"<SDT>{TaoXML.EscapeXml(sdt)}</SDT>" +
                         $"<Email>{TaoXML.EscapeXml(email)}</Email>" +
                         $"<TrangThai>{TaoXML.EscapeXml(trangThai)}</TrangThai>" +
                         "</NhaCungCap>";
            fxml.Them("NhaCungCap.xml", xml);
        }

        public void SuaNCC(string ma, string ten, string diaChi, string sdt, string email, string trangThai)
        {
            string inner = $"<MaNCC>{TaoXML.EscapeXml(ma)}</MaNCC>" +
                           $"<TenNCC>{TaoXML.EscapeXml(ten)}</TenNCC>" +
                           $"<DiaChi>{TaoXML.EscapeXml(diaChi)}</DiaChi>" +
                           $"<SDT>{TaoXML.EscapeXml(sdt)}</SDT>" +
                           $"<Email>{TaoXML.EscapeXml(email)}</Email>" +
                           $"<TrangThai>{TaoXML.EscapeXml(trangThai)}</TrangThai>";
            fxml.Sua("NhaCungCap.xml", $"NhaCungCap[MaNCC='{ma}']", inner, "NhaCungCap");
        }

        public void XoaNCC(string ma) => fxml.Xoa("NhaCungCap.xml", $"NhaCungCap[MaNCC='{ma}']");
    }

    public class ChamCongClass
    {
        private readonly TaoXML fxml = new TaoXML();

        public DataTable TaiDanhSach() => fxml.loadDataGridView("ChamCong.xml");

        public bool DaChamCongHomNay(string maNV, int ngay, int thang, int nam)
        {
            DataTable dt = fxml.TimKiemXPath("ChamCong.xml",
                $"/NewDataSet/ChamCong[MaNV='{maNV}' and Ngay={ngay} and Thang={thang} and Nam={nam}]");
            return dt.Rows.Count > 0;
        }

        public void GhiChamCong(string maNV, int ngay, int thang, int nam, string caLam, string ghiChu)
        {
            string maCC = fxml.TaoMaTuDong("CC", "ChamCong.xml", "MaCC");
            string xml = "<ChamCong>" +
                         $"<MaCC>{maCC}</MaCC>" +
                         $"<MaNV>{TaoXML.EscapeXml(maNV)}</MaNV>" +
                         $"<Ngay>{ngay}</Ngay>" +
                         $"<Thang>{thang}</Thang>" +
                         $"<Nam>{nam}</Nam>" +
                         $"<CaLam>{TaoXML.EscapeXml(caLam)}</CaLam>" +
                         $"<GhiChu>{TaoXML.EscapeXml(ghiChu)}</GhiChu>" +
                         "</ChamCong>";
            fxml.Them("ChamCong.xml", xml);
        }
    }
}
