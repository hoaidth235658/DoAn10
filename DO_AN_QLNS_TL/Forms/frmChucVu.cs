using ClosedXML.Excel;
using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using XLColor = ClosedXML.Excel.XLColor;
using WinColor = System.Drawing.Color;

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmChucVu : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        bool xuLyThem = false;
        int id;

        BindingSource bindingSource = new BindingSource();
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "CHUCVU";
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
        public frmChucVu()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtTenChucVu.Enabled = giaTri;
            txtMaChucVu.Enabled = giaTri;

            grpTimKiem.Enabled = !giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void frmChucVu_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            List<ChucVu> cv = new List<ChucVu>();
            cv = context.ChucVu.ToList();

            bindingSource.DataSource = cv;

            txtTenChucVu.DataBindings.Clear();
            txtTenChucVu.DataBindings.Add("Text", bindingSource, "TenChucVu", false, DataSourceUpdateMode.Never);

            txtMaChucVu.DataBindings.Clear();
            txtMaChucVu.DataBindings.Add("Text", bindingSource, "MaChucVu", false, DataSourceUpdateMode.Never);

            dgvHienThi.DataSource = bindingSource;

            // Đặt mặc định chọn tìm kiếm theo Mã chức vụ
            radMaChucVu.Checked = true;

            // Xóa hết các lỗi
            errMaChucVu.Clear();
            errTenChucVu.Clear();
            errTimKiem.Clear();

            // Phân quyền
            phanQuyenHelper.ApDungQuyen(this, context, "CHUCVU");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtTenChucVu.Clear();
            txtMaChucVu.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["ChucVuID"].Value.ToString());

            if (dgvHienThi.CurrentRow.Cells["MaChucVu"].Value.ToString() == "TRUONG_PHONG")
            {
                txtMaChucVu.Enabled = false;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            bool kiemTra = true;
            if (string.IsNullOrWhiteSpace(txtTenChucVu.Text))
            {
                errMaChucVu.SetError(txtTenChucVu, "Vui lòng nhập tên chức vụ!");
                kiemTra = false;
            }
            else
            {
                errMaChucVu.Clear();
            }
            if (string.IsNullOrWhiteSpace(txtMaChucVu.Text))
            {
                errTenChucVu.SetError(txtMaChucVu, "Vui lòng nhập mã chức vụ!");
                kiemTra = false;
            }
            else
            {
                errTenChucVu.Clear();
            }
            if (kiemTra)
            {
                if (xuLyThem)
                {
                    ChucVu cv = new ChucVu();
                    cv.TenChucVu = txtTenChucVu.Text;
                    cv.MaChucVu = txtMaChucVu.Text;
                    context.ChucVu.Add(cv);

                    context.SaveChanges();
                    LogActionThongTin("Thêm chức vụ", $"Mã chức vụ: {cv.MaChucVu}, tên chức vụ: {cv.TenChucVu}");
                }
                else
                {
                    ChucVu cv = context.ChucVu.Find(id);
                    if (cv != null)
                    {
                        string oldString = $"Mã chức vụ: {txtMaChucVu.Text}, tên chức vụ : {txtTenChucVu.Text}";
                        cv.TenChucVu = txtTenChucVu.Text;
                        cv.MaChucVu = txtMaChucVu.Text;
                        context.ChucVu.Update(cv);

                        context.SaveChanges();
                        LogActionThongTin("Sửa chức vụ", $"Thông tin cũ: {oldString} thành Mã chức vụ: {cv.MaChucVu}, tên chức vụ: {cv.TenChucVu}");
                    }
                }
                frmChucVu_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa chức vụ " + txtTenChucVu.Text + " không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (txtMaChucVu.Text == "TRUONG_PHONG")
                    {
                        MessageBox.Show("Chức vụ Trưởng phòng không thể xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    var cvCheck = context.NhanVien.Count(x => x.ChucVuID == id);
                    if(cvCheck > 0 )
                    {
                        MessageBox.Show("Không thể xóa chức vụ này vì đang có "+ cvCheck.ToString() +" nhân viên sử dụng chức vụ này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }    

                    id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["ChucVuID"].Value.ToString());
                    ChucVu cv = context.ChucVu.Find(id);
                    if (cv != null)
                    {
                        context.ChucVu.Remove(cv);
                        context.SaveChanges();
                        LogActionCanhBao("Xóa chức vụ", $"MaChucVu: {cv.MaChucVu}, TenChucVu: {cv.TenChucVu}");
                    }

                    frmChucVu_Load(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmChucVu_Load(sender, e);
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
                if (radMaChucVu.Checked)
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập mã chức vụ cần tìm kiếm!");
                }
                else
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập tên chức vụ cần tìm kiếm!");
                }
                return;
            }
            else
            {
                errTimKiem.Clear();
                List<ChucVu> cv = new List<ChucVu>();
                if (radMaChucVu.Checked)
                {
                    cv = context.ChucVu.Where(c => c.MaChucVu.Contains(txtTimKiem.Text)).ToList();
                }
                else
                {
                    cv = context.ChucVu.Where(c => c.TenChucVu.Contains(txtTimKiem.Text)).ToList();
                }
                if (cv.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy chức vụ phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    bindingSource.DataSource = cv;
                }
            }
        }

        private void picHuyTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            frmChucVu_Load(sender, e);
        }

        private void picTimKiem_MouseEnter(object sender, EventArgs e)
        {
            picTimKiem.BackColor = WinColor.Bisque;
            picTimKiem.Cursor = Cursors.Hand;
        }

        private void picHuyTimKiem_MouseEnter(object sender, EventArgs e)
        {
            picHuyTimKiem.BackColor = WinColor.Bisque;
            picHuyTimKiem.Cursor = Cursors.Hand;
        }

        private void picTimKiem_MouseLeave(object sender, EventArgs e)
        {
            picTimKiem.BackColor = WinColor.Transparent;
        }

        private void picHuyTimKiem_MouseLeave(object sender, EventArgs e)
        {
            picHuyTimKiem.BackColor = WinColor.Transparent;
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

                var dsMaDB = context.ChucVu.Select(x => x.MaChucVu).ToHashSet();
                if (table == null)
                    return;

                table = importValidator.ValidateChucVu(table, dsMaDB);

                frmPreviewImport f = new frmPreviewImport(table);
                f.SaveFunction = importService.SaveChucVu;


                if (f.ShowDialog() == DialogResult.OK)
                {
                    LogActionThongTin("Nhập Excel chức vụ", $"File: {path}, Số bản ghi: {table.Rows.Count}");
                    frmChucVu_Load(sender, e);
                }
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu tệp ra tệp tin Excel";
            saveFileDialog.Filter = "Tệp tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "ChucVu" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[3]
                    {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("MaChucVu", typeof(string)),
                        new DataColumn("TenChucVu", typeof(string)),
                    });

                    var chucVu = context.ChucVu.ToList();
                    if (chucVu != null)
                    {
                        foreach (var p in chucVu)
                            table.Rows.Add(p.ID, p.MaChucVu, p.TenChucVu);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "ChucVu");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ra tệp tin Excel thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LogActionThongTin("Xuất Excel chức vụ", $"File: {saveFileDialog.FileName}, Số bản ghi: {chucVu.Count}");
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
            saveFileDialog.Title = "Tải template import chức vụ";
            saveFileDialog.Filter = "Excel File|*.xlsx";
            saveFileDialog.FileName = "Template_Import_ChucVu.xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add("ChucVuTemplate");

                        // Header
                        sheet.Cell(1, 1).Value = "MaChucVu";
                        sheet.Cell(1, 2).Value = "TenChucVu";

                        // Dữ liệu mẫu
                        sheet.Cell(2, 1).Value = "CV01";
                        sheet.Cell(2, 2).Value = "Nhân viên";

                        sheet.Cell(3, 1).Value = "CV02";
                        sheet.Cell(3, 2).Value = "Trưởng phòng";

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
