using DO_AN_QLNS_TL.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DO_AN_QLNS_TL.Helpers;

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmChucNang : baseForm
    {
        QLNS_TLContext context = new QLNS_TLContext();
        BindingSource bindingSource = new BindingSource();
        public frmChucNang()
        {
            InitializeComponent();
        }

        private void frmChucNang_Load(object sender, EventArgs e)
        {
            List<ChucNang> cn = new List<ChucNang>();
            cn = context.ChucNang.OrderBy(x => x.MaChucNang).ToList();
            bindingSource.DataSource = cn;
            dgvHienThi.DataSource = bindingSource;

            // Bật chức năng tìm theo mã trước
            radMaChucNang.Checked = true;
        }

        private void picTimKiem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                if (radMaChucNang.Checked)
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập mã chức năng cần tìm kiếm!");
                }
                else
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập tên chức năng chỉ cần tìm kiếm!");
                }
                return;
            }
            else
            {
                errTimKiem.Clear();
                List<ChucNang> cn = new List<ChucNang>();
                if (radMaChucNang.Checked)
                {
                    cn = context.ChucNang.Where(c => c.MaChucNang.Contains(txtTimKiem.Text)).ToList();
                }
                else
                {
                    cn = context.ChucNang.Where(c => c.TenChucNang.Contains(txtTimKiem.Text)).ToList();
                }
                if (cn.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy chức năng phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    bindingSource.DataSource = cn;
                }
            }
        }

        private void picHuyTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            frmChucNang_Load(sender, e);
        }

        private void picTimKiem_MouseEnter(object sender, EventArgs e)
        {
            picTimKiem.BackColor = Color.Bisque;
            picTimKiem.Cursor = Cursors.Hand;
        }

        private void picHuyTimKiem_MouseEnter(object sender, EventArgs e)
        {
            picHuyTimKiem.BackColor = Color.Bisque;
            picHuyTimKiem.Cursor = Cursors.Hand;
        }

        private void picTimKiem_MouseLeave(object sender, EventArgs e)
        {
            picTimKiem.BackColor = Color.Transparent;
        }

        private void picHuyTimKiem_MouseLeave(object sender, EventArgs e)
        {
            picHuyTimKiem.BackColor = Color.Transparent;
        }
    }
}
