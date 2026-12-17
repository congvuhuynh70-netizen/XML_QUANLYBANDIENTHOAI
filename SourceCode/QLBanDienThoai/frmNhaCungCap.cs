using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLBanDienThoai.Class;

namespace QLBanDienThoai
{
    public class frmNhaCungCap : Form
    {
        private readonly TaoXML taoXml = new TaoXML();
        private readonly NhaCungCapClass nccBus = new NhaCungCapClass();
        private TextBox txtMaNCC, txtTenNCC, txtDiaChi, txtSDT, txtEmail, txtTimKiem;
        private ComboBox cboTrangThai;
        private DataGridView dgv;

        public frmNhaCungCap()
        {
            InitializeComponent();
            TaiDanhSach();
        }

        private void InitializeComponent()
        {
            Text = "Quản Lý Nhà Cung Cấp Điện Thoại";
            BackColor = UITheme.PageBg;
            Font = UITheme.RegularFont;
            Size = new Size(1040, 650);

            Panel header = UITheme.CreateHeaderBanner(
                "QUẢN LÝ NHÀ CUNG CẤP ĐIỆN THOẠI (NhaCungCap.xml)",
                "Quản lý đối tác phân phối (Apple VN, Samsung, Digiworld, OPPO, Synnex FPT), kiểm định NhaCungCap.xsd & XSLT");

            GroupBox grp = new GroupBox
            {
                Text = " Thông tin nhà cung cấp ",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.PrimaryDark,
                BackColor = Color.White,
                Dock = DockStyle.Top,
                Height = 148
            };

            txtMaNCC = AddField(grp, "Mã NCC:", 18, 28, 72, 115);
            txtTenNCC = AddField(grp, "Tên nhà cung cấp:", 220, 28, 122, 260);
            txtSDT = AddField(grp, "Số ĐT:", 625, 28, 58, 160);

            txtDiaChi = AddField(grp, "Địa chỉ:", 18, 66, 72, 345);
            txtEmail = AddField(grp, "Email:", 455, 66, 55, 210);

            Label lblTT = new Label { Text = "Trạng thái:", Font = UITheme.RegularFont, ForeColor = UITheme.TextPrimary, Location = new Point(735, 70), Size = new Size(76, 22) };
            cboTrangThai = new ComboBox { Font = UITheme.RegularFont, DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(814, 66), Size = new Size(145, 26) };
            cboTrangThai.Items.AddRange(new object[] { "Đang hợp tác", "Tạm ngưng" });
            cboTrangThai.SelectedIndex = 0;
            grp.Controls.AddRange(new Control[] { lblTT, cboTrangThai });

            Button btnMoi = UITheme.CreateButton("Mã mới", UITheme.NeutralGray, 94, 32);
            btnMoi.Location = new Point(18, 104);
            btnMoi.Click += (s, e) =>
            {
                txtMaNCC.Text = taoXml.TaoMaTuDong("NCC", "NhaCungCap.xml", "MaNCC");
                txtTenNCC.Clear();
                txtDiaChi.Clear();
                txtSDT.Clear();
                txtEmail.Clear();
                txtTenNCC.Focus();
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
                bool ok = taoXml.KiemTraHopLeXSD("NhaCungCap.xml", "NhaCungCap.xsd", out string msg);
                MessageBox.Show(msg, "Kiểm tra NhaCungCap.xsd", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            };

            Button btnXslt = UITheme.CreateButton("Hiển thị Web (XSLT)", UITheme.PurpleXslt, 168, 32);
            btnXslt.Location = new Point(574, 104);
            btnXslt.Click += (s, e) => taoXml.TimKiemXSLT(txtTimKiem.Text.Trim(), "NhaCungCap", "XSLTNhaCungCap", true);

            grp.Controls.AddRange(new Control[] { btnMoi, btnThem, btnSua, btnXoa, btnXsd, btnXslt });

            Panel searchBar = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.FromArgb(238, 245, 252) };
            Label lbl = new Label { Text = "Tìm kiếm XPath (Mã / Tên NCC / SĐT):", Font = UITheme.BoldFont, AutoSize = true, Location = new Point(18, 12) };
            txtTimKiem = new TextBox { Font = UITheme.RegularFont, Location = new Point(275, 9), Size = new Size(265, 26) };
            Button btnTim = UITheme.CreateButton("Tìm kiếm", UITheme.PrimaryBlue, 105, 28);
            btnTim.Location = new Point(550, 8);
            btnTim.Click += (s, e) =>
            {
                string kw = txtTimKiem.Text.Trim().Replace("'", "");
                if (string.IsNullOrEmpty(kw)) { TaiDanhSach(); return; }
                dgv.DataSource = taoXml.TimKiemXPath("NhaCungCap.xml",
                    $"/NewDataSet/NhaCungCap[contains(MaNCC,'{kw}') or contains(TenNCC,'{kw}') or contains(SDT,'{kw}')]");
            };
            Button btnAll = UITheme.CreateButton("Tất cả", UITheme.NeutralGray, 90, 28);
            btnAll.Location = new Point(664, 8);
            btnAll.Click += (s, e) => { txtTimKiem.Clear(); TaiDanhSach(); };
            searchBar.Controls.AddRange(new Control[] { lbl, txtTimKiem, btnTim, btnAll });

            Panel gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
            dgv = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleDataGridView(dgv);
            dgv.SelectionChanged += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                txtMaNCC.Text = dgv.CurrentRow.Cells["MaNCC"].Value?.ToString();
                txtTenNCC.Text = dgv.CurrentRow.Cells["TenNCC"].Value?.ToString();
                txtDiaChi.Text = dgv.CurrentRow.Cells["DiaChi"].Value?.ToString();
                txtSDT.Text = dgv.CurrentRow.Cells["SDT"].Value?.ToString();
                txtEmail.Text = dgv.CurrentRow.Cells["Email"].Value?.ToString();
                cboTrangThai.Text = dgv.CurrentRow.Cells["TrangThai"].Value?.ToString();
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
            dgv.DataSource = nccBus.TaiDanhSach();
            if (dgv.Columns["MaNCC"] != null) dgv.Columns["MaNCC"].HeaderText = "Mã NCC";
            if (dgv.Columns["TenNCC"] != null) { dgv.Columns["TenNCC"].HeaderText = "Tên nhà cung cấp"; dgv.Columns["TenNCC"].FillWeight = 160; }
            if (dgv.Columns["DiaChi"] != null) { dgv.Columns["DiaChi"].HeaderText = "Địa chỉ trụ sở"; dgv.Columns["DiaChi"].FillWeight = 175; }
            if (dgv.Columns["SDT"] != null) dgv.Columns["SDT"].HeaderText = "Số điện thoại";
            if (dgv.Columns["Email"] != null) dgv.Columns["Email"].HeaderText = "Email";
            if (dgv.Columns["TrangThai"] != null) dgv.Columns["TrangThai"].HeaderText = "Trạng thái";
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            string ma = txtMaNCC.Text.Trim();
            if (string.IsNullOrEmpty(ma) || string.IsNullOrWhiteSpace(txtTenNCC.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã và Tên nhà cung cấp!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (nccBus.KiemTraTonTai(ma))
            {
                MessageBox.Show("Mã nhà cung cấp đã tồn tại!", "Trùng khóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            nccBus.ThemNCC(ma, txtTenNCC.Text, txtDiaChi.Text, txtSDT.Text, txtEmail.Text, cboTrangThai.Text);
            TaiDanhSach();
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            string ma = txtMaNCC.Text.Trim();
            if (!nccBus.KiemTraTonTai(ma)) return;
            nccBus.SuaNCC(ma, txtTenNCC.Text, txtDiaChi.Text, txtSDT.Text, txtEmail.Text, cboTrangThai.Text);
            TaiDanhSach();
            MessageBox.Show("Đã cập nhật thông tin nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaNCC.Text.Trim();
            if (taoXml.KiemTraTonTai("DienThoai.xml", "MaNCC", ma) || taoXml.KiemTraTonTai("PhieuNhap.xml", "MaNCC", ma))
            {
                MessageBox.Show("Nhà cung cấp đang có sản phẩm hoặc phiếu nhập liên kết, không thể xóa!", "Ràng buộc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"Xóa nhà cung cấp '{ma}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                nccBus.XoaNCC(ma);
                TaiDanhSach();
            }
        }
    }
}
