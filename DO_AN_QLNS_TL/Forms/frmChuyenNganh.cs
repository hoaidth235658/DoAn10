using ClosedXML.Excel;
using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using DocumentFormat.OpenXml.Vml.Office;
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

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmChuyenNganh : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        bool xuLyThem = false;
        int id;

        BindingSource bindingSource = new BindingSource();
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "CHUYENNGANH";
            switch (e.KeyCode)
            {
                case Keys.N:
                    if (canExecuteHelper.CanExecuteCoQuyen(btnThem, context, maChucNang, "Them"))
                        btnThem.PerformClick();
                    break;

                case Keys.E:
                    if (canExecuteHelper.CanExecuteCoQuyen(btnSua, context, maChucNang, "Sua"))
                        btnSua.PerformClick();
                    break;

                case Keys.D:
                    if (canExecuteHelper.CanExecuteCoQuyen(btnXoa, context, maChucNang, "Xoa"))
                        btnXoa.PerformClick();
                    break;

                case Keys.S:
                    if (canExecuteHelper.CanExecuteKhongQuyen(btnLuu))
                        btnLuu.PerformClick();
                    break;

                case Keys.Z:
                    btnHuyBo.PerformClick();
                    break;

                case Keys.Q:
                    btnThoat.PerformClick();
                    break;

                case Keys.I:
                    btnNhapExcel.PerformClick();
                    break;

                case Keys.X:
                    btnXuatExcel.PerformClick();
                    break;

                case Keys.T:
                    btnTaiTemplate.PerformClick();
                    break;

                case Keys.Enter:
                    picTimKiem_Click(null, null);
                    break;

                case Keys.R:
                    picHuyTimKiem_Click(null, null);
                    break;
            }

            e.Handled = true;
        }
        public frmChuyenNganh()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtTenChuyenNganh.Enabled = giaTri;

            grpTimKiem.Enabled = !giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void frmChuyenNganh_Load(object sender, EventArgs e)
        {
            // Đặt mặc định chọn tìm kiếm theo ID chuyên ngành
            radChuyenNganhID.Checked = true;

            BatTatChucNang(false);

            List<ChuyenNganh> cn = new List<ChuyenNganh>();
            cn = context.ChuyenNganh.ToList();

            bindingSource.DataSource = cn;

            txtTenChuyenNganh.DataBindings.Clear();
            txtTenChuyenNganh.DataBindings.Add("Text", bindingSource, "TenChuyenNganh", false, DataSourceUpdateMode.Never);

            dgvHienThi.DataSource = bindingSource;

            // Xóa hết các lỗi
            errTenChuyenNganh.Clear();
            errTimKiem.Clear();

            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "CHUYENNGANH");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtTenChuyenNganh.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["ChuyenNganhID"].Value.ToString());
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            bool kiemTra = true;
            if (string.IsNullOrWhiteSpace(txtTenChuyenNganh.Text))
            {
                errTenChuyenNganh.SetError(txtTenChuyenNganh, "Vui lòng nhập tên chuyên ngành!");
                kiemTra = false;
            }
            else
            {
                errTenChuyenNganh.Clear();
            }
            if (kiemTra)
            {
                if (xuLyThem)
                {
                    ChuyenNganh cn = new ChuyenNganh();
                    cn.TenChuyenNganh = txtTenChuyenNganh.Text;
                    context.ChuyenNganh.Add(cn);

                    context.SaveChanges();
                    LogActionThongTin("Thêm chuyên ngành", $"Tên: {txtTenChuyenNganh.Text}");
                }
                else
                {
                    ChuyenNganh cn = context.ChuyenNganh.Find(id);
                    if (cn != null)
                    {
                        string oldValue = cn.TenChuyenNganh;
                        cn.TenChuyenNganh = txtTenChuyenNganh.Text;
                        context.ChuyenNganh.Update(cn);
                        LogActionThongTin("Sửa chuyên ngành", $"Tên cũ: {oldValue}, Tên mới: {txtTenChuyenNganh.Text}");
                    }
                    context.SaveChanges();
                    
                }
                frmChuyenNganh_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa chuyên ngành " + txtTenChuyenNganh.Text + " không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["ChuyenNganhID"].Value.ToString());
                    ChuyenNganh cn = context.ChuyenNganh.Find(id);

                    var checkCN = context.TrinhDoHocVan.Count(nv => nv.ChuyenNganhID == id);
                    if(checkCN > 0)
                    {
                        MessageBox.Show("Không thể xóa chuyên ngành này vì đang có nhân viên liên quan!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (cn != null)
                    {
                        context.ChuyenNganh.Remove(cn);
                    }
                    context.SaveChanges();
                    LogActionCanhBao("Xóa chuyên ngành", $"Tên: {cn.TenChuyenNganh}");
                    frmChuyenNganh_Load(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmChuyenNganh_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void picTimKiem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                if (radChuyenNganhID.Checked)
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập ID chuyên ngành cần tìm kiếm!");
                }
                else
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập tên chuyên ngành cần tìm kiếm!");
                }
                return;
            }
            else
            {
                errTimKiem.Clear();
                List<ChuyenNganh> cn = new List<ChuyenNganh>();
                if (radChuyenNganhID.Checked)
                {
                    int id;
                    if (int.TryParse(txtTimKiem.Text, out id))
                    {
                        cn = context.ChuyenNganh.Where(c => c.ID == id).ToList();
                    }
                }
                else
                {
                    cn = context.ChuyenNganh.Where(c => c.TenChuyenNganh.Contains(txtTimKiem.Text)).ToList();
                }
                if (cn.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy chuyên ngành phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            frmChuyenNganh_Load(sender, e);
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

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu tệp ra tệp tin Excel";
            saveFileDialog.Filter = "Tệp tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "ChuyenNganh" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[2]
                    {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("TenChuyenNganh", typeof(string)),
                    });

                    var chuyenNganh = context.ChuyenNganh.ToList();
                    if (chuyenNganh != null)
                    {
                        foreach (var p in chuyenNganh)
                            table.Rows.Add(p.ID, p.TenChuyenNganh);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "ChuyenNganh");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ra tệp tin Excel thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LogActionThongTin("Xuất Excel chuyên ngành", $"File: {saveFileDialog.FileName}, Số bản ghi: {chuyenNganh.Count}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnNhapExcel_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Excel Files|*.xlsx;*.xls";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                DataTable table = excelHelper.ReadExcel(dlg.FileName);

                if (table == null)
                {
                    return;
                }

                table = importValidator.ValidateChuyenNganh(table);
                if (table == null)
                    return;

                frmPreviewImport f = new frmPreviewImport(table);
                f.SaveFunction = importService.SaveChuyenNganh;

                if (f.ShowDialog() == DialogResult.OK)
                {
                    frmChuyenNganh_Load(sender, e);
                    LogActionThongTin("Nhập Excel chuyên ngành", $"File: {dlg.FileName}, Số bản ghi: {table.Rows.Count}");
                }
            }
        }

        private void btnTaiTemplate_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Tải template import chuyên ngành";
            saveFileDialog.Filter = "Excel File|*.xlsx";
            saveFileDialog.FileName = "Template_Import_ChuyenNganh.xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add("ChuyenNganhTemplate");

                        // Header
                        sheet.Cell(1, 1).Value = "TenChuyenNganh";

                        // Dữ liệu mẫu
                        sheet.Cell(2, 1).Value = "Công nghê thông tin";

                        sheet.Cell(3, 1).Value = "Kỹ thuật phần mềm";

                        sheet.Columns().AdjustToContents();

                        // Style header
                        sheet.Range(1, 1, 1, 1).Style.Font.Bold = true;
                        sheet.Range(1, 1, 1, 1).Style.Fill.BackgroundColor = XLColor.LightGray;

                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã tải template thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
