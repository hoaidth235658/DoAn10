using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using DO_AN_QLNS_TL.Migrations;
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
    public partial class frmTabChamCong : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        private frmChinh _frmChinh;
        public frmTabChamCong(frmChinh frm)
        {
            InitializeComponent();
            _frmChinh = frm;
        }
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.D1 && phanQuyenHelper.CoQuyen(context, "BANGCONG", "Xem"))
            {
                picBangCong_Click(null, null);
            }

            else if (e.Control && e.KeyCode == Keys.D2 && phanQuyenHelper.CoQuyen(context, "CHAMCONG", "Xem"))
            {
                picChamCongHienTai_Click(null, null);

            }
            else if (e.Control && e.KeyCode == Keys.D3 && phanQuyenHelper.CoQuyen(context, "CHECKINCHECKOUT", "Xem"))
            {
                picCheckInOut_Click(null, null);
            }

            else if (e.Control && e.KeyCode == Keys.D4 && phanQuyenHelper.CoQuyen(context, "CALAM", "Xem"))
            {
                picCaLam_Click(null, null);
            }

            e.SuppressKeyPress = true;
        }
        private void frmTabChamCong_Load(object sender, EventArgs e)
        {
            // Phân quyền danh mục
            if (!phanQuyenHelper.CoQuyen(context, "BANGCONG", "Xem"))
            {
                pnBangCong.Visible = false;
            }
            if (!phanQuyenHelper.CoQuyen(context, "CHECKINCHECKOUT", "Xem"))
            {
                pnCheckInOut.Visible = false;
            }
            if (!phanQuyenHelper.CoQuyen(context, "CHAMCONG", "Xem"))
            {
                pnChamCong.Visible = false;
            }
            if (!phanQuyenHelper.CoQuyen(context, "CALAM", "Xem"))
            {
                pnCaLam.Visible = false;

            }
            // Bật màu cho lbl
            if (pnBangCong.Visible)
            {
                lblBangCong.BackColor = Color.FromArgb(239, 107, 72);
                lblBangCong.ForeColor = Color.White;
            }
            else if (pnChamCong.Visible)
            {
                lblChamCong.BackColor = Color.FromArgb(239, 107, 72);
                lblChamCong.ForeColor = Color.White;
            }
            else if (pnCheckInOut.Visible)
            {
                lblCheckInOut.BackColor = Color.FromArgb(239, 107, 72);
                lblCheckInOut.ForeColor = Color.White;
            }
            else if (pnCaLam.Visible)
            {
                lblCaLam.BackColor = Color.FromArgb(239, 107, 72);
                lblCaLam.ForeColor = Color.White;
            }
        }

        private void picBangCong_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmBangCong());
            lblBangCong.BackColor = Color.FromArgb(239, 107, 72);
            lblBangCong.ForeColor = Color.White;

            lblChamCong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChamCong.ForeColor = Color.Navy;

            lblCaLam.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblCaLam.ForeColor = Color.Navy;

            lblCheckInOut.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblCheckInOut.ForeColor = Color.Navy;
        }

        private void picChamCongHienTai_Click(object sender, EventArgs e)
        {
            int? nhanVienID = NguoiDungHienTai.NhanVienID;
            _frmChinh.OpenChildForm(new frmChamCong(nhanVienID, DateTime.Now.Month, DateTime.Now.Year));

            lblBangCong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBangCong.ForeColor = Color.Navy;

            lblChamCong.BackColor = Color.FromArgb(239, 107, 72);
            lblChamCong.ForeColor = Color.White;

            lblCaLam.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblCaLam.ForeColor = Color.Navy;

            lblCheckInOut.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblCheckInOut.ForeColor = Color.Navy;
        }

        private void picCaLam_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmCaLam());
            lblBangCong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBangCong.ForeColor = Color.Navy;

            lblChamCong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChamCong.ForeColor = Color.Navy;

            lblCaLam.BackColor = Color.FromArgb(239, 107, 72);
            lblCaLam.ForeColor = Color.White;

            lblCheckInOut.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblCheckInOut.ForeColor = Color.Navy;
        }
        private void picCheckInOut_Click(object sender, EventArgs e)
        {
            if(NguoiDungHienTai.NhanVienID == null)
            {
                MessageBox.Show("Để xem được chữ năng này bạn phải dùng tài khoản của nhân viên!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }    
            _frmChinh.OpenChildForm(new frmCheckInOut());
            lblBangCong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBangCong.ForeColor = Color.Navy;

            lblChamCong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChamCong.ForeColor = Color.Navy;

            lblCaLam.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblCaLam.ForeColor = Color.Navy;

            lblCheckInOut.BackColor = Color.FromArgb(239, 107, 72);
            lblCheckInOut.ForeColor = Color.White;
        }

        private void picBangCong_MouseEnter(object sender, EventArgs e)
        {
            picBangCong.BorderStyle = BorderStyle.FixedSingle;
            picBangCong.Cursor = Cursors.Hand;
            picBangCong.BackColor = Color.Bisque;
        }

        private void picBangCong_MouseLeave(object sender, EventArgs e)
        {
            picBangCong.BorderStyle = BorderStyle.None;
            picBangCong.BackColor = Color.Transparent;
        }

        private void picChamCongHienTai_MouseEnter(object sender, EventArgs e)
        {
            picChamCongHienTai.BorderStyle = BorderStyle.FixedSingle;
            picChamCongHienTai.Cursor = Cursors.Hand;
            picChamCongHienTai.BackColor = Color.Bisque;
        }

        private void picChamCongHienTai_MouseLeave(object sender, EventArgs e)
        {
            picChamCongHienTai.BorderStyle = BorderStyle.None;
            picChamCongHienTai.BackColor = Color.Transparent;
        }

        private void picCaLam_MouseEnter(object sender, EventArgs e)
        {
            picCaLam.BorderStyle = BorderStyle.FixedSingle;
            picCaLam.Cursor = Cursors.Hand;
            picCaLam.BackColor = Color.Bisque;
        }

        private void picCaLam_MouseLeave(object sender, EventArgs e)
        {
            picCaLam.BorderStyle = BorderStyle.None;
            picCaLam.BackColor = Color.Transparent;
        }

        private void picCheckInOut_MouseEnter(object sender, EventArgs e)
        {
            picCheckInOut.BorderStyle = BorderStyle.FixedSingle;
            picCheckInOut.Cursor = Cursors.Hand;
            picCheckInOut.BackColor = Color.Bisque;
        }

        private void picCheckInOut_MouseLeave(object sender, EventArgs e)
        {
            picCheckInOut.BorderStyle = BorderStyle.None;
            picCheckInOut.BackColor = Color.Transparent;
        }
    }
}
