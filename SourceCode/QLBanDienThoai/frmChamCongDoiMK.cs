using System;
using System.Drawing;
using System.Windows.Forms;
using QLBanDienThoai.Class;

namespace QLBanDienThoai
{
    public class frmChamCongDoiMK : Form
    {
        private readonly TaoXML taoXml = new TaoXML();
        private readonly ChamCongClass ccBus = new ChamCongClass();
        private readonly DoiMatKhauClass dmkBus = new DoiMatKhauClass();

        private ComboBox cboCaLam;
        private TextBox txtGhiChuCC, txtMatKhauCu, txtMatKhauMoi, txtNhapLaiMK;
        private DataGridView dgvChamCong;

        public frmChamCongDoiMK()
        {
            InitializeComponent();
            TaiBangChamCong();
        }

        private void InitializeComponent()
        {
            Text = "Chấm Công Đi Làm & Đổi Mật Khẩu Cá Nhân";
            BackColor = UITheme.PageBg;
            Font = UITheme.RegularFont;
            Size = new Size(1040, 650);

            Panel header = UITheme.CreateHeaderBanner(
                "CHẤM CÔNG NHÂN VIÊN & ĐỔI MẬT KHẨU TÀI KHOẢN (ChamCong.xml - TaiKhoan.xml)",
                "Xác nhận ca làm việc hằng ngày lưu trực tiếp vào ChamCong.xml và cập nhật bảo mật mật khẩu trên TaiKhoan.xml");

            Panel topRow = new Panel
            {
                Dock = DockStyle.Top,
                Height = 195,
                Padding = new Padding(12, 8, 12, 6)
            };

            GroupBox grpCC = new GroupBox
            {
                Text = " 1. Xác nhận Chấm công đi làm hôm nay (ChamCong.xml) ",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.PrimaryDark,
                BackColor = Color.White,
                Dock = DockStyle.Left,
                Width = 505
            };

            Label lblInfo = new Label
            {
                Text = $"Nhân viên đang đăng nhập: {PhienDangNhap.HoTen} ({PhienDangNhap.MaNV})  |  Ngày: {DateTime.Today:dd/MM/yyyy}",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.PrimaryBlue,
                AutoSize = true,
                Location = new Point(16, 28)
            };

            Label lblCa = new Label { Text = "Ca làm việc:", Font = UITheme.RegularFont, Location = new Point(16, 65), Size = new Size(88, 22) };
            cboCaLam = new ComboBox { Font = UITheme.RegularFont, DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(106, 61), Size = new Size(255, 26) };
            cboCaLam.Items.AddRange(new object[]
            {
                "Ca sáng (07:30 - 15:30)",
                "Ca chiều (14:00 - 21:30)",
                "Hành chính (08:00 - 17:30)"
            });
            cboCaLam.SelectedIndex = 0;

            Label lblGC = new Label { Text = "Ghi chú:", Font = UITheme.RegularFont, Location = new Point(16, 102), Size = new Size(88, 22) };
            txtGhiChuCC = new TextBox { Text = "Có mặt đúng giờ", Font = UITheme.RegularFont, Location = new Point(106, 98), Size = new Size(365, 26) };

            Button btnChamCong = UITheme.CreateButton("Xác nhận đi làm", UITheme.SuccessGreen, 148, 34);
            btnChamCong.Location = new Point(106, 136);
            btnChamCong.Click += BtnChamCong_Click;

            Button btnXsdCC = UITheme.CreateButton("Kiểm tra XSD", UITheme.TealXsd, 120, 34);
            btnXsdCC.Location = new Point(262, 136);
            btnXsdCC.Click += (s, e) =>
            {
                bool ok = taoXml.KiemTraHopLeXSD("ChamCong.xml", "ChamCong.xsd", out string msg);
                MessageBox.Show(msg, "Kiểm tra ChamCong.xsd", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            };

            Button btnWebCC = UITheme.CreateButton("In Web XSLT", UITheme.PurpleXslt, 118, 34);
            btnWebCC.Location = new Point(388, 136);
            btnWebCC.Click += (s, e) => taoXml.TimKiemXSLT("", "ChamCong", "XSLTChamCong", true);

            grpCC.Controls.AddRange(new Control[] { lblInfo, lblCa, cboCaLam, lblGC, txtGhiChuCC, btnChamCong, btnXsdCC, btnWebCC });

            GroupBox grpDMK = new GroupBox
            {
                Text = $" 2. Đổi mật khẩu tài khoản ({PhienDangNhap.TenDangNhap}) ",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.PrimaryDark,
                BackColor = Color.White,
                Dock = DockStyle.Fill
            };

            Label l1 = new Label { Text = "Mật khẩu hiện tại:", Font = UITheme.RegularFont, Location = new Point(18, 34), Size = new Size(135, 22) };
            txtMatKhauCu = new TextBox { Font = UITheme.RegularFont, UseSystemPasswordChar = true, Location = new Point(160, 30), Size = new Size(275, 26) };

            Label l2 = new Label { Text = "Mật khẩu mới:", Font = UITheme.RegularFont, Location = new Point(18, 69), Size = new Size(135, 22) };
            txtMatKhauMoi = new TextBox { Font = UITheme.RegularFont, UseSystemPasswordChar = true, Location = new Point(160, 65), Size = new Size(275, 26) };

            Label l3 = new Label { Text = "Nhập lại mật khẩu:", Font = UITheme.RegularFont, Location = new Point(18, 104), Size = new Size(135, 22) };
            txtNhapLaiMK = new TextBox { Font = UITheme.RegularFont, UseSystemPasswordChar = true, Location = new Point(160, 100), Size = new Size(275, 26) };

            Button btnDoiMK = UITheme.CreateButton("Lưu mật khẩu mới", UITheme.EditBlue, 165, 34);
            btnDoiMK.Location = new Point(160, 136);
            btnDoiMK.Click += BtnDoiMK_Click;

            grpDMK.Controls.AddRange(new Control[] { l1, txtMatKhauCu, l2, txtMatKhauMoi, l3, txtNhapLaiMK, btnDoiMK });

            Panel spacer = new Panel { Dock = DockStyle.Left, Width = 10 };
            topRow.Controls.Add(grpDMK);
            topRow.Controls.Add(spacer);
            topRow.Controls.Add(grpCC);

            Panel gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
            GroupBox grpBang = new GroupBox
            {
                Text = " Nhật ký Chấm công nhân viên cửa hàng (ChamCong.xml) ",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.PrimaryDark,
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Padding = new Padding(8)
            };
            dgvChamCong = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleDataGridView(dgvChamCong);
            grpBang.Controls.Add(dgvChamCong);
            gridHost.Controls.Add(grpBang);

            Controls.Add(gridHost);
            Controls.Add(topRow);
            Controls.Add(header);
        }

        private void TaiBangChamCong()
        {
            dgvChamCong.DataSource = ccBus.TaiDanhSach();
            if (dgvChamCong.Columns["MaCC"] != null) dgvChamCong.Columns["MaCC"].HeaderText = "Mã chấm công";
            if (dgvChamCong.Columns["MaNV"] != null) dgvChamCong.Columns["MaNV"].HeaderText = "Mã nhân viên";
            if (dgvChamCong.Columns["Ngay"] != null) dgvChamCong.Columns["Ngay"].HeaderText = "Ngày";
            if (dgvChamCong.Columns["Thang"] != null) dgvChamCong.Columns["Thang"].HeaderText = "Tháng";
            if (dgvChamCong.Columns["Nam"] != null) dgvChamCong.Columns["Nam"].HeaderText = "Năm";
            if (dgvChamCong.Columns["CaLam"] != null) { dgvChamCong.Columns["CaLam"].HeaderText = "Ca làm việc"; dgvChamCong.Columns["CaLam"].FillWeight = 160; }
            if (dgvChamCong.Columns["GhiChu"] != null) { dgvChamCong.Columns["GhiChu"].HeaderText = "Ghi chú"; dgvChamCong.Columns["GhiChu"].FillWeight = 160; }
        }

        private void BtnChamCong_Click(object sender, EventArgs e)
        {
            DateTime today = DateTime.Today;
            if (ccBus.DaChamCongHomNay(PhienDangNhap.MaNV, today.Day, today.Month, today.Year))
            {
                MessageBox.Show($"Nhân viên {PhienDangNhap.MaNV} đã xác nhận đi làm trong ngày hôm nay ({today:dd/MM/yyyy})!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            ccBus.GhiChamCong(PhienDangNhap.MaNV, today.Day, today.Month, today.Year, cboCaLam.Text, txtGhiChuCC.Text);
            TaiBangChamCong();
            MessageBox.Show($"Đã chấm công thành công cho {PhienDangNhap.HoTen} ngày {today:dd/MM/yyyy}!",
                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDoiMK_Click(object sender, EventArgs e)
        {
            if (!dmkBus.KiemTraMatKhauCu(PhienDangNhap.TenDangNhap, txtMatKhauCu.Text.Trim()))
            {
                MessageBox.Show("Mật khẩu hiện tại không chính xác!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtMatKhauMoi.Text) || txtMatKhauMoi.Text != txtNhapLaiMK.Text)
            {
                MessageBox.Show("Mật khẩu mới không được rỗng và phải khớp với ô nhập lại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            dmkBus.CapNhatMatKhauMoi(PhienDangNhap.TenDangNhap, txtMatKhauMoi.Text.Trim());
            txtMatKhauCu.Clear();
            txtMatKhauMoi.Clear();
            txtNhapLaiMK.Clear();
            MessageBox.Show("Đổi mật khẩu trên TaiKhoan.xml thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
