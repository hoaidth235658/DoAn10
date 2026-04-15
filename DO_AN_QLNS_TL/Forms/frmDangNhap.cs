using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using Microsoft.EntityFrameworkCore;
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
    public partial class frmDangNhap : baseForm
    {
        QLNS_TLContext context = new QLNS_TLContext();
        private Form currentFormChild;
        public frmDangNhap()
        {
            InitializeComponent();
        }

        public void OpenChildForm(Form childForm)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }
            currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            childForm.BringToFront();
            pnBody.Controls.Add(childForm);
            pnBody.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            // Đặt nền trong suốt cho nhãn "Quên Mật Khẩu"
            lblQuenMatKhau.Parent = picNen;
            lblQuenMatKhau.BackColor = Color.Transparent;


            // Khởi tạo trạng thái ban đầu của biểu tượng xem mật khẩu
            picDuocXem.Visible = false;
            picDuocXem.BackColor = Color.White;
            picKhongDuocXem.BackColor = Color.White;

            // Đặt mặc định khi bật form
            txtTenDangNhap.Focus();
            this.AcceptButton = btnDangNhap;
            this.CancelButton = btnThoat;

            // Xóa log cũ sau 30 ngày 
            XoaLogCu(30);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult traloi = MessageBox.Show("Bạn có chắn chắn muốn thoát ứng dụng", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (traloi == DialogResult.OK)
            {
                Application.Exit();
            }
        }

        private void lblQuenMatKhau_MouseEnter(object sender, EventArgs e)
        {
            lblQuenMatKhau.Cursor = Cursors.Hand;
        }

        private void lblQuenMatKhau_MouseLeave(object sender, EventArgs e)
        {
            lblQuenMatKhau.Cursor = Cursors.Default;
        }

        private void picKhongDuocXem_Click(object sender, EventArgs e)
        {
            string kytupass = txtMatKhau.PasswordChar.ToString();
            if (kytupass == "●")
            {
                txtMatKhau.PasswordChar = '\0';
                picKhongDuocXem.Visible = false;
                picDuocXem.Visible = true;
            }
        }

        private void picDuocXem_Click(object sender, EventArgs e)
        {
            string kytupass = txtMatKhau.PasswordChar.ToString();
            if (kytupass != "●")
            {
                txtMatKhau.PasswordChar = '●';
                picDuocXem.Visible = false;
                picKhongDuocXem.Visible = true;
            }
        }

        private void picKhongDuocXem_MouseEnter(object sender, EventArgs e)
        {
            picDuocXem.Cursor = Cursors.Hand;
        }

        private void picDuocXem_MouseEnter(object sender, EventArgs e)
        {
            picKhongDuocXem.Cursor = Cursors.Hand;
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            bool kiemTraTrong = true;

            if (string.IsNullOrEmpty(txtTenDangNhap.Text))
            {
                errTenDangNhap.SetError(txtTenDangNhap, "Tên đăng nhập không được để trống!");
                txtTenDangNhap.Focus();
                kiemTraTrong = false;
            }
            else
                errTenDangNhap.Clear();

            if (string.IsNullOrEmpty(txtMatKhau.Text))
            {
                errMatKhau.SetError(txtMatKhau, "Mật khẩu không được để trống!");
                txtMatKhau.Focus();
                kiemTraTrong = false;
            }
            else
                errMatKhau.Clear();

            if (!kiemTraTrong)
                return;
            
            var taiKhoan = context.TaiKhoan
                .FirstOrDefault(t => t.TenDangNhap == txtTenDangNhap.Text.Trim());

            if (taiKhoan != null)
            {
                context.Entry(taiKhoan).Reload();
            }
            //context.Entry(taiKhoan).Reload();

            if (taiKhoan == null)
            {
                errTenDangNhap.SetError(txtTenDangNhap, "Tên đăng nhập sai!");
                txtTenDangNhap.Focus();
                return;
            }

            if (taiKhoan.TrangThaiTaiKhoan == false)
            {
                errTenDangNhap.SetError(txtTenDangNhap, "Tài khoản của bạn đã bị khóa!");
                txtTenDangNhap.Focus();
                return;
            }

            bool dangNhapBangMatKhauChinh = passwordHelper.VerifyPassword(txtMatKhau.Text, taiKhoan.MatKhau);
            bool dangNhapBangMatKhauTam = false;

            if (!dangNhapBangMatKhauChinh)
            {
                // kiểm tra mật khẩu tạm
                if (!string.IsNullOrEmpty(taiKhoan.MatKhauTam)
                    && taiKhoan.HanSuDung != null
                    && taiKhoan.HanSuDung >= DateTime.Now
                    && passwordHelper.VerifyPassword(txtMatKhau.Text, taiKhoan.MatKhauTam))
                {
                    dangNhapBangMatKhauTam = true;
                }
                else
                {
                    errMatKhau.SetError(txtMatKhau, "Mật khẩu sai!");
                    txtMatKhau.Focus();
                    return;
                }
            }

            // Reset lại thông tin người dùng
            NguoiDungHienTai.Reset();

            // Lưu thông tin đăng nhập
            NguoiDungHienTai.TaiKhoanID = taiKhoan.ID;
            NguoiDungHienTai.NhanVienID = taiKhoan.NhanVienID;
            NguoiDungHienTai.NhomQuyenID = taiKhoan.NhomQuyenID;
            NguoiDungHienTai.TenDangNhap = taiKhoan.TenDangNhap;
            NguoiDungHienTai.ThemeType = taiKhoan.ThemeType;

            var nv = context.NhanVien.Find(taiKhoan.NhanVienID);
            if (nv != null)
            {
                NguoiDungHienTai.HoTenNhanVien = nv.HoVaTen;
                NguoiDungHienTai.PhongBanID = nv.PhongBanID;
            }

            this.Hide();

            if (dangNhapBangMatKhauTam)
            {
                MessageBox.Show("Bạn đang đăng nhập bằng mật khẩu tạm. Vui lòng đổi mật khẩu mới!", "Cảnh báo mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LogActionCanhBao("Đăng nhập bằng mật khẩu tạm", $"Tài khoản: {taiKhoan.TenDangNhap}, lúc {DateTime.Now}");
            }

            // Ghi log
            LogActionThongTin($"Đăng nhập thành công", $"Tài khoản: {taiKhoan.TenDangNhap}, Nhân viên: {nv?.HoVaTen}");

            frmLoading load = new frmLoading();
            load.ShowDialog();
            
            this.Close();

        }
        // Hàm xóa log cũ
        public void XoaLogCu(int soNgay)
        {
            var date = DateTime.Now.AddDays(-soNgay);

            var logs = context.NhatKyHeThong
                .Where(x => x.ThoiGian < date)
                .ToList();

            context.NhatKyHeThong.RemoveRange(logs);
            context.SaveChanges();
        }

        private void lblQuenMatKhau_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmQuenMatKhau());
        }
        
    }
}
