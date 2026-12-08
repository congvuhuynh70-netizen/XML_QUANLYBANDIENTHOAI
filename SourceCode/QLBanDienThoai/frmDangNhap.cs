using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QLBanDienThoai
{
    public class frmDangNhap : Form
    {
        private readonly TaoXML taoXml = new TaoXML();
        public TextBox txtTenDangNhap;
        public TextBox txtMatKhau;
        private CheckBox chkHienMatKhau;
        public Button btnDangNhap;
        private Button btnThoat;

        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Đăng Nhập Hệ Thống - Quản Lý Bán Điện Thoại Di Động (XML)";
            Size = new Size(560, 390);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = UITheme.PageBg;
            Font = UITheme.RegularFont;

            Panel topBanner = new Panel
            {
                Dock = DockStyle.Top,
                Height = 94,
                BackColor = UITheme.PrimaryDark
            };

            PictureBox picLogo = new PictureBox
            {
                Image = UITheme.DrawPhoneLogo(60),
                Size = new Size(60, 60),
                Location = new Point(26, 17),
                SizeMode = PictureBoxSizeMode.StretchImage
            };

            Label lblHeader = new Label
            {
                Text = "HỆ THỐNG QUẢN LÝ BÁN ĐIỆN THOẠI",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(100, 20)
            };

            Label lblSub = new Label
            {
                Text = "Ứng dụng Công nghệ XML - Trường ĐH Sư Phạm Kỹ Thuật (ĐHĐN)",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(219, 234, 254),
                AutoSize = true,
                Location = new Point(102, 50)
            };

            topBanner.Controls.Add(picLogo);
            topBanner.Controls.Add(lblHeader);
            topBanner.Controls.Add(lblSub);

            Panel card = new Panel
            {
                BackColor = Color.White,
                Location = new Point(32, 114),
                Size = new Size(480, 215),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTitle = new Label
            {
                Text = "ĐĂNG NHẬP TÀI KHOẢN",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = UITheme.PrimaryDark,
                AutoSize = true,
                Location = new Point(150, 14)
            };

            Label lblUser = new Label
            {
                Text = "Tên đăng nhập:",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.TextPrimary,
                AutoSize = true,
                Location = new Point(34, 56)
            };

            txtTenDangNhap = new TextBox
            {
                Text = "admin",
                Font = new Font("Segoe UI", 10.5F),
                Location = new Point(160, 52),
                Size = new Size(276, 28)
            };

            Label lblPass = new Label
            {
                Text = "Mật khẩu:",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.TextPrimary,
                AutoSize = true,
                Location = new Point(34, 98)
            };

            txtMatKhau = new TextBox
            {
                Text = "123456",
                Font = new Font("Segoe UI", 10.5F),
                Location = new Point(160, 94),
                Size = new Size(276, 28),
                UseSystemPasswordChar = true
            };

            chkHienMatKhau = new CheckBox
            {
                Text = "Hiển thị mật khẩu",
                Font = new Font("Segoe UI", 8.8F),
                ForeColor = UITheme.TextMuted,
                AutoSize = true,
                Location = new Point(160, 128)
            };
            chkHienMatKhau.CheckedChanged += (s, e) =>
            {
                txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
            };

            btnDangNhap = UITheme.CreateButton("Đăng nhập", UITheme.PrimaryBlue, 134, 36);
            btnDangNhap.Location = new Point(160, 160);
            btnDangNhap.Click += BtnDangNhap_Click;

            btnThoat = UITheme.CreateButton("Thoát", UITheme.DangerRed, 126, 36);
            btnThoat.Location = new Point(310, 160);
            btnThoat.Click += (s, e) => Application.Exit();

            card.Controls.AddRange(new Control[]
            {
                lblTitle, lblUser, txtTenDangNhap, lblPass, txtMatKhau,
                chkHienMatKhau, btnDangNhap, btnThoat
            });

            Controls.Add(card);
            Controls.Add(topBanner);
            AcceptButton = btnDangNhap;
        }

        public bool ThucHienDangNhap(bool hienThongBao = true)
        {
            string user = txtTenDangNhap.Text.Trim();
            string pass = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                if (hienThongBao)
                    MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập và Mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            DataTable dt = taoXml.loadDataGridView("TaiKhoan.xml");
            foreach (DataRow row in dt.Rows)
            {
                string u = row["TenDangNhap"]?.ToString().Trim();
                string p = row["MatKhau"]?.ToString().Trim();
                if (string.Equals(u, user, StringComparison.OrdinalIgnoreCase) && p == pass)
                {
                    string maNV = row["MaNV"]?.ToString().Trim();
                    string quyen = row["Quyen"]?.ToString().Trim();
                    string hoTen = taoXml.LayGiaTri("NhanVien.xml", "MaNV", maNV, "HoTen");
                    if (string.IsNullOrEmpty(hoTen)) hoTen = user;

                    PhienDangNhap.TenDangNhap = u;
                    PhienDangNhap.MaNV = maNV;
                    PhienDangNhap.HoTen = hoTen;
                    PhienDangNhap.Quyen = quyen;
                    return true;
                }
            }

            if (hienThongBao)
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        private void BtnDangNhap_Click(object sender, EventArgs e)
        {
            if (ThucHienDangNhap(true))
            {
                Hide();
                frmMain main = new frmMain();
                main.FormClosed += (s, args) => Close();
                main.Show();
            }
        }
    }
}
