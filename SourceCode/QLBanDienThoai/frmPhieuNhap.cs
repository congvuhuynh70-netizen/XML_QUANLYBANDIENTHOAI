using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;

namespace QLBanDienThoai
{
    public class frmPhieuNhap : Form
    {
        private readonly TaoXML taoXml = new TaoXML();
        private TextBox txtMaPN, txtNgayNhap, txtGhiChu, txtDonGiaNhap, txtSoLuongNhap;
        private ComboBox cboNhaCungCap, cboNhanVien, cboDienThoai;
        private Label lblTongTien;
        private DataGridView dgvPhieuNhap, dgvChiTiet;

        public frmPhieuNhap()
        {
            InitializeComponent();
            TaiComboBox();
            TaiDanhSachPhieuNhap();
        }

        private void InitializeComponent()
        {
            Text = "Quản Lý Phiếu Nhập Kho Điện Thoại";
            BackColor = UITheme.PageBg;
            Font = UITheme.RegularFont;
            Size = new Size(1040, 650);

            Panel header = UITheme.CreateHeaderBanner(
                "QUẢN LÝ PHIẾU NHẬP KHO ĐIỆN THOẠI (PhieuNhap.xml - ChiTietPhieuNhap.xml)",
                "Lập phiếu nhập lô hàng mới từ Nhà cung cấp, tự động cộng dồn tồn kho DienThoai.xml và xuất báo cáo XSLT");

            Panel topContainer = new Panel
            {
                Dock = DockStyle.Top,
                Height = 205,
                Padding = new Padding(12, 6, 12, 6)
            };

            GroupBox grpPN = new GroupBox
            {
                Text = " 1. Thông tin Phiếu nhập kho (PhieuNhap.xml) ",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.PrimaryDark,
                BackColor = Color.White,
                Dock = DockStyle.Left,
                Width = 515
            };

            txtMaPN = AddField(grpPN, "Mã PN:", 14, 28, 72, 115);
            txtNgayNhap = AddField(grpPN, "Ngày nhập:", 220, 28, 80, 190);
            txtNgayNhap.Text = DateTime.Now.ToString("yyyy-MM-dd");

            cboNhaCungCap = AddCombo(grpPN, "Nhà CC:", 14, 64, 72, 185);
            cboNhanVien = AddCombo(grpPN, "Nhân viên:", 278, 64, 78, 134);

            txtGhiChu = AddField(grpPN, "Ghi chú:", 14, 100, 72, 245);
            lblTongTien = new Label
            {
                Text = "Tổng: 0 đ",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = UITheme.SuccessGreen,
                AutoSize = true,
                Location = new Point(340, 103)
            };
            grpPN.Controls.Add(lblTongTien);

            Button btnMaMoi = UITheme.CreateButton("PN mới", UITheme.NeutralGray, 84, 32);
            btnMaMoi.Location = new Point(14, 144);
            btnMaMoi.Click += (s, e) =>
            {
                txtMaPN.Text = taoXml.TaoMaTuDong("PN", "PhieuNhap.xml", "MaPN");
                txtNgayNhap.Text = DateTime.Now.ToString("yyyy-MM-dd");
                txtGhiChu.Text = "Nhập lô hàng chính hãng";
                lblTongTien.Text = "Tổng: 0 đ";
            };

            Button btnTaoPN = UITheme.CreateButton("Tạo PN", UITheme.SuccessGreen, 88, 32);
            btnTaoPN.Location = new Point(104, 144);
            btnTaoPN.Click += BtnTaoPN_Click;

            Button btnXoaPN = UITheme.CreateButton("Xóa PN", UITheme.DangerRed, 86, 32);
            btnXoaPN.Location = new Point(198, 144);
            btnXoaPN.Click += BtnXoaPN_Click;

            Button btnInDSPN = UITheme.CreateButton("In DS PN (XSLT)", UITheme.PurpleXslt, 145, 32);
            btnInDSPN.Location = new Point(292, 144);
            btnInDSPN.Click += (s, e) => taoXml.TimKiemXSLT("", "PhieuNhap", "XSLTPhieuNhap", true);

            grpPN.Controls.AddRange(new Control[] { btnMaMoi, btnTaoPN, btnXoaPN, btnInDSPN });

            GroupBox grpCT = new GroupBox
            {
                Text = " 2. Chi tiết lô điện thoại nhập kho (ChiTietPhieuNhap.xml) ",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.PrimaryDark,
                BackColor = Color.White,
                Dock = DockStyle.Fill
            };

            cboDienThoai = AddCombo(grpCT, "Điện thoại:", 16, 30, 82, 365);
            cboDienThoai.SelectedIndexChanged += CboDienThoai_SelectedIndexChanged;

            txtDonGiaNhap = AddField(grpCT, "Giá nhập:", 16, 68, 82, 150);
            txtSoLuongNhap = AddField(grpCT, "SL nhập:", 270, 68, 68, 125);
            txtSoLuongNhap.Text = "10";

            Button btnThemSP = UITheme.CreateButton("Nhập vào kho", UITheme.EditBlue, 130, 34);
            btnThemSP.Location = new Point(16, 142);
            btnThemSP.Click += BtnThemSP_Click;

            Button btnXoaSP = UITheme.CreateButton("Xóa dòng CT", UITheme.DangerRed, 120, 34);
            btnXoaSP.Location = new Point(154, 142);
            btnXoaSP.Click += BtnXoaSP_Click;

            Button btnInCT = UITheme.CreateButton("In Chi Tiết (XSLT)", UITheme.TealXsd, 168, 34);
            btnInCT.Location = new Point(282, 142);
            btnInCT.Click += (s, e) => taoXml.TimKiemXSLT(txtMaPN.Text.Trim(), "ChiTietPhieuNhap", "XSLTChiTietPhieuNhap", true);

            grpCT.Controls.AddRange(new Control[] { btnThemSP, btnXoaSP, btnInCT });

            Panel spacer = new Panel { Dock = DockStyle.Left, Width = 10 };
            topContainer.Controls.Add(grpCT);
            topContainer.Controls.Add(spacer);
            topContainer.Controls.Add(grpPN);

            SplitContainer split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                Padding = new Padding(12, 4, 12, 12)
            };
            Load += (s, e) => { if (split.Width > 200) split.SplitterDistance = (int)(split.Width * 0.54); };
            SizeChanged += (s, e) => { if (split.Width > 200) split.SplitterDistance = (int)(split.Width * 0.54); };

