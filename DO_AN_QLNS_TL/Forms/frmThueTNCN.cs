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
    public partial class frmThueTNCN : baseForm, IHandleShortcut
    {
        public frmThueTNCN()
        {
            InitializeComponent();
        }
        QLNS_TLContext context = new QLNS_TLContext();
        bool xuLyThem = false;
        int id;

        BindingSource bindingSource = new BindingSource();
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "THUETNCN";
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
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            numThuNhapTu.Enabled = giaTri;
            numThuNhapDen.Enabled = giaTri;
            numThueSuat.Enabled = giaTri;

            grpTimKiem.Enabled = !giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        private void frmThueTNCN_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            List<ThueTNCN> ttncn = new List<ThueTNCN>();
            ttncn = context.ThueTNCN.Select(x => new ThueTNCN
            {
                ID = x.ID,
                ThuNhapTu = x.ThuNhapTu,
                ThuNhapDen = x.ThuNhapDen,
                ThueSuat = x.ThueSuat / 100,
            }).ToList();

            bindingSource.DataSource = ttncn;

            numThuNhapTu.DataBindings.Clear();
            numThuNhapTu.DataBindings.Add("Value", bindingSource, "ThuNhapTu", false, DataSourceUpdateMode.Never);

            numThuNhapDen.DataBindings.Clear();
            numThuNhapDen.DataBindings.Add("Value", bindingSource, "ThuNhapDen", false, DataSourceUpdateMode.Never);

            numThueSuat.DataBindings.Clear();
            numThueSuat.DataBindings.Add("Value", bindingSource, "ThueSuat", false, DataSourceUpdateMode.Never);

            dgvHienThi.DataSource = bindingSource;

            // Đặt mặc định chọn tìm kiếm theo thu nhập từ
            radThuNhapTu.Checked = true;

            // Xóa hết các lỗi
            errThuNhapTu.Clear();
            errThuNhapDen.Clear();
            errThuNhapDen.Clear();
            errThueSuat.Clear();
            errTimKiem.Clear();

            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "ThueTNCN");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            BatTatChucNang(true);
            xuLyThem = true;
            numThueSuat.Value = 0;
            numThuNhapTu.Value = 0;
            numThuNhapDen.Value = 0;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            BatTatChucNang(true);
            xuLyThem = false;
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["ThueTNCNID"].Value.ToString());
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            bool kiemTra = true;
            if (numThuNhapTu.Value > numThuNhapDen.Value && numThuNhapDen.Value != 0)
            {
                errThuNhapTu.SetError(numThuNhapTu, "Thu nhập từ không thể lớn hơn thu nhập đến!");
                errThuNhapDen.SetError(numThuNhapDen, "Thu nhập đến không thể nhỏ hơn thu nhập đến!");
                kiemTra = false;
            }
            else
            {
                errThuNhapTu.Clear();
                errThuNhapDen.Clear();
            }
            if (numThueSuat.Value == 0)
            {
                errThueSuat.SetError(numThueSuat, "Thuế suất không thể bằng không!");
                kiemTra = false;
            }
            else
            {
                errThueSuat.Clear();
            }
            if (kiemTra)
            {
                if (xuLyThem)
                {
                    ThueTNCN ttncn = new ThueTNCN();
                    ttncn.ThuNhapTu = Convert.ToInt32(numThuNhapTu.Value);
                    ttncn.ThuNhapDen = Convert.ToInt32(numThuNhapDen.Value);
                    ttncn.ThueSuat = Convert.ToInt32(numThueSuat.Value);
                    context.ThueTNCN.Add(ttncn);

                    context.SaveChanges();
                    LogActionThongTin("Thêm Thuế TNCN", $"Thêm thuế TNCN: {ttncn.ThuNhapTu} - {ttncn.ThuNhapDen} | Thuế suất {ttncn.ThueSuat}%");
                }
                else
                {
                    ThueTNCN ttncn = context.ThueTNCN.Find(id);
                    if (ttncn != null)
                    {
                        decimal oldThuNhapTu = ttncn.ThuNhapTu;
                        decimal oldThuNhapDen = ttncn.ThuNhapDen;
                        decimal oldThueSuat = ttncn.ThueSuat;

                        ttncn.ThuNhapTu = Convert.ToInt32(numThuNhapTu.Value);
                        ttncn.ThuNhapDen = Convert.ToInt32(numThuNhapDen.Value);
                        ttncn.ThueSuat = Convert.ToInt32(numThueSuat.Value);
                        context.ThueTNCN.Update(ttncn);

                        context.SaveChanges();
                        LogActionThongTin("Sửa Thuế TNCN", $"Sửa thuế TNCN: {oldThuNhapTu}-{oldThuNhapDen}|{oldThueSuat}% thành {ttncn.ThuNhapTu}-{ttncn.ThuNhapDen}|{ttncn.ThueSuat}%");
                    }
                }
                frmThueTNCN_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa thuế thu nhập cá nhân này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["ThueTNCNID"].Value.ToString());
                    ThueTNCN ttncn = context.ThueTNCN.Find(id);
                    if (ttncn != null)
                    {
                        context.ThueTNCN.Remove(ttncn);
                        context.SaveChanges();
                        LogActionCanhBao("Xóa", $"Xóa thuế TNCN: {ttncn.ThuNhapTu}-{ttncn.ThuNhapDen}|{ttncn.ThueSuat}%");
                    }
                    
                    frmThueTNCN_Load(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmThueTNCN_Load(sender, e);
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
            if (numTimKiem.Value < 0)
            {
                if (radThuNhapTu.Checked)
                {
                    errTimKiem.SetError(numTimKiem, "Vui lòng nhập thu nhập từ cần tìm kiếm!");
                }
                else if (radThuNhapDen.Checked)
                {
                    errTimKiem.SetError(numTimKiem, "Vui lòng nhập thu nhập đến cần cần tìm kiếm!");
                }
                else
                {
                    errTimKiem.SetError(numTimKiem, "Vui lòng nhập thuế suất cần cần tìm kiếm!");
                }
                return;
            }
            else
            {
                errTimKiem.Clear();
                int timKiem = Convert.ToInt32(numTimKiem.Value);

                List<ThueTNCN> ttncn = new List<ThueTNCN>();
                if (radThuNhapTu.Checked)
                {
                    ttncn = context.ThueTNCN.Where(c => c.ThuNhapTu == timKiem).ToList();
                }
                else if (radThuNhapDen.Checked)
                {
                    ttncn = context.ThueTNCN.Where(c => c.ThuNhapDen == timKiem).ToList();
                }
                else
                {
                    ttncn = context.ThueTNCN.Where(c => c.ThueSuat == timKiem).ToList();
                }
                if (ttncn.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy thuế thu nhập cá nhân phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    bindingSource.DataSource = ttncn;
                }
            }
        }

        private void picHuyTimKiem_Click(object sender, EventArgs e)
        {
            numThueSuat.Value = 0;
            frmThueTNCN_Load(sender, e);
        }
        private void picTimKiem_MouseEnter(object sender, EventArgs e)
        {
            picTimKiem.BackColor = Color.Bisque;
            picTimKiem.Cursor = Cursors.Hand;
        }

        private void picTimKiem_MouseLeave(object sender, EventArgs e)
        {
            picTimKiem.BackColor = Color.Transparent;
        }

        private void picHuyTimKiem_MouseEnter(object sender, EventArgs e)
        {
            picHuyTimKiem.BackColor = Color.Bisque;
            picHuyTimKiem.Cursor = Cursors.Hand;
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

                table = importValidator.ValidateThueTNCN(table);
                if (table == null)
                    return;

                frmPreviewImport f = new frmPreviewImport(table);
                f.SaveFunction = importService.SaveThueTNCN;

                if (f.ShowDialog() == DialogResult.OK)
                {
                    LogActionThongTin("Nhập Excel Thuế TNCN", $"Nhập thuế TNCN từ file: {path}");
                    frmThueTNCN_Load(sender, e);
                }
            }
        }

        private void btnTaiTemplate_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Tải template import thuế thu nhập cá nhân";
            saveFileDialog.Filter = "Excel File|*.xlsx";
            saveFileDialog.FileName = "Template_Import_ThueTNCN.xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add("ThueTNCNTemplate");

                        // Header
                        sheet.Cell(1, 1).Value = "ThuNhapTu";
                        sheet.Cell(1, 2).Value = "ThuNhapDen";
                        sheet.Cell(1, 3).Value = "ThueSuat";

                        // Dữ liệu mẫu
                        sheet.Cell(2, 1).Value = "0";
                        sheet.Cell(2, 2).Value = "5000000";
                        sheet.Cell(2, 3).Value = "5";

                        sheet.Cell(3, 1).Value = "5000000";
                        sheet.Cell(3, 2).Value = "10000000";
                        sheet.Cell(3, 3).Value = "10";

                        sheet.Columns().AdjustToContents();

                        // Style header
                        sheet.Range(1, 1, 1, 3).Style.Font.Bold = true;
                        sheet.Range(1, 1, 1, 3).Style.Fill.BackgroundColor = XLColor.LightGray;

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

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu tệp ra tệp tin Excel";
            saveFileDialog.Filter = "Tệp tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "ThueTNCN" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[4]
                    {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("ThuNhapTu", typeof(int)),
                        new DataColumn("ThuNhapDen", typeof(int)),
                        new DataColumn("ThueSuat", typeof(int)),
                    });

                    var thueTNCN = context.ThueTNCN.ToList();
                    if (thueTNCN != null)
                    {
                        foreach (var p in thueTNCN)
                            table.Rows.Add(p.ID, p.ThuNhapTu, p.ThuNhapDen, p.ThueSuat);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "ThueTNCN");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ra tệp tin Excel thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LogActionThongTin("Xuất Excel Thuế TNCN", $"Xuất thuế TNCN ra file: {saveFileDialog.FileName}");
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
