using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DO_AN_QLNS_TL.Forms.Tabs
{
    public partial class frmTabHeThong : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        private frmChinh _frmChinh;

        public frmTabHeThong(frmChinh frm)
        {
            InitializeComponent();
            _frmChinh = frm;
        }
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.D1 && phanQuyenHelper.CoQuyen(context, "MATKHAUHETHONG", "Xem"))
            {
                picMatKhauHeThong_Click(null, null);
            }

            else if (e.Control && e.KeyCode == Keys.D2 && phanQuyenHelper.CoQuyen(context, "CHUCNANG", "Xem"))
            {
                picChucNang_Click(null, null);

            }
            else if (e.Control && e.KeyCode == Keys.D3 && phanQuyenHelper.CoQuyen(context, "PHANQUYEN", "Xem"))
            {
                picPhanQuyen_Click(null, null);
            }
            else if (e.Control && e.KeyCode == Keys.D4 && phanQuyenHelper.CoQuyen(context, "NHATKYHETHONG", "Xem"))
            {
                picNhatKyHeThong_Click(null, null);
            }

            e.SuppressKeyPress = true;
        }
        private void frmTabHeThong_Load(object sender, EventArgs e)
        {
            // Phân quyền danh mục
            if (!phanQuyenHelper.CoQuyen(context, "MATKHAUHETHONG", "Xem"))
            {
                pnMatKhauHeThong.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "CHUCNANG", "Xem"))
            {
                pnChucNang.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "PHANQUYEN", "Xem"))
            {
                pnPhanQuyen.Visible = false;
            }
            if (!phanQuyenHelper.CoQuyen(context, "NHATKYHETHONG", "Xem"))
            {
                pnNhatKyHeThong.Visible = false;
            }

            // Bật màu cho lbl
            if (pnMatKhauHeThong.Visible)
            {
                lblMatKhauHeThong.BackColor = Color.FromArgb(239, 107, 72);
                lblMatKhauHeThong.ForeColor = Color.White;
            }
            else if (pnChucNang.Visible)
            {
                lblChucNang.BackColor = Color.FromArgb(239, 107, 72);
                lblChucNang.ForeColor = Color.White;
            }
            else if (pnPhanQuyen.Visible)
            {
                lblPhanQuyen.BackColor = Color.FromArgb(239, 107, 72);
                lblPhanQuyen.ForeColor = Color.White;
            }
            else if (pnNhatKyHeThong.Visible)
            {
                lblNhatKyHeThong.BackColor = Color.FromArgb(239, 107, 72);
                lblNhatKyHeThong.ForeColor = Color.White;
            }
        }
        private void picMatKhauHeThong_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmMatKhauHeThong());
            lblMatKhauHeThong.BackColor = Color.FromArgb(239, 107, 72);
            lblMatKhauHeThong.ForeColor = Color.White;

            lblChucNang.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChucNang.ForeColor = Color.Navy;

            lblPhanQuyen.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblPhanQuyen.ForeColor = Color.Navy;

            lblNhatKyHeThong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblNhatKyHeThong.ForeColor = Color.Navy;
        }
        private void picChucNang_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmChucNang());
            lblMatKhauHeThong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblMatKhauHeThong.ForeColor = Color.Navy;

            lblChucNang.BackColor = Color.FromArgb(239, 107, 72);
            lblChucNang.ForeColor = Color.White;

            lblPhanQuyen.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblPhanQuyen.ForeColor = Color.Navy;

            lblNhatKyHeThong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblNhatKyHeThong.ForeColor = Color.Navy;
        }

        private void picPhanQuyen_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmPhanQuyen());
            lblMatKhauHeThong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblMatKhauHeThong.ForeColor = Color.Navy;

            lblChucNang.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChucNang.ForeColor = Color.Navy;

            lblPhanQuyen.BackColor = Color.FromArgb(239, 107, 72);
            lblPhanQuyen.ForeColor = Color.White;

            lblNhatKyHeThong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblNhatKyHeThong.ForeColor = Color.Navy;
        }

        private void picNhatKyHeThong_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmNhatKyHeThong());
            lblMatKhauHeThong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblMatKhauHeThong.ForeColor = Color.Navy;

            lblChucNang.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChucNang.ForeColor = Color.Navy;

            lblPhanQuyen.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblPhanQuyen.ForeColor = Color.Navy;

            lblNhatKyHeThong.BackColor = Color.FromArgb(239, 107, 72);
            lblNhatKyHeThong.ForeColor = Color.White;
        }

        private void picMatKhauHeThong_MouseEnter(object sender, EventArgs e)
        {
            picMatKhauHeThong.BorderStyle = BorderStyle.FixedSingle;
            picMatKhauHeThong.Cursor = Cursors.Hand;
            picMatKhauHeThong.BackColor = Color.Bisque;
        }

        private void picMatKhauHeThong_MouseLeave(object sender, EventArgs e)
        {
            picMatKhauHeThong.BorderStyle = BorderStyle.None;
            picMatKhauHeThong.BackColor = Color.Transparent;
        }

        private void picChucNang_MouseEnter(object sender, EventArgs e)
        {
            picChucNang.BorderStyle = BorderStyle.FixedSingle;
            picChucNang.Cursor = Cursors.Hand;
            picChucNang.BackColor = Color.Bisque;
        }

        private void picChucNang_MouseLeave(object sender, EventArgs e)
        {
            picChucNang.BorderStyle = BorderStyle.None;
            picChucNang.BackColor = Color.Transparent;
        }

        private void picPhanQuyen_MouseEnter(object sender, EventArgs e)
        {
            picPhanQuyen.BorderStyle = BorderStyle.FixedSingle;
            picPhanQuyen.Cursor = Cursors.Hand;
            picPhanQuyen.BackColor = Color.Bisque;
        }

        private void picPhanQuyen_MouseLeave(object sender, EventArgs e)
        {
            picPhanQuyen.BorderStyle = BorderStyle.None;
            picPhanQuyen.BackColor = Color.Transparent;
        }

        private void picNhatKyHeThong_MouseEnter(object sender, EventArgs e)
        {
            picNhatKyHeThong.BorderStyle = BorderStyle.FixedSingle;
            picNhatKyHeThong.Cursor = Cursors.Hand;
            picNhatKyHeThong.BackColor = Color.Bisque;
        }

        private void picNhatKyHeThong_MouseLeave(object sender, EventArgs e)
        {
            picNhatKyHeThong.BorderStyle = BorderStyle.None;
            picNhatKyHeThong.BackColor = Color.Transparent;
        }
    }
}
