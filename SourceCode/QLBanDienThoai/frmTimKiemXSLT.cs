using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QLBanDienThoai
{
    public class frmTimKiemXSLT : Form
    {
        private readonly TaoXML taoXml = new TaoXML();
        private ComboBox cboBangDuLieu;
        private TextBox txtTuKhoa;
        private WebBrowser webPreview;
        private Label lblDuongDanHtml;

        public frmTimKiemXSLT()
        {
            InitializeComponent();
            XemTruocBaoCao();
        }

        private void InitializeComponent()
        {
            Text = "Tìm Kiếm & Xuất Báo Cáo Web Bằng XSLT";
            BackColor = UITheme.PageBg;
            Font = UITheme.RegularFont;
            Size = new Size(1040, 650);

            Panel header = UITheme.CreateHeaderBanner(
                "TÌM KIẾM & HIỂN THỊ TRÌNH DUYỆT BẰNG XSLT (XslCompiledTransform)",
                "Biến đổi dữ liệu XML sang trang HTML thông qua XSLT Stylesheet và mở trực tiếp trên trình duyệt Web");

            Panel bar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 62,
                BackColor = Color.White,
                Padding = new Padding(16, 12, 16, 10)
            };

            Label lblLoai = new Label
            {
                Text = "Chọn danh mục XML:",
                Font = UITheme.BoldFont,
                AutoSize = true,
                Location = new Point(16, 19)
            };

            cboBangDuLieu = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UITheme.RegularFont,
                Location = new Point(165, 15),
                Size = new Size(215, 28)
            };
            cboBangDuLieu.Items.AddRange(new object[]
            {
                "1. Điện thoại di động (DienThoai.xml)",
                "2. Hóa đơn bán hàng (HoaDon.xml)",
                "3. Chi tiết hóa đơn (ChiTietHoaDon.xml)",
                "4. Nhà cung cấp (NhaCungCap.xml)",
                "5. Phiếu nhập kho (PhieuNhap.xml)",
                "6. Chi tiết phiếu nhập (ChiTietPhieuNhap.xml)",
                "7. Khách hàng (KhachHang.xml)",
                "8. Nhân viên (NhanVien.xml)",
                "9. Chấm công nhân viên (ChamCong.xml)",
                "10. Tài khoản hệ thống (TaiKhoan.xml)"
            });
            cboBangDuLieu.SelectedIndex = 0;
            cboBangDuLieu.SelectedIndexChanged += (s, e) => XemTruocBaoCao();

            Label lblKw = new Label
            {
                Text = "Từ khóa lọc (Data):",
                Font = UITheme.BoldFont,
                AutoSize = true,
                Location = new Point(398, 19)
            };

            txtTuKhoa = new TextBox
            {
                Font = UITheme.RegularFont,
                Location = new Point(538, 15),
                Size = new Size(175, 28)
            };

            Button btnXem = UITheme.CreateButton("Xem trước HTML", UITheme.PrimaryBlue, 138, 32);
            btnXem.Location = new Point(724, 13);
            btnXem.Click += (s, e) => XemTruocBaoCao();

            Button btnMoWeb = UITheme.CreateButton("Mở Trình Duyệt", UITheme.PurpleXslt, 146, 32);
            btnMoWeb.Location = new Point(870, 13);
            btnMoWeb.Click += (s, e) => ChayXslt(true);

            bar.Controls.AddRange(new Control[] { lblLoai, cboBangDuLieu, lblKw, txtTuKhoa, btnXem, btnMoWeb });

            Panel statusPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 30,
                BackColor = Color.FromArgb(238, 245, 252)
            };
            lblDuongDanHtml = new Label
            {
                Text = "Tệp HTML xuất ra: ...",
                Font = new Font("Segoe UI", 8.8F),
                ForeColor = UITheme.PrimaryDark,
                AutoSize = true,
                Location = new Point(14, 6)
            };
            statusPanel.Controls.Add(lblDuongDanHtml);

            Panel browserHost = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12)
            };
            webPreview = new WebBrowser
            {
                Dock = DockStyle.Fill,
                ScriptErrorsSuppressed = true
            };
            browserHost.Controls.Add(webPreview);

            Controls.Add(browserHost);
            Controls.Add(statusPanel);
            Controls.Add(bar);
            Controls.Add(header);
        }

        public void ChonBaoCao(int index, string keyword)
        {
            if (index >= 0 && index < cboBangDuLieu.Items.Count)
                cboBangDuLieu.SelectedIndex = index;
            txtTuKhoa.Text = keyword ?? "";
            XemTruocBaoCao();
        }

        public string ChayXslt(bool moTrinhDuyetNgoai)
        {
            string xmlName = "DienThoai";
            string xsltName = "XSLTDienThoai";
            switch (cboBangDuLieu.SelectedIndex)
            {
                case 0: xmlName = "DienThoai"; xsltName = "XSLTDienThoai"; break;
                case 1: xmlName = "HoaDon"; xsltName = "XSLTHoaDon"; break;
                case 2: xmlName = "ChiTietHoaDon"; xsltName = "XSLTChiTietHoaDon"; break;
                case 3: xmlName = "NhaCungCap"; xsltName = "XSLTNhaCungCap"; break;
                case 4: xmlName = "PhieuNhap"; xsltName = "XSLTPhieuNhap"; break;
                case 5: xmlName = "ChiTietPhieuNhap"; xsltName = "XSLTChiTietPhieuNhap"; break;
                case 6: xmlName = "KhachHang"; xsltName = "XSLTKhachHang"; break;
                case 7: xmlName = "NhanVien"; xsltName = "XSLTNhanVien"; break;
                case 8: xmlName = "ChamCong"; xsltName = "XSLTChamCong"; break;
                case 9: xmlName = "TaiKhoan"; xsltName = "XSLTTaiKhoan"; break;
            }

            string htmlPath = taoXml.TimKiemXSLT(txtTuKhoa.Text.Trim(), xmlName, xsltName, moTrinhDuyetNgoai);
            lblDuongDanHtml.Text = "Đã kết xuất XSLT sang HTML: " + htmlPath;
            if (File.Exists(htmlPath))
            {
                webPreview.DocumentText = File.ReadAllText(htmlPath);
            }
            return htmlPath;
        }

        private void XemTruocBaoCao()
        {
            ChayXslt(false);
        }
    }
}
