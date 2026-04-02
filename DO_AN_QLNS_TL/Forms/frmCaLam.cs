using ClosedXML.Excel;
using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using DocumentFormat.OpenXml.Office2010.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ColorWin = System.Drawing.Color;

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmCaLam : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        BindingSource bindingSource = new BindingSource();
        int id;
        public frmCaLam()
        {
            InitializeComponent();
        }
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "CALAM";
            switch (e.KeyCode)
            {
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

                case Keys.X:
                    btnXuatExcel.PerformClick();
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
            dtGioBatDau.Enabled = giaTri;
            dtGioKetThuc.Enabled = giaTri;

            grpTimKiem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
        }
        private void frmCaLam_Load(object sender, EventArgs e)
        {
            // Đặt mặc định chọn tìm kiếm theo ID chuyên ngành
            radCaLamID.Checked = true;

            BatTatChucNang(false);

            List<CaLam> cl = new List<CaLam>();
            cl = context.CaLam.ToList();

            bindingSource.DataSource = cl;

            txtTenCaLam.DataBindings.Clear();
            txtTenCaLam.DataBindings.Add("Text", bindingSource, "TenCaLam", false, DataSourceUpdateMode.Never);

            dtGioBatDau.DataBindings.Clear();
            var bindingStart = new Binding("Value", bindingSource, "GioBatDau", true);
            bindingStart.Format += (s, e) =>
            {
                if (e.Value != null)
                {
                    TimeSpan t = (TimeSpan)e.Value;
                    e.Value = DateTime.Today.Add(t);
                }
            };
            dtGioBatDau.DataBindings.Add(bindingStart);

            dtGioKetThuc.DataBindings.Clear();
            dtGioKetThuc.DataBindings.Clear();
            var bindingEnd = new Binding("Value", bindingSource, "GioKetThuc", true);
            bindingEnd.Format += (s, e) =>
            {
                if (e.Value != null)
                {
                    TimeSpan t = (TimeSpan)e.Value;
                    e.Value = DateTime.Today.Add(t);
                }
            };
            dtGioKetThuc.DataBindings.Add(bindingEnd);

            dgvHienThi.DataSource = bindingSource;

            // Xóa hết các lỗi
            errTimKiem.Clear();

            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "CALAM");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["CaLamID"].Value.ToString());
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            bool kiemTra = true;
            if (dtGioBatDau.Value.TimeOfDay >= dtGioKetThuc.Value.TimeOfDay)
            {
                errGioBatDau.SetError(dtGioBatDau, "Giờ bắt đầu không thể lớn hơn giờ kết thúc!");
                errGioKetThuc.SetError(dtGioKetThuc, "Giờ bắt đầu không thể lớn hơn giờ kết thúc!");
                kiemTra = false;
                return;
            }
            else
            {
                errGioBatDau.Clear();
                errGioKetThuc.Clear();
            }

            // Kiểm tra trùng giờ với ca khác
            var caTrung = context.CaLam
                .Where(x => x.ID != id)
                .ToList()
                .Any(x =>
                    dtGioBatDau.Value.TimeOfDay < x.GioKetThuc &&
                    dtGioKetThuc.Value.TimeOfDay > x.GioBatDau
                );

            if (caTrung)
            {
                errGioBatDau.SetError(dtGioBatDau, "Ca bị trùng với ca khác. Hãy kiểm tra lại!!");
                errGioKetThuc.SetError(dtGioKetThuc, "Ca bị trùng với ca khác. Hãy kiểm tra lại!");
                kiemTra = false;
            }

            if (kiemTra)
            {
                CaLam cl = context.CaLam.Find(id);
                if (cl != null)
                {
                    // Lưu lại giá trị cũ trước khi sửa
                    TimeSpan gioBatDauCu = cl.GioBatDau;
                    TimeSpan gioKetThucCu = cl.GioKetThuc;

                    cl.GioBatDau = dtGioBatDau.Value.TimeOfDay;
                    cl.GioKetThuc = dtGioKetThuc.Value.TimeOfDay;
                    context.CaLam.Update(cl);

                    context.SaveChanges();
                    LogActionThongTin("Sửa ca làm", $"CaLamID: {cl.ID}, GioBatDau: {gioBatDauCu} -> {cl.GioBatDau}, GioKetThuc: {gioKetThucCu} -> {cl.GioKetThuc}");
                }
                

                frmCaLam_Load(sender, e);
            }
        }

        private void picTimKiem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                if (radCaLamID.Checked)
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập ID ca làm cần tìm kiếm!");
                }
                else
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập tên ca làm cần tìm kiếm!");
                }
                return;
            }
            else
            {
                errTimKiem.Clear();
                List<CaLam> cl = new List<CaLam>();
                if (radCaLamID.Checked)
                {
                    int id;
                    if (int.TryParse(txtTimKiem.Text, out id))
                    {
                        cl = context.CaLam.Where(c => c.ID == id).ToList();
                    }
                }
                else
                {
                    cl = context.CaLam.Where(c => c.TenCaLam.Contains(txtTimKiem.Text)).ToList();
                }
                if (cl.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy ca làm phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    bindingSource.DataSource = cl;
                }
            }
        }

        private void picHuyTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            frmCaLam_Load(sender, e);
        }
        private void picTimKiem_MouseEnter(object sender, EventArgs e)
        {
            picTimKiem.BackColor = ColorWin.Bisque;
            picTimKiem.Cursor = Cursors.Hand;
        }

        private void picHuyTimKiem_MouseEnter(object sender, EventArgs e)
        {
            picHuyTimKiem.BackColor = ColorWin.Bisque;
            picHuyTimKiem.Cursor = Cursors.Hand;
        }

        private void picTimKiem_MouseLeave(object sender, EventArgs e)
        {
            picTimKiem.BackColor = ColorWin.Transparent;
        }

        private void picHuyTimKiem_MouseLeave(object sender, EventArgs e)
        {
            picHuyTimKiem.BackColor = ColorWin.Transparent;
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu tệp ra tệp tin Excel";
            saveFileDialog.Filter = "Tệp tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "CaLam" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[4]
                    {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("TenCaLam", typeof(string)),
                        new DataColumn("GioBatDau", typeof(TimeSpan)),
                        new DataColumn("GioKetThuc", typeof(TimeSpan)),
                    });

                    var caLam = context.CaLam.ToList();
                    if (caLam != null)
                    {
                        foreach (var p in caLam)
                            table.Rows.Add(p.ID, p.TenCaLam, p.GioBatDau, p.GioKetThuc);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "CaLam");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ra tệp tin Excel thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LogActionThongTin("Xuất Excel ca làm", $"Người dùng: {NguoiDungHienTai.TaiKhoanID}, File: {saveFileDialog.FileName}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmCaLam_Load(sender, e);
        }
    }
}
