using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QLBanDienThoai
{
    public class frmKhachHang : Form
    {
        private readonly TaoXML taoXml = new TaoXML();
        private TextBox txtMaKH, txtTenKH, txtDiaChi, txtSDT, txtEmail, txtTimKiem;
        private DataGridView dgv;

        public frmKhachHang()
        {
            InitializeComponent();
            TaiDanhSach();
        }

        private void InitializeComponent()
        {
            Text = "Quản Lý Khách Hàng";
            BackColor = UITheme.PageBg;
            Font = UITheme.RegularFont;
            Size = new Size(1040, 650);

            Panel header = UITheme.CreateHeaderBanner(
                "QUẢN LÝ KHÁCH HÀNG (KhachHang.xml)",
                "Quản lý hồ sơ khách hàng mua điện thoại, tìm kiếm XPath, kiểm tra KhachHang.xsd và xuất Web XSLT");

            GroupBox grp = new GroupBox
            {
                Text = " Thông tin khách hàng ",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.PrimaryDark,
                BackColor = Color.White,
                Dock = DockStyle.Top,
                Height = 148
            };

            txtMaKH = AddField(grp, "Mã KH:", 18, 28, 75, 125);
            txtTenKH = AddField(grp, "Họ và tên:", 240, 28, 82, 240);
            txtSDT = AddField(grp, "Số ĐT:", 585, 28, 65, 185);

            txtDiaChi = AddField(grp, "Địa chỉ:", 18, 66, 75, 467);
            txtEmail = AddField(grp, "Email:", 585, 66, 65, 260);

            Button btnMoi = UITheme.CreateButton("Mã mới", UITheme.NeutralGray, 94, 32);
            btnMoi.Location = new Point(18, 104);
            btnMoi.Click += (s, e) =>
            {
                txtMaKH.Text = taoXml.TaoMaTuDong("KH", "KhachHang.xml", "MaKH");
                txtTenKH.Clear();
                txtDiaChi.Clear();
                txtSDT.Clear();
                txtEmail.Clear();
                txtTenKH.Focus();
            };

            Button btnThem = UITheme.CreateButton("Thêm", UITheme.SuccessGreen, 98, 32);
            btnThem.Location = new Point(120, 104);
            btnThem.Click += BtnThem_Click;

            Button btnSua = UITheme.CreateButton("Sửa", UITheme.EditBlue, 98, 32);
            btnSua.Location = new Point(226, 104);
            btnSua.Click += BtnSua_Click;

            Button btnXoa = UITheme.CreateButton("Xóa", UITheme.DangerRed, 98, 32);
            btnXoa.Location = new Point(332, 104);
            btnXoa.Click += BtnXoa_Click;

            Button btnXsd = UITheme.CreateButton("Kiểm tra XSD", UITheme.TealXsd, 126, 32);
            btnXsd.Location = new Point(440, 104);
            btnXsd.Click += (s, e) =>
            {
                bool ok = taoXml.KiemTraHopLeXSD("KhachHang.xml", "KhachHang.xsd", out string msg);
                MessageBox.Show(msg, "Kiểm tra KhachHang.xsd", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            };

            Button btnXslt = UITheme.CreateButton("Hiển thị Web (XSLT)", UITheme.PurpleXslt, 168, 32);
            btnXslt.Location = new Point(574, 104);
            btnXslt.Click += (s, e) => taoXml.TimKiemXSLT(txtTimKiem.Text.Trim(), "KhachHang", "XSLTKhachHang", true);

            grp.Controls.AddRange(new Control[] { btnMoi, btnThem, btnSua, btnXoa, btnXsd, btnXslt });

            Panel searchBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = Color.FromArgb(238, 245, 252)
            };
            Label lbl = new Label { Text = "Tìm kiếm XPath (Mã / Tên / SĐT):", Font = UITheme.BoldFont, AutoSize = true, Location = new Point(18, 12) };
            txtTimKiem = new TextBox { Font = UITheme.RegularFont, Location = new Point(250, 9), Size = new Size(270, 26) };
            Button btnTim = UITheme.CreateButton("Tìm kiếm", UITheme.PrimaryBlue, 105, 28);
            btnTim.Location = new Point(532, 8);
            btnTim.Click += (s, e) =>
            {
                string kw = txtTimKiem.Text.Trim().Replace("'", "");
                if (string.IsNullOrEmpty(kw)) { TaiDanhSach(); return; }
                DataTable dt = taoXml.TimKiemXPath("KhachHang.xml",
                    $"/NewDataSet/KhachHang[contains(MaKH,'{kw}') or contains(TenKH,'{kw}') or contains(SDT,'{kw}')]");
                dgv.DataSource = dt;
            };
            Button btnAll = UITheme.CreateButton("Tất cả", UITheme.NeutralGray, 90, 28);
            btnAll.Location = new Point(645, 8);
            btnAll.Click += (s, e) => { txtTimKiem.Clear(); TaiDanhSach(); };
            searchBar.Controls.AddRange(new Control[] { lbl, txtTimKiem, btnTim, btnAll });

            Panel gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
            dgv = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleDataGridView(dgv);
            dgv.SelectionChanged += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                txtMaKH.Text = dgv.CurrentRow.Cells["MaKH"].Value?.ToString();
                txtTenKH.Text = dgv.CurrentRow.Cells["TenKH"].Value?.ToString();
                txtDiaChi.Text = dgv.CurrentRow.Cells["DiaChi"].Value?.ToString();
                txtSDT.Text = dgv.CurrentRow.Cells["SDT"].Value?.ToString();
                txtEmail.Text = dgv.CurrentRow.Cells["Email"].Value?.ToString();
            };
            gridPanel.Controls.Add(dgv);

            Controls.Add(gridPanel);
            Controls.Add(searchBar);
            Controls.Add(grp);
            Controls.Add(header);
        }

        private TextBox AddField(Control p, string label, int x, int y, int lw, int tw)
        {
            Label lbl = new Label { Text = label, Font = UITheme.RegularFont, ForeColor = UITheme.TextPrimary, Location = new Point(x, y + 4), Size = new Size(lw, 22) };
            TextBox txt = new TextBox { Font = UITheme.RegularFont, Location = new Point(x + lw, y), Size = new Size(tw, 26) };
            p.Controls.Add(lbl);
            p.Controls.Add(txt);
            return txt;
        }

        public void TaiDanhSach()
        {
            dgv.DataSource = taoXml.loadDataGridView("KhachHang.xml");
            if (dgv.Columns["MaKH"] != null) dgv.Columns["MaKH"].HeaderText = "Mã KH";
            if (dgv.Columns["TenKH"] != null) dgv.Columns["TenKH"].HeaderText = "Họ và tên khách hàng";
            if (dgv.Columns["DiaChi"] != null) { dgv.Columns["DiaChi"].HeaderText = "Địa chỉ"; dgv.Columns["DiaChi"].FillWeight = 180; }
            if (dgv.Columns["SDT"] != null) dgv.Columns["SDT"].HeaderText = "Số điện thoại";
            if (dgv.Columns["Email"] != null) dgv.Columns["Email"].HeaderText = "Email";
        }

        private string BuildInner()
        {
            return $"<MaKH>{TaoXML.EscapeXml(txtMaKH.Text)}</MaKH>" +
                   $"<TenKH>{TaoXML.EscapeXml(txtTenKH.Text)}</TenKH>" +
                   $"<DiaChi>{TaoXML.EscapeXml(txtDiaChi.Text)}</DiaChi>" +
                   $"<SDT>{TaoXML.EscapeXml(txtSDT.Text)}</SDT>" +
                   $"<Email>{TaoXML.EscapeXml(txtEmail.Text)}</Email>";
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            string ma = txtMaKH.Text.Trim();
            if (string.IsNullOrEmpty(ma) || string.IsNullOrWhiteSpace(txtTenKH.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã khách hàng và Họ tên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (taoXml.KiemTraTonTai("KhachHang.xml", "MaKH", ma))
            {
                MessageBox.Show("Mã khách hàng đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            taoXml.Them("KhachHang.xml", $"<KhachHang>{BuildInner()}</KhachHang>");
            TaiDanhSach();
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            string ma = txtMaKH.Text.Trim();
            if (!taoXml.KiemTraTonTai("KhachHang.xml", "MaKH", ma)) return;
            taoXml.Sua("KhachHang.xml", $"KhachHang[MaKH='{ma}']", BuildInner(), "KhachHang");
            TaiDanhSach();
            MessageBox.Show("Đã cập nhật thông tin khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaKH.Text.Trim();
            if (taoXml.KiemTraTonTai("HoaDon.xml", "MaKH", ma))
            {
                MessageBox.Show("Khách hàng này đã có hóa đơn mua hàng, không thể xóa!", "Ràng buộc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"Xóa khách hàng '{ma}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                taoXml.Xoa("KhachHang.xml", $"KhachHang[MaKH='{ma}']");
                TaiDanhSach();
            }
        }
    }
}
