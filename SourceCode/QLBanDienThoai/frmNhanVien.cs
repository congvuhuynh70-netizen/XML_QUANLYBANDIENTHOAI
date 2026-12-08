using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QLBanDienThoai
{
    public class frmNhanVien : Form
    {
        private readonly TaoXML taoXml = new TaoXML();
        private TextBox txtMaNV, txtHoTen, txtNgaySinh, txtDiaChi, txtSDT, txtTimKiem;
        private ComboBox cboGioiTinh, cboChucVu;
        private DataGridView dgv;

        public frmNhanVien()
        {
            InitializeComponent();
            TaiDanhSach();
        }

        private void InitializeComponent()
        {
            Text = "Quản Lý Nhân Viên";
            BackColor = UITheme.PageBg;
            Font = UITheme.RegularFont;
            Size = new Size(1040, 650);

            Panel header = UITheme.CreateHeaderBanner(
                "QUẢN LÝ NHÂN VIÊN CỬA HÀNG (NhanVien.xml)",
                "Quản lý nhân sự cửa hàng điện thoại, tra cứu XPath, kiểm tra NhanVien.xsd và xuất báo cáo XSLT");

            GroupBox grp = new GroupBox
            {
                Text = " Thông tin nhân viên ",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.PrimaryDark,
                BackColor = Color.White,
                Dock = DockStyle.Top,
                Height = 150
            };

            txtMaNV = AddField(grp, "Mã NV:", 18, 28, 64, 105);
            txtHoTen = AddField(grp, "Họ và tên:", 202, 28, 78, 195);
            txtNgaySinh = AddField(grp, "Ngày sinh:", 492, 28, 76, 118);

            Label lblGT = new Label { Text = "Giới tính:", Font = UITheme.RegularFont, ForeColor = UITheme.TextPrimary, Location = new Point(680, 32), Size = new Size(68, 22) };
            cboGioiTinh = new ComboBox { Font = UITheme.RegularFont, DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(750, 28), Size = new Size(105, 26) };
            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            cboGioiTinh.SelectedIndex = 0;
            grp.Controls.AddRange(new Control[] { lblGT, cboGioiTinh });

            txtDiaChi = AddField(grp, "Địa chỉ:", 18, 66, 72, 348);
            txtSDT = AddField(grp, "Số ĐT:", 458, 66, 80, 125);

            Label lblCV = new Label { Text = "Chức vụ:", Font = UITheme.RegularFont, ForeColor = UITheme.TextPrimary, Location = new Point(680, 70), Size = new Size(68, 22) };
            cboChucVu = new ComboBox { Font = UITheme.RegularFont, DropDownStyle = ComboBoxStyle.DropDown, Location = new Point(750, 66), Size = new Size(175, 26) };
            cboChucVu.Items.AddRange(new object[] { "Quản lý cửa hàng", "Quản lý kỹ thuật", "Nhân viên bán hàng", "Nhân viên thu ngân" });
            cboChucVu.SelectedIndex = 2;
            grp.Controls.AddRange(new Control[] { lblCV, cboChucVu });

            Button btnMoi = UITheme.CreateButton("Mã mới", UITheme.NeutralGray, 94, 32);
            btnMoi.Location = new Point(18, 105);
            btnMoi.Click += (s, e) =>
            {
                txtMaNV.Text = taoXml.TaoMaTuDong("NV", "NhanVien.xml", "MaNV");
                txtHoTen.Clear();
                txtNgaySinh.Text = "2004-01-01";
                txtDiaChi.Clear();
                txtSDT.Clear();
                txtHoTen.Focus();
            };

            Button btnThem = UITheme.CreateButton("Thêm", UITheme.SuccessGreen, 98, 32);
            btnThem.Location = new Point(120, 105);
            btnThem.Click += BtnThem_Click;

            Button btnSua = UITheme.CreateButton("Sửa", UITheme.EditBlue, 98, 32);
            btnSua.Location = new Point(226, 105);
            btnSua.Click += BtnSua_Click;

            Button btnXoa = UITheme.CreateButton("Xóa", UITheme.DangerRed, 98, 32);
            btnXoa.Location = new Point(332, 105);
            btnXoa.Click += BtnXoa_Click;

            Button btnXsd = UITheme.CreateButton("Kiểm tra XSD", UITheme.TealXsd, 126, 32);
            btnXsd.Location = new Point(440, 105);
            btnXsd.Click += (s, e) =>
            {
                bool ok = taoXml.KiemTraHopLeXSD("NhanVien.xml", "NhanVien.xsd", out string msg);
                MessageBox.Show(msg, "Kiểm tra NhanVien.xsd", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            };

            Button btnXslt = UITheme.CreateButton("Hiển thị Web (XSLT)", UITheme.PurpleXslt, 168, 32);
            btnXslt.Location = new Point(574, 105);
            btnXslt.Click += (s, e) => taoXml.TimKiemXSLT(txtTimKiem.Text.Trim(), "NhanVien", "XSLTNhanVien", true);

            grp.Controls.AddRange(new Control[] { btnMoi, btnThem, btnSua, btnXoa, btnXsd, btnXslt });

            Panel searchBar = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.FromArgb(238, 245, 252) };
            Label lbl = new Label { Text = "Tìm kiếm XPath (Mã / Họ tên / SĐT):", Font = UITheme.BoldFont, AutoSize = true, Location = new Point(18, 12) };
            txtTimKiem = new TextBox { Font = UITheme.RegularFont, Location = new Point(265, 9), Size = new Size(270, 26) };
            Button btnTim = UITheme.CreateButton("Tìm kiếm", UITheme.PrimaryBlue, 105, 28);
            btnTim.Location = new Point(545, 8);
            btnTim.Click += (s, e) =>
            {
                string kw = txtTimKiem.Text.Trim().Replace("'", "");
                if (string.IsNullOrEmpty(kw)) { TaiDanhSach(); return; }
                dgv.DataSource = taoXml.TimKiemXPath("NhanVien.xml",
                    $"/NewDataSet/NhanVien[contains(MaNV,'{kw}') or contains(HoTen,'{kw}') or contains(SDT,'{kw}')]");
            };
            Button btnAll = UITheme.CreateButton("Tất cả", UITheme.NeutralGray, 90, 28);
            btnAll.Location = new Point(658, 8);
            btnAll.Click += (s, e) => { txtTimKiem.Clear(); TaiDanhSach(); };
            searchBar.Controls.AddRange(new Control[] { lbl, txtTimKiem, btnTim, btnAll });

            Panel gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
            dgv = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleDataGridView(dgv);
            dgv.SelectionChanged += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                txtMaNV.Text = dgv.CurrentRow.Cells["MaNV"].Value?.ToString();
                txtHoTen.Text = dgv.CurrentRow.Cells["HoTen"].Value?.ToString();
                txtNgaySinh.Text = dgv.CurrentRow.Cells["NgaySinh"].Value?.ToString();
                cboGioiTinh.Text = dgv.CurrentRow.Cells["GioiTinh"].Value?.ToString();
                txtDiaChi.Text = dgv.CurrentRow.Cells["DiaChi"].Value?.ToString();
                txtSDT.Text = dgv.CurrentRow.Cells["SDT"].Value?.ToString();
                cboChucVu.Text = dgv.CurrentRow.Cells["ChucVu"].Value?.ToString();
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
            dgv.DataSource = taoXml.loadDataGridView("NhanVien.xml");
            if (dgv.Columns["MaNV"] != null) dgv.Columns["MaNV"].HeaderText = "Mã NV";
            if (dgv.Columns["HoTen"] != null) { dgv.Columns["HoTen"].HeaderText = "Họ và tên"; dgv.Columns["HoTen"].FillWeight = 140; }
            if (dgv.Columns["NgaySinh"] != null) dgv.Columns["NgaySinh"].HeaderText = "Ngày sinh";
            if (dgv.Columns["GioiTinh"] != null) dgv.Columns["GioiTinh"].HeaderText = "Giới tính";
            if (dgv.Columns["DiaChi"] != null) { dgv.Columns["DiaChi"].HeaderText = "Địa chỉ"; dgv.Columns["DiaChi"].FillWeight = 175; }
            if (dgv.Columns["SDT"] != null) dgv.Columns["SDT"].HeaderText = "Số ĐT";
            if (dgv.Columns["ChucVu"] != null) dgv.Columns["ChucVu"].HeaderText = "Chức vụ";
        }

        private string BuildInner()
        {
            return $"<MaNV>{TaoXML.EscapeXml(txtMaNV.Text)}</MaNV>" +
                   $"<HoTen>{TaoXML.EscapeXml(txtHoTen.Text)}</HoTen>" +
                   $"<NgaySinh>{TaoXML.EscapeXml(txtNgaySinh.Text)}</NgaySinh>" +
                   $"<GioiTinh>{TaoXML.EscapeXml(cboGioiTinh.Text)}</GioiTinh>" +
                   $"<DiaChi>{TaoXML.EscapeXml(txtDiaChi.Text)}</DiaChi>" +
                   $"<SDT>{TaoXML.EscapeXml(txtSDT.Text)}</SDT>" +
                   $"<ChucVu>{TaoXML.EscapeXml(cboChucVu.Text)}</ChucVu>";
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            string ma = txtMaNV.Text.Trim();
            if (string.IsNullOrEmpty(ma) || string.IsNullOrWhiteSpace(txtHoTen.Text)) return;
            if (taoXml.KiemTraTonTai("NhanVien.xml", "MaNV", ma))
            {
                MessageBox.Show("Mã nhân viên đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            taoXml.Them("NhanVien.xml", $"<NhanVien>{BuildInner()}</NhanVien>");
            TaiDanhSach();
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            string ma = txtMaNV.Text.Trim();
            if (!taoXml.KiemTraTonTai("NhanVien.xml", "MaNV", ma)) return;
            taoXml.Sua("NhanVien.xml", $"NhanVien[MaNV='{ma}']", BuildInner(), "NhanVien");
            TaiDanhSach();
            MessageBox.Show("Đã cập nhật thông tin nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaNV.Text.Trim();
            if (taoXml.KiemTraTonTai("HoaDon.xml", "MaNV", ma))
            {
                MessageBox.Show("Nhân viên đã lập hóa đơn, không thể xóa!", "Ràng buộc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"Xóa nhân viên '{ma}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                taoXml.Xoa("NhanVien.xml", $"NhanVien[MaNV='{ma}']");
                TaiDanhSach();
            }
        }
    }
}
