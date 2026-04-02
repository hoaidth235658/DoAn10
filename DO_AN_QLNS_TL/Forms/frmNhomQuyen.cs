using ClosedXML.Excel;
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
    public partial class frmNhomQuyen : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        bool xuLyThem = false;
        int id;

        BindingSource bindingSource = new BindingSource();
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "NHOMQUYEN";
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
        public frmNhomQuyen()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtTenNhomQuyen.Enabled = giaTri;
            txtMoTa.Enabled = giaTri;

            grpTimKiem.Enabled = !giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        private void frmNhomQuyen_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            List<NhomQuyen> nq = new List<NhomQuyen>();
            nq = context.NhomQuyen.ToList();

            bindingSource.DataSource = nq;

            txtTenNhomQuyen.DataBindings.Clear();
            txtTenNhomQuyen.DataBindings.Add("Text", bindingSource, "TenNhomQuyen", false, DataSourceUpdateMode.Never);

            txtMoTa.DataBindings.Clear();
            txtMoTa.DataBindings.Add("Text", bindingSource, "MoTa", false, DataSourceUpdateMode.Never);

            dgvHienThi.DataSource = bindingSource;

            // Đặt mặc định chọn tìm kiếm theo ID nhóm quyền
            radNhomQuyenID.Checked = true;

            // Xóa hết các lỗi
            errTenNhomQuyen.Clear();
            errTimKiem.Clear();

            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "NHOMQUYEN");
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtTenNhomQuyen.Clear();
            txtMoTa.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["NhomQuyenID"].Value.ToString());
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            bool kiemTra = true;
            if (string.IsNullOrWhiteSpace(txtTenNhomQuyen.Text))
            {
                errTenNhomQuyen.SetError(txtTenNhomQuyen, "Vui lòng nhập tên nhóm quyền!");
                return;
            }
            else
            {
                errTenNhomQuyen.Clear();
            }
            if (kiemTra)
            {
                if (xuLyThem)
                {
                    NhomQuyen nq = new NhomQuyen();
                    nq.TenNhomQuyen = txtTenNhomQuyen.Text;
                    nq.MoTa = txtMoTa.Text;
                    context.NhomQuyen.Add(nq);

                    context.SaveChanges();
                    LogActionThongTin("Thêm nhóm quyền", $"Nhóm quyền mới: {nq.TenNhomQuyen}, ID: {nq.ID}");
                }
                else
                {
                    NhomQuyen nq = context.NhomQuyen.Find(id);
                    if (nq != null)
                    {
                        string oldInfo = $"TenNhomQuyen: {nq.TenNhomQuyen}, MoTa: {nq.MoTa}";

                        nq.TenNhomQuyen = txtTenNhomQuyen.Text;
                        nq.MoTa = txtMoTa.Text;
                        context.NhomQuyen.Update(nq);

                        LogActionThongTin("Sửa nhóm quyền", $"Nhóm quyền ID {nq.ID} đã được sửa. Thông tin cũ: {oldInfo}, Thông tin mới: TenNhomQuyen: {nq.TenNhomQuyen}, MoTa: {nq.MoTa}");
                    }
                    context.SaveChanges();
                }
                frmNhomQuyen_Load(sender, e);
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa nhóm quyền " + txtTenNhomQuyen.Text + " không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["NhomQuyenID"].Value.ToString());
                    NhomQuyen nq = context.NhomQuyen.Find(id);

                    if (nq != null)
                    {
                        LogActionCanhBao("Xóa nhóm quyền", $"Nhóm quyền đã xóa: {nq.TenNhomQuyen}, ID: {nq.ID}");
                        context.NhomQuyen.Remove(nq);
                        context.SaveChanges();
                    }

                    frmNhomQuyen_Load(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmNhomQuyen_Load(sender, e);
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
                if (radNhomQuyenID.Checked)
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập ID nhóm quyền cần tìm kiếm!");
                }
                else
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập tên tên nhóm quyền cần tìm kiếm!");
                }
                return;
            }
            else
            {
                errTimKiem.Clear();
                List<NhomQuyen> nq = new List<NhomQuyen>();
                if (radNhomQuyenID.Checked)
                {
                    int id;
                    if (int.TryParse(txtTimKiem.Text, out id))
                    {
                        nq = context.NhomQuyen.Where(c => c.ID == id).ToList();
                    }
                }
                else
                {
                    nq = context.NhomQuyen.Where(c => c.TenNhomQuyen.Contains(txtTimKiem.Text)).ToList();
                }
                if (nq.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy nhóm quyền phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    bindingSource.DataSource = nq;
                }
            }
        }

        private void picHuyTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            frmNhomQuyen_Load(sender, e);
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

        private void btnNhapExcel_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Excel Files|*.xlsx;*.xls";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                string path = dlg.FileName;

                DataTable table = excelHelper.ReadExcel(path);

                if (table == null)
                    return;

                table = importValidator.ValidateNhomQuyen(table);
                if (table == null)
                    return;

                frmPreviewImport f = new frmPreviewImport(table);
                f.SaveFunction = importService.SaveNhomQuyen;

                if (f.ShowDialog() == DialogResult.OK)
                {
                    LogActionThongTin("Nhập Excel nhóm quyền", $"Đã nhập {table.Rows.Count} bản ghi từ file {path}");
                    frmNhomQuyen_Load(sender, e);
                }
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu tệp ra tệp tin Excel";
            saveFileDialog.Filter = "Tệp tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "NhomQuyen" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[3]
                    {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("TenNhomQuyen", typeof(string)),
                        new DataColumn("MoTa", typeof(string)),
                    });

                    var nhomQuyen = context.NhomQuyen.ToList();
                    if (nhomQuyen != null)
                    {
                        foreach (var p in nhomQuyen)
                            table.Rows.Add(p.ID, p.TenNhomQuyen, p.MoTa);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "NhomQuyen");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ra tệp tin Excel thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LogActionThongTin("Xuất Excel nhóm quyền", $"Đã xuất {table.Rows.Count} bản ghi ra file {saveFileDialog.FileName}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnTaiTemplate_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Tải template import nhóm quyền";
            saveFileDialog.Filter = "Excel File|*.xlsx";
            saveFileDialog.FileName = "Template_Import_NhomQuyen.xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add("NhomQuyenTemplate");

                        // Header
                        sheet.Cell(1, 1).Value = "TenNhomQuyen";
                        sheet.Cell(1, 2).Value = "MoTa";

                        // Dữ liệu mẫu
                        sheet.Cell(2, 1).Value = "Nhân viên";
                        sheet.Cell(2, 2).Value = "được dùng các quyền ...";

                        sheet.Cell(3, 1).Value = "admin";
                        sheet.Cell(3, 2).Value = "được dùng toàn quyền hệ thống";

                        sheet.Columns().AdjustToContents();

                        // Style header
                        sheet.Range(1, 1, 1, 2).Style.Font.Bold = true;
                        sheet.Range(1, 1, 1, 2).Style.Fill.BackgroundColor = XLColor.LightGray;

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
