using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace QLBanDienThoai
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (args != null && args.Length >= 2 && args[0] == "--capture-demo")
            {
                try
                {
                    ChupGiaoDienTuDong(args[1]);
                }
                catch (Exception ex)
                {
                    Directory.CreateDirectory(args[1]);
                    File.WriteAllText(Path.Combine(args[1], "capture_error.txt"), ex.ToString());
                    Environment.Exit(2);
                }
                return;
            }

            Application.Run(new frmDangNhap());
        }

        private static void PumpUi(int milliseconds)
        {
            int steps = Math.Max(1, milliseconds / 25);
            for (int i = 0; i < steps; i++)
            {
                Application.DoEvents();
                Thread.Sleep(25);
            }
        }

        private static void CaptureFormPng(Form form, string filePath)
        {
            form.Refresh();
            PumpUi(140);
            using (Bitmap bmp = new Bitmap(form.Width, form.Height))
            {
                form.DrawToBitmap(bmp, new Rectangle(0, 0, form.Width, form.Height));
                bmp.Save(filePath, ImageFormat.Png);
            }
        }

        private static void ChupGiaoDienTuDong(string outDir)
        {
            Directory.CreateDirectory(outDir);

            using (frmDangNhap login = new frmDangNhap())
            {
                login.StartPosition = FormStartPosition.Manual;
                login.Location = new Point(80, 80);
                login.Show();
                PumpUi(250);
                CaptureFormPng(login, Path.Combine(outDir, "01_frmDangNhap.png"));
                login.ThucHienDangNhap(false);
                login.Close();
            }

            using (frmMain main = new frmMain())
            {
                main.StartPosition = FormStartPosition.Manual;
                main.Location = new Point(20, 20);
                main.Show();
                PumpUi(350);
                CaptureFormPng(main, Path.Combine(outDir, "02_frmMain_Dashboard.png"));

                main.MoFormCon(new frmDienThoai());
                PumpUi(400);
                CaptureFormPng(main, Path.Combine(outDir, "03_frmDienThoai.png"));

                main.MoFormCon(new frmNhaCungCap());
                PumpUi(350);
                CaptureFormPng(main, Path.Combine(outDir, "04_frmNhaCungCap.png"));

                main.MoFormCon(new frmPhieuNhap());
                PumpUi(400);
                CaptureFormPng(main, Path.Combine(outDir, "05_frmPhieuNhap.png"));

                main.MoFormCon(new frmHoaDon());
                PumpUi(400);
                CaptureFormPng(main, Path.Combine(outDir, "06_frmHoaDon.png"));

                main.MoFormCon(new frmKhachHang());
                PumpUi(350);
                CaptureFormPng(main, Path.Combine(outDir, "07_frmKhachHang.png"));

                main.MoFormCon(new frmNhanVien());
                PumpUi(350);
                CaptureFormPng(main, Path.Combine(outDir, "08_frmNhanVien.png"));

                main.MoFormCon(new frmTaiKhoan());
                PumpUi(350);
                CaptureFormPng(main, Path.Combine(outDir, "09_frmTaiKhoan.png"));

                main.MoFormCon(new frmChamCongDoiMK());
                PumpUi(350);
                CaptureFormPng(main, Path.Combine(outDir, "10_frmChamCongDoiMK.png"));

                frmTimKiemXSLT xsltForm = new frmTimKiemXSLT();
                main.MoFormCon(xsltForm);
                xsltForm.ChonBaoCao(1, "");
                PumpUi(950);
                CaptureFormPng(main, Path.Combine(outDir, "12_frmTimKiemXSLT_HoaDon.png"));

                xsltForm.ChonBaoCao(4, "");
                PumpUi(950);
                CaptureFormPng(main, Path.Combine(outDir, "13_frmTimKiemXSLT_PhieuNhap.png"));

                xsltForm.ChonBaoCao(0, "");
                PumpUi(950);
                CaptureFormPng(main, Path.Combine(outDir, "11_frmTimKiemXSLT_DienThoai.png"));

                main.MoFormCon(new frmDongBoCSDL());
                PumpUi(400);
                CaptureFormPng(main, Path.Combine(outDir, "14_frmDongBoCSDL_XSD.png"));

                main.Close();
            }
        }
    }
}
