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

namespace DO_AN_QLNS_TL.Forms.Tab
{
    public partial class frmTabHoSoNhanSu : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        private frmChinh _frmChinh;
        public frmTabHoSoNhanSu(frmChinh frm)
        {
            InitializeComponent();
            _frmChinh = frm;
        }
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.D1 && phanQuyenHelper.CoQuyen(context, "NHANVIEN", "Xem"))
            {
                picNhanVien_Click(null, null);
            }

            else if (e.Control && e.KeyCode == Keys.D2 && phanQuyenHelper.CoQuyen(context, "HOPDONG", "Xem"))
            {
                picHopDong_Click(null, null);

            }
            else if (e.Control && e.KeyCode == Keys.D3 && phanQuyenHelper.CoQuyen(context, "QUANHEGIADINH", "Xem"))
            {
                picQuanHeGiaDinh_Click(null, null);
            }

            else if (e.Control && e.KeyCode == Keys.D4 && phanQuyenHelper.CoQuyen(context, "TRINHDOHOCVAN", "Xem"))
            {
                picTrinhDoHocVan_Click(null, null);
            }

            else if (e.Control && e.KeyCode == Keys.D5 && phanQuyenHelper.CoQuyen(context, "CHUNGCHI", "Xem"))
            {
                picChungChi_Click(null, null);
            }

            else if (e.Control && e.KeyCode == Keys.D6 && phanQuyenHelper.CoQuyen(context, "THONGTINNGHI", "Xem"))
            {
                picThongTinNghi_Click(null, null);
            }

            e.SuppressKeyPress = true;
        }

        private void frmTabHoSoNhanSu_Load(object sender, EventArgs e)
        {
            // Phân quyền danh mục
            if (!phanQuyenHelper.CoQuyen(context, "NHANVIEN", "Xem"))
            {
                pnNhanVien.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "HOPDONG", "Xem"))
            {
                pnHopDong.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "QUANHEGIADINH", "Xem"))
            {
                pnQuanHeGiaDinh.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "TRINHDOHOCVAN", "Xem"))
            {
                pnTrinhDoHocVan.Visible = false;
            }

            if (!phanQuyenHelper.CoQuyen(context, "CHUNGCHI", "Xem"))
            {
                pnChungChi.Visible = false;
            }
            if (!phanQuyenHelper.CoQuyen(context, "THONGTINNGHI", "Xem"))
            {
                pnThongTinNghi.Visible = false;
            }

            // Bật màu cho lbl
            if (pnNhanVien.Visible)
            {
                lblNhanVien.BackColor = Color.FromArgb(239, 107, 72);
                lblNhanVien.ForeColor = Color.White;
            }
            else if (pnHopDong.Visible)
            {
                lblHopDong.BackColor = Color.FromArgb(239, 107, 72);
                lblHopDong.ForeColor = Color.White;
            }
            else if (pnQuanHeGiaDinh.Visible)
            {
                lblQuanHeGiaDinh.BackColor = Color.FromArgb(239, 107, 72);
                lblQuanHeGiaDinh.ForeColor = Color.White;
            }
            else if (pnTrinhDoHocVan.Visible)
            {
                lblTrinhDoHocVan.BackColor = Color.FromArgb(239, 107, 72);
                lblTrinhDoHocVan.ForeColor = Color.White;
            }
            else if (pnChungChi.Visible)
            {
                lblChungChi.BackColor = Color.FromArgb(239, 107, 72);
                lblChungChi.ForeColor = Color.White;
            }
            else if (pnThongTinNghi.Visible)
            {
                lblThongTinNghi.BackColor = Color.FromArgb(239, 107, 72);
                lblThongTinNghi.ForeColor = Color.White;
            }
        }

        private void picNhanVien_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmNhanVien());
            lblNhanVien.BackColor = Color.FromArgb(239, 107, 72);
            lblNhanVien.ForeColor = Color.White;

            lblHopDong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblHopDong.ForeColor = Color.Navy;

            lblQuanHeGiaDinh.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblQuanHeGiaDinh.ForeColor = Color.Navy;

            lblTrinhDoHocVan.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblTrinhDoHocVan.ForeColor = Color.Navy;

            lblChungChi.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChungChi.ForeColor = Color.Navy;

            lblThongTinNghi.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongTinNghi.ForeColor = Color.Navy;
        }

        private void picHopDong_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmHopDong());
            lblNhanVien.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblNhanVien.ForeColor = Color.Navy;

            lblHopDong.BackColor = Color.FromArgb(239, 107, 72);
            lblHopDong.ForeColor = Color.White;

            lblQuanHeGiaDinh.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblQuanHeGiaDinh.ForeColor = Color.Navy;

            lblTrinhDoHocVan.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblTrinhDoHocVan.ForeColor = Color.Navy;

            lblChungChi.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChungChi.ForeColor = Color.Navy;

            lblThongTinNghi.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongTinNghi.ForeColor = Color.Navy;
        }
        private void picQuanHeGiaDinh_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmQuanHeGiaDinh());
            lblNhanVien.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblNhanVien.ForeColor = Color.Navy;

            lblHopDong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblHopDong.ForeColor = Color.Navy;

            lblQuanHeGiaDinh.BackColor = Color.FromArgb(239, 107, 72);
            lblQuanHeGiaDinh.ForeColor = Color.White;

            lblTrinhDoHocVan.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblTrinhDoHocVan.ForeColor = Color.Navy;

            lblChungChi.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChungChi.ForeColor = Color.Navy;

            lblThongTinNghi.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongTinNghi.ForeColor = Color.Navy;
        }

        private void picTrinhDoHocVan_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmTrinhDoHocVan());
            lblNhanVien.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblNhanVien.ForeColor = Color.Navy;

            lblHopDong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblHopDong.ForeColor = Color.Navy;

            lblQuanHeGiaDinh.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblQuanHeGiaDinh.ForeColor = Color.Navy;

            lblTrinhDoHocVan.BackColor = Color.FromArgb(239, 107, 72);
            lblTrinhDoHocVan.ForeColor = Color.White;

            lblChungChi.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChungChi.ForeColor = Color.Navy;

            lblThongTinNghi.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongTinNghi.ForeColor = Color.Navy;
        }
        private void picChungChi_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmChungChi());
            lblNhanVien.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblNhanVien.ForeColor = Color.Navy;

            lblHopDong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblHopDong.ForeColor = Color.Navy;

            lblQuanHeGiaDinh.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblQuanHeGiaDinh.ForeColor = Color.Navy;

            lblTrinhDoHocVan.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblTrinhDoHocVan.ForeColor = Color.Navy;

            lblChungChi.BackColor = Color.FromArgb(239, 107, 72);
            lblChungChi.ForeColor = Color.White;

            lblThongTinNghi.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblThongTinNghi.ForeColor = Color.Navy;
        }
        private void picThongTinNghi_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmThongTinNghi());
            lblNhanVien.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblNhanVien.ForeColor = Color.Navy;

            lblHopDong.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblHopDong.ForeColor = Color.Navy;

            lblQuanHeGiaDinh.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblQuanHeGiaDinh.ForeColor = Color.Navy;

            lblTrinhDoHocVan.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblTrinhDoHocVan.ForeColor = Color.Navy;

            lblChungChi.BackColor = Color.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                lblChungChi.ForeColor = Color.Navy;

            lblThongTinNghi.BackColor = Color.FromArgb(239, 107, 72);
            lblThongTinNghi.ForeColor = Color.White;
        }
        private void picNhanVien_MouseEnter(object sender, EventArgs e)
        {
            picNhanVien.BorderStyle = BorderStyle.FixedSingle;
            picNhanVien.Cursor = Cursors.Hand;
            picNhanVien.BackColor = Color.Bisque;
        }

        private void picNhanVien_MouseLeave(object sender, EventArgs e)
        {
            picNhanVien.BorderStyle = BorderStyle.None;
            picNhanVien.BackColor = Color.Transparent;
        }

        private void picHopDong_MouseEnter(object sender, EventArgs e)
        {
            picHopDong.BorderStyle = BorderStyle.FixedSingle;
            picHopDong.Cursor = Cursors.Hand;
            picHopDong.BackColor = Color.Bisque;
        }

        private void picHopDong_MouseLeave(object sender, EventArgs e)
        {
            picHopDong.BorderStyle = BorderStyle.None;
            picHopDong.BackColor = Color.Transparent;
        }

        private void picQuanHeGiaDinh_MouseEnter(object sender, EventArgs e)
        {
            picQuanHeGiaDinh.BorderStyle = BorderStyle.FixedSingle;
            picQuanHeGiaDinh.Cursor = Cursors.Hand;
            picQuanHeGiaDinh.BackColor = Color.Bisque;
        }

        private void picQuanHeGiaDinh_MouseLeave(object sender, EventArgs e)
        {
            picQuanHeGiaDinh.BorderStyle = BorderStyle.None;
            picQuanHeGiaDinh.BackColor = Color.Transparent;
        }

        private void picTrinhDoHocVan_MouseEnter(object sender, EventArgs e)
        {
            picTrinhDoHocVan.BorderStyle = BorderStyle.FixedSingle;
            picTrinhDoHocVan.Cursor = Cursors.Hand;
            picTrinhDoHocVan.BackColor = Color.Bisque;
        }

        private void picTrinhDoHocVan_MouseLeave(object sender, EventArgs e)
        {
            picTrinhDoHocVan.BorderStyle = BorderStyle.None;
            picTrinhDoHocVan.BackColor = Color.Transparent;
        }

        private void picChungChi_MouseEnter(object sender, EventArgs e)
        {
            picChungChi.BorderStyle = BorderStyle.FixedSingle;
            picChungChi.Cursor = Cursors.Hand;
            picChungChi.BackColor = Color.Bisque;
        }

        private void picChungChi_MouseLeave(object sender, EventArgs e)
        {
            picChungChi.BorderStyle = BorderStyle.None;
            picChungChi.BackColor = Color.Transparent;
        }

        private void picThongTinNghi_MouseEnter(object sender, EventArgs e)
        {
            picThongTinNghi.BorderStyle = BorderStyle.FixedSingle;
            picThongTinNghi.Cursor = Cursors.Hand;
            picThongTinNghi.BackColor = Color.Bisque;
        }

        private void picThongTinNghi_MouseLeave(object sender, EventArgs e)
        {
            picThongTinNghi.BorderStyle = BorderStyle.None;
            picThongTinNghi.BackColor = Color.Transparent;
        }
    }
}
