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
            Size = new Size(1280, 780);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UITheme.PageBg;
            Font = UITheme.RegularFont;

            MenuStrip menu = new MenuStrip
            {
                BackColor = Color.White,
                Font = UITheme.RegularFont
            };
            ToolStripMenuItem mnuHeThong = new ToolStripMenuItem("Hệ thống");
            mnuHeThong.DropDownItems.Add("Trang chủ tổng quan", null, (s, e) => HienThiTrangChu());
            mnuHeThong.DropDownItems.Add("Chấm công đi làm & Đổi mật khẩu", null, (s, e) => MoFormCon(new frmChamCongDoiMK()));
            mnuHeThong.DropDownItems.Add("Đồng bộ SQL <-> XML & Kiểm tra 10 XSD", null, (s, e) => MoFormCon(new frmDongBoCSDL()));
            mnuHeThong.DropDownItems.Add(new ToolStripSeparator());
            mnuHeThong.DropDownItems.Add("Đăng xuất", null, (s, e) => DangXuat());
            mnuHeThong.DropDownItems.Add("Thoát chương trình", null, (s, e) => Application.Exit());

            ToolStripMenuItem mnuQuanLy = new ToolStripMenuItem("Quản lý kinh doanh && kho");
            mnuQuanLy.DropDownItems.Add("Quản lý Sản phẩm Điện thoại", null, (s, e) => MoFormCon(new frmDienThoai()));
            mnuQuanLy.DropDownItems.Add("Quản lý Nhà cung cấp", null, (s, e) => MoFormCon(new frmNhaCungCap()));
            mnuQuanLy.DropDownItems.Add("Quản lý Phiếu nhập kho", null, (s, e) => MoFormCon(new frmPhieuNhap()));
            mnuQuanLy.DropDownItems.Add("Quản lý Hóa đơn & Bán hàng", null, (s, e) => MoFormCon(new frmHoaDon()));
            mnuQuanLy.DropDownItems.Add("Quản lý Khách hàng", null, (s, e) => MoFormCon(new frmKhachHang()));

            ToolStripMenuItem mnuNhanSu = new ToolStripMenuItem("Quản lý nhân sự");
            mnuNhanSu.DropDownItems.Add("Quản lý Nhân viên", null, (s, e) => MoFormCon(new frmNhanVien()));
            mnuNhanSu.DropDownItems.Add("Quản lý Tài khoản & Phân quyền", null, (s, e) => MoTaiKhoan());
            mnuNhanSu.DropDownItems.Add("Chấm công nhân viên", null, (s, e) => MoFormCon(new frmChamCongDoiMK()));

            ToolStripMenuItem mnuBaoCao = new ToolStripMenuItem("Báo cáo Web XSLT");
            mnuBaoCao.DropDownItems.Add("Trung tâm Tìm kiếm & Xuất báo cáo Web (10 XSLT)", null, (s, e) => MoFormCon(new frmTimKiemXSLT()));
            mnuBaoCao.DropDownItems.Add("Xuất nhanh DS Điện thoại ra trình duyệt", null, (s, e) => taoXml.TimKiemXSLT("", "DienThoai", "XSLTDienThoai", true));
            mnuBaoCao.DropDownItems.Add("Xuất nhanh DS Hóa đơn ra trình duyệt", null, (s, e) => taoXml.TimKiemXSLT("", "HoaDon", "XSLTHoaDon", true));
            mnuBaoCao.DropDownItems.Add("Xuất nhanh DS Phiếu nhập ra trình duyệt", null, (s, e) => taoXml.TimKiemXSLT("", "PhieuNhap", "XSLTPhieuNhap", true));

            ToolStripMenuItem mnuGioiThieu = new ToolStripMenuItem("Thông tin đề tài");
            mnuGioiThieu.Click += (s, e) =>
            {
                MessageBox.Show(
                    "ĐỒ ÁN CUỐI KỲ HỌC PHẦN: CÔNG NGHỆ XML\n" +
                    "Đề tài: Ứng dụng XML trong Quản Lý Bán Điện Thoại Di Động\n\n" +
                    "Sinh viên thực hiện:\n" +
                    "1. Phạm Hữu Nguyên - MSSV: 23115053122327 (TK)\n" +
                    "2. Huỳnh Công Vũ   - MSSV: 2415053122151\n\n" +
                    "Trường Đại học Sư phạm Kỹ thuật - Đại học Đà Nẵng",
                    "Thông tin nhóm thực hiện", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            menu.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuQuanLy, mnuNhanSu, mnuBaoCao, mnuGioiThieu });

            Panel topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 62,
                BackColor = UITheme.PrimaryDark
            };

            PictureBox logo = new PictureBox
            {
                Image = UITheme.DrawPhoneLogo(44),
                Size = new Size(44, 44),
                Location = new Point(16, 9),
                SizeMode = PictureBoxSizeMode.StretchImage
            };

            Label lblAppTitle = new Label
            {
                Text = "UTE MOBILE - HỆ THỐNG QUẢN LÝ BÁN ĐIỆN THOẠI DI ĐỘNG ỨNG DỤNG XML",
                UseMnemonic = false,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(72, 9)
            };

            Label lblTeam = new Label
            {
                Text = "Sinh viên thực hiện: Phạm Hữu Nguyên - 23115053122327 (TK)   |   Huỳnh Công Vũ - 2415053122151",
                UseMnemonic = false,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(191, 219, 254),
                AutoSize = true,
                Location = new Point(74, 36)
            };

            lblUserStatus = new Label
            {
                Text = $"Xin chào: {PhienDangNhap.HoTen} ({PhienDangNhap.Quyen})",
                UseMnemonic = false,
                Font = UITheme.BoldFont,
                ForeColor = Color.FromArgb(254, 240, 138),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(940, 21)
            };

            topBar.Controls.AddRange(new Control[] { logo, lblAppTitle, lblTeam, lblUserStatus });

            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = UITheme.HeaderDark,
                Padding = new Padding(10, 10, 10, 10)
            };

            int y = 10;
            int stepY = 42;
            AddNavButton("Trang Chủ Tổng Quan", y, () => HienThiTrangChu()); y += stepY;
            AddNavButton("Sản Phẩm Điện Thoại", y, () => MoFormCon(new frmDienThoai())); y += stepY;
            AddNavButton("Quản Lý Nhà Cung Cấp", y, () => MoFormCon(new frmNhaCungCap())); y += stepY;
            AddNavButton("Phiếu Nhập Kho ĐT", y, () => MoFormCon(new frmPhieuNhap())); y += stepY;
            AddNavButton("Hóa Đơn & Bán Hàng", y, () => MoFormCon(new frmHoaDon())); y += stepY;
            AddNavButton("Quản Lý Khách Hàng", y, () => MoFormCon(new frmKhachHang())); y += stepY;
            AddNavButton("Quản Lý Nhân Viên", y, () => MoFormCon(new frmNhanVien())); y += stepY;
            AddNavButton("Tài Khoản & Quyền", y, () => MoTaiKhoan()); y += stepY;
            AddNavButton("Chấm Công & Đổi MK", y, () => MoFormCon(new frmChamCongDoiMK())); y += stepY;
            AddNavButton("Báo Cáo Web (XSLT)", y, () => MoFormCon(new frmTimKiemXSLT())); y += stepY;
            AddNavButton("Đồng Bộ SQL & XSD", y, () => MoFormCon(new frmDongBoCSDL())); y += stepY + 8;

            Button btnLogout = UITheme.CreateButton("Đăng Xuất", UITheme.DangerRed, 200, 36);
            btnLogout.Location = new Point(10, y);
            btnLogout.Click += (s, e) => DangXuat();
            pnlSidebar.Controls.Add(btnLogout);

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
                Size = new Size(200, 36),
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
            DataTable dtPN = taoXml.loadDataGridView("PhieuNhap.xml");
            DataTable dtNCC = taoXml.loadDataGridView("NhaCungCap.xml");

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

            long tongVonNhap = 0;
            foreach (DataRow r in dtPN.Rows)
            {
                if (long.TryParse(r["TongTien"]?.ToString(), out long tn)) tongVonNhap += tn;
            }

            Panel header = UITheme.CreateHeaderBanner(
                "BẢNG ĐIỀU KHIỂN TRUNG TÂM - CỬA HÀNG ĐIỆN THOẠI DI ĐỘNG UTE MOBILE",
                "Tổng hợp dữ liệu thời gian thực từ 10 tệp XML: DienThoai, NhaCungCap, PhieuNhap, HoaDon, KhachHang, NhanVien, ChamCong...");

            Panel cardsRow = new Panel
            {
                Dock = DockStyle.Top,
                Height = 122,
                Padding = new Padding(16, 14, 16, 10)
            };

            cardsRow.Controls.Add(CreateKpiCard("DOANH THU BÁN HÀNG", $"{tongDoanhThu:N0} đ", $"{dtHD.Rows.Count} hóa đơn xuất bán", UITheme.SuccessGreen, 766));
            cardsRow.Controls.Add(CreateKpiCard("TỔNG GIÁ TRỊ NHẬP KHO", $"{tongVonNhap:N0} đ", $"{dtPN.Rows.Count} phiếu nhập / {dtNCC.Rows.Count} nhà CC", UITheme.PurpleXslt, 516));
            cardsRow.Controls.Add(CreateKpiCard("TỔNG MÁY TỒN KHO", $"{tongTonKho} máy", "Sẵn sàng xuất bán tại quầy", UITheme.EditBlue, 266));
            cardsRow.Controls.Add(CreateKpiCard("DANH MỤC ĐIỆN THOẠI", $"{dtDT.Rows.Count} dòng máy", "Apple, Samsung, Xiaomi, OPPO...", UITheme.PrimaryDark, 16));

            Panel tablesContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 4, 16, 16)
            };

            GroupBox grpTopPhones = new GroupBox
            {
                Text = " Danh mục Sản phẩm Điện thoại di động & Cấu hình chi tiết trong kho (DienThoai.xml) ",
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
                dgvPreview.Columns["TenDT"].FillWeight = 155;
            }
            if (dgvPreview.Columns["HinhAnh"] != null) dgvPreview.Columns["HinhAnh"].Visible = false;
        }

        private Panel CreateKpiCard(string title, string value, string note, Color accent, int left)
        {
            Panel card = new Panel
            {
                BackColor = Color.White,
                Location = new Point(left, 12),
                Size = new Size(238, 96),
                BorderStyle = BorderStyle.FixedSingle
            };
            Panel stripe = new Panel { Dock = DockStyle.Left, Width = 6, BackColor = accent };
            Label lTitle = new Label { Text = title, UseMnemonic = false, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = UITheme.TextMuted, AutoSize = true, Location = new Point(14, 10) };
            Label lVal = new Label { Text = value, UseMnemonic = false, Font = new Font("Segoe UI", 12.5F, FontStyle.Bold), ForeColor = accent, AutoSize = true, Location = new Point(14, 34) };
            Label lNote = new Label { Text = note, UseMnemonic = false, Font = new Font("Segoe UI", 8.5F), ForeColor = UITheme.TextMuted, AutoSize = true, Location = new Point(14, 68) };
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
