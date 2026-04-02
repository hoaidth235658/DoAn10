using ClosedXML.Excel;
using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using DocumentFormat.OpenXml.Packaging;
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
    public partial class frmThongTinNghi : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        bool xuLyThem = false;
        int id;
        bool dangDongBo = false;
        BindingSource bindingSource = new BindingSource();

        public frmThongTinNghi()
        {
            InitializeComponent();
        }
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "THONGTINNGHI";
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

                case Keys.W:
                    btnXuatWord.PerformClick();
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
            cboMaNhanVien.Enabled = giaTri;
            cboHoVaTen.Enabled = giaTri;
            cboLoaiNghi.Enabled = giaTri;
            dtNgayBatDau.Enabled = giaTri;
            dtNgayKetThuc.Enabled = giaTri;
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

        private void LayLoaiNghiVaoComboBox()
        {
            // Load dữ liệu cho ComboBox loại nghỉ
            var list = Enum.GetValues(typeof(LoaiNghi))
               .Cast<LoaiNghi>()
               .Select(x => new
               {
                   Value = (int)x,
                   Text = enumHelper.GetEnumDescription(x)
               })
               .ToList();
            cboLoaiNghi.DataSource = list;
            cboLoaiNghi.DisplayMember = "Text";
            cboLoaiNghi.ValueMember = "Value";

            var listLoc = Enum.GetValues(typeof(LoaiNghi))
               .Cast<LoaiNghi>()
               .Select(x => new
               {
                   Value = (int)x,
                   Text = enumHelper.GetEnumDescription(x)
               })
               .ToList();

            cboLocLoaiNghi.DataSource = listLoc;
            cboLocLoaiNghi.DisplayMember = "Text";
            cboLocLoaiNghi.ValueMember = "Value";
        }
        private void LayTrangThaiVaoComboBox()
        {
            // Load dữ liệu cho ComboBox Trạng Thái
            var list = Enum.GetValues(typeof(TrangThaiDuyetNghi))
               .Cast<TrangThaiDuyetNghi>()
               .Select(x => new
               {
                   Value = (int)x,
                   Text = enumHelper.GetEnumDescription(x)
               })
               .ToList();
            cboTrangThai.DataSource = list;
            cboTrangThai.DisplayMember = "Text";
            cboTrangThai.ValueMember = "Value";

            var listLoc = Enum.GetValues(typeof(TrangThaiDuyetNghi))
               .Cast<TrangThaiDuyetNghi>()
               .Select(x => new
               {
                   Value = (int)x,
                   Text = enumHelper.GetEnumDescription(x)
               })
               .ToList();

            cboLocTrangThai.DataSource = listLoc;
            cboLocTrangThai.DisplayMember = "Text";
            cboLocTrangThai.ValueMember = "Value";
        }

        private void frmThongTinNghi_Load(object sender, EventArgs e)
        {
            dgvHienThi.AutoGenerateColumns = false;
            LayNhanVienVaoComboBox();
            LayLoaiNghiVaoComboBox();
            LayTrangThaiVaoComboBox();
            BatTatChucNang(false);

            var query = ApplyScopeThongTinNghi(
                context.ThongTinNghi
                    .Include(t => t.NhanVien)
                    .AsNoTracking()
            );

            var dsNghi = query.Select(t => new DanhSachThongTinNghi
            {
                ID = t.ID,
                NhanVienID = t.NhanVienID,
                MaNhanVien = t.NhanVien.MaNhanVien,
                HoVaTen = t.NhanVien.HoVaTen,
                NgayBatDau = t.NgayBatDau,
                NgayKetThuc = t.NgayKetThuc,
                TrangThai = (int)t.TrangThai,
                TrangThaiText = enumHelper.GetEnumDescription(t.TrangThai),
                LoaiNghi = (int)t.LoaiNghi,
                LoaiDonNghiText = enumHelper.GetEnumDescription(t.LoaiNghi),
                NgayCapNhat = t.NgayCapNhat,
                NgayTao = t.NgayTao,
                LyDo = t.LyDo,
            }).ToList();

            bindingSource.DataSource = dsNghi;

            cboMaNhanVien.DataBindings.Clear();
            cboMaNhanVien.DataBindings.Add("SelectedValue", bindingSource, "NhanVienID", false, DataSourceUpdateMode.Never);

            cboHoVaTen.DataBindings.Clear();
            cboHoVaTen.DataBindings.Add("SelectedValue", bindingSource, "NhanVienID", false, DataSourceUpdateMode.Never);

            cboLoaiNghi.DataBindings.Clear();
            cboLoaiNghi.DataBindings.Add("SelectedValue", bindingSource, "LoaiNghi", false, DataSourceUpdateMode.Never);

            dtNgayBatDau.DataBindings.Clear();
            dtNgayBatDau.DataBindings.Add("Value", bindingSource, "NgayBatDau", true, DataSourceUpdateMode.OnPropertyChanged);

            dtNgayKetThuc.DataBindings.Clear();
            dtNgayKetThuc.DataBindings.Add("Value", bindingSource, "NgayKetThuc", true, DataSourceUpdateMode.OnPropertyChanged);

            dtNgayTao.DataBindings.Clear();
            dtNgayTao.DataBindings.Add("Value", bindingSource, "NgayTao", true, DataSourceUpdateMode.OnPropertyChanged);

            dtNgayCapNhat.DataBindings.Clear();
            dtNgayCapNhat.DataBindings.Add("Value", bindingSource, "NgayCapNhat", true, DataSourceUpdateMode.OnPropertyChanged);

            txtLyDo.DataBindings.Clear();
            txtLyDo.DataBindings.Add("Text", bindingSource, "LyDo", false, DataSourceUpdateMode.OnPropertyChanged);

            dgvHienThi.DataSource = bindingSource;
            // Đặt mặc định chọn tìm kiếm theo Mã nhân viên
            radMaNhanVien.Checked = true;

            cboHoVaTen.Text = "";

            // Xóa các lỗi
            errMaNhanVien.Clear();
            errHoVaTen.Clear();
            errLoaiNghi.Clear();
            errNgayBatDau.Clear();
            errNgayKetThuc.Clear();

            errLocLoaiNghi.Clear();
            errLocTrangThai.Clear();
            errLocNgayBatDau.Clear();
            errLocNgayKetThuc.Clear();
            errLocNgayTao.Clear();
            errLyDo.Clear();
            errLocNgayCapNhat.Clear();
            errTimKiem.Clear();

            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "THONGTINNGHI");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            bindingSource.SuspendBinding();

            cboMaNhanVien.SelectedIndex = -1;
            cboHoVaTen.SelectedIndex = -1;
            cboTrangThai.SelectedIndex = -1;
            cboLoaiNghi.SelectedIndex = -1;
            cboTrangThai.SelectedIndex = 0;
            dtNgayBatDau.Value = DateTime.Now;
            dtNgayKetThuc.Value = DateTime.Now;
            txtLyDo.Text = "";
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["ThongTinNghiID"].Value);

            var tt = context.ThongTinNghi.Find(id);

            if (tt.TrangThai == TrangThaiDuyetNghi.DaDuyet)
            {
                MessageBox.Show("Bạn không thể sửa đơn xin nghỉ đã được duyệt", "Sửa đơn xin nghỉ", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                return;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Lấy dữ liệu cần thiết
            int nhanVienId = Convert.ToInt32(cboMaNhanVien.SelectedValue);
            LoaiNghi loaiNghi = (LoaiNghi)cboLoaiNghi.SelectedValue;
            DateTime ngayBatDau = dtNgayBatDau.Value.Date;
            DateTime ngayKetThuc = dtNgayKetThuc.Value.Date;

            // Tính số ngày nghỉ của đơn hiện tại
            int soNgayNghiMoi = (ngayKetThuc - ngayBatDau).Days + 1;

            // Check nếu là nghỉ phép
            if (loaiNghi == LoaiNghi.NghiPhep)
            {
                int nam = ngayBatDau.Year;

                var query = context.ThongTinNghi
                    .Where(t => t.NhanVienID == nhanVienId
                                && t.LoaiNghi == LoaiNghi.NghiPhep
                                && t.NgayBatDau.Year == nam
                                && t.TrangThai == TrangThaiDuyetNghi.DaDuyet);

                // Nếu đang sửa thì loại trừ chính nó
                if (!xuLyThem)
                {
                    query = query.Where(t => t.ID != id);
                }

                int tongNgayDaNghi = query
                    .ToList() // lấy về để tính ngày
                    .Sum(t => (t.NgayKetThuc - t.NgayBatDau).Days + 1);

                if (tongNgayDaNghi + soNgayNghiMoi > 12)
                {
                    MessageBox.Show(
                        $"Nhân viên đã nghỉ {tongNgayDaNghi} ngày phép trong năm {nam}.\n" +
                        $"Chỉ còn {12 - tongNgayDaNghi} ngày!\n" +
                        $"Không thể thêm đơn này ({soNgayNghiMoi} ngày).",
                        "Quá số ngày nghỉ phép",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }
            }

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
            if (string.IsNullOrWhiteSpace(cboLoaiNghi.Text))
            {
                errLoaiNghi.SetError(cboLoaiNghi, "Loại nghỉ không được để trống");
                kiemTra = false;
            }
            else
            {
                errLoaiNghi.Clear();
            }

            if (string.IsNullOrWhiteSpace(dtNgayBatDau.Text))
            {
                errNgayBatDau.SetError(dtNgayBatDau, "Ngày bắt đầu nghỉ không được để trống");
                kiemTra = false;
            }
            else
            {
                errNgayBatDau.Clear();
            }
            if (string.IsNullOrWhiteSpace(dtNgayKetThuc.Text))
            {
                errNgayKetThuc.SetError(dtNgayKetThuc, "Ngày kết thúc nghỉ không được để trống");
                kiemTra = false;
            }
            else
            {
                errNgayKetThuc.Clear();
            }
            if (dtNgayKetThuc.Value < dtNgayBatDau.Value)
            {
                errNgayKetThuc.SetError(dtNgayKetThuc, "Ngày kết thúc nghỉ không được nhỏ hơn ngày bắt đầu nghỉ");
                kiemTra = false;
            }
            else
            {
                errNgayKetThuc.Clear();
            }
            if (string.IsNullOrWhiteSpace(txtLyDo.Text))
            {
                errLyDo.SetError(txtLyDo, "lý do nghỉ không được để trống");
                kiemTra = false;
            }
            else
            {
                errLyDo.Clear();
            }
            if (kiemTra)
            {
                if (xuLyThem)
                {
                    var tt = new ThongTinNghi
                    {
                        NhanVienID = Convert.ToInt32(cboMaNhanVien.SelectedValue),
                        LoaiNghi = (LoaiNghi)cboLoaiNghi.SelectedValue,
                        NgayBatDau = dtNgayBatDau.Value.Date,
                        NgayKetThuc = dtNgayKetThuc.Value.Date,
                        LyDo = txtLyDo.Text,
                        TrangThai = TrangThaiDuyetNghi.ChoDuyet,
                        NgayTao = DateTime.Now,
                        NgayCapNhat = DateTime.Now
                    };
                    context.ThongTinNghi.Add(tt);
                }
                else
                {
                    var tt = context.ThongTinNghi.Find(id);
                    if (tt != null)
                    {
                        tt.NhanVienID = Convert.ToInt32(cboMaNhanVien.SelectedValue);
                        tt.LoaiNghi = (LoaiNghi)cboLoaiNghi.SelectedValue;
                        tt.NgayBatDau = dtNgayBatDau.Value.Date;
                        tt.NgayKetThuc = dtNgayKetThuc.Value.Date;
                        tt.LyDo = txtLyDo.Text;
                        tt.TrangThai = TrangThaiDuyetNghi.ChoDuyet;
                        tt.NgayTao = DateTime.Now;
                        tt.NgayCapNhat = DateTime.Now;
                        context.ThongTinNghi.Update(tt);
                    }
                }
                context.SaveChanges();
                frmThongTinNghi_Load(sender, e);
            }

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["ThongTinNghiID"].Value);
            var tt = context.ThongTinNghi.Find(id);

            if (tt.TrangThai == TrangThaiDuyetNghi.DaDuyet)
            {
                MessageBox.Show("Bạn không thể xóa đơn xin nghỉ đã được duyệt?", "Xóa đơn xin nghỉ", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa bản ghi này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (tt != null)
                {
                    context.ThongTinNghi.Remove(tt);
                    context.SaveChanges();
                    frmThongTinNghi_Load(sender, e);
                }
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmThongTinNghi_Load(sender, e);
        }
        private IQueryable<ThongTinNghi> ApplyScopeThongTinNghi(IQueryable<ThongTinNghi> query)
        {
            Scope scope = phanQuyenHelper.GetScope(context, "THONGTINNGHI");
            NhanVien nvHienTai = null;
            if (NguoiDungHienTai.NhanVienID != null)
            {
                nvHienTai = context.NhanVien.AsNoTracking().FirstOrDefault(x => x.ID == NguoiDungHienTai.NhanVienID);
            }
            switch (scope)
            {
                case Scope.TATCA:
                    return query;
                case Scope.PHONGBAN:
                    if (nvHienTai?.PhongBanID != null)
                        return query.Where(x => x.NhanVien.PhongBanID == nvHienTai.PhongBanID);
                    return query.Where(x => x.ID == -1);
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
                nvHienTai = context.NhanVien.AsNoTracking().FirstOrDefault(x => x.ID == NguoiDungHienTai.NhanVienID);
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
            if (string.IsNullOrWhiteSpace(cboLocLoaiNghi.Text)
                && string.IsNullOrWhiteSpace(cboLocTrangThai.Text)
                && !dtLocNgayBatDau.Checked
                && !dtLocNgayTao.Checked
                && !dtNgayTao.Checked
                && !dtNgayCapNhat.Checked
                && string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                errLoaiNghi.SetError(cboLocLoaiNghi, "Vui lòng chọn loại nghỉ!");
                errLocTrangThai.SetError(cboLocTrangThai, "Vui lòng chọn trạng thái!");
                errLocNgayBatDau.SetError(dtLocNgayBatDau, "Vui lòng chọn ngày bắt đầu!");
                errLocNgayKetThuc.SetError(dtLocNgayTao, "Vui lòng chọn ngày kết thúc!");
                errLocNgayTao.SetError(dtNgayTao, "Vui lòng chọn ngày tạo!");
                errLocNgayCapNhat.SetError(dtNgayCapNhat, "Vui lòng chọn ngày cập nhật!");

                if (radMaNhanVien.Checked)
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập mã nhân viên!");
                else
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập tên nhân viên!");
            }
            else
            {
                int? loaiNghi = string.IsNullOrWhiteSpace(cboLocLoaiNghi.Text) ? (int?)null : Convert.ToInt32(cboLocLoaiNghi.SelectedValue);

                int? trangThai = string.IsNullOrWhiteSpace(cboLocTrangThai.Text) ? (int?)null : Convert.ToInt32(cboLocTrangThai.SelectedValue);

                DateTime? ngayBatDau = dtLocNgayBatDau.Checked ? dtLocNgayBatDau.Value.Date : (DateTime?)null;
                DateTime? ngayKetThuc = dtLocNgayKetThuc.Checked ? dtLocNgayKetThuc.Value.Date : (DateTime?)null;
                DateTime? ngayTao = dtLocNgayTao.Checked ? dtLocNgayTao.Value.Date : (DateTime?)null;
                DateTime? ngayCapNhat = dtLocNgayCapNhat.Checked ? dtLocNgayCapNhat.Value.Date : (DateTime?)null;

                var query = ApplyScopeThongTinNghi(
                    context.ThongTinNghi
                        .Include(t => t.NhanVien)
                        .AsNoTracking()
                );

                // Lọc loại nghỉ
                if (loaiNghi.HasValue)
                {
                    query = query.Where(t => (int)t.LoaiNghi == loaiNghi.Value);
                }

                // Lọc trạng thái
                if (trangThai.HasValue)
                {
                    query = query.Where(t => (int)t.TrangThai == trangThai.Value);
                }

                // Lọc ngày
                if (ngayBatDau.HasValue)
                {
                    query = query.Where(t => t.NgayBatDau.Date == ngayBatDau.Value);
                }

                if (ngayKetThuc.HasValue)
                {
                    query = query.Where(t => t.NgayKetThuc.Date == ngayKetThuc.Value);
                }

                if (ngayTao.HasValue)
                {
                    query = query.Where(t => t.NgayTao.Date == ngayTao.Value);
                }

                if (ngayCapNhat.HasValue)
                {
                    query = query.Where(t => t.NgayCapNhat.Date == ngayCapNhat.Value);
                }

                // Tìm kiếm theo nhân viên
                if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                {
                    if (radMaNhanVien.Checked)
                    {
                        query = query.Where(t => t.NhanVien.MaNhanVien.Contains(txtTimKiem.Text));
                    }
                    else
                    {
                        query = query.Where(t => t.NhanVien.HoVaTen.Contains(txtTimKiem.Text));
                    }
                }

                var list = query.Select(t => new
                {
                    t.ID,
                    t.NhanVienID,
                    HoVaTen = t.NhanVien.HoVaTen,
                    MaNhanVien = t.NhanVien.MaNhanVien,
                    t.LoaiNghi,
                    LoaiDonNghiText = enumHelper.GetEnumDescription(t.LoaiNghi),
                    t.NgayBatDau,
                    t.NgayKetThuc,
                    t.LyDo,
                    t.TrangThai,
                    TrangThaiText = enumHelper.GetEnumDescription(t.TrangThai),
                    t.NgayTao,
                    t.NgayCapNhat
                }).ToList();

                if (list.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy dữ liệu nghỉ phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            cboLocLoaiNghi.SelectedIndex = -1;
            cboLocTrangThai.SelectedIndex = -1;
            dtLocNgayBatDau.Checked = false;
            dtLocNgayTao.Checked = false;
            dtLocNgayKetThuc.Checked = false;
            dtLocNgayCapNhat.Checked = false;
            frmThongTinNghi_Load(sender, e);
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

                table = importValidator.ValidateThongTinNghi(table, dsNhanVien);
                if (table == null)
                    return;

                frmPreviewImport f = new frmPreviewImport(table);
                f.SaveFunction = importService.SaveThongTinNghi;

                if (f.ShowDialog() == DialogResult.OK)
                {
                    frmThongTinNghi_Load(sender, e);

                }
            }
        }

        private void btnTaiTemplate_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Tải template import thông tin nghỉ";
            saveFileDialog.Filter = "Excel File|*.xlsx";
            saveFileDialog.FileName = "Template_Import_ThongTinNghi.xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add("ThongTinNghiTemplate");

                        // Header
                        sheet.Cell(1, 1).Value = "NhanVienID";
                        sheet.Cell(1, 2).Value = "LoaiNghi";
                        sheet.Cell(1, 3).Value = "NgayBatDau";
                        sheet.Cell(1, 4).Value = "NgayKetThuc";
                        sheet.Cell(1, 5).Value = "LyDo";

                        // Dữ liệu mẫu
                        sheet.Cell(2, 1).Value = "3";
                        sheet.Cell(2, 2).Value = "NghiPhep";
                        sheet.Cell(2, 3).Value = "01/04/2026";
                        sheet.Cell(2, 4).Value = "03/04/2026";
                        sheet.Cell(2, 5).Value = "Du lịch";

                        sheet.Cell(3, 1).Value = "1";
                        sheet.Cell(3, 2).Value = "NghiOm";
                        sheet.Cell(3, 3).Value = "10/04/2026";
                        sheet.Cell(3, 4).Value = "12/04/2026";
                        sheet.Cell(3, 5).Value = "Bệnh";

                        // Auto fit
                        sheet.Columns().AdjustToContents();

                        // Format ngày
                        sheet.Column("C").Style.DateFormat.Format = "dd/MM/yyyy";
                        sheet.Column("D").Style.DateFormat.Format = "dd/MM/yyyy";

                        // Style header
                        var header = sheet.Range(1, 1, 1, 5);
                        header.Style.Font.Bold = true;
                        header.Style.Fill.BackgroundColor = XLColor.LightGray;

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
            saveFileDialog.Title = "Xuất dữ liệu nghỉ ra Excel";
            saveFileDialog.Filter = "Tệp tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "ThongTinNghi_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[10]
                    {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("MaNhanVien", typeof(string)),
                        new DataColumn("HoVaTen", typeof(string)),
                        new DataColumn("LoaiNghi", typeof(string)),
                        new DataColumn("NgayBatDau", typeof(DateTime)),
                        new DataColumn("NgayKetThuc", typeof(DateTime)),
                        new DataColumn("SoNgayNghi", typeof(int)),
                        new DataColumn("LyDo", typeof(string)),
                        new DataColumn("TrangThai", typeof(string)),
                        new DataColumn("NgayTao", typeof(DateTime))
                    });

                    var list = ApplyScopeThongTinNghi(context.ThongTinNghi.Include(t => t.NhanVien)).ToList();

                    if (list != null && list.Count > 0)
                    {
                        foreach (var t in list)
                        {
                            int soNgay = (t.NgayKetThuc - t.NgayBatDau).Days + 1;

                            table.Rows.Add(t.ID, t.NhanVien.MaNhanVien, t.NhanVien.HoVaTen, t.LoaiNghi.ToString(), t.NgayBatDau, t.NgayKetThuc, soNgay, t.LyDo, t.TrangThai.ToString(), t.NgayTao);
                        }
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "ThongTinNghi");

                        // Auto fit
                        sheet.Columns().AdjustToContents();

                        // Format ngày 
                        sheet.Column("E").Style.DateFormat.Format = "dd/MM/yyyy";
                        sheet.Column("F").Style.DateFormat.Format = "dd/MM/yyyy";
                        sheet.Column("J").Style.DateFormat.Format = "dd/MM/yyyy HH:mm";

                        //// Header 
                        //var headerRange = sheet.Range(1, 1, 1, table.Columns.Count);
                        //headerRange.Style.Font.Bold = true;
                        //headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnXuatWord_Click(object sender, EventArgs e)
        {
            if (dgvHienThi.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn đơn nghỉ cần in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DanhSachThongTinNghi dongDangChon = (DanhSachThongTinNghi)dgvHienThi.CurrentRow.DataBoundItem;

            SaveFileDialog hopThoaiLuu = new SaveFileDialog
            {
                Filter = "Tệp Word (*.docx)|*.docx",
                FileName = $"Don_Xin_Nghi_{dongDangChon.MaNhanVien}_{dongDangChon.HoVaTen}.docx"
            };

            if (hopThoaiLuu.ShowDialog() == DialogResult.OK)
            {
                string duongDanFileMau = Path.Combine(Application.StartupPath, "Templates", "DonXinNghi_Template.docx");

                await XuatDonNghiRaWordEF(duongDanFileMau, hopThoaiLuu.FileName, dongDangChon.ID);
            }
        }
        private async Task XuatDonNghiRaWordEF(string duongDanFileMau, string duongDanFileDich, int id)
        {
            try
            {
                if (!File.Exists(duongDanFileMau))
                {
                    MessageBox.Show($"Không tìm thấy file mẫu: {duongDanFileMau}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var don = await context.ThongTinNghi
                    .Include(x => x.NhanVien)
                    .FirstOrDefaultAsync(x => x.ID == id);

                if (don == null)
                {
                    MessageBox.Show("Không tìm thấy đơn nghỉ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // copy file mẫu
                File.Copy(duongDanFileMau, duongDanFileDich, true);

                using var word = WordprocessingDocument.Open(duongDanFileDich, true);
                var body = word.MainDocumentPart.Document.Body;

                foreach (var text in body.Descendants<DocumentFormat.OpenXml.Wordprocessing.Text>())
                {
                    string value = text.Text;

                    value = value.Replace("{HoTen}", don.NhanVien?.HoVaTen ?? "");
                    value = value.Replace("{MaNhanVien}", don.NhanVien?.MaNhanVien ?? "");
                    value = value.Replace("{LoaiNghi}", enumHelper.GetEnumDescription(don.LoaiNghi));
                    value = value.Replace("{NgayBatDau}", don.NgayBatDau.ToString("dd/MM/yyyy"));
                    value = value.Replace("{NgayKetThuc}", don.NgayKetThuc.ToString("dd/MM/yyyy"));
                    value = value.Replace("{LyDo}", don.LyDo ?? "");

                    // ngày hiện tại
                    value = value.Replace("{NgayHienTai}", DateTime.Now.ToString("dd/MM/yyyy"));

                    text.Text = value;
                }

                word.MainDocumentPart.Document.Save();

                MessageBox.Show($"Xuất đơn nghỉ thành công!\n\nFile: {duongDanFileDich}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất Word:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTuChoiDonXinNghi_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["ThongTinNghiID"].Value.ToString());
            ThongTinNghi tt = context.ThongTinNghi.Find(id);
            if (tt == null)
            {
                MessageBox.Show("Đơn xin nghỉ không tồn tại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            else if (tt.TrangThai != TrangThaiDuyetNghi.ChoDuyet)
            {
                MessageBox.Show("Chỉ có thể từ chối đơn xin nghỉ chờ duyệt", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn từ chối đơn xin nghỉ của nhân viên " + cboMaNhanVien.Text + " - " + cboHoVaTen.Text + " không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                tt.TrangThai = TrangThaiDuyetNghi.TuChoi;
                tt.NgayCapNhat = DateTime.Now;
                context.ThongTinNghi.Update(tt);

                context.SaveChanges();
                frmThongTinNghi_Load(sender, e);
            }
        }

        private void btnDuyetDonXinNghi_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["ThongTinNghiID"].Value.ToString());
            ThongTinNghi tt = context.ThongTinNghi.Find(id);
            if (tt == null)
            {
                MessageBox.Show("Đơn xin nghỉ không tồn tại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            else if (tt.TrangThai != TrangThaiDuyetNghi.ChoDuyet)
            {
                MessageBox.Show("Chỉ có thể duyệt đơn xin nghỉ chờ duyệt", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn duyệt đơn xin nghỉ của nhân viên " + cboMaNhanVien.Text + " - " + cboHoVaTen.Text + " không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                tt.TrangThai = TrangThaiDuyetNghi.DaDuyet;
                tt.NgayCapNhat = DateTime.Now;
                context.ThongTinNghi.Update(tt);

                context.SaveChanges();
                frmThongTinNghi_Load(sender, e);
            }
        }
    }
}
