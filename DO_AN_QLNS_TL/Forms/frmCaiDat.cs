using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using DocumentFormat.OpenXml.InkML;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
using ThemeType = DO_AN_QLNS_TL.Helpers.ThemeType;

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmCaiDat : baseForm
    {
        QLNS_TLContext context = new QLNS_TLContext();
        public frmCaiDat()
        {
            InitializeComponent();
        }

        private void radSegoeUI_CheckedChanged(object sender, EventArgs e)
        {
            if (radSegoeUI.Checked)
            {
                fontManagerHelper.CurrentFont = new Font("Segoe UI", 9);

                foreach (Form f in Application.OpenForms)
                {
                    fontManagerHelper.ApplyFont(f);
                }

                // Lưu vào database
                var tk = context.TaiKhoan.Find(NguoiDungHienTai.TaiKhoanID);
                if (tk != null)
                {
                    tk.FontType = FontType.SegoeUI;
                    context.SaveChanges();
                    LogActionThongTin("Thay đổi font", $"Người dùng: {NguoiDungHienTai.TaiKhoanID}, Font: {tk.FontType}");
                }
            }
        }

        private void radArial_CheckedChanged(object sender, EventArgs e)
        {
            if (radArial.Checked)
            {
                fontManagerHelper.CurrentFont = new Font("Arial", 10);

                foreach (Form f in Application.OpenForms)
                {
                    fontManagerHelper.ApplyFont(f);
                }

                // Lưu vào database
                var tk = context.TaiKhoan.Find(NguoiDungHienTai.TaiKhoanID);
                if (tk != null)
                {
                    tk.FontType = FontType.Arial;
                    context.SaveChanges();
                    LogActionThongTin("Thay đổi font", $"Người dùng: {NguoiDungHienTai.TaiKhoanID}, Font: {tk.FontType}");
                }
            }
        }

        private void radTahoma_CheckedChanged(object sender, EventArgs e)
        {
            if (radTahoma.Checked)
            {
                fontManagerHelper.CurrentFont = new Font("Tahoma", 10);

                foreach (Form f in Application.OpenForms)
                {
                    fontManagerHelper.ApplyFont(f);
                }
                // Lưu vào database
                var tk = context.TaiKhoan.Find(NguoiDungHienTai.TaiKhoanID);
                if (tk != null)
                {
                    tk.FontType = FontType.Tahoma;
                    context.SaveChanges();
                    LogActionThongTin("Thay đổi font", $"Người dùng: {NguoiDungHienTai.TaiKhoanID}, Font: {tk.FontType}");
                }
            }
        }

        private void frmCaiDat_Load(object sender, EventArgs e)
        {
            LoadUserSettings();
        }
        // Load font + theme từ DB
        private void LoadUserSettings()
        {
            var tk = context.TaiKhoan.Find(NguoiDungHienTai.TaiKhoanID);
            if (tk == null) return;

            // Font
            switch (tk.FontType)
            {
                case FontType.Arial:
                    radArial.Checked = true;
                    fontManagerHelper.CurrentFont = new Font("Arial", 10);
                    break;
                case FontType.Tahoma:
                    radTahoma.Checked = true;
                    fontManagerHelper.CurrentFont = new Font("Tahoma", 10);
                    break;
                default:
                    radSegoeUI.Checked = true;
                    fontManagerHelper.CurrentFont = new Font("Segoe UI", 9);
                    break;
            }

            // Theme
            switch (tk.ThemeType)
            {
                case ThemeType.Sang:
                    radSang.Checked = true;
                    themeManagerHelper.BackColor = Color.White;
                    themeManagerHelper.ForeColor = Color.Black;
                    break;
                case ThemeType.Toi:
                    radToi.Checked = true;
                    themeManagerHelper.BackColor = Color.FromArgb(45, 45, 48);
                    themeManagerHelper.ForeColor = Color.White;
                    break;
                default:
                    radMacDinh.Checked = true;
                    themeManagerHelper.BackColor = themeManagerHelper.DefaultBackColor;
                    themeManagerHelper.ForeColor = themeManagerHelper.DefaultForeColor;
                    break;
            }

            themeManagerHelper.ApplyThemePanelOnly(this);
            fontManagerHelper.ApplyFont(this);
        }

        private void radSang_CheckedChanged(object sender, EventArgs e)
        {
            if (radSang.Checked)
            {
                themeManagerHelper.BackColor = Color.White;
                themeManagerHelper.ForeColor = Color.Black;

                foreach (Form f in Application.OpenForms)
                {
                    themeManagerHelper.ApplyThemePanelOnly(f);
                }
                // Lưu vào database
                var tk = context.TaiKhoan.Find(NguoiDungHienTai.TaiKhoanID);
                if (tk != null)
                {
                    tk.ThemeType = ThemeType.Sang;
                    NguoiDungHienTai.ThemeType = tk.ThemeType;  
                    context.SaveChanges();
                    LogActionThongTin("Thay đổi theme", $"Người dùng: {NguoiDungHienTai.TaiKhoanID}, Theme: {tk.ThemeType}");
                }

            }
        }

        private void radToi_CheckedChanged(object sender, EventArgs e)
        {
            if (radToi.Checked)
            {
                themeManagerHelper.BackColor = Color.FromArgb(45, 45, 48);
                themeManagerHelper.ForeColor = Color.White;

                foreach (Form f in Application.OpenForms)
                {
                    themeManagerHelper.ApplyThemePanelOnly(f);
                }
                // Lưu vào database
                var tk = context.TaiKhoan.Find(NguoiDungHienTai.TaiKhoanID);
                if (tk != null)
                {
                    tk.ThemeType = ThemeType.Toi;
                    NguoiDungHienTai.ThemeType = tk.ThemeType;
                    context.SaveChanges();
                    LogActionThongTin("Thay đổi theme", $"Người dùng: {NguoiDungHienTai.TaiKhoanID}, Theme: {tk.ThemeType}");
                }
            }
        }

        private void radMacDinh_CheckedChanged(object sender, EventArgs e)
        {
            if (radMacDinh.Checked)
            {
                themeManagerHelper.BackColor = themeManagerHelper.DefaultBackColor;
                themeManagerHelper.ForeColor = themeManagerHelper.DefaultForeColor;

                fontManagerHelper.CurrentFont = themeManagerHelper.DefaultFont;

                foreach (Form f in Application.OpenForms)
                {
                    themeManagerHelper.ApplyThemePanelOnly(f);
                }
                // Lưu vào database
                var tk = context.TaiKhoan.Find(NguoiDungHienTai.TaiKhoanID);
                if (tk != null)
                {
                    tk.ThemeType = ThemeType.MacDinh;
                    NguoiDungHienTai.ThemeType = tk.ThemeType;
                    context.SaveChanges();
                    LogActionThongTin("Thay đổi theme", $"Người dùng: {NguoiDungHienTai.TaiKhoanID}, Theme: {tk.ThemeType}");
                }
            }
        }
        

    }
}
