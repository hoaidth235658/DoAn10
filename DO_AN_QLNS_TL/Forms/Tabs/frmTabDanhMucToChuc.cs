using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using DO_AN_QLNS_TL.Migrations;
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

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmTabDanhMucToChuc : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        private frmChinh _frmChinh;
        public frmTabDanhMucToChuc(frmChinh frm)
        {
            InitializeComponent();
            _frmChinh = frm;
        }
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.D1 && phanQuyenHelper.CoQuyen(context, "CHUCVU", "Xem") )
            {
                picChucVu_Click(null, null);
            }

            else if (e.Control && e.KeyCode == Keys.D2 && phanQuyenHelper.CoQuyen(context, "PHONGBAN", "Xem") )
            {
                picPhongBan_Click(null, null);

            }
            else if (e.Control && e.KeyCode == Keys.D3 && phanQuyenHelper.CoQuyen(context, "NGANHANG", "Xem"))
            {
                picNganHang_Click(null, null);
            }

            else if (e.Control && e.KeyCode == Keys.D4 && phanQuyenHelper.CoQuyen(context, "TRUONGHOC", "Xem"))
            {
                picTruongHoc_Click(null, null);
            }

            else if (e.Control && e.KeyCode == Keys.D5 && phanQuyenHelper.CoQuyen(context, "CHUYENNGANH", "Xem"))
            {
                picChuyenNgang_Click(null, null);
            }

            else if (e.Control && e.KeyCode == Keys.D6 && phanQuyenHelper.CoQuyen(context, "LOAIBANGCAP", "Xem"))
            {
                picLoaiBangCap_Click(null, null);
            }

            else if (e.Control && e.KeyCode == Keys.D7 && phanQuyenHelper.CoQuyen(context, "LOAICHUNGCHI", "Xem"))
            {
                picLoaiChungChi_Click(null, null);
            }
            else if (e.Control && e.KeyCode == Keys.D8 && phanQuyenHelper.CoQuyen(context, "QUANHE", "Xem"))
            {
                picQuanHe_Click(null, null);
            }

            e.SuppressKeyPress = true;
        }
        private void frmTabDanhMucToChuc_Load(object sender, EventArgs e)
        {
            // Phân quyền danh mục
            if (!phanQuyenHelper.CoQuyen(context, "CHUCVU", "Xem"))
            {
                pnChucVu.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "PHONGBAN", "Xem"))
            {
                pnPhongBan.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "NGANHANG", "Xem"))
            {
                pnNganHang.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "TRUONGHOC", "Xem"))
            {
                pnTruongHoc.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "CHUYENNGANH", "Xem"))
            {
                pnChuyenNganh.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "LOAIBANGCAP", "Xem"))
            {
                pnLoaiBangCap.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "LOAICHUNGCHI", "Xem"))
            {
                pnLoaiChungChi.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "QUANHE", "Xem"))
            {
                pnQuanHe.Visible = false;
            }

            // Bật màu cho lbl
            if (pnChucVu.Visible)
            {
                lblChucVu.BackColor = Color.FromArgb(239, 107, 72);
                lblChucVu.ForeColor = Color.White;
            }
            else if (pnPhongBan.Visible)
            {
                lblPhongBan.BackColor = Color.FromArgb(239, 107, 72);
                lblPhongBan.ForeColor = Color.White;
            }
            else if (pnNganHang.Visible)
            {
                lblNganHang.BackColor = Color.FromArgb(239, 107, 72);
                lblNganHang.ForeColor = Color.White;
            }
            else if (pnTruongHoc.Visible)
            {
                lblTruongHoc.BackColor = Color.FromArgb(239, 107, 72);
                lblTruongHoc.ForeColor = Color.White;
            }
            else if (pnChuyenNganh.Visible)
            {
                lblChuyenNganh.BackColor = Color.FromArgb(239, 107, 72);
                lblChuyenNganh.ForeColor = Color.White;
            }
            else if (pnLoaiBangCap.Visible)
            {
                lblLoaiBangCap.BackColor = Color.FromArgb(239, 107, 72);
                lblLoaiBangCap.ForeColor = Color.White;
            }
            else if (pnLoaiChungChi.Visible)
            {
                lblLoaiChungChi.BackColor = Color.FromArgb(239, 107, 72);
                lblLoaiChungChi.ForeColor = Color.White;
            }
            else if (pnQuanHe.Visible)
            {
                lblQuanHe.BackColor = Color.FromArgb(239, 107, 72);
                lblQuanHe.ForeColor = Color.White;
            }
        }

        private void picChucVu_Click(object sender, EventArgs e)
        {
            
            _frmChinh.OpenChildForm(new frmChucVu());

            lblChucVu.BackColor = Color.FromArgb(239, 107, 72);
            lblChucVu.ForeColor = Color.White;

            lblPhongBan.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblPhongBan.ForeColor = Color.Navy;

            lblNganHang.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblNganHang.ForeColor = Color.Navy;

            lblTruongHoc.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblTruongHoc.ForeColor = Color.Navy;

            lblChuyenNganh.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChuyenNganh.ForeColor = Color.Navy;

            lblLoaiBangCap.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblLoaiBangCap.ForeColor = Color.Navy;

            lblLoaiChungChi.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblLoaiChungChi.ForeColor = Color.Navy;

            lblQuanHe.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblQuanHe.ForeColor = Color.Navy;

        }

        private void picPhongBan_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmPhongBan());

            lblChucVu.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChucVu.ForeColor = Color.Navy;

            lblPhongBan.BackColor = Color.FromArgb(239, 107, 72);
            lblPhongBan.ForeColor = Color.White;

            lblNganHang.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblNganHang.ForeColor = Color.Navy;

            lblTruongHoc.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblTruongHoc.ForeColor = Color.Navy;

            lblChuyenNganh.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChuyenNganh.ForeColor = Color.Navy;

            lblLoaiBangCap.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblLoaiBangCap.ForeColor = Color.Navy;

            lblLoaiChungChi.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblLoaiChungChi.ForeColor = Color.Navy;

            lblQuanHe.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblQuanHe.ForeColor = Color.Navy;

        }

        private void picNganHang_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmNganHang());

            lblPhongBan.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblPhongBan.ForeColor = Color.Navy;

            lblChucVu.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChucVu.ForeColor = Color.Navy;

            lblNganHang.BackColor = Color.FromArgb(239, 107, 72);
            lblNganHang.ForeColor = Color.White;

            lblTruongHoc.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblTruongHoc.ForeColor = Color.Navy;

            lblChuyenNganh.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChuyenNganh.ForeColor = Color.Navy;

            lblLoaiBangCap.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblLoaiBangCap.ForeColor = Color.Navy;

            lblLoaiChungChi.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblLoaiChungChi.ForeColor = Color.Navy;

            lblQuanHe.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblQuanHe.ForeColor = Color.Navy;
        }
        private void picTruongHoc_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmTruongHoc());

            lblNganHang.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblNganHang.ForeColor = Color.Navy;

            lblPhongBan.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblPhongBan.ForeColor = Color.Navy;

            lblChucVu.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChucVu.ForeColor = Color.Navy;

            lblTruongHoc.BackColor = Color.FromArgb(239, 107, 72);
            lblTruongHoc.ForeColor = Color.White;

            lblChuyenNganh.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChuyenNganh.ForeColor = Color.Navy;

            lblLoaiBangCap.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblLoaiBangCap.ForeColor = Color.Navy;

            lblLoaiChungChi.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblLoaiChungChi.ForeColor = Color.Navy;

            lblQuanHe.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblQuanHe.ForeColor = Color.Navy;
        }
        private void picChuyenNgang_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmChuyenNganh());

            lblTruongHoc.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblTruongHoc.ForeColor = Color.Navy; 

            lblNganHang.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblNganHang.ForeColor = Color.Navy;

            lblPhongBan.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblPhongBan.ForeColor = Color.Navy;

            lblChucVu.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChucVu.ForeColor = Color.Navy;

            lblChuyenNganh.BackColor = Color.FromArgb(239, 107, 72);
            lblChuyenNganh.ForeColor = Color.White;

            lblLoaiBangCap.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblLoaiBangCap.ForeColor = Color.Navy;

            lblLoaiChungChi.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblLoaiChungChi.ForeColor = Color.Navy;

            lblQuanHe.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblQuanHe.ForeColor = Color.Navy;
        }
        private void picLoaiBangCap_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmLoaiBangCap());

            lblTruongHoc.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblTruongHoc.ForeColor = Color.Navy; 

            lblNganHang.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblNganHang.ForeColor = Color.Navy;

            lblPhongBan.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblPhongBan.ForeColor = Color.Navy;

            lblChucVu.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChucVu.ForeColor = Color.Navy;

            lblChuyenNganh.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChuyenNganh.ForeColor = Color.Navy;

            lblLoaiBangCap.BackColor = Color.FromArgb(239, 107, 72);
            lblLoaiBangCap.ForeColor = Color.White;

            lblLoaiChungChi.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblLoaiChungChi.ForeColor = Color.Navy;

            lblQuanHe.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblQuanHe.ForeColor = Color.Navy;
        }
        private void picLoaiChungChi_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmLoaiChungChi());

            lblTruongHoc.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblTruongHoc.ForeColor = Color.Navy; 

            lblNganHang.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblNganHang.ForeColor = Color.Navy;

            lblPhongBan.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblPhongBan.ForeColor = Color.Navy;

            lblChucVu.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChucVu.ForeColor = Color.Navy;

            lblChuyenNganh.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChuyenNganh.ForeColor = Color.Navy;

            lblLoaiBangCap.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblLoaiBangCap.ForeColor = Color.Navy;

            lblLoaiChungChi.BackColor = Color.FromArgb(239, 107, 72);
            lblLoaiChungChi.ForeColor = Color.White;

            lblQuanHe.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblQuanHe.ForeColor = Color.Navy;
        }
        private void picQuanHe_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmQuanHe());

            lblTruongHoc.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblTruongHoc.ForeColor = Color.Navy; 

            lblNganHang.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblNganHang.ForeColor = Color.Navy;

            lblPhongBan.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblPhongBan.ForeColor = Color.Navy;

            lblChucVu.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChucVu.ForeColor = Color.Navy;

            lblChuyenNganh.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChuyenNganh.ForeColor = Color.Navy;

            lblLoaiBangCap.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblLoaiBangCap.ForeColor = Color.Navy;

            lblLoaiChungChi.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblLoaiChungChi.ForeColor = Color.Navy;

            lblQuanHe.BackColor = Color.FromArgb(239, 107, 72);
            lblQuanHe.ForeColor = Color.White;
        }
        private void picChucVu_MouseEnter(object sender, EventArgs e)
        {
            picChucVu.BorderStyle = BorderStyle.FixedSingle;
            picChucVu.Cursor = Cursors.Hand;
            picChucVu.BackColor = Color.Bisque;
        }

        private void picPhongBan_MouseEnter(object sender, EventArgs e)
        {
            picPhongBan.BorderStyle = BorderStyle.FixedSingle;
            picPhongBan.Cursor = Cursors.Hand;
            picPhongBan.BackColor = Color.Bisque;
        }

        private void picChucVu_MouseLeave(object sender, EventArgs e)
        {
            picChucVu.BorderStyle = BorderStyle.None;
            picChucVu.BackColor = Color.Transparent;
        }

        private void picPhongBan_MouseLeave(object sender, EventArgs e)
        {
            picPhongBan.BorderStyle = BorderStyle.None;
            picPhongBan.BackColor = Color.Transparent;
        }

        private void picNganHang_MouseEnter(object sender, EventArgs e)
        {
            picNganHang.BorderStyle = BorderStyle.FixedSingle;
            picNganHang.Cursor = Cursors.Hand;
            picNganHang.BackColor = Color.Bisque;
        }

        private void picNganHang_MouseLeave(object sender, EventArgs e)
        {
            picNganHang.BorderStyle = BorderStyle.None;
            picNganHang.BackColor = Color.Transparent;
        }

        private void picTruongHoc_MouseEnter(object sender, EventArgs e)
        {
            picTruongHoc.BorderStyle = BorderStyle.FixedSingle;
            picTruongHoc.Cursor = Cursors.Hand;
            picTruongHoc.BackColor = Color.Bisque;
        }

        private void picTruongHoc_MouseLeave(object sender, EventArgs e)
        {
            picTruongHoc.BorderStyle = BorderStyle.None;
            picTruongHoc.BackColor = Color.Transparent;
        }

        private void picChuyenNgang_MouseEnter(object sender, EventArgs e)
        {
            picChuyenNganh.BorderStyle = BorderStyle.FixedSingle;
            picChuyenNganh.Cursor = Cursors.Hand;
            picChuyenNganh.BackColor = Color.Bisque;
        }

        private void picChuyenNgang_MouseLeave(object sender, EventArgs e)
        {
            picChuyenNganh.BorderStyle = BorderStyle.None;
            picChuyenNganh.BackColor = Color.Transparent;
        }

        private void picLoaiBangCap_MouseEnter(object sender, EventArgs e)
        {
            picLoaiBangCap.BorderStyle = BorderStyle.FixedSingle;
            picLoaiBangCap.Cursor = Cursors.Hand;
            picLoaiBangCap.BackColor = Color.Bisque;
        }

        private void picLoaiBangCap_MouseLeave(object sender, EventArgs e)
        {
            picLoaiBangCap.BorderStyle = BorderStyle.None;
            picLoaiBangCap.BackColor = Color.Transparent;
        }

        private void picLoaiChungChi_MouseEnter(object sender, EventArgs e)
        {
            picLoaiChungChi.BorderStyle = BorderStyle.FixedSingle;
            picLoaiChungChi.Cursor = Cursors.Hand;
            picLoaiChungChi.BackColor = Color.Bisque;
        }

        private void picLoaiChungChi_MouseLeave(object sender, EventArgs e)
        {
            picLoaiChungChi.BorderStyle = BorderStyle.None;
            picLoaiChungChi.BackColor = Color.Transparent;
        }

        private void picQuanHe_MouseEnter(object sender, EventArgs e)
        {
            picQuanHe.BorderStyle = BorderStyle.FixedSingle;
            picQuanHe.Cursor = Cursors.Hand;
            picQuanHe.BackColor = Color.Bisque;
        }

        private void picQuanHe_MouseLeave(object sender, EventArgs e)
        {
            picQuanHe.BorderStyle = BorderStyle.None;
            picQuanHe.BackColor = Color.Transparent;
        }
    }
}