            GroupBox grpGridPN = new GroupBox
            {
                Text = " Danh sách Phiếu nhập hàng ",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.PrimaryDark,
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Padding = new Padding(8)
            };
            dgvPhieuNhap = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleDataGridView(dgvPhieuNhap);
            dgvPhieuNhap.SelectionChanged += DgvPhieuNhap_SelectionChanged;
            grpGridPN.Controls.Add(dgvPhieuNhap);

            GroupBox grpGridCT = new GroupBox
            {
                Text = " Chi tiết dòng máy nhập của Phiếu đang chọn ",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.PrimaryDark,
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Padding = new Padding(8)
            };
            dgvChiTiet = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleDataGridView(dgvChiTiet);
            grpGridCT.Controls.Add(dgvChiTiet);

            split.Panel1.Controls.Add(grpGridPN);
            split.Panel2.Controls.Add(grpGridCT);

            Controls.Add(split);
            Controls.Add(topContainer);
            Controls.Add(header);
        }

        private TextBox AddField(Control parent, string label, int x, int y, int lw, int tw)
        {
            Label lbl = new Label { Text = label, Font = UITheme.RegularFont, ForeColor = UITheme.TextPrimary, Location = new Point(x, y + 4), Size = new Size(lw, 22) };
            TextBox txt = new TextBox { Font = UITheme.RegularFont, Location = new Point(x + lw, y), Size = new Size(tw, 26) };
            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
            return txt;
        }

