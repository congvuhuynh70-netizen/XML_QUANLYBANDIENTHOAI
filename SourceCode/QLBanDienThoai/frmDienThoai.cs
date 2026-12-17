using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QLBanDienThoai
{
    public class frmDienThoai : Form
    {
        private readonly TaoXML taoXml = new TaoXML();
        private TextBox txtMaDT, txtTenDT, txtChipXuLy, txtMauSac, txtSoLuong, txtDonGia, txtHinhAnh, txtTimKiem;
        private ComboBox cboHangSX, cboHeDieuHanh, cboRAM, cboBoNho, cboNhaCungCap, cboBaoHanh, cboLocHang;
        private PictureBox picDienThoai;
        private DataGridView dgvDienThoai;

        public frmDienThoai()
        {
            InitializeComponent();
            TaiComboNhaCungCap();
            TaiDanhSach();
        }

        private void InitializeComponent()
        {
            Text = "Quản Lý Sản Phẩm Điện Thoại Di Động";
            BackColor = UITheme.PageBg;
            Font = UITheme.RegularFont;
            Size = new Size(1040, 650);

            Panel header = UITheme.CreateHeaderBanner(
                "QUẢN LÝ SẢN PHẨM ĐIỆN THOẠI DI ĐỘNG (DienThoai.xml)",
                "Quản lý thông số kỹ thuật (HĐH, Chip, RAM, Bộ nhớ, Hình ảnh, Nhà cung cấp), tra cứu XPath, XSD & XSLT");

            GroupBox grpInput = new GroupBox
            {
                Text = " Thông tin cấu hình && giá bán điện thoại ",
                Font = UITheme.BoldFont,
                ForeColor = UITheme.PrimaryDark,
                BackColor = Color.White,
                Dock = DockStyle.Top,
                Height = 186,
                Padding = new Padding(12)
            };

            // Picture preview box on the right of grpInput
            picDienThoai = new PictureBox
            {
                Location = new Point(885, 22),
                Size = new Size(125, 125),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(248, 250, 252)
            };
            Button btnChonAnh = UITheme.CreateButton("Chọn ảnh...", UITheme.NeutralGray, 125, 26);
            btnChonAnh.Location = new Point(885, 151);
            btnChonAnh.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnChonAnh.Click += BtnChonAnh_Click;
            grpInput.Controls.AddRange(new Control[] { picDienThoai, btnChonAnh });

            // Row 1
            txtMaDT = AddLabeledTextBox(grpInput, "Mã ĐT:", 16, 26, 62, 90);
            txtTenDT = AddLabeledTextBox(grpInput, "Tên máy:", 184, 26, 68, 195);
            cboHangSX = AddLabeledCombo(grpInput, "Hãng SX:", 462, 26, 68, 118,
                new[] { "Apple", "Samsung", "Xiaomi", "OPPO", "Vivo", "Realme", "Honor" });
            cboHeDieuHanh = AddLabeledCombo(grpInput, "HĐH:", 662, 26, 48, 155,
                new[] { "iOS 18", "iOS 17", "Android 14", "HyperOS", "ColorOS 15", "Funtouch 14", "Realme UI 5" });

            // Row 2
            txtChipXuLy = AddLabeledTextBox(grpInput, "Chip xử lý:", 16, 63, 74, 165);
            cboRAM = AddLabeledCombo(grpInput, "RAM:", 270, 63, 46, 86,
                new[] { "4GB", "6GB", "8GB", "12GB", "16GB", "24GB" });
            cboBoNho = AddLabeledCombo(grpInput, "Bộ nhớ:", 418, 63, 58, 95,
                new[] { "64GB", "128GB", "256GB", "512GB", "1TB" });
            txtMauSac = AddLabeledTextBox(grpInput, "Màu sắc:", 588, 63, 64, 110);
            txtSoLuong = AddLabeledTextBox(grpInput, "SL:", 772, 63, 30, 63);

            // Row 3
            cboNhaCungCap = AddLabeledCombo(grpInput, "Nhà CC:", 16, 100, 62, 178, new string[0]);
            cboNhaCungCap.DropDownStyle = ComboBoxStyle.DropDownList;
            txtDonGia = AddLabeledTextBox(grpInput, "Đơn giá:", 270, 100, 62, 130);
            cboBaoHanh = AddLabeledCombo(grpInput, "Bảo hành:", 478, 100, 72, 110,
                new[] { "12 tháng", "18 tháng", "24 tháng", "6 tháng" });
            txtHinhAnh = AddLabeledTextBox(grpInput, "Tệp ảnh:", 672, 100, 62, 131);

            // Row 4: Action buttons
            Button btnTaoMa = UITheme.CreateButton("Mã mới", UITheme.NeutralGray, 90, 32);
            btnTaoMa.Location = new Point(16, 142);
            btnTaoMa.Click += (s, e) => LamMoiInput();

            Button btnThem = UITheme.CreateButton("Thêm", UITheme.SuccessGreen, 95, 32);
            btnThem.Location = new Point(114, 142);
            btnThem.Click += BtnThem_Click;

            Button btnSua = UITheme.CreateButton("Sửa", UITheme.EditBlue, 95, 32);
            btnSua.Location = new Point(217, 142);
            btnSua.Click += BtnSua_Click;

            Button btnXoa = UITheme.CreateButton("Xóa", UITheme.DangerRed, 95, 32);
            btnXoa.Location = new Point(320, 142);
            btnXoa.Click += BtnXoa_Click;

            Button btnXsd = UITheme.CreateButton("Kiểm tra XSD", UITheme.TealXsd, 130, 32);
            btnXsd.Location = new Point(425, 142);
            btnXsd.Click += BtnXsd_Click;

            Button btnXslt = UITheme.CreateButton("Hiển thị Web (XSLT)", UITheme.PurpleXslt, 175, 32);
            btnXslt.Location = new Point(565, 142);
            btnXslt.Click += (s, e) =>
            {
                string filter = cboLocHang.SelectedIndex > 0 ? cboLocHang.Text : txtTimKiem.Text.Trim();
                taoXml.TimKiemXSLT(filter, "DienThoai", "XSLTDienThoai", true);
            };

            grpInput.Controls.AddRange(new Control[] { btnTaoMa, btnThem, btnSua, btnXoa, btnXsd, btnXslt });

            Panel searchBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = Color.FromArgb(238, 245, 252)
            };

            Label lblSearch = new Label
            {
                Text = "Tìm kiếm XPath (Mã / Tên / Chip):",
                Font = UITheme.BoldFont,
                AutoSize = true,
                Location = new Point(16, 12)
            };
            txtTimKiem = new TextBox
            {
                Font = UITheme.RegularFont,
                Location = new Point(248, 9),
                Size = new Size(220, 26)
            };

            Label lblHang = new Label
            {
                Text = "Hãng SX:",
                Font = UITheme.BoldFont,
                AutoSize = true,
                Location = new Point(484, 12)
            };
            cboLocHang = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UITheme.RegularFont,
                Location = new Point(554, 9),
                Size = new Size(135, 26)
            };
            cboLocHang.Items.AddRange(new object[] { "-- Tất cả --", "Apple", "Samsung", "Xiaomi", "OPPO", "Vivo", "Realme" });
            cboLocHang.SelectedIndex = 0;
            cboLocHang.SelectedIndexChanged += (s, e) => ThucHienTimKiem();

            Button btnTim = UITheme.CreateButton("Tìm kiếm", UITheme.PrimaryBlue, 105, 28);
            btnTim.Location = new Point(702, 8);
            btnTim.Click += (s, e) => ThucHienTimKiem();

            Button btnTatCa = UITheme.CreateButton("Tất cả", UITheme.NeutralGray, 90, 28);
            btnTatCa.Location = new Point(815, 8);
            btnTatCa.Click += (s, e) =>
            {
                txtTimKiem.Clear();
                cboLocHang.SelectedIndex = 0;
                TaiDanhSach();
            };

            searchBar.Controls.AddRange(new Control[] { lblSearch, txtTimKiem, lblHang, cboLocHang, btnTim, btnTatCa });

            Panel gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
            dgvDienThoai = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleDataGridView(dgvDienThoai);
            dgvDienThoai.SelectionChanged += DgvDienThoai_SelectionChanged;
            gridPanel.Controls.Add(dgvDienThoai);

            Controls.Add(gridPanel);
            Controls.Add(searchBar);
            Controls.Add(grpInput);
            Controls.Add(header);
        }

        private void TaiComboNhaCungCap()
        {
            DataTable dt = taoXml.loadDataGridView("NhaCungCap.xml");
            cboNhaCungCap.DataSource = dt;
            cboNhaCungCap.DisplayMember = "TenNCC";
            cboNhaCungCap.ValueMember = "MaNCC";
        }

        private TextBox AddLabeledTextBox(Control parent, string label, int x, int y, int lblWidth, int txtWidth)
        {
            Label lbl = new Label { Text = label, Font = UITheme.RegularFont, ForeColor = UITheme.TextPrimary, Location = new Point(x, y + 4), Size = new Size(lblWidth, 22) };
            TextBox txt = new TextBox { Font = UITheme.RegularFont, Location = new Point(x + lblWidth, y), Size = new Size(txtWidth, 26) };
            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
            return txt;
        }

        private ComboBox AddLabeledCombo(Control parent, string label, int x, int y, int lblWidth, int cboWidth, string[] items)
        {
            Label lbl = new Label { Text = label, Font = UITheme.RegularFont, ForeColor = UITheme.TextPrimary, Location = new Point(x, y + 4), Size = new Size(lblWidth, 22) };
            ComboBox cbo = new ComboBox { Font = UITheme.RegularFont, DropDownStyle = ComboBoxStyle.DropDown, Location = new Point(x + lblWidth, y), Size = new Size(cboWidth, 26) };
            if (items.Length > 0)
            {
                cbo.Items.AddRange(items);
                cbo.SelectedIndex = 0;
            }
            parent.Controls.Add(lbl);
            parent.Controls.Add(cbo);
            return cbo;
        }

        public void TaiDanhSach()
        {
            GanDuLieuGrid(taoXml.loadDataGridView("DienThoai.xml"));
        }

        private void GanDuLieuGrid(DataTable dt)
        {
            dgvDienThoai.DataSource = dt;
            if (dgvDienThoai.Columns["MaDT"] != null) { dgvDienThoai.Columns["MaDT"].HeaderText = "Mã ĐT"; dgvDienThoai.Columns["MaDT"].FillWeight = 68; }
            if (dgvDienThoai.Columns["TenDT"] != null) { dgvDienThoai.Columns["TenDT"].HeaderText = "Tên điện thoại"; dgvDienThoai.Columns["TenDT"].FillWeight = 155; }
            if (dgvDienThoai.Columns["HangSX"] != null) { dgvDienThoai.Columns["HangSX"].HeaderText = "Hãng"; dgvDienThoai.Columns["HangSX"].FillWeight = 78; }
            if (dgvDienThoai.Columns["HeDieuHanh"] != null) { dgvDienThoai.Columns["HeDieuHanh"].HeaderText = "HĐH"; dgvDienThoai.Columns["HeDieuHanh"].FillWeight = 86; }
            if (dgvDienThoai.Columns["ChipXuLy"] != null) { dgvDienThoai.Columns["ChipXuLy"].HeaderText = "Chip xử lý"; dgvDienThoai.Columns["ChipXuLy"].FillWeight = 128; }
            if (dgvDienThoai.Columns["RAM"] != null) { dgvDienThoai.Columns["RAM"].HeaderText = "RAM"; dgvDienThoai.Columns["RAM"].FillWeight = 58; }
            if (dgvDienThoai.Columns["BoNho"] != null) { dgvDienThoai.Columns["BoNho"].HeaderText = "Bộ nhớ"; dgvDienThoai.Columns["BoNho"].FillWeight = 68; }
            if (dgvDienThoai.Columns["MauSac"] != null) dgvDienThoai.Columns["MauSac"].HeaderText = "Màu sắc";
            if (dgvDienThoai.Columns["MaNCC"] != null) { dgvDienThoai.Columns["MaNCC"].HeaderText = "NCC"; dgvDienThoai.Columns["MaNCC"].FillWeight = 68; }
            if (dgvDienThoai.Columns["SoLuong"] != null)
            {
                dgvDienThoai.Columns["SoLuong"].HeaderText = "Tồn";
                dgvDienThoai.Columns["SoLuong"].FillWeight = 55;
                dgvDienThoai.Columns["SoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvDienThoai.Columns["DonGia"] != null)
            {
                dgvDienThoai.Columns["DonGia"].HeaderText = "Đơn giá (VNĐ)";
                dgvDienThoai.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                dgvDienThoai.Columns["DonGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDienThoai.Columns["DonGia"].FillWeight = 112;
            }
            if (dgvDienThoai.Columns["BaoHanh"] != null) { dgvDienThoai.Columns["BaoHanh"].HeaderText = "Bảo hành"; dgvDienThoai.Columns["BaoHanh"].FillWeight = 78; }
            if (dgvDienThoai.Columns["HinhAnh"] != null) dgvDienThoai.Columns["HinhAnh"].Visible = false;
        }

        private void HienThiAnhSanPham(string fileName)
        {
            try
            {
                if (picDienThoai.Image != null)
                {
                    Image old = picDienThoai.Image;
                    picDienThoai.Image = null;
                    old.Dispose();
                }
                if (!string.IsNullOrWhiteSpace(fileName))
                {
                    string imgPath = Path.Combine(taoXml.DataFolder, "Images", fileName.Trim());
                    if (File.Exists(imgPath))
                    {
                        using (FileStream fs = new FileStream(imgPath, FileMode.Open, FileAccess.Read))
                        {
                            picDienThoai.Image = Image.FromStream(fs);
                        }
                        return;
                    }
                }
                picDienThoai.Image = UITheme.DrawPhoneLogo(96);
            }
            catch
            {
                picDienThoai.Image = UITheme.DrawPhoneLogo(96);
            }
        }

        private void BtnChonAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Hình ảnh (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string imgDir = Path.Combine(taoXml.DataFolder, "Images");
                    Directory.CreateDirectory(imgDir);
                    string fileName = Path.GetFileName(ofd.FileName);
                    string dest = Path.Combine(imgDir, fileName);
                    if (!string.Equals(ofd.FileName, dest, StringComparison.OrdinalIgnoreCase))
                    {
                        File.Copy(ofd.FileName, dest, true);
                    }
                    txtHinhAnh.Text = fileName;
                    HienThiAnhSanPham(fileName);
                }
            }
        }

        private void DgvDienThoai_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDienThoai.CurrentRow == null || dgvDienThoai.CurrentRow.Index < 0) return;
            DataGridViewRow r = dgvDienThoai.CurrentRow;
            txtMaDT.Text = r.Cells["MaDT"].Value?.ToString();
            txtTenDT.Text = r.Cells["TenDT"].Value?.ToString();
            cboHangSX.Text = r.Cells["HangSX"].Value?.ToString();
            cboHeDieuHanh.Text = r.Cells["HeDieuHanh"]?.Value?.ToString();
            txtChipXuLy.Text = r.Cells["ChipXuLy"]?.Value?.ToString();
            cboRAM.Text = r.Cells["RAM"].Value?.ToString();
            cboBoNho.Text = r.Cells["BoNho"].Value?.ToString();
            txtMauSac.Text = r.Cells["MauSac"].Value?.ToString();
            if (r.DataGridView.Columns.Contains("MaNCC"))
                cboNhaCungCap.SelectedValue = r.Cells["MaNCC"].Value?.ToString() ?? "NCC001";
            txtSoLuong.Text = r.Cells["SoLuong"].Value?.ToString();
            txtDonGia.Text = r.Cells["DonGia"].Value?.ToString();
            cboBaoHanh.Text = r.Cells["BaoHanh"].Value?.ToString();
            string hinh = r.DataGridView.Columns.Contains("HinhAnh") ? r.Cells["HinhAnh"].Value?.ToString() : "";
            txtHinhAnh.Text = hinh;
            HienThiAnhSanPham(hinh);
        }

        private void LamMoiInput()
        {
            txtMaDT.Text = taoXml.TaoMaTuDong("DT", "DienThoai.xml", "MaDT");
            txtTenDT.Clear();
            txtChipXuLy.Text = "Snapdragon 8 Gen 3";
            txtMauSac.Text = "Đen Titan";
            txtSoLuong.Text = "15";
            txtDonGia.Text = "19990000";
            txtHinhAnh.Text = "iphone16promax.png";
            txtTenDT.Focus();
        }

        private string BuildInnerXml(out bool valid)
        {
            valid = false;
            if (string.IsNullOrWhiteSpace(txtMaDT.Text) || string.IsNullOrWhiteSpace(txtTenDT.Text))
            {
                MessageBox.Show("Mã điện thoại và Tên điện thoại không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return "";
            }
            if (!int.TryParse(txtSoLuong.Text.Trim(), out int sl) || sl < 0)
            {
                MessageBox.Show("Số lượng tồn kho phải là số nguyên không âm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return "";
            }
            if (!long.TryParse(txtDonGia.Text.Trim().Replace(",", "").Replace(".", ""), out long gia) || gia < 0)
            {
                MessageBox.Show("Đơn giá phải là số nguyên không âm (VNĐ)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return "";
            }

            string maNCC = cboNhaCungCap.SelectedValue?.ToString() ?? "NCC001";
            valid = true;
            return $"<MaDT>{TaoXML.EscapeXml(txtMaDT.Text)}</MaDT>" +
                   $"<TenDT>{TaoXML.EscapeXml(txtTenDT.Text)}</TenDT>" +
                   $"<HangSX>{TaoXML.EscapeXml(cboHangSX.Text)}</HangSX>" +
                   $"<HeDieuHanh>{TaoXML.EscapeXml(cboHeDieuHanh.Text)}</HeDieuHanh>" +
                   $"<ChipXuLy>{TaoXML.EscapeXml(txtChipXuLy.Text)}</ChipXuLy>" +
                   $"<RAM>{TaoXML.EscapeXml(cboRAM.Text)}</RAM>" +
                   $"<BoNho>{TaoXML.EscapeXml(cboBoNho.Text)}</BoNho>" +
                   $"<MauSac>{TaoXML.EscapeXml(txtMauSac.Text)}</MauSac>" +
                   $"<MaNCC>{TaoXML.EscapeXml(maNCC)}</MaNCC>" +
                   $"<SoLuong>{sl}</SoLuong>" +
                   $"<DonGia>{gia}</DonGia>" +
                   $"<BaoHanh>{TaoXML.EscapeXml(cboBaoHanh.Text)}</BaoHanh>" +
                   $"<HinhAnh>{TaoXML.EscapeXml(txtHinhAnh.Text)}</HinhAnh>";
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            string ma = txtMaDT.Text.Trim();
            if (taoXml.KiemTraTonTai("DienThoai.xml", "MaDT", ma))
            {
                MessageBox.Show($"Mã điện thoại '{ma}' đã tồn tại!", "Trùng khóa chính", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string inner = BuildInnerXml(out bool ok);
            if (!ok) return;

            taoXml.Them("DienThoai.xml", $"<DienThoai>{inner}</DienThoai>");
            TaiDanhSach();
            MessageBox.Show("Đã thêm điện thoại mới vào DienThoai.xml!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            string ma = txtMaDT.Text.Trim();
            if (!taoXml.KiemTraTonTai("DienThoai.xml", "MaDT", ma)) return;
            string inner = BuildInnerXml(out bool ok);
            if (!ok) return;

            taoXml.Sua("DienThoai.xml", $"DienThoai[MaDT='{ma}']", inner, "DienThoai");
            TaiDanhSach();
            MessageBox.Show("Đã cập nhật thông tin điện thoại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaDT.Text.Trim();
            if (string.IsNullOrEmpty(ma)) return;
            if (taoXml.KiemTraTonTai("ChiTietHoaDon.xml", "MaDT", ma) || taoXml.KiemTraTonTai("ChiTietPhieuNhap.xml", "MaDT", ma))
            {
                MessageBox.Show($"Điện thoại '{ma}' đã phát sinh giao dịch nhập/xuất, không thể xóa!", "Ràng buộc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"Xóa điện thoại '{ma}' khỏi DienThoai.xml?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                taoXml.Xoa("DienThoai.xml", $"DienThoai[MaDT='{ma}']");
                TaiDanhSach();
            }
        }

        private void BtnXsd_Click(object sender, EventArgs e)
        {
            bool ok = taoXml.KiemTraHopLeXSD("DienThoai.xml", "DienThoai.xsd", out string msg);
            MessageBox.Show(msg, "Kiểm tra lược đồ DienThoai.xsd", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }

        private void ThucHienTimKiem()
        {
            string kw = txtTimKiem.Text.Trim().Replace("'", "");
            string hang = cboLocHang.SelectedIndex > 0 ? cboLocHang.Text : "";

            string cond = "true()";
            if (!string.IsNullOrEmpty(kw))
            {
                string kwLower = kw.ToLowerInvariant();
                cond += $" and (contains(translate(MaDT,'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'),'{kwLower}')" +
                        $" or contains(translate(TenDT,'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'),'{kwLower}')" +
                        $" or contains(translate(ChipXuLy,'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'),'{kwLower}'))";
            }
            if (!string.IsNullOrEmpty(hang))
            {
                cond += $" and HangSX='{hang}'";
            }

            GanDuLieuGrid(taoXml.TimKiemXPath("DienThoai.xml", $"/NewDataSet/DienThoai[{cond}]"));
        }
    }
}
