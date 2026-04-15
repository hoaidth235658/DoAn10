using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using DocumentFormat.OpenXml.InkML;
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
    public partial class frmTabTaiKhoan : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        private frmChinh _frmChinh;
        public frmTabTaiKhoan(frmChinh frm)
        {
            InitializeComponent();
            _frmChinh = frm;
        }
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.D1 && phanQuyenHelper.CoQuyen(context, "TAIKHOAN", "Xem"))
            {
                picTaiKhoan_Click(null, null);
            }

            else if (e.Control && e.KeyCode == Keys.D2 && phanQuyenHelper.CoQuyen(context, "NHOMQUYEN", "Xem"))
            {
                picNhomQuyen_Click(null, null);

            }

            e.SuppressKeyPress = true;
        }
        private void frmTabTaiKhoan_Load(object sender, EventArgs e)
        {
            // Phân quyền danh mục
            if (!phanQuyenHelper.CoQuyen(context, "TAIKHOAN", "Xem"))
            {
                pnTaiKhoan.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "NHOMQUYEN", "Xem"))
            {
                pnNhomQuyen.Visible = false;
            }
            // Bật màu cho lbl
            if (pnTaiKhoan.Visible)
            {
                lblTaiKhoan.BackColor = Color.FromArgb(239, 107, 72);
                lblTaiKhoan.ForeColor = Color.White;
            }
            else if (pnNhomQuyen.Visible)
            {
                lblNhomQuyen.BackColor = Color.FromArgb(239, 107, 72);
                lblNhomQuyen.ForeColor = Color.White;
            }
        }
        private void picTaiKhoan_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmTaiKhoan());
            lblTaiKhoan.BackColor = Color.FromArgb(239, 107, 72);
            lblTaiKhoan.ForeColor = Color.White;

            lblNhomQuyen.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblNhomQuyen.ForeColor = Color.Navy;
        }

        private void picNhomQuyen_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmNhomQuyen());
            lblTaiKhoan.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblTaiKhoan.ForeColor = Color.Navy;

            lblNhomQuyen.BackColor = Color.FromArgb(239, 107, 72);
            lblNhomQuyen.ForeColor = Color.White;
        }

        private void picTaiKhoan_MouseEnter(object sender, EventArgs e)
        {
            picTaiKhoan.BorderStyle = BorderStyle.FixedSingle;
            picTaiKhoan.Cursor = Cursors.Hand;
            picTaiKhoan.BackColor = Color.Bisque;
        }

        private void picTaiKhoan_MouseLeave(object sender, EventArgs e)
        {
            picTaiKhoan.BorderStyle = BorderStyle.None;
            picTaiKhoan.BackColor = Color.Transparent;
        }

        private void picNhomQuyen_MouseEnter(object sender, EventArgs e)
        {
            picNhomQuyen.BorderStyle = BorderStyle.FixedSingle;
            picNhomQuyen.Cursor = Cursors.Hand;
            picNhomQuyen.BackColor = Color.Bisque;
        }

        private void picNhomQuyen_MouseLeave(object sender, EventArgs e)
        {
            picNhomQuyen.BorderStyle = BorderStyle.None;
            picNhomQuyen.BackColor = Color.Transparent;
        }

        
    }
}
