using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QLBanDienThoai
{
    public class frmHoaDon : Form
    {
        private readonly TaoXML taoXml = new TaoXML();
        private TextBox txtMaHD, txtNgayLap, txtGhiChu, txtDonGiaBan, txtSoLuongMua;
        private ComboBox cboNhanVien, cboKhachHang, cboDienThoai;
        private Label lblTongTien;
        private DataGridView dgvHoaDon, dgvChiTiet;

        public frmHoaDon()
        {
            InitializeComponent();
            TaiComboBox();
            TaiDanhSachHoaDon();
        }

        private void InitializeComponent()
        {
            Text = "Quản Lý Hóa Đơn & Chi Tiết Bán Hàng";
            BackColor = UITheme.PageBg;
            Font = UITheme.RegularFont;
            Size = new Size(1040, 650);

            Panel header = UITheme.CreateHeaderBanner(
                "QUẢN LÝ HÓA ĐƠN & CHI TIẾT BÁN ĐIỆN THOẠI (HoaDon.xml - ChiTietHoaDon.xml)",
                "Lập hóa đơn mới, thêm sản phẩm vào hóa đơn, tự động tính tổng tiền, trừ tồn kho XML và in báo cáo XSLT");

            Panel topContainer = new Panel
            {
                Dock = DockStyle.Top,
                Height = 205,
                Padding = new Padding(12, 6, 12, 6)
            };

            GroupBox grpHD = new GroupBox
            {
                Text = " 1. Thông tin Hóa đơn (HoaDon.xml) ",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.PrimaryDark,
                BackColor = Color.White,
                Dock = DockStyle.Left,
                Width = 515
            };

            txtMaHD = AddField(grpHD, "Mã HĐ:", 14, 28, 72, 120);
            txtNgayLap = AddField(grpHD, "Ngày lập:", 225, 28, 74, 195);
            txtNgayLap.Text = DateTime.Now.ToString("yyyy-MM-dd");

            cboNhanVien = AddCombo(grpHD, "Nhân viên:", 14, 64, 72, 185);
            cboKhachHang = AddCombo(grpHD, "Khách hàng:", 280, 64, 84, 130);

            txtGhiChu = AddField(grpHD, "Ghi chú:", 14, 100, 72, 260);
            lblTongTien = new Label
            {
                Text = "Tổng: 0 đ",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = UITheme.DangerRed,
                AutoSize = true,
                Location = new Point(352, 103)
            };
            grpHD.Controls.Add(lblTongTien);

            Button btnMaHDMoi = UITheme.CreateButton("HĐ mới", UITheme.NeutralGray, 84, 32);
            btnMaHDMoi.Location = new Point(14, 144);
            btnMaHDMoi.Click += (s, e) =>
            {
                txtMaHD.Text = taoXml.TaoMaTuDong("HD", "HoaDon.xml", "MaHD");
                txtNgayLap.Text = DateTime.Now.ToString("yyyy-MM-dd");
                txtGhiChu.Text = "Thanh toán tại quầy";
                lblTongTien.Text = "Tổng: 0 đ";
            };

            Button btnTaoHD = UITheme.CreateButton("Tạo HĐ", UITheme.SuccessGreen, 88, 32);
            btnTaoHD.Location = new Point(104, 144);
            btnTaoHD.Click += BtnTaoHD_Click;

            Button btnXoaHD = UITheme.CreateButton("Xóa HĐ", UITheme.DangerRed, 86, 32);
            btnXoaHD.Location = new Point(198, 144);
            btnXoaHD.Click += BtnXoaHD_Click;

            Button btnInDSHD = UITheme.CreateButton("In DS HĐ (XSLT)", UITheme.PurpleXslt, 145, 32);
            btnInDSHD.Location = new Point(292, 144);
            btnInDSHD.Click += (s, e) => taoXml.TimKiemXSLT("", "HoaDon", "XSLTHoaDon", true);

            grpHD.Controls.AddRange(new Control[] { btnMaHDMoi, btnTaoHD, btnXoaHD, btnInDSHD });

            GroupBox grpCT = new GroupBox
            {
                Text = " 2. Thêm mặt hàng vào Chi tiết hóa đơn (ChiTietHoaDon.xml) ",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.PrimaryDark,
                BackColor = Color.White,
                Dock = DockStyle.Fill
            };

            cboDienThoai = AddCombo(grpCT, "Điện thoại:", 16, 30, 82, 365);
            cboDienThoai.SelectedIndexChanged += CboDienThoai_SelectedIndexChanged;

            txtDonGiaBan = AddField(grpCT, "Đơn giá bán:", 16, 68, 86, 150);
            txtSoLuongMua = AddField(grpCT, "Số lượng:", 270, 68, 72, 121);
            txtSoLuongMua.Text = "1";

            Button btnThemSP = UITheme.CreateButton("Thêm vào HĐ", UITheme.EditBlue, 130, 34);
            btnThemSP.Location = new Point(16, 142);
            btnThemSP.Click += BtnThemSP_Click;

            Button btnXoaSP = UITheme.CreateButton("Xóa dòng CT", UITheme.DangerRed, 120, 34);
            btnXoaSP.Location = new Point(154, 142);
            btnXoaSP.Click += BtnXoaSP_Click;

            Button btnInChiTiet = UITheme.CreateButton("In Phiếu HĐ (XSLT)", UITheme.TealXsd, 168, 34);
            btnInChiTiet.Location = new Point(282, 142);
            btnInChiTiet.Click += (s, e) =>
            {
                string ma = txtMaHD.Text.Trim();
                taoXml.TimKiemXSLT(ma, "ChiTietHoaDon", "XSLTChiTietHoaDon", true);
            };

            grpCT.Controls.AddRange(new Control[] { btnThemSP, btnXoaSP, btnInChiTiet });

            Panel spacer = new Panel { Dock = DockStyle.Left, Width = 10 };
            topContainer.Controls.Add(grpCT);
            topContainer.Controls.Add(spacer);
            topContainer.Controls.Add(grpHD);

            SplitContainer split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                Padding = new Padding(12, 4, 12, 12)
            };
            Load += (s, e) => { if (split.Width > 200) split.SplitterDistance = (int)(split.Width * 0.54); };
            SizeChanged += (s, e) => { if (split.Width > 200) split.SplitterDistance = (int)(split.Width * 0.54); };

            GroupBox grpGridHD = new GroupBox
            {
                Text = " Danh sách Hóa đơn bán hàng ",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.PrimaryDark,
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Padding = new Padding(8)
            };
            dgvHoaDon = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleDataGridView(dgvHoaDon);
            dgvHoaDon.SelectionChanged += DgvHoaDon_SelectionChanged;
            grpGridHD.Controls.Add(dgvHoaDon);

            GroupBox grpGridCT = new GroupBox
            {
                Text = " Chi tiết sản phẩm của Hóa đơn đang chọn ",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.PrimaryDark,
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Padding = new Padding(8)
            };
            dgvChiTiet = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleDataGridView(dgvChiTiet);
            grpGridCT.Controls.Add(dgvChiTiet);

            split.Panel1.Controls.Add(grpGridHD);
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
            DataTable dtNV = taoXml.loadDataGridView("NhanVien.xml");
            cboNhanVien.DataSource = dtNV;
            cboNhanVien.DisplayMember = "HoTen";
            cboNhanVien.ValueMember = "MaNV";

            DataTable dtKH = taoXml.loadDataGridView("KhachHang.xml");
            cboKhachHang.DataSource = dtKH;
            cboKhachHang.DisplayMember = "MaKH";
            cboKhachHang.ValueMember = "MaKH";

            DataTable dtDT = taoXml.loadDataGridView("DienThoai.xml");
            cboDienThoai.DataSource = dtDT;
            cboDienThoai.DisplayMember = "TenDT";
            cboDienThoai.ValueMember = "MaDT";
            CboDienThoai_SelectedIndexChanged(null, EventArgs.Empty);
        }

        private void CboDienThoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDienThoai.SelectedValue == null) return;
            string maDT = cboDienThoai.SelectedValue.ToString();
            string gia = taoXml.LayGiaTri("DienThoai.xml", "MaDT", maDT, "DonGia");
            if (!string.IsNullOrEmpty(gia)) txtDonGiaBan.Text = gia;
        }

        public void TaiDanhSachHoaDon()
        {
            DataTable dt = taoXml.loadDataGridView("HoaDon.xml");
            dgvHoaDon.DataSource = dt;
            if (dgvHoaDon.Columns["MaHD"] != null) dgvHoaDon.Columns["MaHD"].HeaderText = "Mã HĐ";
            if (dgvHoaDon.Columns["MaNV"] != null) dgvHoaDon.Columns["MaNV"].HeaderText = "Mã NV";
            if (dgvHoaDon.Columns["MaKH"] != null) dgvHoaDon.Columns["MaKH"].HeaderText = "Mã KH";
            if (dgvHoaDon.Columns["NgayLap"] != null) dgvHoaDon.Columns["NgayLap"].HeaderText = "Ngày lập";
            if (dgvHoaDon.Columns["TongTien"] != null)
            {
                dgvHoaDon.Columns["TongTien"].HeaderText = "Tổng tiền (VNĐ)";
                dgvHoaDon.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                dgvHoaDon.Columns["TongTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvHoaDon.Columns["GhiChu"] != null) dgvHoaDon.Columns["GhiChu"].HeaderText = "Ghi chú";
        }

        private void DgvHoaDon_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null || dgvHoaDon.CurrentRow.Index < 0) return;
            DataGridViewRow r = dgvHoaDon.CurrentRow;
            string maHD = r.Cells["MaHD"].Value?.ToString();
            txtMaHD.Text = maHD;
            cboNhanVien.SelectedValue = r.Cells["MaNV"].Value?.ToString() ?? "";
            cboKhachHang.SelectedValue = r.Cells["MaKH"].Value?.ToString() ?? "";
            txtNgayLap.Text = r.Cells["NgayLap"].Value?.ToString();
            txtGhiChu.Text = r.Cells["GhiChu"].Value?.ToString();

            if (long.TryParse(r.Cells["TongTien"].Value?.ToString(), out long tt))
                lblTongTien.Text = $"Tổng: {tt:N0} đ";

            TaiChiTietTheoHoaDon(maHD);
        }

        private void TaiChiTietTheoHoaDon(string maHD)
        {
            DataTable dt = taoXml.TimKiemXPath("ChiTietHoaDon.xml", $"/NewDataSet/ChiTietHoaDon[MaHD='{maHD}']");
            dgvChiTiet.DataSource = dt;
            if (dgvChiTiet.Columns["MaHD"] != null) dgvChiTiet.Columns["MaHD"].HeaderText = "Mã HĐ";
            if (dgvChiTiet.Columns["MaDT"] != null) dgvChiTiet.Columns["MaDT"].HeaderText = "Mã ĐT";
            if (dgvChiTiet.Columns["SoLuongMua"] != null)
            {
                dgvChiTiet.Columns["SoLuongMua"].HeaderText = "SL Mua";
                dgvChiTiet.Columns["SoLuongMua"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvChiTiet.Columns["DonGiaBan"] != null)
            {
                dgvChiTiet.Columns["DonGiaBan"].HeaderText = "Đơn giá";
                dgvChiTiet.Columns["DonGiaBan"].DefaultCellStyle.Format = "N0";
                dgvChiTiet.Columns["DonGiaBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvChiTiet.Columns["ThanhTien"] != null)
            {
                dgvChiTiet.Columns["ThanhTien"].HeaderText = "Thành tiền";
                dgvChiTiet.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                dgvChiTiet.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void CapNhatTongTienHoaDon(string maHD)
        {
            DataTable dtCT = taoXml.TimKiemXPath("ChiTietHoaDon.xml", $"/NewDataSet/ChiTietHoaDon[MaHD='{maHD}']");
            long tong = 0;
            foreach (DataRow r in dtCT.Rows)
            {
                if (long.TryParse(r["ThanhTien"]?.ToString(), out long tt)) tong += tt;
            }

            DataTable dtHD = taoXml.TimKiemXPath("HoaDon.xml", $"/NewDataSet/HoaDon[MaHD='{maHD}']");
            if (dtHD.Rows.Count > 0)
            {
                DataRow hd = dtHD.Rows[0];
                string inner = $"<MaHD>{TaoXML.EscapeXml(maHD)}</MaHD>" +
                               $"<MaNV>{TaoXML.EscapeXml(hd["MaNV"].ToString())}</MaNV>" +
                               $"<MaKH>{TaoXML.EscapeXml(hd["MaKH"].ToString())}</MaKH>" +
                               $"<NgayLap>{TaoXML.EscapeXml(hd["NgayLap"].ToString())}</NgayLap>" +
                               $"<TongTien>{tong}</TongTien>" +
                               $"<GhiChu>{TaoXML.EscapeXml(hd["GhiChu"].ToString())}</GhiChu>";
                taoXml.Sua("HoaDon.xml", $"HoaDon[MaHD='{maHD}']", inner, "HoaDon");
            }
        }

        private void BtnTaoHD_Click(object sender, EventArgs e)
        {
            string maHD = txtMaHD.Text.Trim();
            if (string.IsNullOrEmpty(maHD))
            {
                MessageBox.Show("Vui lòng nhập Mã hóa đơn!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (taoXml.KiemTraTonTai("HoaDon.xml", "MaHD", maHD))
            {
                MessageBox.Show($"Mã hóa đơn '{maHD}' đã tồn tại!", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string maNV = cboNhanVien.SelectedValue?.ToString() ?? "NV001";
            string maKH = cboKhachHang.SelectedValue?.ToString() ?? "KH001";
            string xml = $"<HoaDon><MaHD>{TaoXML.EscapeXml(maHD)}</MaHD><MaNV>{TaoXML.EscapeXml(maNV)}</MaNV>" +
                         $"<MaKH>{TaoXML.EscapeXml(maKH)}</MaKH><NgayLap>{TaoXML.EscapeXml(txtNgayLap.Text)}</NgayLap>" +
                         $"<TongTien>0</TongTien><GhiChu>{TaoXML.EscapeXml(txtGhiChu.Text)}</GhiChu></HoaDon>";
            taoXml.Them("HoaDon.xml", xml);
            TaiDanhSachHoaDon();
            MessageBox.Show($"Đã tạo hóa đơn '{maHD}'! Hãy chọn điện thoại ở khung bên phải để thêm vào hóa đơn.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnXoaHD_Click(object sender, EventArgs e)
        {
            string maHD = txtMaHD.Text.Trim();
            if (string.IsNullOrEmpty(maHD)) return;
            if (MessageBox.Show($"Xóa hóa đơn '{maHD}' và toàn bộ chi tiết hóa đơn liên quan?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                taoXml.Xoa("ChiTietHoaDon.xml", $"ChiTietHoaDon[MaHD='{maHD}']");
                taoXml.Xoa("HoaDon.xml", $"HoaDon[MaHD='{maHD}']");
                TaiDanhSachHoaDon();
            }
        }

        private void BtnThemSP_Click(object sender, EventArgs e)
        {
            string maHD = txtMaHD.Text.Trim();
            if (!taoXml.KiemTraTonTai("HoaDon.xml", "MaHD", maHD))
            {
                MessageBox.Show("Vui lòng chọn hoặc tạo Hóa đơn trước khi thêm sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboDienThoai.SelectedValue == null) return;
            string maDT = cboDienThoai.SelectedValue.ToString();

            if (!int.TryParse(txtSoLuongMua.Text.Trim(), out int slMua) || slMua <= 0)
            {
                MessageBox.Show("Số lượng mua phải lớn hơn 0!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!long.TryParse(txtDonGiaBan.Text.Trim().Replace(",", ""), out long gia) || gia < 0)
            {
                MessageBox.Show("Đơn giá bán không hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable existing = taoXml.TimKiemXPath("ChiTietHoaDon.xml", $"/NewDataSet/ChiTietHoaDon[MaHD='{maHD}' and MaDT='{maDT}']");
            long thanhTien = slMua * gia;
            if (existing.Rows.Count > 0)
            {
                int slCu = int.Parse(existing.Rows[0]["SoLuongMua"].ToString());
                int slMoi = slCu + slMua;
                long ttMoi = slMoi * gia;
                string inner = $"<MaHD>{maHD}</MaHD><MaDT>{maDT}</MaDT><SoLuongMua>{slMoi}</SoLuongMua><DonGiaBan>{gia}</DonGiaBan><ThanhTien>{ttMoi}</ThanhTien>";
                taoXml.Sua("ChiTietHoaDon.xml", $"ChiTietHoaDon[MaHD='{maHD}' and MaDT='{maDT}']", inner, "ChiTietHoaDon");
            }
            else
            {
                string node = $"<ChiTietHoaDon><MaHD>{maHD}</MaHD><MaDT>{maDT}</MaDT><SoLuongMua>{slMua}</SoLuongMua><DonGiaBan>{gia}</DonGiaBan><ThanhTien>{thanhTien}</ThanhTien></ChiTietHoaDon>";
                taoXml.Them("ChiTietHoaDon.xml", node);
            }

            CapNhatTongTienHoaDon(maHD);
            TaiDanhSachHoaDon();
            TaiChiTietTheoHoaDon(maHD);
        }

        private void BtnXoaSP_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null) return;
            string maHD = dgvChiTiet.CurrentRow.Cells["MaHD"].Value?.ToString();
            string maDT = dgvChiTiet.CurrentRow.Cells["MaDT"].Value?.ToString();
            if (string.IsNullOrEmpty(maHD) || string.IsNullOrEmpty(maDT)) return;

            taoXml.Xoa("ChiTietHoaDon.xml", $"ChiTietHoaDon[MaHD='{maHD}' and MaDT='{maDT}']");
            CapNhatTongTienHoaDon(maHD);
            TaiDanhSachHoaDon();
            TaiChiTietTheoHoaDon(maHD);
        }
    }
}
