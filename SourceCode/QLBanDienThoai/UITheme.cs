using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QLBanDienThoai
{
    public static class PhienDangNhap
    {
        public static string TenDangNhap { get; set; } = "admin";
        public static string MaNV { get; set; } = "NV001";
        public static string HoTen { get; set; } = "Phạm Hữu Nguyên";
        public static string Quyen { get; set; } = "Quản lý";
        public static bool LaQuanLy => string.Equals(Quyen, "Quản lý", StringComparison.OrdinalIgnoreCase);
    }

    public static class UITheme
    {
        public static readonly Color PrimaryDark = Color.FromArgb(15, 76, 129);
        public static readonly Color PrimaryBlue = Color.FromArgb(29, 112, 184);
        public static readonly Color HeaderDark = Color.FromArgb(30, 58, 95);
        public static readonly Color PageBg = Color.FromArgb(241, 245, 249);
        public static readonly Color CardBg = Color.White;
        public static readonly Color TextPrimary = Color.FromArgb(30, 41, 59);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);

        public static readonly Color SuccessGreen = Color.FromArgb(22, 163, 74);
        public static readonly Color EditBlue = Color.FromArgb(37, 99, 235);
        public static readonly Color DangerRed = Color.FromArgb(220, 38, 38);
        public static readonly Color PurpleXslt = Color.FromArgb(124, 58, 237);
        public static readonly Color TealXsd = Color.FromArgb(13, 148, 136);
        public static readonly Color NeutralGray = Color.FromArgb(100, 116, 139);

        public static readonly Font TitleFont = new Font("Segoe UI", 14F, FontStyle.Bold);
        public static readonly Font SectionFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        public static readonly Font RegularFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font BoldFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        public static Button CreateButton(string text, Color bgColor, int width = 120, int height = 34)
        {
            Button btn = new Button
            {
                Text = text,
                UseMnemonic = false,
                BackColor = bgColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = BoldFont,
                Size = new Size(width, height),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(226, 232, 240);
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = HeaderDark;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = BoldFont;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 5, 6, 5);
            dgv.ColumnHeadersHeight = 36;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.Font = RegularFont;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgv.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
            dgv.RowTemplate.Height = 30;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        public static Panel CreateHeaderBanner(string title, string subtitle)
        {
            Panel banner = new Panel
            {
                Dock = DockStyle.Top,
                Height = 62,
                BackColor = Color.White,
                Padding = new Padding(18, 8, 18, 8)
            };

            Label lblTitle = new Label
            {
                Text = title,
                UseMnemonic = false,
                Font = TitleFont,
                ForeColor = PrimaryDark,
                AutoSize = true,
                Location = new Point(16, 8)
            };

            Label lblSub = new Label
            {
                Text = subtitle,
                UseMnemonic = false,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = TextMuted,
                AutoSize = true,
                Location = new Point(18, 36)
            };

            Panel bottomLine = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 2,
                BackColor = Color.FromArgb(219, 234, 254)
            };

            banner.Controls.Add(lblTitle);
            banner.Controls.Add(lblSub);
            banner.Controls.Add(bottomLine);
            return banner;
        }

        public static Bitmap DrawPhoneLogo(int size)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (LinearGradientBrush br = new LinearGradientBrush(
                    new Rectangle(0, 0, size, size),
                    PrimaryDark, PrimaryBlue, 45f))
                {
                    g.FillEllipse(br, 2, 2, size - 4, size - 4);
                }

                int pw = (int)(size * 0.42);
                int ph = (int)(size * 0.64);
                int px = (size - pw) / 2;
                int py = (size - ph) / 2;
                using (Pen pen = new Pen(Color.White, 2.5f))
                {
                    g.DrawRectangle(pen, px, py, pw, ph);
                }
                using (SolidBrush screenBrush = new SolidBrush(Color.FromArgb(180, 219, 234, 254)))
                {
                    g.FillRectangle(screenBrush, px + 4, py + 7, pw - 8, ph - 16);
                }
                g.FillEllipse(Brushes.White, size / 2 - 2, py + ph - 6, 4, 4);
            }
            return bmp;
        }
    }
}
