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

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmMatKhauHeThong : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        public frmMatKhauHeThong()
        {
            InitializeComponent();
        }
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "MATKHAUHETHONG";
            switch (e.KeyCode)
            {
                case Keys.R:
                    if (canExecuteHelper.CanExecuteCoQuyen(btnResetMatKhau, context, maChucNang, "Them"))
                        btnResetMatKhau.PerformClick();
                    break;

                case Keys.E:
                    if (canExecuteHelper.CanExecuteCoQuyen(btnDoiMatKhau, context, maChucNang, "Sua"))
                        btnDoiMatKhau.PerformClick();
                    break;

                case Keys.Enter:
                    if (canExecuteHelper.CanExecuteKhongQuyen(picCapNhat))
                    picCapNhat_Click(null, null);
                    break;

                case Keys.Z:
                    picHuy_Click(null, null);
                    break;

                case Keys.Q:
                    btnThoat.PerformClick();
                    break;
            }

            e.Handled = true;
        }
        private void BatTatChucNang(bool giaTri)
        {
            grpMatKhau.Enabled = giaTri;

            btnDoiMatKhau.Enabled = !giaTri;
            btnResetMatKhau.Enabled = !giaTri;

        }
        public bool KiemTraMatKhau(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
                return false;

            bool coChuHoa = false;
            bool coChuThuong = false;
            bool coSo = false;
            bool coKyTuDacBiet = false;

            foreach (char c in password)
            {
                if (char.IsWhiteSpace(c))
                    return false;

                if (char.IsUpper(c)) coChuHoa = true;
                else if (char.IsLower(c)) coChuThuong = true;
                else if (char.IsDigit(c)) coSo = true;
                else coKyTuDacBiet = true;
            }

            return coChuHoa && coChuThuong && coSo && coKyTuDacBiet;
        }
        private string TaoMatKhauManh()
        {
            string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string lower = "abcdefghijklmnopqrstuvwxyz";
            string number = "0123456789";
            string special = "@#$%^&*!";

            Random rnd = new Random();

            // Trả về ngẫu nhiên mật khẩu 8 ký tự
            return
                upper[rnd.Next(upper.Length)].ToString() +
                lower[rnd.Next(lower.Length)].ToString() +
                number[rnd.Next(number.Length)].ToString() +
                special[rnd.Next(special.Length)].ToString() +
                Guid.NewGuid().ToString("N").Substring(0, 4);
        }

        private void btnResetMatKhau_Click(object sender, EventArgs e)
        {
            var mkht = context.MatKhauHeThong.FirstOrDefault();

            if (mkht == null)
            {
                MessageBox.Show("Chưa có mật khẩu hệ thống.");
                return;
            }
            string oldPassword = mkht.MatKhau;
            string newPassword = TaoMatKhauManh();

            mkht.MatKhau = passwordHelper.HashPassword(newPassword);

            context.SaveChanges();

            MessageBox.Show($"Mật khẩu hệ thống mới: {newPassword}");
            LogActionCanhBao("Reset mật khẩu hệ thống", $"Mật khẩu hệ thống đã được reset từ hash cũ: {oldPassword} thành hash mới: {mkht.MatKhau}");
        }

        private void picCapNhat_Click(object sender, EventArgs e)
        {
            var mkht = context.MatKhauHeThong.FirstOrDefault();
            if (mkht == null)
            {
                MessageBox.Show("Chưa có mật khẩu hệ thống.");
                return;
            }

            // Kiểm tra trống 
            bool kiemTraTrong = true;
            if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                errMatKhau.SetError(txtMatKhau, "Mật khẩu không được để trống");
                kiemTraTrong = false;
            }
            else
            {
                errMatKhau.Clear();
            }
            if (string.IsNullOrWhiteSpace(txtMatKhauMoi.Text))
            {
                errMatKhauMoi.SetError(txtMatKhauMoi, "Mật khẩu mới không được để trống");
                kiemTraTrong = false;
            }
            else
            {
                errMatKhauMoi.Clear();
            }
            if (string.IsNullOrWhiteSpace(txtXacNhan.Text))
            {
                errXacNhan.SetError(txtXacNhan, "Mật khẩu xác nhận không được để trống");
                kiemTraTrong = false;
            }
            else
            {
                errXacNhan.Clear();
            }
            if (!kiemTraTrong)
            {
                return;
            }

            // Kiểm tra mật khẩu nhập vào
            bool kiemTraNhap = true;
            if (!KiemTraMatKhau(txtMatKhau.Text))
            {
                errMatKhau.SetError(txtMatKhau, "Mật khẩu phải có ít nhất 8 ký tự và không có khoảng trắng. Có chữ hoa, chữ thường, chữ số và ký tự đặc biệt");
                kiemTraNhap = false;
            }
            else
            {
                errMatKhau.Clear();
            }
            if (!KiemTraMatKhau(txtMatKhauMoi.Text))
            {
                errMatKhauMoi.SetError(txtMatKhauMoi, "Mật khẩu phải có ít nhất 8 ký tự và không có khoảng trắng. Có chữ hoa, chữ thường, chữ số và ký tự đặc biệt");
                kiemTraNhap = false;
            }
            else
            {
                errMatKhauMoi.Clear();
            }
            if (!KiemTraMatKhau(txtXacNhan.Text))
            {
                errXacNhan.SetError(txtXacNhan, "Mật khẩu phải có ít nhất 8 ký tự và không có khoảng trắng. Có chữ hoa, chữ thường, chữ số và ký tự đặc biệt");
                kiemTraNhap = false;
            }
            else
            {
                errXacNhan.Clear();
            }
            if (!kiemTraNhap)
            {
                return;
            }

            // Kiểm tra chính xác
            bool kiemTraChinhXac = true;
            if (txtMatKhauMoi.Text != txtXacNhan.Text)
            {
                errMatKhauMoi.SetError(txtMatKhauMoi, "Mật khẩu mới và mật khẩu xác nhận không giống nhau");
                errXacNhan.SetError(txtXacNhan, "Mật khẩu mới và mật khẩu xác nhận không giống nhau");
                kiemTraChinhXac = false;
            }
            else
            {
                errMatKhauMoi.Clear();
                errXacNhan.Clear();
            }
            if (txtMatKhauMoi.Text == txtMatKhau.Text)
            {
                errMatKhauMoi.SetError(txtMatKhauMoi, "Mật khẩu mới và mật khẩu cũ không thể giống nhau");
                errMatKhau.SetError(txtMatKhau, "Mật khẩu mới và mật khẩu cũ không thể giống nhau");
                kiemTraChinhXac = false;
            }
            else
            {
                errMatKhauMoi.Clear();
                errMatKhau.Clear();
            }
            if (!kiemTraChinhXac)
            {
                return;
            }

            // Kiểm tra đúng mật khẩu 
            bool kiemTraDung = true;
            if (!passwordHelper.VerifyPassword(txtMatKhau.Text, mkht.MatKhau))
            {
                errMatKhau.SetError(txtMatKhau, "Sai mật khẩu");
                kiemTraDung = false;
            }
            else
            {
                errMatKhau.Clear();
            }
            if (!kiemTraDung)
            {
                return;
            }

            // Nếu đúng
            if (kiemTraTrong && kiemTraDung && kiemTraChinhXac && kiemTraNhap)
            {
                mkht.MatKhau = passwordHelper.HashPassword(txtMatKhauMoi.Text);

                context.MatKhauHeThong.Update(mkht);
                context.SaveChanges();

                frmMatKhauHeThong_Load(sender, e);

                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LogActionThongTin("Đổi mật khẩu hệ thống", $"Người dùng đã đổi mật khẩu hệ thống thành công. Hash mới: {mkht.MatKhau}");
            }
        }

        private void frmMatKhauHeThong_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            txtMatKhau.Clear();
            txtMatKhauMoi.Clear();
            txtXacNhan.Clear();

            errMatKhau.Clear();
            errMatKhauMoi.Clear();
            errXacNhan.Clear();

            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "MATKHAUHETHONG");
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            BatTatChucNang(true);
        }

        private void picHuy_Click(object sender, EventArgs e)
        {
            frmMatKhauHeThong_Load(sender, e);
        }

        private void picKhongXemMatKhauCu_Click(object sender, EventArgs e)
        {
            string kytupass = txtMatKhau.PasswordChar.ToString();
            if (kytupass == "●")
            {
                txtMatKhau.PasswordChar = '\0';
                picKhongXemMatKhauCu.Visible = false;
                picDuocXemMatKhauCu.Visible = true;
            }
        }

        private void picDuocXemMatKhauCu_Click(object sender, EventArgs e)
        {
            string kytupass = txtMatKhau.PasswordChar.ToString();
            if (kytupass != "●")
            {
                txtMatKhau.PasswordChar = '●';
                picDuocXemMatKhauCu.Visible = false;
                picKhongXemMatKhauCu.Visible = true;
            }
        }

        private void picKhongXemMatKhauMoi_Click(object sender, EventArgs e)
        {
            string kytupass = txtMatKhauMoi.PasswordChar.ToString();
            if (kytupass == "●")
            {
                txtMatKhauMoi.PasswordChar = '\0';
                picKhongXemMatKhauMoi.Visible = false;
                picDuocXemMatKhauMoi.Visible = true;
            }
        }

        private void picDuocXemMatKhauMoi_Click(object sender, EventArgs e)
        {
            string kytupass = txtMatKhauMoi.PasswordChar.ToString();
            if (kytupass != "●")
            {
                txtMatKhauMoi.PasswordChar = '●';
                picDuocXemMatKhauMoi.Visible = false;
                picKhongXemMatKhauMoi.Visible = true;
            }
        }

        private void picKhongXemXacNhan_Click(object sender, EventArgs e)
        {
            string kytupass = txtXacNhan.PasswordChar.ToString();
            if (kytupass == "●")
            {
                txtXacNhan.PasswordChar = '\0';
                picKhongXemXacNhan.Visible = false;
                picDuocXemXacNhan.Visible = true;
            }
        }

        private void picDuocXemXacNhan_Click(object sender, EventArgs e)
        {
            string kytupass = txtXacNhan.PasswordChar.ToString();
            if (kytupass != "●")
            {
                txtXacNhan.PasswordChar = '●';
                picDuocXemXacNhan.Visible = false;
                picKhongXemXacNhan.Visible = true;
            }
        }

        private void picKhongXemMatKhauCu_MouseEnter(object sender, EventArgs e)
        {
            picKhongXemMatKhauCu.Cursor = Cursors.Hand;
        }

        private void picDuocXemMatKhauCu_MouseEnter(object sender, EventArgs e)
        {
            picDuocXemMatKhauCu.Cursor = Cursors.Hand;
        }

        private void picKhongXemMatKhauMoi_MouseEnter(object sender, EventArgs e)
        {
            picKhongXemMatKhauMoi.Cursor = Cursors.Hand;
        }

        private void picDuocXemMatKhauMoi_MouseEnter(object sender, EventArgs e)
        {
            picDuocXemMatKhauMoi.Cursor = Cursors.Hand;
        }

        private void picKhongXemXacNhan_MouseEnter(object sender, EventArgs e)
        {
            picKhongXemXacNhan.Cursor = Cursors.Hand;
        }

        private void picDuocXemXacNhan_MouseEnter(object sender, EventArgs e)
        {
            picDuocXemXacNhan.Cursor = Cursors.Hand;
        }

        private void picCapNhat_MouseEnter(object sender, EventArgs e)
        {
            picCapNhat.BackColor = Color.Bisque;
            picCapNhat.Cursor = Cursors.Hand;
        }

        private void picCapNhat_MouseLeave(object sender, EventArgs e)
        {
            picCapNhat.BackColor = Color.Transparent;
        }

        private void picHuy_MouseEnter(object sender, EventArgs e)
        {
            picHuy.BackColor = Color.Bisque;
            picHuy.Cursor = Cursors.Hand;
        }

        private void picHuy_MouseLeave(object sender, EventArgs e)
        {
            picHuy.BackColor = Color.Transparent;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void txtMatKhau_TextChanged(object sender, EventArgs e)
        {
            if (!KiemTraMatKhau(txtMatKhau.Text))
            {
                errMatKhau.SetError(txtMatKhau, "Mật khẩu phải có ít nhất 8 ký tự và không có khoảng trắng. Có chữ hoa, chữ thường, chữ số và ký tự đặc biệt");
            }
            else
            {
                errMatKhau.Clear();
            }
        }

        private void txtMatKhauMoi_TextChanged(object sender, EventArgs e)
        {
            if (!KiemTraMatKhau(txtMatKhauMoi.Text))
            {
                errMatKhauMoi.SetError(txtMatKhauMoi, "Mật khẩu phải có ít nhất 8 ký tự và không có khoảng trắng. Có chữ hoa, chữ thường, chữ số và ký tự đặc biệt");
            }
            else
            {
                errMatKhauMoi.Clear();
            }
        }

        private void txtXacNhan_TextChanged(object sender, EventArgs e)
        {
            if (!KiemTraMatKhau(txtXacNhan.Text))
            {
                errXacNhan.SetError(txtXacNhan, "Mật khẩu phải có ít nhất 8 ký tự và không có khoảng trắng. Có chữ hoa, chữ thường, chữ số và ký tự đặc biệt");
            }
            else
            {
                errXacNhan.Clear();
            }
        }
    }
}
