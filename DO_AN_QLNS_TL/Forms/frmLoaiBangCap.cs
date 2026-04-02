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
    public partial class frmLoaiBangCap : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        bool xuLyThem = false;
        int id;

        BindingSource bindingSource = new BindingSource();
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "LOAIBANGCAP";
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
        public frmLoaiBangCap()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtTenLoaiBangCap.Enabled = giaTri;

            grpTimKiem.Enabled = !giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        private void frmLoaiBangCap_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            List<LoaiBangCap> lbc = new List<LoaiBangCap>();
            lbc = context.LoaiBangCap.ToList();

            bindingSource.DataSource = lbc;

            txtTenLoaiBangCap.DataBindings.Clear();
            txtTenLoaiBangCap.DataBindings.Add("Text", bindingSource, "TenLoaiBangCap", false, DataSourceUpdateMode.Never);

            dgvHienThi.DataSource = bindingSource;

            // Đặt mặc định chọn tìm kiếm theo ID loại bằng cấp
            radLoaiBangCapID.Checked = true;

            // Xóa hết các lỗi
            errTenLoaiBangCap.Clear();
            errTimKiem.Clear();

            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "LOAIBANGCAP");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtTenLoaiBangCap.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["LoaiBangCapID"].Value.ToString());
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            bool kiemTra = true;
            if (string.IsNullOrWhiteSpace(txtTenLoaiBangCap.Text))
            {
                errTenLoaiBangCap.SetError(txtTenLoaiBangCap, "Vui lòng nhập tên loại bằng cấp!");
                kiemTra = false;
            }
            else
            {
                errTenLoaiBangCap.Clear();
            }
            if (kiemTra)
            {
                if (xuLyThem)
                {
                    LoaiBangCap lbc = new LoaiBangCap();
                    lbc.TenLoaiBangCap = txtTenLoaiBangCap.Text;
                    context.LoaiBangCap.Add(lbc);

                    context.SaveChanges();
                    LogActionThongTin("Thêm loại bằng cấp", $"Tên loại bằng cấp: {lbc.TenLoaiBangCap}");
                }
                else
                {
                    LoaiBangCap lbc = context.LoaiBangCap.Find(id);
                    if (lbc != null)
                    {
                        string oldInfo = $"Tên loại bằng cấp cũ: {lbc.TenLoaiBangCap}";

                        lbc.TenLoaiBangCap = txtTenLoaiBangCap.Text;
                        context.LoaiBangCap.Update(lbc);

                        LogActionThongTin("Sửa loại bằng cấp", $"Cũ: {oldInfo} → Mới: Tên loại bằng cấp: {lbc.TenLoaiBangCap}");
                    }
                    context.SaveChanges();
                }
                frmLoaiBangCap_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa loại bằng cấp " + txtTenLoaiBangCap.Text + " không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["LoaiBangCapID"].Value.ToString());

                    var soLuongNhanVien = context.TrinhDoHocVan.Count(nv => nv.LoaiBangCapID == id);
                    if (soLuongNhanVien > 0)
                    {
                        MessageBox.Show($"Không thể xóa loại bằng cấp này vì đang có {soLuongNhanVien} nhân viên sử dụng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    LoaiBangCap lbc = context.LoaiBangCap.Find(id);
                    if (lbc != null)
                    {
                        LogActionCanhBao("Xóa loại bằng cấp", $"Tên loại bằng cấp: {lbc.TenLoaiBangCap}");
                        context.LoaiBangCap.Remove(lbc);
                    }
                    context.SaveChanges();
                    
                    frmLoaiBangCap_Load(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmLoaiBangCap_Load(sender, e);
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
                if (radLoaiBangCapID.Checked)
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập ID loại bằng cấp cần tìm kiếm!");
                }
                else
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập tên loại bằng cấp cần tìm kiếm!");
                }
                return;
            }
            else
            {
                errTimKiem.Clear();
                List<LoaiBangCap> lbc = new List<LoaiBangCap>();
                if (radLoaiBangCapID.Checked)
                {
                    int id;
                    if (int.TryParse(txtTimKiem.Text, out id))
                    {
                        lbc = context.LoaiBangCap.Where(c => c.ID == id).ToList();
                    }
                }
                else
                {
                    lbc = context.LoaiBangCap.Where(c => c.TenLoaiBangCap.Contains(txtTimKiem.Text)).ToList();
                }
                if (lbc.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy loại bằng cấp phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    bindingSource.DataSource = lbc;
                }
            }
        }

        private void picHuyTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            frmLoaiBangCap_Load(sender, e);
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

                table = importValidator.ValidateLoaiBangCap(table);
                if (table == null)
                    return;

                frmPreviewImport f = new frmPreviewImport(table);
                f.SaveFunction = importService.SaveLoaiBangCap;

                if (f.ShowDialog() == DialogResult.OK)
                {
                    LogActionThongTin("Nhập Excel loại bằng cấp", $"File: {dlg.FileName}, Số bản ghi: {table.Rows.Count}");
                    frmLoaiBangCap_Load(sender, e);
                }
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu tệp ra tệp tin Excel";
            saveFileDialog.Filter = "Tệp tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "LoaiBangCap" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[2]
                    {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("TenLoaiBangCap", typeof(string)),
                    });

                    var loaiBangCap = context.LoaiBangCap.ToList();
                    if (loaiBangCap != null)
                    {
                        foreach (var p in loaiBangCap)
                            table.Rows.Add(p.ID, p.TenLoaiBangCap);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "LoaiBangCap");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ra tệp tin Excel thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LogActionThongTin("Xuất Excel loại bằng cấp", $"File: {saveFileDialog.FileName}, Số bản ghi: {loaiBangCap.Count}");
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
            saveFileDialog.Title = "Tải template import loại bằng cấp";
            saveFileDialog.Filter = "Excel File|*.xlsx";
            saveFileDialog.FileName = "Template_Import_LoaiBangCap.xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add("LoaiBangCapTemplate");

                        // Header
                        sheet.Cell(1, 1).Value = "TenLoaiBangCap";

                        // Dữ liệu mẫu
                        sheet.Cell(2, 1).Value = "Xuất sắc";

                        sheet.Cell(3, 1).Value = "Giỏi";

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
