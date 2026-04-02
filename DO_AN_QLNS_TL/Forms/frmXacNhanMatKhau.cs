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
    public partial class frmXacNhanMatKhau : baseForm
    {
        QLNS_TLContext context = new QLNS_TLContext();
        public frmXacNhanMatKhau()
        {
            InitializeComponent();
        }
        private void picXacNhan_Click(object sender, EventArgs e)
        {
            var mkht = context.MatKhauHeThong.FirstOrDefault();
            if (mkht == null)
            {
                MessageBox.Show("Chưa có mật khẩu hệ thống.");
                return;
            }

            bool kiemTra = true;
            if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                errMatKhau.SetError(txtMatKhau, "Vui lòng nhập mật khẩu hệ thống");
                kiemTra = false;
                return;
            }
            else
            {
                errMatKhau.Clear();
            }
            if (!passwordHelper.VerifyPassword(txtMatKhau.Text, mkht.MatKhau))
            {
                errMatKhau.SetError(txtMatKhau, "Sai mật khẩu. Vui lòng nhập lại!");
                kiemTra = false;
                return;
            }
            else
            {
                errMatKhau.Clear();
            }
            if (kiemTra)
            {
                this.DialogResult = DialogResult.OK;
                LogActionCanhBao("Xác nhận mật khẩu hệ thống", "Mật khẩu hệ thống được xác nhận");
                this.Close();
            }
        }

        private void picHuy_Click(object sender, EventArgs e)
        {
            txtMatKhau.Clear();
            txtMatKhau.Focus();
        }

        private void picThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void picKhongXemMatKhau_Click(object sender, EventArgs e)
        {
            string kytupass = txtMatKhau.PasswordChar.ToString();
            if (kytupass == "●")
            {
                txtMatKhau.PasswordChar = '\0';
                picKhongXemMatKhau.Visible = false;
                picDuocXemMatKhau.Visible = true;
            }
        }

        private void picDuocXemMatKhau_Click(object sender, EventArgs e)
        {
            string kytupass = txtMatKhau.PasswordChar.ToString();
            if (kytupass != "●")
            {
                txtMatKhau.PasswordChar = '●';
                picDuocXemMatKhau.Visible = false;
                picKhongXemMatKhau.Visible = true;
            }
        }

        private void picKhongXemMatKhau_MouseEnter(object sender, EventArgs e)
        {
            picKhongXemMatKhau.Cursor = Cursors.Hand;
        }

        private void picDuocXemMatKhau_MouseEnter(object sender, EventArgs e)
        {
            picDuocXemMatKhau.Cursor = Cursors.Hand;
        }

        private void picXacNhan_MouseEnter(object sender, EventArgs e)
        {
            picXacNhan.BackColor = Color.Bisque;
            picXacNhan.Cursor = Cursors.Hand;
        }

        private void picHuy_MouseEnter(object sender, EventArgs e)
        {
            picHuy.BackColor = Color.Bisque;
            picHuy.Cursor = Cursors.Hand;
        }

        private void picThoat_MouseEnter(object sender, EventArgs e)
        {
            picThoat.BackColor = Color.Bisque;
            picThoat.Cursor = Cursors.Hand;
        }

        private void picXacNhan_MouseLeave(object sender, EventArgs e)
        {
            picXacNhan.BackColor = Color.Transparent;
        }

        private void picHuy_MouseLeave(object sender, EventArgs e)
        {
            picHuy.BackColor = Color.Transparent;
        }

        private void picThoat_MouseLeave(object sender, EventArgs e)
        {
            picThoat.BackColor = Color.Transparent;
        }

        private void frmXacNhanMatKhau_Load(object sender, EventArgs e)
        {
            txtMatKhau.Focus();
        }

        private void frmXacNhanMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            if (!e.Control) return;

            switch (e.KeyCode)
            {
                case Keys.R:
                    picHuy_Click(null, null);
                    break;

                case Keys.Q:
                    picThoat_Click(null, null);
                    break;

                case Keys.A:
                    picXacNhan_Click(null, null);
                    break;
            }

            e.Handled = true;
        }
    }
}
