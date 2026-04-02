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
    public partial class frmLoaiChungChi : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        bool xuLyThem = false;
        int id;

        BindingSource bindingSource = new BindingSource();
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "LOAICHUNGCHI";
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

        public frmLoaiChungChi()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtTenLoaiChungChi.Enabled = giaTri;
            txtMoTa.Enabled = giaTri;

            grpTimKiem.Enabled = !giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void frmLoaiChungChi_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            List<LoaiChungChi> lcc = new List<LoaiChungChi>();
            lcc = context.LoaiChungChi.ToList();

            bindingSource.DataSource = lcc;

            txtTenLoaiChungChi.DataBindings.Clear();
            txtTenLoaiChungChi.DataBindings.Add("Text", bindingSource, "TenLoaiChungChi", false, DataSourceUpdateMode.Never);

            txtMoTa.DataBindings.Clear();
            txtMoTa.DataBindings.Add("Text", bindingSource, "MoTa", false, DataSourceUpdateMode.Never);

            dgvHienThi.DataSource = bindingSource;

            // Đặt mặc định chọn tìm kiếm theo ID loại chứng chỉ
            radLoaiChungChiID.Checked = true;

            // Xóa hết các lỗi
            errTenLoaiChungChi.Clear();
            errTimKiem.Clear();

            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "LOAICHUNGCHI");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtTenLoaiChungChi.Clear();
            txtMoTa.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["LoaiChungChiID"].Value.ToString());
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            bool kiemTra = true;
            if (string.IsNullOrWhiteSpace(txtTenLoaiChungChi.Text))
            {
                errTenLoaiChungChi.SetError(txtTenLoaiChungChi, "Vui lòng nhập tên loại chứng chỉ!");
                return;
            }
            else
            {
                errTenLoaiChungChi.Clear();
            }
            if (kiemTra)
            {
                if (xuLyThem)
                {
                    LoaiChungChi lcc = new LoaiChungChi();
                    lcc.TenLoaiChungChi = txtTenLoaiChungChi.Text;
                    lcc.MoTa = txtMoTa.Text;
                    context.LoaiChungChi.Add(lcc);

                    context.SaveChanges();
                    LogActionThongTin("Thêm loại chứng chỉ", $"Tên loại: {lcc.TenLoaiChungChi}, Mô tả: {lcc.MoTa}");
                }
            
                else
                {
                    LoaiChungChi lcc = context.LoaiChungChi.Find(id);
                    if (lcc != null)
                    {
                        string oldInfo = $"Tên: {lcc.TenLoaiChungChi}, Mô tả: {lcc.MoTa}";

                        lcc.TenLoaiChungChi = txtTenLoaiChungChi.Text;
                        lcc.MoTa = txtMoTa.Text;

                        context.LoaiChungChi.Update(lcc);
                        LogActionThongTin("Sửa loại chứng chỉ", $"Cũ: {oldInfo} → Mới: Tên: {lcc.TenLoaiChungChi}, Mô tả: {lcc.MoTa}");
                    }
                    context.SaveChanges();
                }
                frmLoaiChungChi_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa loại chứng chỉ " + txtTenLoaiChungChi.Text + " không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["LoaiChungChiID"].Value.ToString());

                    var nhanVienLienQuan = context.ChungChi.Count(cc => cc.LoaiChungChiID == id);
                    if (nhanVienLienQuan != null)
                    {
                        MessageBox.Show("Không thể xóa loại chứng chỉ này vì đang có "+ nhanVienLienQuan.ToString() + " nhân viên liên quan!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    LoaiChungChi lcc = context.LoaiChungChi.Find(id);
                    if (lcc != null)
                    {
                        string oldInfo = $"Tên loại: {lcc.TenLoaiChungChi}, Mô tả: {lcc.MoTa}";
                        context.LoaiChungChi.Remove(lcc);
                        LogActionCanhBao("Xóa loại chứng chỉ", oldInfo);
                    }
                    context.SaveChanges();
                    frmLoaiChungChi_Load(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmLoaiChungChi_Load(sender, e);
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
                if (radLoaiChungChiID.Checked)
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập ID loại chứng chỉ cần tìm kiếm!");
                }
                else
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập tên loại chứng chỉ cần tìm kiếm!");
                }
                return;
            }
            else
            {
                errTimKiem.Clear();
                List<LoaiChungChi> lcc = new List<LoaiChungChi>();
                if (radLoaiChungChiID.Checked)
                {
                    int id;
                    if (int.TryParse(txtTimKiem.Text, out id))
                    {
                        lcc = context.LoaiChungChi.Where(c => c.ID == id).ToList();
                    }
                }
                else
                {
                    lcc = context.LoaiChungChi.Where(c => c.TenLoaiChungChi.Contains(txtTimKiem.Text)).ToList();
                }
                if (lcc.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy loại chứng chỉ phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    bindingSource.DataSource = lcc;
                }
            }
        }

        private void picHuyTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            frmLoaiChungChi_Load(sender, e);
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

                table = importValidator.ValidateLoaiChungChi(table);
                if (table == null)
                    return;

                frmPreviewImport f = new frmPreviewImport(table);
                f.SaveFunction = importService.SaveLoaiChungChi;

                if (f.ShowDialog() == DialogResult.OK)
                {
                    LogActionThongTin("Nhập Excel loại chứng chỉ", $"File: {dlg.FileName}, Số bản ghi: {table.Rows.Count}");
                    frmLoaiChungChi_Load(sender, e);
                }
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu tệp ra tệp tin Excel";
            saveFileDialog.Filter = "Tệp tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "LoaiChungChi" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[3]
                    {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("TenLoaiChungChi", typeof(string)),
                        new DataColumn("MoTa", typeof(string)),
                    });

                    var loaiChungChi = context.LoaiChungChi.ToList();
                    if (loaiChungChi != null)
                    {
                        foreach (var p in loaiChungChi)
                            table.Rows.Add(p.ID, p.TenLoaiChungChi, p.MoTa);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "LoaiChungChi");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ra tệp tin Excel thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LogActionThongTin("Xuất Excel loại chứng chỉ", $"File: {saveFileDialog.FileName}, Số bản ghi: {loaiChungChi.Count}");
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
            saveFileDialog.Title = "Tải template import loại chứng chỉ";
            saveFileDialog.Filter = "Excel File|*.xlsx";
            saveFileDialog.FileName = "Template_Import_LoaiChungChi.xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add("LoaiChungChiTemplate");

                        // Header
                        sheet.Cell(1, 1).Value = "TenLoaiChungChi";
                        sheet.Cell(1, 2).Value = "MoTa";

                        // Dữ liệu mẫu
                        sheet.Cell(2, 1).Value = "MOD";
                        sheet.Cell(2, 2).Value = "";

                        sheet.Cell(3, 1).Value = "VSTEP";
                        sheet.Cell(3, 2).Value = "C1(Bậc 5)";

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
