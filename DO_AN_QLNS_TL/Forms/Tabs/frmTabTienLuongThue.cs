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
    public partial class frmTabTienLuongThue : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        private frmChinh _frmChinh;
        public frmTabTienLuongThue(frmChinh frm)
        {
            InitializeComponent();
            _frmChinh = frm;
        }
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.D1 && phanQuyenHelper.CoQuyen(context, "BANGLUONG", "Xem"))
            {
                picBangLuong_Click(null, null);
            }

            else if (e.Control && e.KeyCode == Keys.D2 && phanQuyenHelper.CoQuyen(context, "BANGLUONGCHITIET", "Xem"))
            {
                picBangLuongChiTiet_Click(null, null);

            }
            else if (e.Control && e.KeyCode == Keys.D3 && phanQuyenHelper.CoQuyen(context, "PHUCAPHOPDONG", "Xem"))
            {
                picPhuCapHopDong_Click(null, null);
            }

            else if (e.Control && e.KeyCode == Keys.D4 && phanQuyenHelper.CoQuyen(context, "KHAUTRU", "Xem"))
            {
                picKhauTru_Click(null, null);
            }

            else if (e.Control && e.KeyCode == Keys.D5 && phanQuyenHelper.CoQuyen(context, "THUONG", "Xem"))
            {
                picThuong_Click(null, null);
            }

            else if (e.Control && e.KeyCode == Keys.D6 && phanQuyenHelper.CoQuyen(context, "THUETNCN", "Xem"))
            {
                picThueTNCN_Click(null, null);
            }

            e.SuppressKeyPress = true;
        }
        private void frmTabTienLuongThue_Load(object sender, EventArgs e)
        {
            lblBangLuong.BackColor = Color.FromArgb(239, 107, 72);
            lblBangLuong.ForeColor = Color.White;

            // Phân quyền danh mục
            if (!phanQuyenHelper.CoQuyen(context, "BANGLUONG", "Xem"))
            {
                pnBangLuong.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "BANGLUONGCHITIET", "Xem"))
            {
                pnBangLuongChiTiet.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "PHUCAPHOPDONG", "Xem"))
            {
                pnPhuCapHopDong.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "KHAUTRU", "Xem"))
            {
                pnKhauTru.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "THUONG", "Xem"))
            {
                pnThuong.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "THUETNCN", "Xem"))
            {
                pnThueTNCN.Visible = false;
            }

            // Bật màu cho lbl
            if (pnBangLuong.Visible)
            {
                lblBangLuong.BackColor = Color.FromArgb(239, 107, 72);
                lblBangLuong.ForeColor = Color.White;
            }
            else if (pnBangLuongChiTiet.Visible)
            {
                lblBangLuongChiTiet.BackColor = Color.FromArgb(239, 107, 72);
                lblBangLuongChiTiet.ForeColor = Color.White;
            }
            else if (pnPhuCapHopDong.Visible)
            {
                lblPhuCapHopDong.BackColor = Color.FromArgb(239, 107, 72);
                lblPhuCapHopDong.ForeColor = Color.White;
            }
            else if (pnKhauTru.Visible)
            {
                lblKhauTru.BackColor = Color.FromArgb(239, 107, 72);
                lblKhauTru.ForeColor = Color.White;
            }
            else if (pnThuong.Visible)
            {
                lblThuong.BackColor = Color.FromArgb(239, 107, 72);
                lblThuong.ForeColor = Color.White;
            }
            else if (pnThueTNCN.Visible)
            {
                lblThueTNCN.BackColor = Color.FromArgb(239, 107, 72);
                lblThueTNCN.ForeColor = Color.White;
            }
        }

        private void picBangLuong_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmBangLuong());
            lblBangLuong.BackColor = Color.FromArgb(239, 107, 72);
            lblBangLuong.ForeColor = Color.White;

            lblBangLuongChiTiet.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBangLuongChiTiet.ForeColor = Color.Navy;

            lblPhuCapHopDong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblPhuCapHopDong.ForeColor = Color.Navy;

            lblKhauTru.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblKhauTru.ForeColor = Color.Navy;

            lblThuong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThuong.ForeColor = Color.Navy;

            lblThueTNCN.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThueTNCN.ForeColor = Color.Navy;
        }
        private void picBangLuongChiTiet_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmBangLuongChiTiet());
            lblBangLuong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBangLuong.ForeColor = Color.Navy;

            lblBangLuongChiTiet.BackColor = Color.FromArgb(239, 107, 72);
            lblBangLuongChiTiet.ForeColor = Color.White;

            lblPhuCapHopDong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblPhuCapHopDong.ForeColor = Color.Navy;

            lblKhauTru.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblKhauTru.ForeColor = Color.Navy;

            lblThuong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThuong.ForeColor = Color.Navy;

            lblThueTNCN.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThueTNCN.ForeColor = Color.Navy;
        }
        private void picPhuCapHopDong_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmPhuCapHopDong());
            lblBangLuong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBangLuong.ForeColor = Color.Navy;

            lblBangLuongChiTiet.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBangLuongChiTiet.ForeColor = Color.Navy;

            lblPhuCapHopDong.BackColor = Color.FromArgb(239, 107, 72);
            lblPhuCapHopDong.ForeColor = Color.White;

            lblKhauTru.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblKhauTru.ForeColor = Color.Navy;

            lblThuong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThuong.ForeColor = Color.Navy;

            lblThueTNCN.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThueTNCN.ForeColor = Color.Navy;
        }

        private void picKhauTru_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmKhauTru());
            lblBangLuong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBangLuong.ForeColor = Color.Navy;

            lblBangLuongChiTiet.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBangLuongChiTiet.ForeColor = Color.Navy;

            lblPhuCapHopDong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblPhuCapHopDong.ForeColor = Color.Navy;

            lblKhauTru.BackColor = Color.FromArgb(239, 107, 72);
            lblKhauTru.ForeColor = Color.White;

            lblThuong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThuong.ForeColor = Color.Navy;

            lblThueTNCN.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThueTNCN.ForeColor = Color.Navy;
        }

        private void picThuong_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmThuong());
            lblBangLuong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBangLuong.ForeColor = Color.Navy;

            lblBangLuongChiTiet.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBangLuongChiTiet.ForeColor = Color.Navy;

            lblPhuCapHopDong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblPhuCapHopDong.ForeColor = Color.Navy;

            lblKhauTru.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblKhauTru.ForeColor = Color.Navy;

            lblThuong.BackColor = Color.FromArgb(239, 107, 72);
            lblThuong.ForeColor = Color.White;

            lblThueTNCN.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThueTNCN.ForeColor = Color.Navy;
        }

        private void picThueTNCN_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmThueTNCN());
            lblBangLuong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBangLuong.ForeColor = Color.Navy;

            lblBangLuongChiTiet.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBangLuongChiTiet.ForeColor = Color.Navy;

            lblPhuCapHopDong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblPhuCapHopDong.ForeColor = Color.Navy;

            lblKhauTru.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblKhauTru.ForeColor = Color.Navy;

            lblThuong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThuong.ForeColor = Color.Navy;

            lblThueTNCN.BackColor = Color.FromArgb(239, 107, 72);
            lblThueTNCN.ForeColor = Color.White;
        }

        private void picBangLuong_MouseEnter(object sender, EventArgs e)
        {
            picBangLuong.BorderStyle = BorderStyle.FixedSingle;
            picBangLuong.Cursor = Cursors.Hand;
            picBangLuong.BackColor = Color.Bisque;
        }

        private void picBangLuong_MouseLeave(object sender, EventArgs e)
        {
            picBangLuong.BorderStyle = BorderStyle.None;
            picBangLuong.BackColor = Color.Transparent;
        }

        private void picPhuCapHopDong_MouseEnter(object sender, EventArgs e)
        {
            picPhuCapHopDong.BorderStyle = BorderStyle.FixedSingle;
            picPhuCapHopDong.Cursor = Cursors.Hand;
            picPhuCapHopDong.BackColor = Color.Bisque;
        }

        private void picPhuCapHopDong_MouseLeave(object sender, EventArgs e)
        {
            picPhuCapHopDong.BorderStyle = BorderStyle.None;
            picPhuCapHopDong.BackColor = Color.Transparent;
        }

        private void picKhauTru_MouseEnter(object sender, EventArgs e)
        {
            picKhauTru.BorderStyle = BorderStyle.FixedSingle;
            picKhauTru.Cursor = Cursors.Hand;
            picKhauTru.BackColor = Color.Bisque;
        }

        private void picKhauTru_MouseLeave(object sender, EventArgs e)
        {
            picKhauTru.BorderStyle = BorderStyle.None;
            picKhauTru.BackColor = Color.Transparent;
        }

        private void picThuong_MouseEnter(object sender, EventArgs e)
        {
            picThuong.BorderStyle = BorderStyle.FixedSingle;
            picThuong.Cursor = Cursors.Hand;
            picThuong.BackColor = Color.Bisque;
        }

        private void picThuong_MouseLeave(object sender, EventArgs e)
        {
            picThuong.BorderStyle = BorderStyle.None;
            picThuong.BackColor = Color.Transparent;
        }

        private void picThueTNCN_MouseEnter(object sender, EventArgs e)
        {
            picThueTNCN.BorderStyle = BorderStyle.FixedSingle;
            picThueTNCN.Cursor = Cursors.Hand;
            picThueTNCN.BackColor = Color.Bisque;
        }

        private void picThueTNCN_MouseLeave(object sender, EventArgs e)
        {
            picThueTNCN.BorderStyle = BorderStyle.None;
            picThueTNCN.BackColor = Color.Transparent;
        }

        private void picBangLuongChiTiet_MouseEnter(object sender, EventArgs e)
        {
            picBangLuongChiTiet.BorderStyle = BorderStyle.FixedSingle;
            picBangLuongChiTiet.Cursor = Cursors.Hand;
            picBangLuongChiTiet.BackColor = Color.Bisque;
        }

        private void picBangLuongChiTiet_MouseLeave(object sender, EventArgs e)
        {
            picBangLuongChiTiet.BorderStyle = BorderStyle.None;
            picBangLuongChiTiet.BackColor = Color.Transparent;
        }
    }
}
