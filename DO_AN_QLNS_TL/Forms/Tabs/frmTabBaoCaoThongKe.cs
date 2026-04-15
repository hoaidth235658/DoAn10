using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using DO_AN_QLNS_TL.Reports;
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
    public partial class frmTabBaoCaoThongKe : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        private frmChinh _frmChinh;
        public frmTabBaoCaoThongKe(frmChinh frm)
        {
            InitializeComponent();
            _frmChinh = frm;
        }
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.D1 && phanQuyenHelper.CoQuyen(context, "BAOCAONHANSU", "Xem"))
            {
                picBaoCaoNhanSu_Click(null, null);
            }

            else if (e.Control && e.KeyCode == Keys.D2 && phanQuyenHelper.CoQuyen(context, "BAOCAOCHAMCONG", "Xem"))
            {
                picBaoCaoChamCong_Click(null, null);

            }
            else if (e.Control && e.KeyCode == Keys.D3 && phanQuyenHelper.CoQuyen(context, "BAOCAOBANGLUONG", "Xem"))
            {
                picBaoCaoBangLuong_Click(null, null);
            }

            else if (e.Control && e.KeyCode == Keys.D4 && phanQuyenHelper.CoQuyen(context, "PHIEULUONGCANHAN", "Xem"))
            {
                picPhieuLuongCaNhan_Click(null, null);
            }

            else if (e.Control && e.KeyCode == Keys.D5 && phanQuyenHelper.CoQuyen(context, "THONGKENHANSU", "Xem"))
            {
                picThongKeLuong_Click(null, null);
            }

            else if (e.Control && e.KeyCode == Keys.D6 && phanQuyenHelper.CoQuyen(context, "THONGKELUONG", "Xem"))
            {
                picThongKeNhanSu_Click(null, null);
            }

            else if (e.Control && e.KeyCode == Keys.D7 && phanQuyenHelper.CoQuyen(context, "THONGKEHOPDONG", "Xem"))
            {
                picThongKeHopDong_Click(null, null);
            }

            e.SuppressKeyPress = true;
        }

        private void frmTabBaoCaoThongKe_Load(object sender, EventArgs e)
        {
            // Phân quyền danh mục
            if (!phanQuyenHelper.CoQuyen(context, "BAOCAONHANSU", "Xem"))
            {
                pnBaoCaoNhanSu.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "BAOCAOCHAMCONG", "Xem"))
            {
                pnBaoCaoChamCong.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "BAOCAOBANGLUONG", "Xem"))
            {
                pnBaoCaoBangLuong.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "PHIEULUONGCANHAN", "Xem"))
            {
                pnPhieuLuongCaNhan.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "THONGKENHANSU", "Xem"))
            {
                pnThongKeNhanSu.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "THONGKELUONG", "Xem"))
            {
                pnThongKeLuong.Visible = false;
            }
            if (!phanQuyenHelper.CoQuyen(context, "THONGKEHOPDONG", "Xem"))
            {
                pnThongKeHopDong.Visible = false;
            }


            // Bật màu cho lbl
            if (pnBaoCaoNhanSu.Visible)
            {
                lblBaoCaoNhanSu.BackColor = Color.FromArgb(239, 107, 72);
                lblBaoCaoNhanSu.ForeColor = Color.White;
            }
            else if (pnBaoCaoChamCong.Visible)
            {
                lblBaoCaoChamCong.BackColor = Color.FromArgb(239, 107, 72);
                lblBaoCaoChamCong.ForeColor = Color.White;
            }
            else if (pnBaoCaoBangLuong.Visible)
            {
                lblBaoCaoBangLuong.BackColor = Color.FromArgb(239, 107, 72);
                lblBaoCaoBangLuong.ForeColor = Color.White;
            }
            else if (pnPhieuLuongCaNhan.Visible)
            {
                lblPhieuLuongCaNhan.BackColor = Color.FromArgb(239, 107, 72);
                lblPhieuLuongCaNhan.ForeColor = Color.White;
            }
            else if (pnThongKeNhanSu.Visible)
            {
                lblThongKeNhanSu.BackColor = Color.FromArgb(239, 107, 72);
                lblThongKeNhanSu.ForeColor = Color.White;
            }
            else if (pnThongKeLuong.Visible)
            {
                lblThongKeLuong.BackColor = Color.FromArgb(239, 107, 72);
                lblThongKeLuong.ForeColor = Color.White;
            }
            else if (pnThongKeHopDong.Visible)
            {
                lblThongKeHopDong.BackColor = Color.FromArgb(239, 107, 72);
                lblThongKeHopDong.ForeColor = Color.White;
            }
        }

        private void picBaoCaoNhanSu_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmBaoCaoNhanSu());

            lblBaoCaoNhanSu.BackColor = Color.FromArgb(239, 107, 72);
            lblBaoCaoNhanSu.ForeColor = Color.White;

            lblBaoCaoChamCong.BackColor = Color.Transparent;

            if(NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBaoCaoChamCong.ForeColor = Color.Navy;
            

            lblBaoCaoBangLuong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBaoCaoBangLuong.ForeColor = Color.Navy;

            lblPhieuLuongCaNhan.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblPhieuLuongCaNhan.ForeColor = Color.Navy;

            lblThongKeNhanSu.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongKeNhanSu.ForeColor = Color.Navy;

            lblThongKeLuong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongKeLuong.ForeColor = Color.Navy;

            lblThongKeHopDong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongKeHopDong.ForeColor = Color.Navy;
        }

        private void picBaoCaoChamCong_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmBaoCaoChamCong());

            lblBaoCaoNhanSu.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBaoCaoNhanSu.ForeColor = Color.Navy;

            lblBaoCaoChamCong.BackColor = Color.FromArgb(239, 107, 72);
            lblBaoCaoChamCong.ForeColor = Color.White;

            lblBaoCaoBangLuong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBaoCaoBangLuong.ForeColor = Color.Navy;

            lblPhieuLuongCaNhan.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblPhieuLuongCaNhan.ForeColor = Color.Navy;

            lblThongKeNhanSu.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongKeNhanSu.ForeColor = Color.Navy;

            lblThongKeLuong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongKeLuong.ForeColor = Color.Navy;

            lblThongKeHopDong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongKeHopDong.ForeColor = Color.Navy;
        }

        private void picBaoCaoBangLuong_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmBaoCaoBangLuong());

            lblBaoCaoNhanSu.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBaoCaoNhanSu.ForeColor = Color.Navy;

            lblBaoCaoChamCong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBaoCaoChamCong.ForeColor = Color.Navy;

            lblBaoCaoBangLuong.BackColor = Color.FromArgb(239, 107, 72);
            lblBaoCaoBangLuong.ForeColor = Color.White;

            lblPhieuLuongCaNhan.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblPhieuLuongCaNhan.ForeColor = Color.Navy;

            lblThongKeNhanSu.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongKeNhanSu.ForeColor = Color.Navy;

            lblThongKeLuong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongKeLuong.ForeColor = Color.Navy;

            lblThongKeHopDong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongKeHopDong.ForeColor = Color.Navy;
        }

        private void picPhieuLuongCaNhan_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmPhieuLuongCaNhan());

            lblBaoCaoNhanSu.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBaoCaoNhanSu.ForeColor = Color.Navy;

            lblBaoCaoChamCong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBaoCaoChamCong.ForeColor = Color.Navy;

            lblBaoCaoBangLuong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBaoCaoBangLuong.ForeColor = Color.Navy;

            lblPhieuLuongCaNhan.BackColor = Color.FromArgb(239, 107, 72);
            lblPhieuLuongCaNhan.ForeColor = Color.White;

            lblThongKeNhanSu.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongKeNhanSu.ForeColor = Color.Navy;

            lblThongKeLuong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongKeLuong.ForeColor = Color.Navy;

            lblThongKeHopDong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongKeHopDong.ForeColor = Color.Navy;
        }
        private void picThongKeNhanSu_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmThongKeNhanSu());

            lblBaoCaoNhanSu.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBaoCaoNhanSu.ForeColor = Color.Navy;

            lblBaoCaoChamCong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBaoCaoChamCong.ForeColor = Color.Navy;

            lblBaoCaoBangLuong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBaoCaoBangLuong.ForeColor = Color.Navy;

            lblPhieuLuongCaNhan.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblPhieuLuongCaNhan.ForeColor = Color.Navy;

            lblThongKeNhanSu.BackColor = Color.FromArgb(239, 107, 72);
            lblThongKeNhanSu.ForeColor = Color.White;

            lblThongKeLuong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongKeLuong.ForeColor = Color.Navy;

            lblThongKeHopDong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongKeHopDong.ForeColor = Color.Navy;
        }
        private void picThongKeLuong_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmThongKeLuong());

            lblBaoCaoNhanSu.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBaoCaoNhanSu.ForeColor = Color.Navy;

            lblBaoCaoChamCong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBaoCaoChamCong.ForeColor = Color.Navy;

            lblBaoCaoBangLuong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBaoCaoBangLuong.ForeColor = Color.Navy;

            lblPhieuLuongCaNhan.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblPhieuLuongCaNhan.ForeColor = Color.Navy;

            lblThongKeNhanSu.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongKeNhanSu.ForeColor = Color.Navy;

            lblThongKeLuong.BackColor = Color.FromArgb(239, 107, 72);
            lblThongKeLuong.ForeColor = Color.White;

            lblThongKeHopDong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongKeHopDong.ForeColor = Color.Navy;
        }



        private void picThongKeHopDong_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmThongKeHopDong());

            lblBaoCaoNhanSu.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBaoCaoNhanSu.ForeColor = Color.Navy;

            lblBaoCaoChamCong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBaoCaoChamCong.ForeColor = Color.Navy;

            lblBaoCaoBangLuong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblBaoCaoBangLuong.ForeColor = Color.Navy;

            lblPhieuLuongCaNhan.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblPhieuLuongCaNhan.ForeColor = Color.Navy;

            lblThongKeNhanSu.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongKeNhanSu.ForeColor = Color.Navy;

            lblThongKeLuong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongKeLuong.ForeColor = Color.Navy;

            lblThongKeHopDong.BackColor = Color.FromArgb(239, 107, 72);
            lblThongKeHopDong.ForeColor = Color.White;
        }

        private void picBaoCaoNhanSu_MouseEnter(object sender, EventArgs e)
        {
            picBaoCaoNhanSu.BorderStyle = BorderStyle.FixedSingle;
            picBaoCaoNhanSu.Cursor = Cursors.Hand;
            picBaoCaoNhanSu.BackColor = Color.Bisque;
        }

        private void picBaoCaoNhanSu_MouseLeave(object sender, EventArgs e)
        {
            picBaoCaoNhanSu.BorderStyle = BorderStyle.None;
            picBaoCaoNhanSu.BackColor = Color.Transparent;
        }

        private void picBaoCaoChamCong_MouseEnter(object sender, EventArgs e)
        {
            picBaoCaoChamCong.BorderStyle = BorderStyle.FixedSingle;
            picBaoCaoChamCong.Cursor = Cursors.Hand;
            picBaoCaoChamCong.BackColor = Color.Bisque;
        }

        private void picBaoCaoChamCong_MouseLeave(object sender, EventArgs e)
        {
            picBaoCaoChamCong.BorderStyle = BorderStyle.None;
            picBaoCaoChamCong.BackColor = Color.Transparent;
        }

        private void picBaoCaoBangLuong_MouseEnter(object sender, EventArgs e)
        {
            picBaoCaoBangLuong.BorderStyle = BorderStyle.FixedSingle;
            picBaoCaoBangLuong.Cursor = Cursors.Hand;
            picBaoCaoBangLuong.BackColor = Color.Bisque;
        }

        private void picBaoCaoBangLuong_MouseLeave(object sender, EventArgs e)
        {
            picBaoCaoBangLuong.BorderStyle = BorderStyle.None;
            picBaoCaoBangLuong.BackColor = Color.Transparent;
        }

        private void picPhieuLuongCaNhan_MouseEnter(object sender, EventArgs e)
        {
            picPhieuLuongCaNhan.BorderStyle = BorderStyle.FixedSingle;
            picPhieuLuongCaNhan.Cursor = Cursors.Hand;
            picPhieuLuongCaNhan.BackColor = Color.Bisque;
        }

        private void picPhieuLuongCaNhan_MouseLeave(object sender, EventArgs e)
        {
            picPhieuLuongCaNhan.BorderStyle = BorderStyle.None;
            picPhieuLuongCaNhan.BackColor = Color.Transparent;
        }

        private void picThongKeLuong_MouseEnter(object sender, EventArgs e)
        {
            picThongKeLuong.BorderStyle = BorderStyle.FixedSingle;
            picThongKeLuong.Cursor = Cursors.Hand;
            picThongKeLuong.BackColor = Color.Bisque;
        }

        private void picThongKeLuong_MouseLeave(object sender, EventArgs e)
        {
            picThongKeLuong.BorderStyle = BorderStyle.None;
            picThongKeLuong.BackColor = Color.Transparent;
        }


        private void picThongKeHopDong_MouseEnter(object sender, EventArgs e)
        {
            picThongKeHopDong.BorderStyle = BorderStyle.FixedSingle;
            picThongKeHopDong.Cursor = Cursors.Hand;
            picThongKeHopDong.BackColor = Color.Bisque;
        }

        private void picThongKeHopDong_MouseLeave(object sender, EventArgs e)
        {
            picThongKeHopDong.BorderStyle = BorderStyle.None;
            picThongKeHopDong.BackColor = Color.Transparent;
        }

        private void picThongKeNhanSu_MouseEnter(object sender, EventArgs e)
        {
            picThongKeNhanSu.BorderStyle = BorderStyle.FixedSingle;
            picThongKeNhanSu.Cursor = Cursors.Hand;
            picThongKeNhanSu.BackColor = Color.Bisque;
        }

        private void picThongKeNhanSu_MouseLeave(object sender, EventArgs e)
        {
            picThongKeNhanSu.BorderStyle = BorderStyle.None;
            picThongKeNhanSu.BackColor = Color.Transparent;
        }

        private void frmTabBaoCaoThongKe_KeyDown(object sender, KeyEventArgs e)
        {
            
        }
    }
}
