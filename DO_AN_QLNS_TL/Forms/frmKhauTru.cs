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
    public partial class frmKhauTru : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        bool xuLyThem = false;
        int id;

        private bool dangDongBo = false;

        BindingSource bindingSource = new BindingSource();
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "KHAUTRU";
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
        public frmKhauTru()
        {
            InitializeComponent();
        }
        public void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            cboMaNhanVien.Enabled = giaTri;
            cboHoVaTen.Enabled = giaTri;
            cboThang.Enabled = giaTri;
            cboNam.Enabled = giaTri;
            numSoTien.Enabled = giaTri;
            txtLyDo.Enabled = giaTri;

            grpTimKiem.Enabled = !giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        private void LayNhanVienVaoComboBox()
        {
            // Load dữ liệu cho ComboBox Max nhân viên và Họ và tên
            var nhanVien = ApplyScopeNhanVien(context.NhanVien)
                .Select(n => new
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

        private void frmKhauTru_Load(object sender, EventArgs e)
        {
            // Tắt tự động tạo cột cho DataGridView
            dgvHienThi.AutoGenerateColumns = false;

            // Đặt mặc định cho cboNam và cboThang
            var dsNam = Enumerable.Range(DateTime.Now.Year - 4, 5).Reverse().ToList();
            var dsThang = Enumerable.Range(1, 12).ToList();
            cboNam.DataSource = dsNam;
            cboThang.DataSource = dsThang;

            // Đặt mặc định cho cboLocNam và cboLocThang
            var dsLocNam = Enumerable.Range(DateTime.Now.Year - 4, 5).Reverse().ToList();
            var dsLocThang = Enumerable.Range(1, 12).ToList();
            cboLocNam.DataSource = dsLocNam;
            cboLocThang.DataSource = dsLocThang;

            // Load dữ liệu cho ComboBox
            LayNhanVienVaoComboBox();

            // Load dữ liệu cho DataGridView
            BatTatChucNang(false);

            var query = ApplyScopeKhauTru(context.KhauTru);

            var kt = query.Select(t => new DanhSachKhauTru
            {
                ID = t.ID,
                Thang = t.Thang,
                Nam = t.Nam,
                NhanVienID = t.NhanVienID,
                HoVaTen = t.NhanVien.HoVaTen,
                MaNhanVien = t.NhanVien.MaNhanVien,
                SoTien = t.SoTien,
                NgayTao = t.NgayTao,
                LyDo = t.LyDo,
            }).ToList();

            bindingSource.DataSource = kt;

            cboMaNhanVien.DataBindings.Clear();
            cboMaNhanVien.DataBindings.Add("SelectedValue", bindingSource, "NhanVienID", false, DataSourceUpdateMode.Never);

            cboHoVaTen.DataBindings.Clear();
            cboHoVaTen.DataBindings.Add("SelectedValue", bindingSource, "NhanVienID", false, DataSourceUpdateMode.Never);

            cboThang.DataBindings.Clear();
            cboThang.DataBindings.Add("SelectedItem", bindingSource, "Thang", false, DataSourceUpdateMode.Never);

            cboNam.DataBindings.Clear();
            cboNam.DataBindings.Add("SelectedItem", bindingSource, "Nam", false, DataSourceUpdateMode.Never);

            numSoTien.DataBindings.Clear();
            numSoTien.DataBindings.Add("Value", bindingSource, "SoTien", false, DataSourceUpdateMode.Never);

            dtNgayTao.DataBindings.Clear();
            dtNgayTao.DataBindings.Add("Value", bindingSource, "NgayTao", false, DataSourceUpdateMode.Never);

            txtLyDo.DataBindings.Clear();
            txtLyDo.DataBindings.Add("Text", bindingSource, "LyDo", false, DataSourceUpdateMode.Never);

            dgvHienThi.DataSource = bindingSource;

            // Đặt mặc định chọn tìm kiếm theo Mã nhân viên
            radMaNhanVien.Checked = true;

            // Xóa các lỗi
            errMaNhanVien.Clear();
            errHoVaTen.Clear();
            errNam.Clear();
            errThang.Clear();
            errSoTien.Clear();
            errNgayTao.Clear();
            errLyDo.Clear();

            errLocNam.Clear();
            errLocThang.Clear();
            errLocSoTien.Clear();
            errLocNgayTao.Clear();
            errTimKiem.Clear();

            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "KHAUTRU");
        }
        private IQueryable<KhauTru> ApplyScopeKhauTru(IQueryable<KhauTru> query)
        {
            Scope scope = phanQuyenHelper.GetScope(context, "KHAUTRU");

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

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            cboMaNhanVien.SelectedIndex = -1;
            cboHoVaTen.SelectedIndex = -1;
            cboThang.SelectedIndex = -1;
            cboNam.SelectedIndex = -1;
            dtNgayTao.Value = DateTime.Now;
            numLocSoTien.Value = 0;
            txtLyDo.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["KhauTruID"].Value.ToString());
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            bool kiemTra = true;
            if (string.IsNullOrWhiteSpace(cboMaNhanVien.Text))
            {
                errMaNhanVien.SetError(cboMaNhanVien, "Mã nhân viên không được để trống!");
                kiemTra = false;
            }
            else
            {
                errMaNhanVien.Clear();
            }

            if (string.IsNullOrWhiteSpace(cboHoVaTen.Text))
            {
                errHoVaTen.SetError(cboHoVaTen, "Họ và tên không được để trống!");
                kiemTra = false;
            }
            else
            {
                errHoVaTen.Clear();
            }
            if (string.IsNullOrWhiteSpace(cboNam.Text))
            {
                errNam.SetError(cboNam, "Năm không được để trống");
                kiemTra = false;
            }
            else
            {
                errNam.Clear();
            }
            if (string.IsNullOrWhiteSpace(cboThang.Text))
            {
                errThang.SetError(cboThang, "Tháng không được để trống");
                kiemTra = false;
            }
            else
            {
                errThang.Clear();
            }
            if (string.IsNullOrWhiteSpace(dtNgayTao.Text))
            {
                errNgayTao.SetError(dtNgayTao, "Ngày tạo không được để trống");
                kiemTra = false;
            }
            else
            {
                errNgayTao.Clear();
            }
            if (string.IsNullOrWhiteSpace(txtLyDo.Text))
            {
                errLyDo.SetError(txtLyDo, "Lý do không được để trống");
                kiemTra = false;
            }
            else
            {
                errLyDo.Clear();
            }
            if (numSoTien.Value == 0)
            {
                errSoTien.SetError(numSoTien, "Số tiền không thể bằng 0");
                kiemTra = false;
            }
            else
            {
                errSoTien.Clear();
            }

            if (kiemTra)
            {
                if (xuLyThem)
                {
                    KhauTru kt = new KhauTru();
                    kt.NhanVienID = Convert.ToInt32(cboMaNhanVien.SelectedValue);
                    kt.Nam = Convert.ToInt32(cboNam.SelectedValue);
                    kt.Thang = Convert.ToInt32(cboThang.SelectedValue);
                    kt.SoTien = Convert.ToInt32(numSoTien.Value);
                    kt.NgayTao = dtNgayTao.Value;
                    kt.LyDo = txtLyDo.Text;
                    context.KhauTru.Add(kt);

                    context.SaveChanges();
                    LogActionThongTin("Thêm khấu trừ", $"Nhân viên {cboMaNhanVien.Text} - {cboHoVaTen.Text}, Tháng {cboThang.Text}, Năm {cboNam.Text}, Số tiền {numSoTien.Value}, Lý do: {txtLyDo.Text}");

                }
                else
                {
                    KhauTru kt = context.KhauTru.Find(id);
                    if (kt != null)
                    {
                        var oldNhanVien = context.NhanVien.FirstOrDefault(n => n.ID == kt.NhanVienID);
                        string oldInfo = $"Nhân viên {oldNhanVien?.MaNhanVien} - {oldNhanVien?.HoVaTen}, Tháng {kt.Thang}, Năm {kt.Nam}, Số tiền {kt.SoTien}, Lý do: {kt.LyDo}";

                        kt.NhanVienID = Convert.ToInt32(cboMaNhanVien.SelectedValue);
                        kt.Nam = Convert.ToInt32(cboNam.SelectedValue);
                        kt.Thang = Convert.ToInt32(cboThang.SelectedValue);
                        kt.SoTien = Convert.ToInt32(numSoTien.Value);
                        kt.NgayTao = dtNgayTao.Value;
                        kt.LyDo = txtLyDo.Text;
                        context.KhauTru.Update(kt);

                        LogActionThongTin("Sửa khấu trừ", $"Cũ: {oldInfo} → Mới: Nhân viên {cboMaNhanVien.Text} - {cboHoVaTen.Text}, Tháng {cboThang.Text}, Năm {cboNam.Text}, Số tiền {numSoTien.Value}, Lý do: {txtLyDo.Text}");

                    }
                    context.SaveChanges();
                }
                frmKhauTru_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa khấu trừ của nhân viên " + cboMaNhanVien.Text + " - " + cboHoVaTen.Text + " không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["KhauTruID"].Value.ToString());
                    KhauTru kt = context.KhauTru.Find(id);
                    if (kt != null)
                    {
                        context.KhauTru.Remove(kt);
                    }
                    context.SaveChanges();
                    LogActionCanhBao("Xóa khấu trừ", $"Nhân viên {cboMaNhanVien.Text} - {cboHoVaTen.Text}, Tháng {kt.Thang}, Năm {kt.Nam}, Số tiền {kt.SoTien}, Lý do: {kt.LyDo}");

                    frmKhauTru_Load(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmKhauTru_Load(sender, e);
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
            if (string.IsNullOrWhiteSpace(cboLocNam.Text) && string.IsNullOrWhiteSpace(cboLocThang.Text) && !dtNgayTao.Checked && numLocSoTien.Value == 0 && string.IsNullOrWhiteSpace(txtTimKiem.Text) && !radNgayTaoXaNhat.Checked && !radNgayTaoGanNhat.Checked && !radSoTienLonNhat.Checked && !radSoTienNhoNhat.Checked)
            {
                errLocNam.SetError(cboLocNam, "Vui lòng chọn năm để tìm kiếm!");
                errLocThang.SetError(cboLocThang, "Vui lòng chọn tháng để tìm kiếm!");
                errLocNgayTao.SetError(dtLocNgayTao, "Vui nhập ngày tạo để tìm kiếm!");
                errLocSoTien.SetError(numLocSoTien, "Vui nhập số tiền để tìm kiếm!");

                if (radMaNhanVien.Checked)
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập mã nhân viên để tìm kiếm!");
                else if (radTenNhanVien.Checked)
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập tên nhân viên để tìm kiếm!");
                else
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập lý do để tìm kiếm!");
            }
            else
            {
                int? nam = string.IsNullOrWhiteSpace(cboLocNam.Text) ? (int?)null : Convert.ToInt32(cboLocNam.SelectedValue);
                int? thang = string.IsNullOrWhiteSpace(cboLocThang.Text) ? (int?)null : Convert.ToInt32(cboLocThang.SelectedValue);
                DateTime? ngayTao = dtLocNgayTao.Checked ? dtLocNgayTao.Value : (DateTime?)null;
                int? soTien = Convert.ToInt32(numLocSoTien.Value) != 0 ? Convert.ToInt32(numLocSoTien.Value) : 0;

                var query = ApplyScopeKhauTru(
                    context.KhauTru
                        .Include(c => c.NhanVien)
                        .AsNoTracking()
                );

                if (nam.HasValue)
                {
                    query = query.Where(cc => cc.Nam == nam.Value);
                }
                if (thang.HasValue)
                {
                    query = query.Where(cc => cc.Thang == thang.Value);
                }
                if (ngayTao.HasValue)
                {
                    query = query.Where(cc => cc.NgayTao.Date == ngayTao.Value.Date);
                }
                if (soTien.HasValue)
                {
                    query = query.Where(cc => cc.SoTien == soTien.Value);
                }
                if (radSoTienLonNhat.Checked)
                {
                    var maxLuong = query.Max(hd => hd.SoTien);
                    query = query.Where(hd => hd.SoTien == maxLuong);
                }
                if (radSoTienNhoNhat.Checked)
                {
                    var mimLuong = query.Min(hd => hd.SoTien);
                    query = query.Where(hd => hd.SoTien == mimLuong);
                }
                if (radNgayTaoXaNhat.Checked)
                {
                    var maxNgay = query.Max(hd => hd.NgayTao);
                    query = query.Where(hd => hd.NgayTao == maxNgay);
                }
                if (radNgayTaoGanNhat.Checked)
                {
                    var minNgay = query.Min(hd => hd.NgayTao);
                    query = query.Where(hd => hd.NgayTao == minNgay);
                }
                if (radMaNhanVien.Checked)
                {
                    query = query.Where(t => t.NhanVien.MaNhanVien.Contains(txtTimKiem.Text));
                }
                else if (radTenNhanVien.Checked)
                {
                    query = query.Where(t => t.NhanVien.HoVaTen.Contains(txtTimKiem.Text));
                }
                else
                {
                    query = query.Where(t => t.LyDo.Contains(txtTimKiem.Text));
                }

                var list = query.Select(t => new DanhSachKhauTru
                {
                    ID = t.ID,
                    Thang = t.Thang,
                    Nam = t.Nam,
                    NhanVienID = t.NhanVienID,
                    HoVaTen = t.NhanVien.HoVaTen,
                    MaNhanVien = t.NhanVien.MaNhanVien,
                    SoTien = t.SoTien,
                    NgayTao = t.NgayTao,
                    LyDo = t.LyDo,
                }).ToList();

                if (list.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy khấu trừ phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            cboNam.Text = "";
            cboThang.Text = "";
            dtNgayTao.Checked = false;
            numLocSoTien.Value = 0;
            radSoTienLonNhat.Checked = false;
            radSoTienNhoNhat.Checked = false;
            radNgayTaoXaNhat.Checked = false;
            radNgayTaoGanNhat.Checked = false;

            frmKhauTru_Load(sender, e);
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

        private void dtLocNgayTao_CheckedChanged(object sender, EventArgs e)
        {
            if (dtLocNgayTao.Checked)
            {
                radNgayTaoGanNhat.Checked = false;
                radNgayTaoXaNhat.Checked = false;
            }
        }

        private void radNgayTaoGanNhat_CheckedChanged(object sender, EventArgs e)
        {
            if (radNgayTaoGanNhat.Checked)
            {
                dtLocNgayTao.Checked = false;
            }
        }

        private void radNgayTaoXaNhat_CheckedChanged(object sender, EventArgs e)
        {
            if (radNgayTaoXaNhat.Checked)
            {
                dtLocNgayTao.Checked = false;
            }
        }

        private void numLocSoTien_ValueChanged(object sender, EventArgs e)
        {
            if (numLocSoTien.Value != 0)
            {
                radSoTienLonNhat.Checked = false;
                radSoTienNhoNhat.Checked = false;
            }
        }

        private void radSoTienNhoNhat_CheckedChanged(object sender, EventArgs e)
        {
            if (radSoTienNhoNhat.Checked)
            {
                numLocSoTien.Value = 0;
            }
        }

        private void radSoTienLonNhat_CheckedChanged(object sender, EventArgs e)
        {
            if (radSoTienLonNhat.Checked)
            {
                numLocSoTien.Value = 0;
            }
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
                DataTable table = excelHelper.ReadExcel(dlg.FileName);

                if (table == null)
                {
                    return;
                }

                var dsNhanVien = context.NhanVien.Select(x => x.ID).ToHashSet();

                table = importValidator.ValidateKhauTru(table, dsNhanVien);
                if (table == null)
                    return;

                frmPreviewImport f = new frmPreviewImport(table);
                f.SaveFunction = importService.SaveKhauTru;

                if (f.ShowDialog() == DialogResult.OK)
                {
                    LogActionThongTin("Nhập Excel khấu trừ", $"File: {dlg.FileName}, Số bản ghi: {table.Rows.Count}");
                    frmKhauTru_Load(sender, e);

                }
            }
        }

        private void btnTaiTemplate_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Tải template import khấu trừ";
            saveFileDialog.Filter = "Excel File|*.xlsx";
            saveFileDialog.FileName = "Template_Import_KhauTru.xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add("KhauTruTemplate");

                        // Header
                        sheet.Cell(1, 1).Value = "NhanVienID";
                        sheet.Cell(1, 2).Value = "Thang";
                        sheet.Cell(1, 3).Value = "Nam";
                        sheet.Cell(1, 4).Value = "SoTien";
                        sheet.Cell(1, 5).Value = "LyDo";

                        // Dữ liệu mẫu
                        sheet.Cell(2, 1).Value = "1";
                        sheet.Cell(2, 2).Value = "1";
                        sheet.Cell(2, 3).Value = "2026";
                        sheet.Cell(2, 4).Value = "1000000";
                        sheet.Cell(2, 5).Value = "Đi trễ";

                        sheet.Cell(3, 1).Value = "2";
                        sheet.Cell(3, 2).Value = "2";
                        sheet.Cell(3, 3).Value = "2025";
                        sheet.Cell(3, 4).Value = "500000";
                        sheet.Cell(3, 5).Value = "Đi trễ";

                        sheet.Columns().AdjustToContents();

                        // Style header
                        sheet.Range(1, 1, 1, 5).Style.Font.Bold = true;
                        sheet.Range(1, 1, 1, 5).Style.Fill.BackgroundColor = XLColor.LightGray;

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
            saveFileDialog.FileName = "KhauTru" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[8]
                    {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("MaNhanVien", typeof(string)),
                        new DataColumn("HoVaTen", typeof(string)),
                        new DataColumn("Thang", typeof(int)),
                        new DataColumn("Nam", typeof(int)),
                        new DataColumn("NgayTao", typeof(DateTime)),
                        new DataColumn("SoTien", typeof(int)),
                        new DataColumn("LyDo", typeof(string)),
                    });

                    var khauTru = ApplyScopeKhauTru(context.KhauTru
                        .Include(p => p.NhanVien))
                        .ToList();

                    if (khauTru != null)
                    {
                        foreach (var p in khauTru)
                            table.Rows.Add(p.ID, p.NhanVien.MaNhanVien, p.NhanVien.HoVaTen, p.Thang, p.Nam, p.NgayTao, p.SoTien, p.LyDo);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "KhauTru");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ra tệp tin Excel thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LogActionThongTin("Xuất Excel khấu trừ", $"File: {saveFileDialog.FileName}, Số bản ghi: {table.Rows.Count}");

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
