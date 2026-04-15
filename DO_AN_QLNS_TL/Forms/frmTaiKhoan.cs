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

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmTaiKhoan : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        bool xuLyThem = false;
        int id;

        private bool dangDongBo = false;

        BindingSource bindingSource = new BindingSource();
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "TAIKHOAN";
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
        public frmTaiKhoan()
        {
            InitializeComponent();
        }
        public void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            cboMaNhanVien.Enabled = giaTri;
            cboHoVaTen.Enabled = giaTri;
            txtTenDangNhap.Enabled = giaTri;
            txtMatKhau.Enabled = giaTri;
            cboNhomQuyen.Enabled = giaTri;
            chkTrangThai.Enabled = giaTri;

            grpTimKiem.Enabled = !giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        private void LayNhanVienVaoComboBox()
        {
            // Load dữ liệu cho ComboBox Max nhân viên và Họ và tên
            var nhanVien = ApplyScopeNhanVien(context.NhanVien).Select(n => new
            {
                ID = n.ID,
                MaNhanVien = n.MaNhanVien,
                HoVaTen = n.HoVaTen
            }).ToList();

            cboMaNhanVien.DataSource = nhanVien;
            cboMaNhanVien.DisplayMember = "MaNhanVien";
            cboMaNhanVien.ValueMember = "ID";
            cboMaNhanVien.SelectedIndex = -1;

            cboHoVaTen.DataSource = nhanVien;
            cboHoVaTen.DisplayMember = "HoVaTen";
            cboHoVaTen.ValueMember = "ID";
            cboHoVaTen.SelectedIndex = -1;
        }
        private void LayNhomQuyenVaoComboBox()
        {
            // Load dữ liệu cho ComboBox Loại bằng cấp

            cboNhomQuyen.DataSource = context.NhomQuyen.ToList();
            cboNhomQuyen.DisplayMember = "TenNhomQuyen";
            cboNhomQuyen.ValueMember = "ID";
            cboNhomQuyen.SelectedIndex = -1;

            cboLocNhomQuyen.DataSource = context.NhomQuyen.ToList();
            cboLocNhomQuyen.DisplayMember = "TenNhomQuyen";
            cboLocNhomQuyen.ValueMember = "ID";
            cboLocNhomQuyen.SelectedIndex = -1;
        }
        private void frmTaiKhoan_Load(object sender, EventArgs e)
        {
            // Tắt tự động tạo cột cho DataGridView
            dgvHienThi.AutoGenerateColumns = false;

            // Load dữ liệu cho ComboBox
            LayNhanVienVaoComboBox();
            LayNhomQuyenVaoComboBox();

            // Load dữ liệu cho DataGridView
            BatTatChucNang(false);

            List<DanhSachTaiKhoan> tk = new List<DanhSachTaiKhoan>();
            tk = ApplyScopeTaiKhoan(context.TaiKhoan).AsNoTracking().Select(t => new DanhSachTaiKhoan
            {
                ID = t.ID,
                TenDangNhap = t.TenDangNhap,
                MatKhau = t.MatKhau,
                NhanVienID = t.NhanVienID,
                HoVaTen = t.NhanVien.HoVaTen,
                MaNhanVien = t.NhanVien.MaNhanVien,
                NhomQuyenID = t.NhomQuyenID,
                TenNhomQuyen = t.NhomQuyen.TenNhomQuyen,
                TrangThaiTaiKhoan = t.TrangThaiTaiKhoan
            }).ToList();

            bindingSource.DataSource = tk;

            cboMaNhanVien.DataBindings.Clear();
            cboMaNhanVien.DataBindings.Add("SelectedValue", bindingSource, "NhanVienID", false, DataSourceUpdateMode.Never);

            cboHoVaTen.DataBindings.Clear();
            cboHoVaTen.DataBindings.Add("SelectedValue", bindingSource, "NhanVienID", false, DataSourceUpdateMode.Never);

            cboNhomQuyen.DataBindings.Clear();
            cboNhomQuyen.DataBindings.Add("SelectedValue", bindingSource, "NhomQuyenID", false, DataSourceUpdateMode.Never);

            txtMatKhau.DataBindings.Clear();
            txtMatKhau.DataBindings.Add("Text", bindingSource, "MatKhau", false, DataSourceUpdateMode.Never);

            txtTenDangNhap.DataBindings.Clear();
            txtTenDangNhap.DataBindings.Add("Text", bindingSource, "TenDangNhap", false, DataSourceUpdateMode.Never);

            chkTrangThai.DataBindings.Clear();
            chkTrangThai.DataBindings.Add("Checked", bindingSource, "TrangThaiTaiKhoan", false, DataSourceUpdateMode.OnPropertyChanged);

            dgvHienThi.DataSource = bindingSource;

            // Đặt mặc định chọn tìm kiếm theo Mã nhân viên
            radTenDangNhap.Checked = true;

            cboLocNhomQuyen.Text = "";

            // Xóa các lỗi
            errMatKhau.Clear();
            errTenDangNhap.Clear();
            errNhomQuyen.Clear();
            errLocNhomQuyen.Clear();
            errDangHoatDong.Clear();
            errNgungHoatDong.Clear();
            errTimKiem.Clear();

            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "TAIKHOAN");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            cboMaNhanVien.SelectedIndex = -1;
            cboHoVaTen.SelectedIndex = -1;
            cboNhomQuyen.SelectedIndex = -1;
            chkTrangThai.Checked = true;
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["TaiKhoanID"].Value.ToString());

            if (dgvHienThi.CurrentRow.Cells["TenDangNhap"].Value.ToString() == "admin")
            {
                txtTenDangNhap.Enabled = false;
            }
            
        }
        private bool kiemTraTrungTenDangNhap(string tenDangNhap)
        {
            if (!xuLyThem)
            {
                int idHienTai = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["TaiKhoanID"].Value.ToString());
                var taiKhoanHienTai = context.TaiKhoan.Find(idHienTai);
                if (taiKhoanHienTai != null && taiKhoanHienTai.TenDangNhap == tenDangNhap)
                {
                    return false;
                }
            }
            int count = context.TaiKhoan.Count(tk => tk.TenDangNhap == tenDangNhap);
            return count > 0;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            bool kiemTra = true;

            if (string.IsNullOrWhiteSpace(cboNhomQuyen.Text))
            {
                errNhomQuyen.SetError(cboNhomQuyen, "Nhóm quyền không được để trống");
                kiemTra = false;
            }
            else
            {
                errNhomQuyen.Clear();
            }
            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
            {
                errTenDangNhap.SetError(txtTenDangNhap, "Tên đăng nhập không được để trống");
                kiemTra = false;
            }
            else
            {
                errTenDangNhap.Clear();
            }
            if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                errMatKhau.SetError(txtMatKhau, "Mật khẩu không được để trống");
                kiemTra = false;
            }
            else
            {
                errMatKhau.Clear();
            }
            if (txtTenDangNhap.Text.Contains(" "))
            {
                errTenDangNhap.SetError(txtTenDangNhap, "Tên đăng nhập không được có khoảng trắng");
                kiemTra = false;
                return;
            }
            else
            {
                errTenDangNhap.Clear();
            }
            if (kiemTraTrungTenDangNhap(txtTenDangNhap.Text))
            {
                errTenDangNhap.SetError(txtTenDangNhap, "Tên đăng nhập không được trùng");
                kiemTra = false;
            }
            else
            {
                errTenDangNhap.Clear();
            }

            if (kiemTra)
            {
                if (xuLyThem)
                {
                    TaiKhoan tk = new TaiKhoan();
                    tk.NhanVienID = cboMaNhanVien.Text != "" ? Convert.ToInt32(cboMaNhanVien.SelectedValue) : null;
                    tk.NhomQuyenID = Convert.ToInt32(cboNhomQuyen.SelectedValue);
                    tk.TenDangNhap = txtTenDangNhap.Text.Trim();
                    tk.MatKhau = passwordHelper.HashPassword(txtMatKhau.Text);
                    tk.TrangThaiTaiKhoan = chkTrangThai.Checked;
                    context.TaiKhoan.Add(tk);

                    context.SaveChanges();
                    string newInfo = $"NVID: {tk.NhanVienID}, TenDN: {tk.TenDangNhap}, NhomQuyenID: {tk.NhomQuyenID}, TrangThai: {tk.TrangThaiTaiKhoan}";
                    LogActionThongTin("Thêm tài khoản", newInfo);
                }
                else
                {
                    TaiKhoan tk = context.TaiKhoan.Find(id);
                    if (tk != null)
                    {
                        string oldInfo = $"NVID: {tk.NhanVienID}, TenDN: {tk.TenDangNhap}, NhomQuyenID: {tk.NhomQuyenID}, TrangThai: {tk.TrangThaiTaiKhoan}";

                        tk.NhanVienID = Convert.ToInt32(cboMaNhanVien.SelectedValue);
                        tk.NhomQuyenID = Convert.ToInt32(cboNhomQuyen.SelectedValue);
                        tk.TenDangNhap = txtTenDangNhap.Text;
                        if(txtMatKhau.Text !=  tk.MatKhau)     
                        {
                            tk.MatKhau = passwordHelper.HashPassword(txtMatKhau.Text);
                        }
                        tk.TrangThaiTaiKhoan = chkTrangThai.Checked;
                        context.TaiKhoan.Update(tk);

                        context.SaveChanges();
                        string newInfo = $"NVID: {tk.NhanVienID}, TenDN: {tk.TenDangNhap}, NhomQuyenID: {tk.NhomQuyenID}, TrangThai: {tk.TrangThaiTaiKhoan}";
                        LogActionThongTin("Sửa tài khoản", $"Cũ: {oldInfo} => Mới: {newInfo}");
                    }
                    
                }
                frmTaiKhoan_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if(dgvHienThi.CurrentRow.Cells["TenDangNhap"].Value.ToString() == "admin")
                {
                    MessageBox.Show("Không thể xóa tài khoản admin", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản của nhân viên " + cboMaNhanVien.Text + " - " + cboHoVaTen.Text + " không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["TaiKhoanID"].Value.ToString());
                    TaiKhoan tk = context.TaiKhoan.Find(id);
                    if (tk != null)
                    {
                        string oldInfo = $"NVID: {tk.NhanVienID}, TenDN: {tk.TenDangNhap}, NhomQuyenID: {tk.NhomQuyenID}, TrangThai: {tk.TrangThaiTaiKhoan}";
                        context.TaiKhoan.Remove(tk);
                        context.SaveChanges();
                        LogActionCanhBao("Xóa tài khoản", oldInfo);
                    }
                    
                    frmTaiKhoan_Load(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmTaiKhoan_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void cboMaNhanVien_SelectedValueChanged(object sender, EventArgs e)
        {
            if (dangDongBo) return;

            if (cboMaNhanVien.SelectedValue != null)
            {
                dangDongBo = true;
                cboHoVaTen.SelectedValue = cboMaNhanVien.SelectedValue;
                dangDongBo = false;
            }
        }

        private void cboHoVaTen_SelectedValueChanged(object sender, EventArgs e)
        {
            if (dangDongBo) return;

            if (cboHoVaTen.SelectedValue != null)
            {
                dangDongBo = true;
                cboMaNhanVien.SelectedValue = cboHoVaTen.SelectedValue;
                dangDongBo = false;
            }
        }
        private void picTimKiem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboLocNhomQuyen.Text) && string.IsNullOrWhiteSpace(txtTimKiem.Text) && chkDangHoatDong.Checked == false && chkNgungHoatDong.Checked == false)
            {
                errLocNhomQuyen.SetError(cboLocNhomQuyen, "Vui lòng chọn nhóm quyền để tìm kiếm!");
                errDangHoatDong.SetError(chkDangHoatDong, "Vui lòng tình trang để tìm kiếm!");
                errNgungHoatDong.SetError(chkNgungHoatDong, "Vui lòng tình trang để tìm kiếm!");

                if (radTenDangNhap.Checked)
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập tên đăng nhập để tìm kiếm!");
                else if (radMaNhanVien.Checked)
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập mã nhân viên để tìm kiếm!");
                else
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập tên nhân viên để tìm kiếm!");
            }
            else
            {
                int? nhomQuyen = string.IsNullOrWhiteSpace(cboLocNhomQuyen.Text) ? (int?)null : Convert.ToInt32(cboLocNhomQuyen.SelectedValue);

                var query = ApplyScopeTaiKhoan(context.TaiKhoan)
                    .Include(c => c.NhanVien)
                    .Include(c => c.NhomQuyen)
                    .AsNoTracking();

                if (nhomQuyen.HasValue)
                {
                    query = query.Where(cc => cc.NhomQuyenID == nhomQuyen.Value);
                }
                // nếu check cả 2 hoặc không check thì không lọc
                if (chkDangHoatDong.Checked && !chkNgungHoatDong.Checked)
                {
                    query = query.Where(hd => hd.TrangThaiTaiKhoan == true);
                }
                else if (!chkDangHoatDong.Checked && chkNgungHoatDong.Checked)
                {
                    query = query.Where(hd => hd.TrangThaiTaiKhoan == false);
                }
                if (radTenDangNhap.Checked)
                {
                    query = query.Where(t => t.TenDangNhap.Contains(txtTimKiem.Text));
                }
                else if (radMaNhanVien.Checked)
                {
                    query = query.Where(t => t.NhanVien.MaNhanVien.Contains(txtTimKiem.Text));
                }
                else
                {
                    query = query.Where(t => t.NhanVien.HoVaTen.Contains(txtTimKiem.Text));
                }

                var list = query.Select(c => new DanhSachTaiKhoan
                {
                    ID = c.ID,
                    NhanVienID = c.NhanVienID,
                    HoVaTen = c.NhanVien.HoVaTen,
                    MaNhanVien = c.NhanVien.MaNhanVien,
                    NhomQuyenID = c.NhomQuyenID,
                    TenNhomQuyen = c.NhomQuyen.TenNhomQuyen,
                    TenDangNhap = c.TenDangNhap,
                    MatKhau = c.MatKhau,
                    TrangThaiTaiKhoan = c.TrangThaiTaiKhoan
                }).ToList();

                if (list.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy tài khoản phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    bindingSource.DataSource = list;
                }
            }

        }
        private void picHuyTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            cboLocNhomQuyen.SelectedIndex = -1;
            chkDangHoatDong.Checked = false;
            chkNgungHoatDong.Checked = false;
            frmTaiKhoan_Load(sender, e);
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
                DataTable table = excelHelper.ReadExcel(dlg.FileName);

                if (table == null)
                {
                    return;
                }
                var dsTenDangNhap = context.TaiKhoan.Select(x => x.TenDangNhap).ToHashSet();
                var dsNhanVien = context.NhanVien.Select(x => x.ID).ToHashSet();
                var dsNhomQuyen = context.NhomQuyen.Select(x => x.ID).ToHashSet();

                table = importValidator.ValidateTaiKhoan(table, dsTenDangNhap, dsNhanVien, dsNhomQuyen);
                if (table == null)
                    return;

                frmPreviewImport f = new frmPreviewImport(table);
                f.SaveFunction = importService.SaveTaiKhoan;

                if (f.ShowDialog() == DialogResult.OK)
                {
                    frmTaiKhoan_Load(sender, e);
                }
            }
        }

        private void btnTaiTemplate_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Tải template import tài khoản";
            saveFileDialog.Filter = "Excel File|*.xlsx";
            saveFileDialog.FileName = "Template_Import_TaiKhoan.xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add("TaiKhoanTemplate");

                        // Header
                        sheet.Cell(1, 1).Value = "NhanVienID";
                        sheet.Cell(1, 2).Value = "TenDangNhap";
                        sheet.Cell(1, 3).Value = "MatKhau";
                        sheet.Cell(1, 4).Value = "NhomQuyenID";
                        sheet.Cell(1, 5).Value = "TrangThaiTaiKhoan";

                        // Dữ liệu mẫu
                        sheet.Cell(2, 1).Value = "1";
                        sheet.Cell(2, 2).Value = "NV01";
                        sheet.Cell(2, 3).Value = "123";
                        sheet.Cell(2, 4).Value = "1";
                        sheet.Cell(2, 5).Value = "True";

                        sheet.Cell(3, 1).Value = "2";
                        sheet.Cell(3, 2).Value = "NV05";
                        sheet.Cell(3, 3).Value = "123";
                        sheet.Cell(3, 4).Value = "4";
                        sheet.Cell(3, 5).Value = "False";

                        sheet.Columns().AdjustToContents();

                        // Style header
                        sheet.Range(1, 1, 1, 4).Style.Font.Bold = true;
                        sheet.Range(1, 1, 1, 4).Style.Fill.BackgroundColor = XLColor.LightGray;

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
            saveFileDialog.FileName = "TaiKhoan" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[6]
                    {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("MaNhanVien", typeof(string)),
                        new DataColumn("HoVaTen", typeof(string)),
                        new DataColumn("TenDangNhap", typeof(string)),
                        new DataColumn("NhomQuyen", typeof(string)),
                        new DataColumn("TrangThaiTaiKhoan", typeof(bool)),
                    });

                    var taiKhoan = context.TaiKhoan
                        .Include(p => p.NhanVien)
                        .Include(P => P.NhomQuyen)
                        .ToList();
                    if (taiKhoan != null)
                    {
                        foreach (var p in taiKhoan)
                            table.Rows.Add(p.ID, p.NhanVien?.MaNhanVien, p.NhanVien?.HoVaTen, p.TenDangNhap, p.NhomQuyen.TenNhomQuyen, p.TrangThaiTaiKhoan);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "TaiKhoan");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ra tệp tin Excel thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        // Áp dụng scope
        private IQueryable<TaiKhoan> ApplyScopeTaiKhoan(IQueryable<TaiKhoan> query)
        {
            Scope scope = phanQuyenHelper.GetScope(context, "TAIKHOAN");

            NhanVien nvHienTai = null;
            if (NguoiDungHienTai.NhanVienID != null)
            {
                nvHienTai = context.NhanVien
                    .AsNoTracking()
                    .FirstOrDefault(x => x.ID == NguoiDungHienTai.NhanVienID);
            }

            switch (scope)
            {
                case Scope.TATCA:
                    return query;

                case Scope.PHONGBAN:
                    if (nvHienTai?.PhongBanID != null)
                        return query.Where(x => x.NhanVien.PhongBanID == nvHienTai.PhongBanID);

                    return query.Where(x => x.ID == -1); // thay vì false

                case Scope.CANHAN:
                    if (NguoiDungHienTai.NhanVienID != null)
                        return query.Where(x => x.NhanVienID == NguoiDungHienTai.NhanVienID);

                    return query.Where(x => x.ID == -1);

                default:
                    return query.Where(x => x.ID == -1);
            }
        }
        private IQueryable<NhanVien> ApplyScopeNhanVien(IQueryable<NhanVien> query)
        {
            Scope scope = phanQuyenHelper.GetScope(context, "NHANVIEN");

            NhanVien nvHienTai = null;
            if (NguoiDungHienTai.NhanVienID != null)
            {
                nvHienTai = context.NhanVien
                    .AsNoTracking()
                    .FirstOrDefault(x => x.ID == NguoiDungHienTai.NhanVienID);
            }

            switch (scope)
            {
                case Scope.TATCA:
                    return query;

                case Scope.PHONGBAN:
                    if (nvHienTai?.PhongBanID != null)
                        return query.Where(x => x.PhongBanID == nvHienTai.PhongBanID);

                    return query.Where(x => false);

                case Scope.CANHAN:
                    if (NguoiDungHienTai.NhanVienID != null)
                        return query.Where(x => x.ID == NguoiDungHienTai.NhanVienID);

                    return query.Where(x => false);

                default:
                    return query.Where(x => false);
            }
        }

    }
}
