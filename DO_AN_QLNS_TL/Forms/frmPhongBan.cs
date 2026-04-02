using ClosedXML.Excel;
using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using DO_AN_QLNS_TL.Migrations;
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
    public partial class frmPhongBan : baseForm, IHandleShortcut
    {
        public frmPhongBan()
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

            string maChucNang = "PHONGBAN";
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
            txtTenPhongBan.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;

            grpTimKiem.Enabled = !giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        private void frmPhongBan_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            List<PhongBan> pb = new List<PhongBan>();
            pb = context.PhongBan.ToList();

            bindingSource.DataSource = pb;

            txtTenPhongBan.DataBindings.Clear();
            txtTenPhongBan.DataBindings.Add("Text", bindingSource, "TenPhongBan", false, DataSourceUpdateMode.Never);

            txtDiaChi.DataBindings.Clear();
            txtDiaChi.DataBindings.Add("Text", bindingSource, "DiaChi", false, DataSourceUpdateMode.Never);

            dgvHienThi.DataSource = bindingSource;

            // Đặt mặc định chọn tìm kiếm theo ID phòng ban
            radPhongBanID.Checked = true;

            // Xóa hết các lỗi
            errTenPhongBan.Clear();
            errDiaChi.Clear();
            errTimKiem.Clear();

            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "PHONGBAN");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            BatTatChucNang(true);
            xuLyThem = true;
            txtTenPhongBan.Clear();
            txtDiaChi.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            BatTatChucNang(true);
            xuLyThem = false;
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["PhongBanID"].Value.ToString());
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            bool kiemTra = true;
            if (string.IsNullOrWhiteSpace(txtTenPhongBan.Text))
            {
                errTenPhongBan.SetError(txtTenPhongBan, "Vui lòng nhập tên phòng ban!");
                kiemTra = false;
            }
            else
            {
                errTenPhongBan.Clear();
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
                    PhongBan pb = new PhongBan();
                    pb.TenPhongBan = txtTenPhongBan.Text;
                    pb.DiaChi = txtDiaChi.Text;
                    context.PhongBan.Add(pb);

                    context.SaveChanges();
                    LogActionThongTin("Thêm phòng ban", $"Thêm phòng ban: {pb.TenPhongBan} - {pb.DiaChi}");
                }
            
                else
                {
                    PhongBan pb = context.PhongBan.Find(id);
                    if (pb != null)
                    {
                        string oldTen = pb.TenPhongBan;
                        string oldDiaChi = pb.DiaChi;

                        pb.TenPhongBan = txtTenPhongBan.Text;
                        pb.DiaChi = txtDiaChi.Text;
                        context.PhongBan.Update(pb);
                        LogActionThongTin("Sửa phòng ban", $"Sửa phòng ban ID {id}: {oldTen} - {oldDiaChi} => {pb.TenPhongBan} - {pb.DiaChi}");
                    }
                    context.SaveChanges();
                }
                frmPhongBan_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa phòng ban " + txtTenPhongBan.Text + " không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["PhongBanID"].Value.ToString());

                    var nhanVienLienQuan = context.NhanVien.Count(nv => nv.PhongBanID == id);
                    if (nhanVienLienQuan > 0)
                    {
                        MessageBox.Show("Không thể xóa phòng ban này vì có "+ nhanVienLienQuan.ToString() +" nhân viên đang thuộc phòng ban!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    PhongBan pb = context.PhongBan.Find(id);
                    if (pb != null)
                    {
                        context.PhongBan.Remove(pb);
                        LogActionCanhBao("Xóa phòng ban", $"Xóa phòng ban ID {pb.ID}: {pb.TenPhongBan} - {pb.DiaChi}");
                        context.SaveChanges();
                    }
                    frmPhongBan_Load(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmPhongBan_Load(sender, e);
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
                if (radPhongBanID.Checked)
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập ID phòng ban cần tìm kiếm!");
                }
                else
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập tên phòng ban cần tìm kiếm!");
                }
                return;
            }
            else
            {
                errTimKiem.Clear();
                List<PhongBan> pb = new List<PhongBan>();
                if (radPhongBanID.Checked)
                {
                    int id;
                    if (int.TryParse(txtTimKiem.Text, out id))
                    {
                        pb = context.PhongBan.Where(c => c.ID == id).ToList();
                    }
                }
                else
                {
                    pb = context.PhongBan.Where(c => c.TenPhongBan.Contains(txtTimKiem.Text)).ToList();
                }
                if (pb.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy phòng ban phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    bindingSource.DataSource = pb;
                }
            }
        }

        private void picHuyTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            frmPhongBan_Load(sender, e);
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

                table = importValidator.ValidatePhongBan(table);
                if (table == null)
                    return;

                frmPreviewImport f = new frmPreviewImport(table);
                f.SaveFunction = importService.SavePhongBan;
                
                if (f.ShowDialog() == DialogResult.OK)
                {
                    LogActionThongTin("Nhập Excel phòng ban", $"Nhập dữ liệu từ file: {path}");
                    frmPhongBan_Load(sender, e);
                }
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu tệp ra tệp tin Excel";
            saveFileDialog.Filter = "Tệp tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "PhongBan" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[3]
                    {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("TenPhongBan", typeof(string)),
                        new DataColumn("DiaChi", typeof(string)),
                    });

                    var phongBan = context.PhongBan.ToList();
                    if (phongBan != null)
                    {
                        foreach (var p in phongBan)
                            table.Rows.Add(p.ID, p.TenPhongBan, p.DiaChi);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "PhongBan");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ra tệp tin Excel thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LogActionThongTin("Xuất Excel phòng ban", $"Xuất dữ liệu ra file: {saveFileDialog.FileName}");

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
            saveFileDialog.Title = "Tải template import phòng ban";
            saveFileDialog.Filter = "Excel File|*.xlsx";
            saveFileDialog.FileName = "Template_Import_PhongBan.xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add("PhongBanTemplate");

                        // Header
                        sheet.Cell(1, 1).Value = "TenPhongBan";
                        sheet.Cell(1, 2).Value = "DiaChi";

                        // Dữ liệu mẫu
                        sheet.Cell(2, 1).Value = "IT";
                        sheet.Cell(2, 2).Value = "Tầng 4";

                        sheet.Cell(3, 1).Value = "Media";
                        sheet.Cell(3, 2).Value = "Tầng 2";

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
