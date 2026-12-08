using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QLBanDienThoai
{
    public class frmMain : Form
    {
        private readonly TaoXML taoXml = new TaoXML();
        private Panel pnlContent;
        private Panel pnlSidebar;
        private Label lblUserStatus;
        private Form activeChild;

        public frmMain()
        {
            InitializeComponent();
            HienThiTrangChu();
        }

        private void InitializeComponent()
        {
            Text = "Phần Mềm Quản Lý Bán Điện Thoại Di Động Ứng Dụng XML - UTE Mobile";
            Size = new Size(1260, 760);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UITheme.PageBg;
            Font = UITheme.RegularFont;

            // MenuStrip
            MenuStrip menu = new MenuStrip
            {
                BackColor = Color.White,
                Font = UITheme.RegularFont
            };
            ToolStripMenuItem mnuHeThong = new ToolStripMenuItem("Hệ thống");
            mnuHeThong.DropDownItems.Add("Trang chủ tổng quan", null, (s, e) => HienThiTrangChu());
            mnuHeThong.DropDownItems.Add("Đồng bộ SQL <-> XML & Kiểm tra XSD", null, (s, e) => MoFormCon(new frmDongBoCSDL()));
            mnuHeThong.DropDownItems.Add(new ToolStripSeparator());
            mnuHeThong.DropDownItems.Add("Đăng xuất", null, (s, e) => DangXuat());
            mnuHeThong.DropDownItems.Add("Thoát chương trình", null, (s, e) => Application.Exit());

            ToolStripMenuItem mnuQuanLy = new ToolStripMenuItem("Quản lý danh mục");
            mnuQuanLy.DropDownItems.Add("Quản lý Điện thoại di động", null, (s, e) => MoFormCon(new frmDienThoai()));
            mnuQuanLy.DropDownItems.Add("Quản lý Hóa đơn & Chi tiết bán hàng", null, (s, e) => MoFormCon(new frmHoaDon()));
            mnuQuanLy.DropDownItems.Add("Quản lý Khách hàng", null, (s, e) => MoFormCon(new frmKhachHang()));
            mnuQuanLy.DropDownItems.Add("Quản lý Nhân viên", null, (s, e) => MoFormCon(new frmNhanVien()));
            mnuQuanLy.DropDownItems.Add("Quản lý Tài khoản", null, (s, e) => MoTaiKhoan());

            ToolStripMenuItem mnuBaoCao = new ToolStripMenuItem("Báo cáo XSLT");
            mnuBaoCao.DropDownItems.Add("Tìm kiếm & Xuất báo cáo Web (XSLT)", null, (s, e) => MoFormCon(new frmTimKiemXSLT()));
            mnuBaoCao.DropDownItems.Add("Xuất nhanh DS Điện thoại ra trình duyệt", null, (s, e) => taoXml.TimKiemXSLT("", "DienThoai", "XSLTDienThoai", true));
            mnuBaoCao.DropDownItems.Add("Xuất nhanh DS Hóa đơn ra trình duyệt", null, (s, e) => taoXml.TimKiemXSLT("", "HoaDon", "XSLTHoaDon", true));

            ToolStripMenuItem mnuGioiThieu = new ToolStripMenuItem("Thông tin đề tài");
            mnuGioiThieu.Click += (s, e) =>
            {
                MessageBox.Show(
                    "ĐỒ ÁN MÔN HỌC: CÔNG NGHỆ XML\n" +
                    "Đề tài: Ứng dụng XML trong Quản Lý Bán Điện Thoại Di Động\n\n" +
                    "Sinh viên thực hiện:\n" +
                    "1. Phạm Hữu Nguyên - MSSV: 23115053122327 (TK)\n" +
                    "2. Huỳnh Công Vũ   - MSSV: 2415053122151\n\n" +
                    "Trường Đại học Sư phạm Kỹ thuật - Đại học Đà Nẵng",
                    "Thông tin nhóm thực hiện", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            menu.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuQuanLy, mnuBaoCao, mnuGioiThieu });

            // Top Topbar
            Panel topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = UITheme.PrimaryDark
            };

            PictureBox logo = new PictureBox
            {
                Image = UITheme.DrawPhoneLogo(46),
                Size = new Size(46, 46),
                Location = new Point(16, 9),
                SizeMode = PictureBoxSizeMode.StretchImage
            };

            Label lblAppTitle = new Label
            {
                Text = "UTE MOBILE - QUẢN LÝ BÁN ĐIỆN THOẠI DI ĐỘNG ỨNG DỤNG XML",
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(74, 10)
            };

            Label lblTeam = new Label
            {
                Text = "Nhóm thực hiện: Phạm Hữu Nguyên (23115053122327)  |  Huỳnh Công Vũ (2415053122151)",
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(191, 219, 254),
                AutoSize = true,
                Location = new Point(76, 37)
            };

            lblUserStatus = new Label
            {
                Text = $"Xin chào: {PhienDangNhap.HoTen} ({PhienDangNhap.Quyen})",
                Font = UITheme.BoldFont,
                ForeColor = Color.FromArgb(254, 240, 138),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(925, 22)
            };

            topBar.Controls.AddRange(new Control[] { logo, lblAppTitle, lblTeam, lblUserStatus });

            // Left Sidebar
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 216,
                BackColor = UITheme.HeaderDark,
                Padding = new Padding(10, 14, 10, 14)
            };

            int y = 14;
            AddNavButton("Trang Chủ Tổng Quan", y, () => HienThiTrangChu()); y += 48;
            AddNavButton("Quản Lý Điện Thoại", y, () => MoFormCon(new frmDienThoai())); y += 48;
            AddNavButton("Hóa Đơn & Bán Hàng", y, () => MoFormCon(new frmHoaDon())); y += 48;
            AddNavButton("Quản Lý Khách Hàng", y, () => MoFormCon(new frmKhachHang())); y += 48;
            AddNavButton("Quản Lý Nhân Viên", y, () => MoFormCon(new frmNhanVien())); y += 48;
            AddNavButton("Quản Lý Tài Khoản", y, () => MoTaiKhoan()); y += 48;
            AddNavButton("Tìm Kiếm Web (XSLT)", y, () => MoFormCon(new frmTimKiemXSLT())); y += 48;
            AddNavButton("Đồng Bộ SQL & XSD", y, () => MoFormCon(new frmDongBoCSDL())); y += 58;

            Button btnLogout = UITheme.CreateButton("Đăng Xuất", UITheme.DangerRed, 196, 38);
            btnLogout.Location = new Point(10, y);
            btnLogout.Click += (s, e) => DangXuat();
            pnlSidebar.Controls.Add(btnLogout);

            // Content Area
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UITheme.PageBg
            };

            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Controls.Add(topBar);
            Controls.Add(menu);
            MainMenuStrip = menu;
        }

        private void AddNavButton(string text, int top, Action onClick)
        {
            Button btn = new Button
            {
                Text = "  " + text,
                UseMnemonic = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(10, top),
                Size = new Size(196, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(41, 74, 117),
                ForeColor = Color.White,
                Font = UITheme.BoldFont,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = UITheme.PrimaryBlue;
            btn.Click += (s, e) => onClick();
            pnlSidebar.Controls.Add(btn);
        }

        public void MoFormCon(Form child)
        {
            if (activeChild != null)
            {
                activeChild.Close();
                activeChild.Dispose();
                activeChild = null;
            }
            pnlContent.Controls.Clear();
            activeChild = child;
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(child);
            child.Show();
        }

        private void MoTaiKhoan()
        {
            if (!PhienDangNhap.LaQuanLy)
            {
                MessageBox.Show("Chức năng Quản lý tài khoản chỉ dành cho cấp Quản lý!", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MoFormCon(new frmTaiKhoan());
        }

        public void HienThiTrangChu()
        {
            if (activeChild != null)
            {
                activeChild.Close();
                activeChild.Dispose();
                activeChild = null;
            }
            pnlContent.Controls.Clear();

            DataTable dtDT = taoXml.loadDataGridView("DienThoai.xml");
            DataTable dtHD = taoXml.loadDataGridView("HoaDon.xml");
            DataTable dtKH = taoXml.loadDataGridView("KhachHang.xml");

            int soMauMay = dtDT.Rows.Count;
            int tongTonKho = 0;
            foreach (DataRow r in dtDT.Rows)
            {
                if (int.TryParse(r["SoLuong"]?.ToString(), out int sl)) tongTonKho += sl;
            }

            long tongDoanhThu = 0;
            foreach (DataRow r in dtHD.Rows)
            {
                if (long.TryParse(r["TongTien"]?.ToString(), out long tt)) tongDoanhThu += tt;
            }

            Panel header = UITheme.CreateHeaderBanner(
                "BẢNG ĐIỀU KHIỂN TRUNG TÂM - CỬA HÀNG ĐIỆN THOẠI DI ĐỘNG UTE MOBILE",
                "Tổng hợp dữ liệu thời gian thực từ các tệp XML: DienThoai.xml, HoaDon.xml, ChiTietHoaDon.xml, KhachHang.xml");

            Panel cardsRow = new Panel
            {
                Dock = DockStyle.Top,
                Height = 122,
                Padding = new Padding(16, 14, 16, 10)
            };

            cardsRow.Controls.Add(CreateKpiCard("DOANH THU HÓA ĐƠN", $"{tongDoanhThu:N0} đ", $"{dtHD.Rows.Count} hóa đơn đã thanh toán", UITheme.SuccessGreen, 760));
            cardsRow.Controls.Add(CreateKpiCard("KHÁCH HÀNG THÂN THIẾT", $"{dtKH.Rows.Count} khách hàng", "Lưu trữ chuẩn KhachHang.xml", UITheme.PurpleXslt, 512));
            cardsRow.Controls.Add(CreateKpiCard("TỔNG MÁY TỒN KHO", $"{tongTonKho} máy", "Sẵn sàng xuất bán tại quầy", UITheme.EditBlue, 264));
            cardsRow.Controls.Add(CreateKpiCard("DANH MỤC ĐIỆN THOẠI", $"{soMauMay} dòng máy", "Apple, Samsung, Xiaomi, OPPO...", UITheme.PrimaryDark, 16));

            Panel tablesContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 4, 16, 16)
            };

            GroupBox grpTopPhones = new GroupBox
            {
                Text = " Danh mục Điện thoại di động nổi bật trong kho (DienThoai.xml) ",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.PrimaryDark,
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };
            DataGridView dgvPreview = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleDataGridView(dgvPreview);
            dgvPreview.DataSource = dtDT;
            grpTopPhones.Controls.Add(dgvPreview);
            tablesContainer.Controls.Add(grpTopPhones);

            pnlContent.Controls.Add(tablesContainer);
            pnlContent.Controls.Add(cardsRow);
            pnlContent.Controls.Add(header);

            if (dgvPreview.Columns["DonGia"] != null)
            {
                dgvPreview.Columns["DonGia"].HeaderText = "Đơn giá (VNĐ)";
                dgvPreview.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                dgvPreview.Columns["DonGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvPreview.Columns["TenDT"] != null)
            {
                dgvPreview.Columns["TenDT"].HeaderText = "Tên điện thoại";
                dgvPreview.Columns["TenDT"].FillWeight = 160;
            }
        }

        private Panel CreateKpiCard(string title, string value, string note, Color accent, int left)
        {
            Panel card = new Panel
            {
                BackColor = Color.White,
                Location = new Point(left, 12),
                Size = new Size(236, 96),
                BorderStyle = BorderStyle.FixedSingle
            };
            Panel stripe = new Panel
            {
                Dock = DockStyle.Left,
                Width = 6,
                BackColor = accent
            };
            Label lTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = UITheme.TextMuted,
                AutoSize = true,
                Location = new Point(16, 10)
            };
            Label lVal = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                ForeColor = accent,
                AutoSize = true,
                Location = new Point(16, 33)
            };
            Label lNote = new Label
            {
                Text = note,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = UITheme.TextMuted,
                AutoSize = true,
                Location = new Point(16, 68)
            };
            card.Controls.AddRange(new Control[] { lTitle, lVal, lNote, stripe });
            return card;
        }

        private void DangXuat()
        {
            Hide();
            frmDangNhap login = new frmDangNhap();
            login.FormClosed += (s, e) => Close();
            login.Show();
        }
    }
}
