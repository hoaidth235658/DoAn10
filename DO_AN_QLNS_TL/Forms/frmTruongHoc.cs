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
    public partial class frmTruongHoc : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        bool xuLyThem = false;
        int id;

        BindingSource bindingSource = new BindingSource();
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "TRUONGHOC";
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
        
        public frmTruongHoc()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtTenTruongHoc.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;

            grpTimKiem.Enabled = !giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void frmTruongHoc_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            List<TruongHoc> th = new List<TruongHoc>();
            th = context.TruongHoc.ToList();

            bindingSource.DataSource = th;

            txtTenTruongHoc.DataBindings.Clear();
            txtTenTruongHoc.DataBindings.Add("Text", bindingSource, "TenTruong", false, DataSourceUpdateMode.Never);

            txtDiaChi.DataBindings.Clear();
            txtDiaChi.DataBindings.Add("Text", bindingSource, "DiaChi", false, DataSourceUpdateMode.Never);

            dgvHienThi.DataSource = bindingSource;

            // Đặt mặc định chọn tìm kiếm theo ID trường học
            radTruongHocID.Checked = true;

            // Xóa hết các lỗi
            errTruongHoc.Clear();
            errDiaChi.Clear();
            errTimKiem.Clear();

            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "TRUONGHOC");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            BatTatChucNang(true);
            xuLyThem = true;
            txtTenTruongHoc.Clear();
            txtDiaChi.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            BatTatChucNang(true);
            xuLyThem = false;
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["TruongHocID"].Value.ToString());
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            bool kiemTra = true;
            if (string.IsNullOrWhiteSpace(txtTenTruongHoc.Text))
            {
                errTruongHoc.SetError(txtTenTruongHoc, "Vui lòng nhập tên trường học!");
                kiemTra = false;
            }
            else
            {
                errTruongHoc.Clear();
            }
            if (string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                errDiaChi.SetError(txtDiaChi, "Vui lòng nhập địa chỉ!");
                kiemTra = false;
            }
            else
            {
                errDiaChi.Clear();
            }
            if (kiemTra)
            {
                if (xuLyThem)
                {
                    TruongHoc th = new TruongHoc();
                    th.TenTruong = txtTenTruongHoc.Text;
                    th.DiaChi = txtDiaChi.Text;
                    context.TruongHoc.Add(th);

                    context.SaveChanges();
                    LogActionThongTin("Thêm trường học", $"Thêm trường học: ID {th.ID}, Tên: {th.TenTruong}, Địa chỉ: {th.DiaChi}");
                }
                else
                {
                    TruongHoc th = context.TruongHoc.Find(id);
                    if (th != null)
                    {
                        string oldInfo = $"ID {th.ID}, Tên: {th.TenTruong}, Địa chỉ: {th.DiaChi}";

                        th.TenTruong = txtTenTruongHoc.Text;
                        th.DiaChi = txtDiaChi.Text;
                        context.TruongHoc.Update(th);

                        context.SaveChanges();
                        string newInfo = $"ID {th.ID}, Tên: {th.TenTruong}, Địa chỉ: {th.DiaChi}";
                        LogActionThongTin("Sửa trường học", $"Sửa trường học:Cũ là {oldInfo} Mới là {newInfo}");
                    }
                    
                }
                frmTruongHoc_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa trường học " + txtTenTruongHoc.Text + " không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["TruongHocID"].Value.ToString());

                    var nhanVienLienQuan = context.TrinhDoHocVan.Where(nv => nv.TruongHocID == id).FirstOrDefault();
                    if (nhanVienLienQuan != null)
                    {
                        MessageBox.Show("Không thể xóa trường học này vì có " + nhanVienLienQuan.ToString() + " nhân viên liên quan!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    TruongHoc th = context.TruongHoc.Find(id);
                    if (th != null)
                    {
                        string oldInfo = $"ID {th.ID}, Tên: {th.TenTruong}, Địa chỉ: {th.DiaChi}";
                        context.TruongHoc.Remove(th);
                        context.SaveChanges();
                        LogActionCanhBao("Xóa trường học", $"Xóa trường học: {oldInfo}");
                    }
                    
                    frmTruongHoc_Load(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmTruongHoc_Load(sender, e);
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
                if (radTruongHocID.Checked)
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập ID trường học cần tìm kiếm!");
                }
                else
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập tên trường học chỉ cần tìm kiếm!");
                }
                return;
            }
            else
            {
                errTimKiem.Clear();
                List<TruongHoc> th = new List<TruongHoc>();
                if (radTruongHocID.Checked)
                {
                    int id;
                    if (int.TryParse(txtTimKiem.Text, out id))
                    {
                        th = context.TruongHoc.Where(c => c.ID == id).ToList();
                    }
                }
                else
                {
                    th = context.TruongHoc.Where(c => c.TenTruong.Contains(txtTimKiem.Text)).ToList();
                }
                if (th.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy trường học phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    bindingSource.DataSource = th;
                }
            }
        }
        private void picHuyTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            frmTruongHoc_Load(sender, e);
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

                table = importValidator.ValidateTruongHoc(table);
                if (table == null)
                    return;

                frmPreviewImport f = new frmPreviewImport(table);
                f.SaveFunction = importService.SaveTruongHoc;

                if (f.ShowDialog() == DialogResult.OK)
                {
                    LogActionThongTin("Nhập excel trường học", $"Nhập trường học từ Excel: {dlg.FileName}");
                    frmTruongHoc_Load(sender, e);
                }
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu tệp ra tệp tin Excel";
            saveFileDialog.Filter = "Tệp tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "TruongHoc" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[3]
                    {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("TenTruong", typeof(string)),
                        new DataColumn("DiaChi", typeof(string)),
                    });

                    var truongHoc = context.TruongHoc.ToList();
                    if (truongHoc != null)
                    {
                        foreach (var p in truongHoc)
                            table.Rows.Add(p.ID, p.TenTruong, p.DiaChi);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "TruongHoc");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ra tệp tin Excel thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LogActionThongTin("Xuất trình trường học", $"Xuất trường học vấn ra Excel: {saveFileDialog.FileName}");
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
            saveFileDialog.Title = "Tải template import trường học";
            saveFileDialog.Filter = "Excel File|*.xlsx";
            saveFileDialog.FileName = "Template_Import_TruongHoc.xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add("TruongHocTemplate");

                        // Header
                        sheet.Cell(1, 1).Value = "TenTruong";
                        sheet.Cell(1, 2).Value = "DiaChi";

                        // Dữ liệu mẫu
                        sheet.Cell(2, 1).Value = "Đại học An Giang";
                        sheet.Cell(2, 2).Value = "An Giang";

                        sheet.Cell(3, 1).Value = "Đại học Bách Khoa";
                        sheet.Cell(3, 2).Value = "TP.Hồ Chí Minh";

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