        private ComboBox AddCombo(Control parent, string label, int x, int y, int lw, int cw)
        {
            Label lbl = new Label { Text = label, Font = UITheme.RegularFont, ForeColor = UITheme.TextPrimary, Location = new Point(x, y + 4), Size = new Size(lw, 22) };
            ComboBox cbo = new ComboBox { Font = UITheme.RegularFont, DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(x + lw, y), Size = new Size(cw, 26) };
            parent.Controls.Add(lbl);
            parent.Controls.Add(cbo);
            return cbo;
        }

        private void TaiComboBox()
        {
            cboNhaCungCap.DataSource = taoXml.loadDataGridView("NhaCungCap.xml");
            cboNhaCungCap.DisplayMember = "TenNCC";
            cboNhaCungCap.ValueMember = "MaNCC";

            cboNhanVien.DataSource = taoXml.loadDataGridView("NhanVien.xml");
            cboNhanVien.DisplayMember = "MaNV";
            cboNhanVien.ValueMember = "MaNV";

            cboDienThoai.DataSource = taoXml.loadDataGridView("DienThoai.xml");
            cboDienThoai.DisplayMember = "TenDT";
            cboDienThoai.ValueMember = "MaDT";
            CboDienThoai_SelectedIndexChanged(null, EventArgs.Empty);
        }

