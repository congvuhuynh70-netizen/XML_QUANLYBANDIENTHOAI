using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QLBanDienThoai
{
    public class frmTaiKhoan : Form
    {
        private readonly TaoXML taoXml = new TaoXML();
        private TextBox txtUser, txtPass;
        private ComboBox cboNhanVien, cboQuyen, cboTrangThai;
        private DataGridView dgv;

        public frmTaiKhoan()
        {
            InitializeComponent();
            TaiComboNhanVien();
            TaiDanhSach();
        }

        private void InitializeComponent()
        {
            Text = "Quản Lý Tài Khoản Người Dùng";
            BackColor = UITheme.PageBg;
            Font = UITheme.RegularFont;
            Size = new Size(1040, 650);

            Panel header = UITheme.CreateHeaderBanner(
                "QUẢN LÝ TÀI KHOẢN & PHÂN QUYỀN HỆ THỐNG (TaiKhoan.xml)",
                "Cấp phát tài khoản nhân sự, phân quyền Quản lý / Nhân viên, khóa tài khoản và kiểm định TaiKhoan.xsd");

            GroupBox grp = new GroupBox
            {
                Text = " Thông tin tài khoản ",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.PrimaryDark,
                BackColor = Color.White,
                Dock = DockStyle.Top,
                Height = 138
            };

            Label l1 = new Label { Text = "Tên ĐN:", Font = UITheme.RegularFont, Location = new Point(16, 34), Size = new Size(62, 22) };
            txtUser = new TextBox { Font = UITheme.RegularFont, Location = new Point(80, 30), Size = new Size(135, 26) };

            Label l2 = new Label { Text = "Mật khẩu:", Font = UITheme.RegularFont, Location = new Point(230, 34), Size = new Size(68, 22) };
            txtPass = new TextBox { Font = UITheme.RegularFont, Location = new Point(300, 30), Size = new Size(125, 26) };

            Label l3 = new Label { Text = "Nhân viên:", Font = UITheme.RegularFont, Location = new Point(440, 34), Size = new Size(72, 22) };
            cboNhanVien = new ComboBox { Font = UITheme.RegularFont, DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(514, 30), Size = new Size(175, 26) };

            Label l4 = new Label { Text = "Quyền:", Font = UITheme.RegularFont, Location = new Point(702, 34), Size = new Size(50, 22) };
            cboQuyen = new ComboBox { Font = UITheme.RegularFont, DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(754, 30), Size = new Size(100, 26) };
            cboQuyen.Items.AddRange(new object[] { "Quản lý", "Nhân viên" });
            cboQuyen.SelectedIndex = 0;

            Label l5 = new Label { Text = "TT:", Font = UITheme.RegularFont, Location = new Point(866, 34), Size = new Size(28, 22) };
            cboTrangThai = new ComboBox { Font = UITheme.RegularFont, DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(896, 30), Size = new Size(115, 26) };
            cboTrangThai.Items.AddRange(new object[] { "Hoạt động", "Đã khóa" });
            cboTrangThai.SelectedIndex = 0;

            Button btnThem = UITheme.CreateButton("Thêm TK", UITheme.SuccessGreen, 110, 34);
            btnThem.Location = new Point(16, 82);
            btnThem.Click += BtnThem_Click;

            Button btnSua = UITheme.CreateButton("Cập nhật", UITheme.EditBlue, 110, 34);
            btnSua.Location = new Point(134, 82);
            btnSua.Click += BtnSua_Click;

            Button btnXoa = UITheme.CreateButton("Xóa TK", UITheme.DangerRed, 110, 34);
            btnXoa.Location = new Point(252, 82);
            btnXoa.Click += BtnXoa_Click;

            Button btnXsd = UITheme.CreateButton("Kiểm tra XSD", UITheme.TealXsd, 130, 34);
            btnXsd.Location = new Point(370, 82);
            btnXsd.Click += (s, e) =>
            {
                bool ok = taoXml.KiemTraHopLeXSD("TaiKhoan.xml", "TaiKhoan.xsd", out string msg);
                MessageBox.Show(msg, "Kiểm tra TaiKhoan.xsd", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            };

            Button btnXslt = UITheme.CreateButton("Hiển thị Web (XSLT)", UITheme.PurpleXslt, 175, 34);
            btnXslt.Location = new Point(508, 82);
            btnXslt.Click += (s, e) => taoXml.TimKiemXSLT("", "TaiKhoan", "XSLTTaiKhoan", true);

            grp.Controls.AddRange(new Control[] { l1, txtUser, l2, txtPass, l3, cboNhanVien, l4, cboQuyen, l5, cboTrangThai, btnThem, btnSua, btnXoa, btnXsd, btnXslt });

            Panel gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
            dgv = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleDataGridView(dgv);
            dgv.SelectionChanged += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                txtUser.Text = dgv.CurrentRow.Cells["TenDangNhap"].Value?.ToString();
                txtPass.Text = dgv.CurrentRow.Cells["MatKhau"].Value?.ToString();
                cboNhanVien.SelectedValue = dgv.CurrentRow.Cells["MaNV"].Value?.ToString() ?? "";
                cboQuyen.Text = dgv.CurrentRow.Cells["Quyen"].Value?.ToString();
                if (dgv.Columns.Contains("TrangThai"))
                    cboTrangThai.Text = dgv.CurrentRow.Cells["TrangThai"].Value?.ToString();
            };
            gridPanel.Controls.Add(dgv);

            Controls.Add(gridPanel);
            Controls.Add(grp);
            Controls.Add(header);
        }

        private void TaiComboNhanVien()
        {
            cboNhanVien.DataSource = taoXml.loadDataGridView("NhanVien.xml");
            cboNhanVien.DisplayMember = "HoTen";
            cboNhanVien.ValueMember = "MaNV";
        }

        public void TaiDanhSach()
        {
            dgv.DataSource = taoXml.loadDataGridView("TaiKhoan.xml");
            if (dgv.Columns["TenDangNhap"] != null) dgv.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
            if (dgv.Columns["MatKhau"] != null) dgv.Columns["MatKhau"].HeaderText = "Mật khẩu";
            if (dgv.Columns["MaNV"] != null) dgv.Columns["MaNV"].HeaderText = "Mã nhân viên";
            if (dgv.Columns["Quyen"] != null) dgv.Columns["Quyen"].HeaderText = "Quyền hạn";
            if (dgv.Columns["TrangThai"] != null) dgv.Columns["TrangThai"].HeaderText = "Trạng thái";
        }

        private string BuildInner()
        {
            string maNV = cboNhanVien.SelectedValue?.ToString() ?? "NV001";
            return $"<TenDangNhap>{TaoXML.EscapeXml(txtUser.Text)}</TenDangNhap>" +
                   $"<MatKhau>{TaoXML.EscapeXml(txtPass.Text)}</MatKhau>" +
                   $"<MaNV>{TaoXML.EscapeXml(maNV)}</MaNV>" +
                   $"<Quyen>{TaoXML.EscapeXml(cboQuyen.Text)}</Quyen>" +
                   $"<TrangThai>{TaoXML.EscapeXml(cboTrangThai.Text)}</TrangThai>";
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            string u = txtUser.Text.Trim();
            if (string.IsNullOrEmpty(u) || string.IsNullOrEmpty(txtPass.Text.Trim())) return;
            if (taoXml.KiemTraTonTai("TaiKhoan.xml", "TenDangNhap", u))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            taoXml.Them("TaiKhoan.xml", $"<TaiKhoan>{BuildInner()}</TaiKhoan>");
            TaiDanhSach();
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            string u = txtUser.Text.Trim();
            if (!taoXml.KiemTraTonTai("TaiKhoan.xml", "TenDangNhap", u)) return;
            taoXml.Sua("TaiKhoan.xml", $"TaiKhoan[TenDangNhap='{u}']", BuildInner(), "TaiKhoan");
            TaiDanhSach();
            MessageBox.Show("Đã cập nhật tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            string u = txtUser.Text.Trim();
            if (string.Equals(u, "admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Không thể xóa tài khoản quản trị mặc định 'admin'!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"Xóa tài khoản '{u}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                taoXml.Xoa("TaiKhoan.xml", $"TaiKhoan[TenDangNhap='{u}']");
                TaiDanhSach();
            }
        }
    }
}
