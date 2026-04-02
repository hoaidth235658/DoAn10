using ClosedXML.Excel;
using DO_AN_QLNS_TL.Data;
using DocumentFormat.OpenXml.InkML;
using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using DO_AN_QLNS_TL.Helpers;

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmPreviewImport : baseForm
    {
        public DataTable table;
        // Biến lưu lại phương thức lưu của mỗi form khác nhau, nhận kiều DataTable và trả về kiểu int
        public Func<DataTable, int> SaveFunction;
        public frmPreviewImport(DataTable dt)
        {
            InitializeComponent();
            table = dt;
        }

        private void frmPreviewImport_Load(object sender, EventArgs e)
        {
            dgvPreview.DataSource = table;

            int tongHopKe = 0;
            int tongLoi = 0;

            foreach (DataGridViewRow row in dgvPreview.Rows)
            {
                if (row.IsNewRow) continue;

                string trangThai = row.Cells["TrangThai"].Value?.ToString();

                if (trangThai == "Hợp lệ")
                    tongHopKe++;
                else if (trangThai == "Lỗi")
                    tongLoi++;
            }

            lblTongHopLe.Text = tongHopKe.ToString();
            lblTongLoi.Text = tongLoi.ToString();
        }

        private void picHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void picLuu_Click(object sender, EventArgs e)
        {
            if (SaveFunction == null)
            {
                MessageBox.Show("Chưa cấu hình hàm lưu dữ liệu");
                return;
            }

            int soDongDaThem = SaveFunction(table);

            if (soDongDaThem > 0)
            {
                MessageBox.Show("Import thành công " + soDongDaThem + " dòng", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Không có dòng hợp lệ để import", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void dgvPreview_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (!dgvPreview.Columns.Contains("TrangThai"))
                return;

            var value = dgvPreview.Rows[e.RowIndex].Cells["TrangThai"].Value;

            if (value != null && value.ToString() == "Lỗi")
            {
                dgvPreview.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightPink;
            }
        }

        private void picLuu_MouseEnter(object sender, EventArgs e)
        {
            picLuu.BackColor = Color.Bisque;
            picLuu.Cursor = Cursors.Hand;
        }

        private void picHuy_MouseEnter(object sender, EventArgs e)
        {
            picHuy.BackColor = Color.Bisque;
            picHuy.Cursor = Cursors.Hand;
        }

        private void picLuu_MouseLeave(object sender, EventArgs e)
        {
            picLuu.BackColor = Color.Transparent;
        }

        private void picHuy_MouseLeave(object sender, EventArgs e)
        {
            picHuy.BackColor = Color.Transparent;
        }

        private void frmPreviewImport_KeyDown(object sender, KeyEventArgs e)
        {
            if (!e.Control) return;

            switch (e.KeyCode)
            {
                case Keys.Z:
                    picHuy_Click(null, null);
                    break;

                case Keys.S:
                    picLuu_Click(null, null);
                    break;
            }

            e.Handled = true;
        }
    }
}