        private void CboDienThoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDienThoai.SelectedValue == null) return;
            string maDT = cboDienThoai.SelectedValue.ToString();
            string giaBan = taoXml.LayGiaTri("DienThoai.xml", "MaDT", maDT, "DonGia");
            if (long.TryParse(giaBan, out long g))
            {
                txtDonGiaNhap.Text = ((long)(g * 0.85)).ToString();
            }
        }

        public void TaiDanhSachPhieuNhap()
        {
            dgvPhieuNhap.DataSource = taoXml.loadDataGridView("PhieuNhap.xml");
            if (dgvPhieuNhap.Columns["MaPN"] != null) dgvPhieuNhap.Columns["MaPN"].HeaderText = "Mã PN";
            if (dgvPhieuNhap.Columns["MaNCC"] != null) dgvPhieuNhap.Columns["MaNCC"].HeaderText = "Mã NCC";
            if (dgvPhieuNhap.Columns["MaNV"] != null) dgvPhieuNhap.Columns["MaNV"].HeaderText = "Mã NV";
            if (dgvPhieuNhap.Columns["NgayNhap"] != null) dgvPhieuNhap.Columns["NgayNhap"].HeaderText = "Ngày nhập";
            if (dgvPhieuNhap.Columns["TongTien"] != null)
            {
                dgvPhieuNhap.Columns["TongTien"].HeaderText = "Tổng tiền nhập";
                dgvPhieuNhap.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                dgvPhieuNhap.Columns["TongTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvPhieuNhap.Columns["GhiChu"] != null) dgvPhieuNhap.Columns["GhiChu"].HeaderText = "Ghi chú";
        }

        private void DgvPhieuNhap_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPhieuNhap.CurrentRow == null) return;
            DataGridViewRow r = dgvPhieuNhap.CurrentRow;
            string maPN = r.Cells["MaPN"].Value?.ToString();
            txtMaPN.Text = maPN;
            cboNhaCungCap.SelectedValue = r.Cells["MaNCC"].Value?.ToString() ?? "";
            cboNhanVien.SelectedValue = r.Cells["MaNV"].Value?.ToString() ?? "";
            txtNgayNhap.Text = r.Cells["NgayNhap"].Value?.ToString();
            txtGhiChu.Text = r.Cells["GhiChu"].Value?.ToString();
            if (long.TryParse(r.Cells["TongTien"].Value?.ToString(), out long tt))
                lblTongTien.Text = $"Tổng: {tt:N0} đ";

            TaiChiTiet(maPN);
        }

        private void TaiChiTiet(string maPN)
        {
            dgvChiTiet.DataSource = taoXml.TimKiemXPath("ChiTietPhieuNhap.xml", $"/NewDataSet/ChiTietPhieuNhap[MaPN='{maPN}']");
            if (dgvChiTiet.Columns["MaPN"] != null) dgvChiTiet.Columns["MaPN"].HeaderText = "Mã PN";
            if (dgvChiTiet.Columns["MaDT"] != null) dgvChiTiet.Columns["MaDT"].HeaderText = "Mã ĐT";
            if (dgvChiTiet.Columns["SoLuongNhap"] != null)
            {
                dgvChiTiet.Columns["SoLuongNhap"].HeaderText = "SL Nhập";
                dgvChiTiet.Columns["SoLuongNhap"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvChiTiet.Columns["DonGiaNhap"] != null)
            {
                dgvChiTiet.Columns["DonGiaNhap"].HeaderText = "Giá nhập";
                dgvChiTiet.Columns["DonGiaNhap"].DefaultCellStyle.Format = "N0";
                dgvChiTiet.Columns["DonGiaNhap"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvChiTiet.Columns["ThanhTien"] != null)
            {
                dgvChiTiet.Columns["ThanhTien"].HeaderText = "Thành tiền";
                dgvChiTiet.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                dgvChiTiet.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void CapNhatTongTienPN(string maPN)
        {
            DataTable dtCT = taoXml.TimKiemXPath("ChiTietPhieuNhap.xml", $"/NewDataSet/ChiTietPhieuNhap[MaPN='{maPN}']");
            long tong = 0;
            foreach (DataRow r in dtCT.Rows)
            {
                if (long.TryParse(r["ThanhTien"]?.ToString(), out long tt)) tong += tt;
            }

            DataTable dtPN = taoXml.TimKiemXPath("PhieuNhap.xml", $"/NewDataSet/PhieuNhap[MaPN='{maPN}']");
            if (dtPN.Rows.Count > 0)
            {
                DataRow pn = dtPN.Rows[0];
                string inner = $"<MaPN>{TaoXML.EscapeXml(maPN)}</MaPN>" +
                               $"<MaNCC>{TaoXML.EscapeXml(pn["MaNCC"].ToString())}</MaNCC>" +
                               $"<MaNV>{TaoXML.EscapeXml(pn["MaNV"].ToString())}</MaNV>" +
                               $"<NgayNhap>{TaoXML.EscapeXml(pn["NgayNhap"].ToString())}</NgayNhap>" +
                               $"<TongTien>{tong}</TongTien>" +
                               $"<GhiChu>{TaoXML.EscapeXml(pn["GhiChu"].ToString())}</GhiChu>";
                taoXml.Sua("PhieuNhap.xml", $"PhieuNhap[MaPN='{maPN}']", inner, "PhieuNhap");
            }
        }

        private void CongTonKhoDienThoai(string maDT, int delta)
        {
            string path = taoXml.ResolveXmlPath("DienThoai.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);
            XmlNode node = doc.SelectSingleNode($"/NewDataSet/DienThoai[MaDT='{maDT}']");
            if (node != null && node["SoLuong"] != null && int.TryParse(node["SoLuong"].InnerText, out int sl))
            {
                node["SoLuong"].InnerText = Math.Max(0, sl + delta).ToString();
                doc.Save(path);
            }
        }

        private void BtnTaoPN_Click(object sender, EventArgs e)
        {
            string maPN = txtMaPN.Text.Trim();
            if (string.IsNullOrEmpty(maPN) || taoXml.KiemTraTonTai("PhieuNhap.xml", "MaPN", maPN))
            {
                MessageBox.Show("Mã phiếu nhập trống hoặc đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string maNCC = cboNhaCungCap.SelectedValue?.ToString() ?? "NCC001";
            string maNV = cboNhanVien.SelectedValue?.ToString() ?? "NV001";
            string xml = $"<PhieuNhap><MaPN>{TaoXML.EscapeXml(maPN)}</MaPN><MaNCC>{TaoXML.EscapeXml(maNCC)}</MaNCC>" +
                         $"<MaNV>{TaoXML.EscapeXml(maNV)}</MaNV><NgayNhap>{TaoXML.EscapeXml(txtNgayNhap.Text)}</NgayNhap>" +
                         $"<TongTien>0</TongTien><GhiChu>{TaoXML.EscapeXml(txtGhiChu.Text)}</GhiChu></PhieuNhap>";
            taoXml.Them("PhieuNhap.xml", xml);
            TaiDanhSachPhieuNhap();
        }

        private void BtnXoaPN_Click(object sender, EventArgs e)
        {
            string maPN = txtMaPN.Text.Trim();
            if (string.IsNullOrEmpty(maPN)) return;
            if (MessageBox.Show($"Xóa phiếu nhập '{maPN}' và chi tiết liên quan?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                taoXml.Xoa("ChiTietPhieuNhap.xml", $"ChiTietPhieuNhap[MaPN='{maPN}']");
                taoXml.Xoa("PhieuNhap.xml", $"PhieuNhap[MaPN='{maPN}']");
                TaiDanhSachPhieuNhap();
            }
        }

        private void BtnThemSP_Click(object sender, EventArgs e)
        {
            string maPN = txtMaPN.Text.Trim();
            if (!taoXml.KiemTraTonTai("PhieuNhap.xml", "MaPN", maPN) || cboDienThoai.SelectedValue == null) return;
            string maDT = cboDienThoai.SelectedValue.ToString();
            if (!int.TryParse(txtSoLuongNhap.Text.Trim(), out int sl) || sl <= 0) return;
            if (!long.TryParse(txtDonGiaNhap.Text.Trim().Replace(",", ""), out long gia) || gia < 0) return;

            long thanhTien = sl * gia;
            DataTable existing = taoXml.TimKiemXPath("ChiTietPhieuNhap.xml", $"/NewDataSet/ChiTietPhieuNhap[MaPN='{maPN}' and MaDT='{maDT}']");
            if (existing.Rows.Count > 0)
            {
                int slMoi = int.Parse(existing.Rows[0]["SoLuongNhap"].ToString()) + sl;
                string inner = $"<MaPN>{maPN}</MaPN><MaDT>{maDT}</MaDT><SoLuongNhap>{slMoi}</SoLuongNhap><DonGiaNhap>{gia}</DonGiaNhap><ThanhTien>{slMoi * gia}</ThanhTien>";
                taoXml.Sua("ChiTietPhieuNhap.xml", $"ChiTietPhieuNhap[MaPN='{maPN}' and MaDT='{maDT}']", inner, "ChiTietPhieuNhap");
            }
            else
            {
                string node = $"<ChiTietPhieuNhap><MaPN>{maPN}</MaPN><MaDT>{maDT}</MaDT><SoLuongNhap>{sl}</SoLuongNhap><DonGiaNhap>{gia}</DonGiaNhap><ThanhTien>{thanhTien}</ThanhTien></ChiTietPhieuNhap>";
                taoXml.Them("ChiTietPhieuNhap.xml", node);
            }

            CongTonKhoDienThoai(maDT, sl);
            CapNhatTongTienPN(maPN);
            TaiDanhSachPhieuNhap();
            TaiChiTiet(maPN);
        }

        private void BtnXoaSP_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null) return;
            string maPN = dgvChiTiet.CurrentRow.Cells["MaPN"].Value?.ToString();
            string maDT = dgvChiTiet.CurrentRow.Cells["MaDT"].Value?.ToString();
            taoXml.Xoa("ChiTietPhieuNhap.xml", $"ChiTietPhieuNhap[MaPN='{maPN}' and MaDT='{maDT}']");
            CapNhatTongTienPN(maPN);
            TaiDanhSachPhieuNhap();
            TaiChiTiet(maPN);
        }
    }
}
