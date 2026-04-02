using ClosedXML.Excel;
using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using Microsoft.EntityFrameworkCore;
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
    public partial class frmPhuCapHopDong : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        bool xuLyThem = false;
        int id;

        BindingSource bindingSource = new BindingSource();
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "PHUCAPHOPDONG";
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
        public frmPhuCapHopDong()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtMoTa.Enabled = giaTri;
            txtTenPhuCap.Enabled = giaTri;

            grpTimKiem.Enabled = !giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        private void frmPhuCapHopDong_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            List<PhuCapHopDong> pc = new List<PhuCapHopDong>();
            pc = context.PhuCapHopDong.ToList();

            bindingSource.DataSource = pc;

            txtMoTa.DataBindings.Clear();
            txtMoTa.DataBindings.Add("Text", bindingSource, "MoTa", false, DataSourceUpdateMode.Never);

            txtTenPhuCap.DataBindings.Clear();
            txtTenPhuCap.DataBindings.Add("Text", bindingSource, "TenPhuCap", false, DataSourceUpdateMode.Never);

            dgvHienThi.DataSource = bindingSource;

            // Đặt mặc định chọn tìm kiếm theo Phụ cấp ID
            radPhuCapID.Checked = true;

            // Xóa hết các lỗi
            errTenPhuCap.Clear();
            errTimKiem.Clear();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtMoTa.Clear();
            txtTenPhuCap.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["PhuCapHopDongID"].Value.ToString());
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            bool kiemTra = true;
            if (string.IsNullOrWhiteSpace(txtTenPhuCap.Text))
            {
                errTenPhuCap.SetError(txtTenPhuCap, "Vui lòng nhập tên phụ cấp!");
                kiemTra = false;
            }
            else
            {
                errTenPhuCap.Clear();
            }
            if (kiemTra)
            {
                if (xuLyThem)
                {
                    PhuCapHopDong pc = new PhuCapHopDong();
                    pc.MoTa = txtMoTa.Text;
                    pc.TenPhuCap = txtTenPhuCap.Text;
                    context.PhuCapHopDong.Add(pc);

                    context.SaveChanges();
                    LogActionThongTin("Thêm phụ cấp HĐ", $"Thêm phụ cấp: {pc.TenPhuCap} - {pc.MoTa}");
                }
                else
                {
                    PhuCapHopDong pc = context.PhuCapHopDong.Find(id);
                    if (pc != null)
                    {
                        string oldTen = pc.TenPhuCap;
                        string oldMoTa = pc.MoTa;

                        pc.MoTa = txtMoTa.Text;
                        pc.TenPhuCap = txtTenPhuCap.Text;
                        context.PhuCapHopDong.Update(pc);

                        context.SaveChanges();
                        LogActionThongTin("Sửa phụ cấp HĐ", $"Sửa phụ cấp ID {id}: {oldTen} - {oldMoTa} => {pc.TenPhuCap} - {pc.MoTa}");
                    }
                }
                frmPhuCapHopDong_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa phụ cấp " + txtTenPhuCap.Text + " không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["PhuCapHopDongID"].Value.ToString());
                    PhuCapHopDong pc = context.PhuCapHopDong.Find(id);
                    if (pc != null)
                    {
                        context.PhuCapHopDong.Remove(pc);
                        context.SaveChanges();
                        LogActionCanhBao("Xóa phụ cấp HĐ", $"Xóa phụ cấp ID {pc.ID}: {pc.TenPhuCap} - {pc.MoTa}");
                    }
                    frmPhuCapHopDong_Load(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmPhuCapHopDong_Load(sender, e);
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
                if (radPhuCapID.Checked)
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập ID phụ cấp cần tìm kiếm!");
                }
                else
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập tên phụ cấp cần tìm kiếm!");
                }
                return;
            }
            else
            {
                errTimKiem.Clear();
                List<PhuCapHopDong> pc = new List<PhuCapHopDong>();
                if (radPhuCapID.Checked)
                {
                    int id;
                    if (int.TryParse(txtTimKiem.Text, out id))
                    {
                        pc = context.PhuCapHopDong.Where(p => p.ID == id).ToList();
                    }

                }
                else
                {
                    pc = context.PhuCapHopDong.Where(p => p.TenPhuCap.Contains(txtTimKiem.Text)).ToList();
                }
                if (pc.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy phụ cấp phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    bindingSource.DataSource = pc;
                }
            }
        }

        private void picHuyTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            frmPhuCapHopDong_Load(sender, e);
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

                table = importValidator.ValidatePhuCapHopDong(table);
                if (table == null)
                    return;

                frmPreviewImport f = new frmPreviewImport(table);
                f.SaveFunction = importService.SavePhuCapHopDong;

                if (f.ShowDialog() == DialogResult.OK)
                {
                    LogActionThongTin("Nhập Excel phụ cấp HĐ", $"Nhập dữ liệu từ file: {path}");
                    frmPhuCapHopDong_Load(sender, e);
                }
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu tệp ra tệp tin Excel";
            saveFileDialog.Filter = "Tệp tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "PhuCapHopDong" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[3]
                    {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("TenPhuCap", typeof(string)),
                        new DataColumn("MoTa", typeof(string)),
                    });

                    var phuCapHopDong = context.PhuCapHopDong.ToList();
                    if (phuCapHopDong != null)
                    {
                        foreach (var p in phuCapHopDong)
                            table.Rows.Add(p.ID, p.TenPhuCap, p.MoTa);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "PhuCapHopDong");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ra tệp tin Excel thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LogActionThongTin("Xuất Excel phụ cấp HĐ", $"Xuất dữ liệu ra file: {saveFileDialog.FileName}");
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
            saveFileDialog.Title = "Tải template import phụ cấp hợp đồng";
            saveFileDialog.Filter = "Excel File|*.xlsx";
            saveFileDialog.FileName = "Template_Import_PhuCapHopDong.xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add("PhuCapHopDongTemplate");

                        // Header
                        sheet.Cell(1, 1).Value = "TenPhuCap";
                        sheet.Cell(1, 2).Value = "MoTa";

                        // Dữ liệu mẫu
                        sheet.Cell(2, 1).Value = "Ăn sáng";
                        sheet.Cell(2, 2).Value = "Để ăn sáng";

                        sheet.Cell(3, 1).Value = "Tăng ca";
                        sheet.Cell(3, 2).Value = "";

                        sheet.Columns().AdjustToContents();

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
