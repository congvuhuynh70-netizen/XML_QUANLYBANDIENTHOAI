using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QLBanDienThoai
{
    public class frmDongBoCSDL : Form
    {
        private readonly TaoXML taoXml = new TaoXML();
        private TextBox txtConnStr;
        private DataGridView dgvXsdStatus;
        private TextBox txtLog;

        public frmDongBoCSDL()
        {
            InitializeComponent();
            KiemTraToanBoXSD();
        }

        private void InitializeComponent()
        {
            Text = "Đồng Bộ SQL Server <-> XML & Kiểm Tra Hợp Lệ Lược Đồ XSD";
            BackColor = UITheme.PageBg;
            Font = UITheme.RegularFont;
            Size = new Size(1040, 650);

            Panel header = UITheme.CreateHeaderBanner(
                "ĐỒNG BỘ CSDL SQL SERVER <-> XML & KIỂM TRA LƯỢC ĐỒ XSD",
                "Chuyển đổi bảng SQL Server ra file XML, cập nhật ngược XML về Database và kiểm tra tính hợp lệ với XSD");

            GroupBox grpSql = new GroupBox
            {
                Text = " Kết nối && Đồng bộ CSDL SQL Server (QLBanDienThoai) ",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.PrimaryDark,
                BackColor = Color.White,
                Dock = DockStyle.Top,
                Height = 122,
                Padding = new Padding(12)
            };

            Label lblCon = new Label
            {
                Text = "Chuỗi kết nối SQL:",
                Font = UITheme.RegularFont,
                Location = new Point(16, 30),
                Size = new Size(120, 24)
            };

            txtConnStr = new TextBox
            {
                Text = taoXml.StrCon,
                Font = UITheme.RegularFont,
                Location = new Point(140, 27),
                Size = new Size(850, 26)
            };

            Button btnSqlToXml = UITheme.CreateButton("1. Xuất SQL Server -> XML", UITheme.PrimaryBlue, 215, 36);
            btnSqlToXml.Location = new Point(140, 66);
            btnSqlToXml.Click += BtnSqlToXml_Click;

            Button btnXmlToSql = UITheme.CreateButton("2. Cập nhật XML -> SQL Server", UITheme.SuccessGreen, 235, 36);
            btnXmlToSql.Location = new Point(368, 66);
            btnXmlToSql.Click += BtnXmlToSql_Click;

            Button btnValidateAll = UITheme.CreateButton("3. Kiểm tra hợp lệ 10 lược đồ XSD", UITheme.TealXsd, 255, 36);
            btnValidateAll.Location = new Point(616, 66);
            btnValidateAll.Click += (s, e) => KiemTraToanBoXSD();

            grpSql.Controls.AddRange(new Control[] { lblCon, txtConnStr, btnSqlToXml, btnXmlToSql, btnValidateAll });

            SplitContainer split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 265,
                Padding = new Padding(12)
            };

            GroupBox grpXsd = new GroupBox
            {
                Text = " Kết quả kiểm tra tính hợp lệ XML đối chiếu với lược đồ XSD ",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.PrimaryDark,
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Padding = new Padding(8)
            };
            dgvXsdStatus = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleDataGridView(dgvXsdStatus);
            grpXsd.Controls.Add(dgvXsdStatus);

            GroupBox grpLog = new GroupBox
            {
                Text = " Nhật ký xử lý đồng bộ && kiểm định dữ liệu ",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.PrimaryDark,
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Padding = new Padding(8)
            };
            txtLog = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9.5F),
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.FromArgb(134, 239, 172)
            };
            grpLog.Controls.Add(txtLog);

            split.Panel1.Controls.Add(grpXsd);
            split.Panel2.Controls.Add(grpLog);

            Controls.Add(split);
            Controls.Add(grpSql);
            Controls.Add(header);
        }

        private void GhiLog(string message)
        {
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
        }

        public void KiemTraToanBoXSD()
        {
            string[,] pairs =
            {
                { "DienThoai.xml", "DienThoai.xsd", "XSLTDienThoai.xslt" },
                { "NhaCungCap.xml", "NhaCungCap.xsd", "XSLTNhaCungCap.xslt" },
                { "PhieuNhap.xml", "PhieuNhap.xsd", "XSLTPhieuNhap.xslt" },
                { "ChiTietPhieuNhap.xml", "ChiTietPhieuNhap.xsd", "XSLTChiTietPhieuNhap.xslt" },
                { "HoaDon.xml", "HoaDon.xsd", "XSLTHoaDon.xslt" },
                { "ChiTietHoaDon.xml", "ChiTietHoaDon.xsd", "XSLTChiTietHoaDon.xslt" },
                { "KhachHang.xml", "KhachHang.xsd", "XSLTKhachHang.xslt" },
                { "NhanVien.xml", "NhanVien.xsd", "XSLTNhanVien.xslt" },
                { "ChamCong.xml", "ChamCong.xsd", "XSLTChamCong.xslt" },
                { "TaiKhoan.xml", "TaiKhoan.xsd", "XSLTTaiKhoan.xslt" }
            };

            DataTable dt = new DataTable();
            dt.Columns.Add("STT");
            dt.Columns.Add("Tệp XML");
            dt.Columns.Add("Lược đồ XSD");
            dt.Columns.Add("Biểu diễn XSLT");
            dt.Columns.Add("Trạng thái");
            dt.Columns.Add("Chi tiết kiểm định");

            int passCount = 0;
            for (int i = 0; i < pairs.GetLength(0); i++)
            {
                bool ok = taoXml.KiemTraHopLeXSD(pairs[i, 0], pairs[i, 1], out string detail);
                if (ok) passCount++;
                dt.Rows.Add((i + 1).ToString(), pairs[i, 0], pairs[i, 1], pairs[i, 2],
                    ok ? "HỢP LỆ (VALID)" : "LỖI SCHEMA", detail);
            }

            dgvXsdStatus.DataSource = dt;
            if (dgvXsdStatus.Columns["STT"] != null) dgvXsdStatus.Columns["STT"].FillWeight = 35;
            if (dgvXsdStatus.Columns["Chi tiết kiểm định"] != null) dgvXsdStatus.Columns["Chi tiết kiểm định"].FillWeight = 190;

            GhiLog($"Hoàn tất kiểm định XSD: {passCount}/{pairs.GetLength(0)} tệp XML hợp lệ tuyệt đối theo lược đồ XSD.");
        }

        private void BtnSqlToXml_Click(object sender, EventArgs e)
        {
            try
            {
                taoXml.StrCon = txtConnStr.Text.Trim();
                taoXml.DongBoSQLSangXML();
                GhiLog("Thành công: Đã trích xuất toàn bộ 6 bảng từ SQL Server (QLBanDienThoai) ra 6 tệp XML!");
                KiemTraToanBoXSD();
                MessageBox.Show("Đã kết xuất dữ liệu từ SQL Server ra 6 tệp XML thành công!", "Đồng bộ SQL -> XML", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                GhiLog("Cảnh báo kết nối SQL Server: " + ex.Message);
                MessageBox.Show("Không kết nối được SQL Server theo chuỗi kết nối hiện tại.\nỨng dụng vẫn hoạt động đầy đủ trực tiếp trên bộ tệp XML!\n\nChi tiết: " + ex.Message,
                    "Thông báo kết nối SQL", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnXmlToSql_Click(object sender, EventArgs e)
        {
            try
            {
                taoXml.StrCon = txtConnStr.Text.Trim();
                taoXml.CapNhatToanBoXMLSangDatabase();
                GhiLog("Thành công: Đã cập nhật toàn bộ dữ liệu từ 6 tệp XML ngược về CSDL SQL Server (QLBanDienThoai)!");
                MessageBox.Show("Đã cập nhật toàn bộ dữ liệu từ các tệp XML về SQL Server thành công!", "Cập nhật XML -> SQL", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                GhiLog("Cảnh báo cập nhật SQL Server: " + ex.Message);
                MessageBox.Show("Không thể cập nhật về SQL Server. Vui lòng kiểm tra SQL Server/LocalDB đã khởi tạo CSDL QLBanDienThoai chưa.\n\nChi tiết: " + ex.Message,
                    "Thông báo kết nối SQL", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
