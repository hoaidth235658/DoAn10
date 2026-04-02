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
    public partial class frmNganHang : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        bool xuLyThem = false;
        int id;
        BindingSource bindingSource = new BindingSource();
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "NGANHANG";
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
        public frmNganHang()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtTenNganHang.Enabled = giaTri;
            txtTenVietTat.Enabled = giaTri;

            grpTimKiem.Enabled = !giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void frmNganHang_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            List<NganHang> nh = new List<NganHang>();
            nh = context.NganHang.ToList();

            bindingSource.DataSource = nh;

            txtTenNganHang.DataBindings.Clear();
            txtTenNganHang.DataBindings.Add("Text", bindingSource, "TenNganHang", false, DataSourceUpdateMode.Never);

            txtTenVietTat.DataBindings.Clear();
            txtTenVietTat.DataBindings.Add("Text", bindingSource, "TenVietTat", false, DataSourceUpdateMode.Never);

            dgvHienThi.DataSource = bindingSource;

            // Đặt mặc định chọn tìm kiếm theo ID ngân hàng
            radNganHangID.Checked = true;

            // Xóa hết các lỗi
            errTenNganHang.Clear();
            errTenVietTat.Clear();
            errTimKiem.Clear();

            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "NGANHANG");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtTenNganHang.Clear();
            txtTenVietTat.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["NganHangID"].Value);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            bool kiemTra = true;
            if (string.IsNullOrWhiteSpace(txtTenNganHang.Text))
            {
                errTenNganHang.SetError(txtTenNganHang, "Vui lòng nhập tên ngân hàng!");
                kiemTra = false;
            }
            else
            {
                errTenNganHang.Clear();
            }

            if (string.IsNullOrWhiteSpace(txtTenVietTat.Text))
            {
                errTenVietTat.SetError(txtTenVietTat, "Vui lòng nhập tên viết tắt của ngân hàng!");
                kiemTra = false;
            }
            else
            {
                errTenVietTat.Clear();
            }
            if (kiemTra)
            {
                if (xuLyThem)
                {
                    NganHang nh = new NganHang();
                    nh.TenNganHang = txtTenNganHang.Text;
                    nh.TenVietTat = txtTenVietTat.Text;
                    context.NganHang.Add(nh);

                    context.SaveChanges();
                    LogActionThongTin("Thêm ngân hàng", $"Ngân hàng mới: {nh.TenNganHang} ({nh.TenVietTat}), ID: {nh.ID}");
                }
                else
                {
                    NganHang nh = context.NganHang.Find(id);
                    if (nh != null)
                    {
                        string oldName = nh.TenNganHang;
                        string oldAbbr = nh.TenVietTat;

                        nh.TenNganHang = txtTenNganHang.Text;
                        nh.TenVietTat = txtTenVietTat.Text;
                        context.NganHang.Update(nh);

                        context.SaveChanges();
                        LogActionThongTin("Sửa ngân hàng", $"Ngân hàng ID {nh.ID} đã được sửa: Tên cũ '{oldName}' → '{nh.TenNganHang}', Viết tắt cũ '{oldAbbr}' → '{nh.TenVietTat}'");
                    }
                }
                frmNganHang_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa ngân hàng " + txtTenNganHang.Text + " không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["NganHangID"].Value.ToString());

                    var soTaiKhoanLienQuan = context.NhanVien.Where(tk => tk.NganHangID == id).Count();
                    if (soTaiKhoanLienQuan > 0)
                    {
                        MessageBox.Show("Không thể xóa ngân hàng này vì đang có " + soTaiKhoanLienQuan + " nhân viên liên quan.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    NganHang nh = context.NganHang.Find(id);
                    if (nh != null)
                    {
                        LogActionCanhBao("Xóa ngân hàng", $"Ngân hàng đã xóa: {nh.TenNganHang} ({nh.TenVietTat}), ID: {nh.ID}");
                        context.NganHang.Remove(nh);

                        context.SaveChanges();
                        
                    }
                    frmNganHang_Load(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmNganHang_Load(sender, e);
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
                if (radNganHangID.Checked)
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập ID ngân hàng cần tìm kiếm!");
                }
                else
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập tên ngân hàng chỉ cần tìm kiếm!");
                }
                return;
            }
            else
            {
                errTimKiem.Clear();
                List<NganHang> nh = new List<NganHang>();
                if (radNganHangID.Checked)
                {
                    int id;
                    if (int.TryParse(txtTimKiem.Text, out id))
                    {
                        nh = context.NganHang.Where(c => c.ID == id).ToList();
                    }
                }
                else
                {
                    nh = context.NganHang.Where(c => c.TenNganHang.Contains(txtTimKiem.Text)).ToList();
                }
                if (nh.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy ngân hàng phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    bindingSource.DataSource = nh;
                }
            }
        }

        private void picHuyTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            frmNganHang_Load(sender, e);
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

                table = importValidator.ValidateNganHang(table);
                if (table == null)
                    return;

                frmPreviewImport f = new frmPreviewImport(table);
                f.SaveFunction = importService.SaveNganHang;

                if (f.ShowDialog() == DialogResult.OK)
                {
                    LogActionThongTin("Nhập Excel ngân hàng", $"Người dùng đã nhập dữ liệu từ Excel: {path}");
                    frmNganHang_Load(sender, e);
                }
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu tệp ra tệp tin Excel";
            saveFileDialog.Filter = "Tệp tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "NganHang" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[3]
                    {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("TenNganHang", typeof(string)),
                        new DataColumn("TenVietTat", typeof(string)),
                    });

                    var nganHang = context.NganHang.ToList();
                    if (nganHang != null)
                    {
                        foreach (var p in nganHang)
                            table.Rows.Add(p.ID, p.TenNganHang, p.TenVietTat);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "NganHang");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ra tệp tin Excel thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LogActionThongTin("Xuất Excel ngân hàng", $"Người dùng xuất dữ liệu ngân hàng ra file {saveFileDialog.FileName}");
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
            saveFileDialog.Title = "Tải template import ngân hàng";
            saveFileDialog.Filter = "Excel File|*.xlsx";
            saveFileDialog.FileName = "Template_Import_NganHang.xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add("NganHangTemplate");

                        // Header
                        sheet.Cell(1, 1).Value = "TenNganHang";
                        sheet.Cell(1, 2).Value = "TenVietTat";

                        // Dữ liệu mẫu
                        sheet.Cell(2, 1).Value = "Ngân hàng Công Thương";
                        sheet.Cell(2, 2).Value = "ACB";

                        sheet.Cell(3, 1).Value = "Ngân hàng Việt Nam";
                        sheet.Cell(3, 2).Value = "BIVD";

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
