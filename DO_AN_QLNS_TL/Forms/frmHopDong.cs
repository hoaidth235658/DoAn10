using ClosedXML.Excel;
using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinColor = System.Drawing.Color;
using WText = DocumentFormat.OpenXml.Wordprocessing.Text;
using Control = System.Windows.Forms.Control;

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmHopDong : baseForm, IHandleShortcut
    {
        public frmHopDong()
        {
            InitializeComponent();
        }
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "HOPDONG";
            switch (e.KeyCode)
            {
                case Keys.N:
                    if(canExecuteHelper.CanExecuteCoQuyen(btnThem, context, maChucNang, "Them"))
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

                case Keys.W:
                    btnXuatWord.PerformClick();
                    break;

                case Keys.H:
                    btnCoCau.PerformClick();
                    break;

                case Keys.U:
                    btnPhuCapHopDong.PerformClick();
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

        QLNS_TLContext context = new QLNS_TLContext();
        bool xuLyThem = false;
        bool xuLyBaoHiem = false;
        int id;

        private bool dangDongBo = false;

        BindingSource bindingSource = new BindingSource();

        public void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtMaHopDong.Enabled = giaTri;
            cboMaNhanVien.Enabled = giaTri;
            cboHoVaTen.Enabled = giaTri;
            dtNgayBatDau.Enabled = giaTri;
            dtNgayKetThuc.Enabled = giaTri;
            numLuongCoBan.Enabled = giaTri;
            numLuongDongBaoHiem.Enabled = false;
            numGioCongChuanThang.Enabled = giaTri;
            numGioCongChuanNgay.Enabled = giaTri;
            chkThamGiaBHXH.Enabled = giaTri;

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
        private void LayTrangThaiVaoComboBox()
        {
            // Load dữ liệu cho ComboBox Trạng Thái
            var listcboTrangThai = Enum.GetValues(typeof(TrangThaiHopDong))
               .Cast<TrangThaiHopDong>()
               .Select(x => new
               {
                   Value = (int)x,
                   Text = enumHelper.GetEnumDescription(x)
               }).ToList();

            cboTrangThai.DataSource = listcboTrangThai;
            cboTrangThai.DisplayMember = "Text";
            cboTrangThai.ValueMember = "Value";

            // Load dữ liệu cho ComboBox Trạng Thái
            var listcboLocTrangThai = Enum.GetValues(typeof(TrangThaiHopDong))
               .Cast<TrangThaiHopDong>()
               .Select(x => new
               {
                   Value = (int)x,
                   Text = enumHelper.GetEnumDescription(x)
               }).ToList();

            cboLocTrangThai.DataSource = listcboLocTrangThai;
            cboLocTrangThai.DisplayMember = "Text";
            cboLocTrangThai.ValueMember = "Value";
        }
        private void LayNguoiKyVaoComboBox()
        {
            // Load dữ liệu cho ComboBox Người ký
            var nguoiky = context.NhanVien.Select(n => new
            {
                ID = n.ID,
                HoVaTen = n.HoVaTen
            }).ToList();

            cboNguoiKy.DataSource = nguoiky;
            cboNguoiKy.DisplayMember = "HoVaTen";
            cboNguoiKy.ValueMember = "ID";
            cboNguoiKy.SelectedIndex = -1;

            // Load dữ liệu cho ComboBox Lọc Người ký
            var nguoiKyLoc = context.NhanVien.Select(n => new
            {
                ID = n.ID,
                HoVaTen = n.HoVaTen
            }).ToList();

            cboLocNguoiKy.DataSource = nguoiKyLoc;
            cboLocNguoiKy.DisplayMember = "HoVaTen";
            cboLocNguoiKy.ValueMember = "ID";
            cboLocNguoiKy.SelectedIndex = -1;
        }
        private void chkThamGiaBHXH_CheckedChanged(object sender, EventArgs e)
        {
            if (xuLyBaoHiem)
            {
                if (chkThamGiaBHXH.Checked)
                {
                    numLuongDongBaoHiem.Enabled = true;
                }
                else
                {
                    numLuongDongBaoHiem.Value = 0;
                    numLuongDongBaoHiem.Enabled = false;
                }
            }
        }
        private bool kiemTraTrungMaHopDong(string maHopDong)
        {
            if (!xuLyThem)
            {
                int idHienTai = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["HopDongID"].Value.ToString());
                var hopDongHienTai = context.HopDong.Find(idHienTai);
                if (hopDongHienTai != null && hopDongHienTai.MaHopDong == maHopDong)
                {
                    return false;
                }
            }
            int count = context.HopDong.Count(hd => hd.MaHopDong == maHopDong);
            return count > 0;
        }
        private void frmHopDong_Load(object sender, EventArgs e)
        {
            // Đặt biến kiểm tra có đang thêm hoặc sửa bảo hiểm không
            xuLyBaoHiem = false;
            // Tắt tự động tạo cột cho DataGridView
            dgvHienThi.AutoGenerateColumns = false;

            // Load dữ liệu cho ComboBox
            LayNhanVienVaoComboBox();
            LayTrangThaiVaoComboBox();
            LayNguoiKyVaoComboBox();

            // Load dữ liệu cho DataGridView
            BatTatChucNang(false);

            var query = ApplyScopeHopDong(
                context.HopDong
                    .Include(h => h.NhanVien)
                    .Include(h => h.NguoiKy)
                    .AsNoTracking()
            );

            var hd = query.Select(t => new DanhSachHopDong
            {
                ID = t.ID,
                MaHopDong = t.MaHopDong,
                NhanVienID = t.NhanVienID,
                HoVaTen = t.NhanVien.HoVaTen,
                MaNhanVien = t.NhanVien.MaNhanVien,
                TrangThai = (int)t.TrangThai,
                TrangThaiText = enumHelper.GetEnumDescription(t.TrangThai),
                GioCongChuanNgay = t.GioCongChuanNgay,
                GioCongChuanThang = t.GioCongChuanThang,
                NgayBatDau = t.NgayBatDau,
                NgayKetThuc = t.NgayKetThuc,
                NgayKy = t.NgayKy,
                LuongCoBan = t.LuongCoBan,
                LuongDongBaoHiem = t.LuongDongBaoHiem,
                ThamGiaBHXH = t.ThamGiaBHXH,
                NguoiKyID = t.NguoiKyID,
                TenNguoiKy = t.NguoiKy.HoVaTen,

            }).ToList();

            bindingSource.DataSource = hd;

            txtMaHopDong.DataBindings.Clear();
            txtMaHopDong.DataBindings.Add("Text", bindingSource, "MaHopDong", false, DataSourceUpdateMode.Never);

            cboMaNhanVien.DataBindings.Clear();
            cboMaNhanVien.DataBindings.Add("SelectedValue", bindingSource, "NhanVienID", false, DataSourceUpdateMode.Never);

            cboHoVaTen.DataBindings.Clear();
            cboHoVaTen.DataBindings.Add("SelectedValue", bindingSource, "NhanVienID", false, DataSourceUpdateMode.Never);

            cboTrangThai.DataBindings.Clear();
            cboTrangThai.DataBindings.Add("SelectedValue", bindingSource, "TrangThai", false, DataSourceUpdateMode.Never);

            cboNguoiKy.DataBindings.Clear();
            cboNguoiKy.DataBindings.Add("SelectedValue", bindingSource, "NguoiKyID", false, DataSourceUpdateMode.Never);

            dtNgayBatDau.DataBindings.Clear();
            dtNgayBatDau.DataBindings.Add("Value", bindingSource, "NgayBatDau", false, DataSourceUpdateMode.Never);

            dtNgayKetThuc.DataBindings.Clear();
            dtNgayKetThuc.DataBindings.Add("Value", bindingSource, "NgayKetThuc", false, DataSourceUpdateMode.Never);

            numLuongCoBan.DataBindings.Clear();
            numLuongCoBan.DataBindings.Add("Value", bindingSource, "LuongCoBan", false, DataSourceUpdateMode.Never);

            numGioCongChuanNgay.DataBindings.Clear();
            numGioCongChuanNgay.DataBindings.Add("Value", bindingSource, "GioCongChuanNgay", false, DataSourceUpdateMode.Never);

            numGioCongChuanThang.DataBindings.Clear();
            numGioCongChuanThang.DataBindings.Add("Value", bindingSource, "GioCongChuanThang", false, DataSourceUpdateMode.Never);

            numLuongDongBaoHiem.DataBindings.Clear();
            var bd = numLuongDongBaoHiem.DataBindings.Add("Value", bindingSource, "LuongDongBaoHiem", true, DataSourceUpdateMode.Never);

            bd.Format += (s, e) =>
            {
                if (e.Value == null)
                    e.Value = 0m;
            };

            chkThamGiaBHXH.DataBindings.Clear();
            chkThamGiaBHXH.DataBindings.Add("Checked", bindingSource, "ThamGiaBHXH", true, DataSourceUpdateMode.OnPropertyChanged);

            dgvHienThi.DataSource = bindingSource;


            // Đặt mặc định chọn tìm kiếm theo Mã nhân viên
            radMaHopDong.Checked = true;

            cboLocTrangThai.Text = "";
            cboLocTrangThai.SelectedItem = null;

            // Xóa các lỗi
            errMaNhanVien.Clear();
            errHoVaTen.Clear();
            errMaHopDong.Clear();
            errNgayBatDau.Clear();
            errNgayKetThuc.Clear();
            errNgayKy.Clear();
            errLuongCoBan.Clear();
            errLuongDongBaoHiem.Clear();
            errNguoiKy.Clear();
            errLocNgayBatDau.Clear();
            errLocNgayKetThuc.Clear();
            errLocNgayKy.Clear();
            errLocTrangThai.Clear();
            errLocNguoiKy.Clear();
            errTimKiem.Clear();
            errLocLuongCoBan.Clear();
            errLocLuongDongBaoHiem.Clear();
            errLocThamGiaBHXH.Clear();
            errGioCongChuanNgay.Clear();
            errGioCongChuanThang.Clear();
            errLocGioCongChuanNgay.Clear();
            errLocGioCongChuanThang.Clear();

            // Load TreeView
            LoadTreeHopDong();

            // Load Tình trạng hợp đồng
            LoadTinhTrangHopDong();

            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "HOPDONG");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            BatTatChucNang(true);
            xuLyThem = true;
            xuLyBaoHiem = true;

            // ngắt binding để tránh lỗi
            bindingSource.SuspendBinding();

            txtMaHopDong.DataBindings.Clear();
            cboMaNhanVien.DataBindings.Clear();
            cboHoVaTen.DataBindings.Clear();
            cboTrangThai.DataBindings.Clear();
            cboNguoiKy.DataBindings.Clear();
            dtNgayBatDau.DataBindings.Clear();
            dtNgayKetThuc.DataBindings.Clear();
            numLuongCoBan.DataBindings.Clear();
            numLuongDongBaoHiem.DataBindings.Clear();
            numGioCongChuanNgay.DataBindings.Clear();
            numGioCongChuanThang.DataBindings.Clear();
            chkThamGiaBHXH.DataBindings.Clear();

            dtNgayKy.Checked = false;
            cboTrangThai.SelectedIndex = 0;
            cboMaNhanVien.SelectedIndex = -1;
            cboHoVaTen.SelectedIndex = -1;
            cboNguoiKy.SelectedIndex = -1;
            txtMaHopDong.Clear();
            numLuongCoBan.Value = 0;
            numLuongDongBaoHiem.Value = 0;
            numGioCongChuanThang.Value = 192;
            numGioCongChuanNgay.Value = 8;
            chkThamGiaBHXH.Checked = false;
            dtNgayBatDau.Value = DateTime.Now;
            dtNgayKetThuc.Value = DateTime.Now;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["HopDongID"].Value.ToString());
            var tt = context.HopDong.Find(id);

            if (tt.TrangThai == TrangThaiHopDong.HetHan || tt.TrangThai == TrangThaiHopDong.DaKy)
            {
                MessageBox.Show("Bạn không thể sửa hóa đơn đã hết hạn hoặc đã ký", "Sửa hợp đồng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            xuLyThem = false;
            xuLyBaoHiem = true;
            BatTatChucNang(true);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            bool kiemTra = true;
            if (string.IsNullOrWhiteSpace(txtMaHopDong.Text))
            {
                errMaHopDong.SetError(txtMaHopDong, "Mã hợp đồng không được để trống!");
                kiemTra = false;
            }
            else
            {
                errMaHopDong.Clear();
            }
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
            if (string.IsNullOrWhiteSpace(dtNgayBatDau.Text))
            {
                errNgayBatDau.SetError(dtNgayBatDau, "Ngày bắt đầu hợp đồng không được để trống");
                kiemTra = false;
            }
            else
            {
                errNgayBatDau.Clear();
            }
            if (string.IsNullOrWhiteSpace(dtNgayKetThuc.Text))
            {
                errNgayKetThuc.SetError(dtNgayKetThuc, "Ngày kết thúc hợp đồng không được để trống");
                kiemTra = false;
            }
            else
            {
                errNgayKetThuc.Clear();
            }
            if (dtNgayBatDau.Value > dtNgayKetThuc.Value)
            {
                errNgayKetThuc.SetError(dtNgayKy, "Ngày bắt đầu hợp đồng không được lớn hơn ngày kết thúc hợp đồng");
                kiemTra = false;
            }
            else
            {
                errNgayKetThuc.Clear();
            }

            if (numLuongCoBan.Value == 0)
            {
                errLuongCoBan.SetError(numLuongCoBan, "Lương cơ bản không thể bằng 0");
                kiemTra = false;
            }
            else
            {
                errLuongCoBan.Clear();
            }
            if (numGioCongChuanNgay.Value == 0)
            {
                errGioCongChuanNgay.SetError(numGioCongChuanNgay, "Giờ công chuẩn ngày không thể bằng 0");
                kiemTra = false;
            }
            else
            {
                errGioCongChuanNgay.Clear();
            }
            if (numGioCongChuanThang.Value == 0)
            {
                errGioCongChuanThang.SetError(numGioCongChuanThang, "Giờ công chuẩn tháng không thể bằng 0");
                kiemTra = false;
            }
            else
            {
                errGioCongChuanThang.Clear();
            }
            if (chkThamGiaBHXH.Checked)
            {
                if (numLuongDongBaoHiem.Value == 0)
                {
                    errLuongDongBaoHiem.SetError(numLuongDongBaoHiem, "Lương đóng bảo hiểm không thể bằng 0");
                    kiemTra = false;
                }
            }
            else
            {
                errLuongDongBaoHiem.Clear();
            }

            if (kiemTraTrungMaHopDong(txtMaHopDong.Text))
            {
                errMaHopDong.SetError(txtMaHopDong, "Mã hợp đồng đã tồn tại!");
                kiemTra = false;
            }
            else
            {
                errMaHopDong.Clear();
            }

            // Kiểm tra trùng lặp khoảng thời gian hiệu lực
            int nhanVienID = Convert.ToInt32(cboMaNhanVien.SelectedValue);
            DateTime ngayBD = dtNgayBatDau.Value.Date;
            DateTime ngayKT = dtNgayKetThuc.Value.Date;

            var hopDongTrung = context.HopDong
                .Where(hd => hd.NhanVienID == nhanVienID
                             && (xuLyThem || hd.ID != id) 
                             && hd.TrangThai != TrangThaiHopDong.DaHuy 
                             && ((ngayBD <= hd.NgayKetThuc && ngayKT >= hd.NgayBatDau))) 
                .ToList();

            if (hopDongTrung.Any())
            {
                string tenHopDongTrung = string.Join(", ", hopDongTrung.Select(h => h.MaHopDong));
                MessageBox.Show($"Nhân viên này đã có hợp đồng hiệu lực trong khoảng thời gian này!\nHợp đồng: {tenHopDongTrung}", "Lỗi trùng hợp đồng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }

            if (kiemTra)
            {
                if (xuLyThem)
                {
                    HopDong hd = new HopDong();
                    hd.MaHopDong = txtMaHopDong.Text;
                    hd.NhanVienID = Convert.ToInt32(cboMaNhanVien.SelectedValue);
                    hd.TrangThai = (TrangThaiHopDong)Convert.ToInt32(cboTrangThai.SelectedValue);
                    hd.GioCongChuanNgay = Convert.ToInt32(numGioCongChuanNgay.Value);
                    hd.GioCongChuanThang = Convert.ToInt32(numGioCongChuanThang.Value);
                    hd.NgayBatDau = dtNgayBatDau.Value;
                    hd.NgayKetThuc = dtNgayKetThuc.Value;
                    hd.NgayKy = dtNgayKy.Checked ? dtNgayKy.Value : (DateTime?)null;
                    hd.LuongCoBan = Convert.ToInt32(numLuongCoBan.Value);
                    hd.ThamGiaBHXH = chkThamGiaBHXH.Checked;
                    hd.LuongDongBaoHiem = chkThamGiaBHXH.Checked ? Convert.ToInt32(numLuongDongBaoHiem.Value) : 0;

                    context.HopDong.Add(hd);
                    LogActionThongTin("Thêm hợp đồng", $"Mã: {hd.MaHopDong}, NV: {cboMaNhanVien.Text} - {cboHoVaTen.Text}");

                    context.SaveChanges();
                }
                else
                {
                    HopDong hd = context.HopDong.Find(id);
                    if (hd != null)
                    {
                        string oldInfo = $"Mã cũ: {hd.MaHopDong}, NV cũ: {hd.NhanVienID}, Lương cũ: {hd.LuongCoBan}";

                        hd.MaHopDong = txtMaHopDong.Text;
                        hd.NhanVienID = Convert.ToInt32(cboMaNhanVien.SelectedValue);
                        hd.TrangThai = (TrangThaiHopDong)Convert.ToInt32(cboTrangThai.SelectedValue);
                        hd.GioCongChuanNgay = Convert.ToInt32(numGioCongChuanNgay.Value);
                        hd.GioCongChuanThang = Convert.ToInt32(numGioCongChuanThang.Value);
                        hd.NgayBatDau = dtNgayBatDau.Value;
                        hd.NgayKetThuc = dtNgayKetThuc.Value;
                        hd.NgayKy = dtNgayKy.Checked ? dtNgayKy.Value : (DateTime?)null;
                        hd.LuongCoBan = Convert.ToInt32(numLuongCoBan.Value);
                        hd.ThamGiaBHXH = chkThamGiaBHXH.Checked;
                        hd.LuongDongBaoHiem = chkThamGiaBHXH.Checked ? Convert.ToInt32(numLuongDongBaoHiem.Value) : 0;
                        context.HopDong.Update(hd);

                        LogActionThongTin("Sửa hợp đồng", $"{oldInfo} => Mã mới: {hd.MaHopDong}, NV mới: {cboMaNhanVien.Text} - {cboHoVaTen.Text}, Lương mới: {hd.LuongCoBan}");
                    }
                    context.SaveChanges();
                }
                frmHopDong_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy ID hợp đồng đang chọn
                int id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["HopDongID"].Value.ToString());
                HopDong hd = context.HopDong
                    .Include(h => h.ChiTietPhuCapHopDong)
                    .Include(h => h.BangLuongChiTiet)
                    .Include(h => h.NhanVien)
                    .FirstOrDefault(h => h.ID == id);

                if (hd == null)
                {
                    MessageBox.Show("Hợp đồng không tồn tại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                bool kiemTra = true;
                // Kiểm tra trạng thái: chỉ xóa hợp đồng đã hủy 
                if (hd.TrangThai != TrangThaiHopDong.DaHuy )
                {
                    MessageBox.Show("Chỉ có thể xóa hợp đồng đã hủy ", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    kiemTra = false;
                }

                if(kiemTra)
                {
                    if(DateTime.Now.Year - hd.NgayKetThuc.Year < 5)
                    {
                        MessageBox.Show("Chỉ có thể xóa hợp đồng đã tồn tại ít nhất 5 năm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }    

                // Xác nhận người dùng
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa hợp đồng " + hd.MaHopDong + " của nhân viên " + hd.NhanVien.MaNhanVien + " - " + hd.NhanVien.HoVaTen + " không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // Xóa chi tiết phụ cấp
                    if (hd.ChiTietPhuCapHopDong != null && hd.ChiTietPhuCapHopDong.Any())
                        context.ChiTietPhuCapHopDong.RemoveRange(hd.ChiTietPhuCapHopDong);

                    // Xóa chi tiết bảng lương
                    if (hd.BangLuongChiTiet != null && hd.BangLuongChiTiet.Any())
                        context.BangLuongChiTiet.RemoveRange(hd.BangLuongChiTiet);

                    // Xóa các bản ghi chấm công trong khoảng hợp đồng
                    var chamCongCanXoa = context.ChamCong
                        .Where(cc => cc.NhanVienID == hd.NhanVienID
                                  && cc.NgayCong >= hd.NgayBatDau
                                  && (hd.NgayKetThuc == null || cc.NgayCong <= hd.NgayKetThuc))
                        .ToList();

                    if (chamCongCanXoa.Any())
                        context.ChamCong.RemoveRange(chamCongCanXoa);

                    // Xóa hợp đồng chính
                    context.HopDong.Remove(hd);

                    context.SaveChanges();

                    LogActionCanhBao("Xóa hợp đồng", $"Mã: {hd.MaHopDong}, NV: {hd.NhanVien.MaNhanVien} - {hd.NhanVien.HoVaTen}");

                    frmHopDong_Load(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmHopDong_Load(sender, e);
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

        private void btnCoCau_Click(object sender, EventArgs e)
        {
            if (grpCoCau.Visible == false)
            {
                grpCoCau.Visible = true;
                lblCoCau.Text = "Đóng cơ cấu hợp đồng";
            }
            else
            {
                grpCoCau.Visible = false;
                lblCoCau.Text = "Mở cơ cấu hợp đồng";
            }
        }

        private void btnPhuCapHopDong_Click(object sender, EventArgs e)
        {
            if (grpChiTietPhuCap.Visible == false)
            {
                grpChiTietPhuCap.Visible = true;
                lblChiTietPhuCap.Text = "Đóng chi tiết phụ cấp";
            }
            else
            {
                grpChiTietPhuCap.Visible = false;
                lblChiTietPhuCap.Text = "Mở chi tiết phụ cấp";
            }
        }

        private void dtLocNgayBatDau_CheckedChanged(object sender, EventArgs e)
        {
            if (dtLocNgayBatDau.Checked == true)
            {
                radNgayBatDauGanNhat.Checked = false;
                radNgayBatDauXaNhat.Checked = false;
            }
        }

        private void dtLocNgayKetThuc_CheckedChanged(object sender, EventArgs e)
        {
            if (dtLocNgayKetThuc.Checked == true)
            {
                radNgayKetThucGanNhat.Checked = false;
                radNgayKetThucXaNhat.Checked = false;
            }
        }

        private void dtLocNgayKy_CheckedChanged(object sender, EventArgs e)
        {
            if (dtLocNgayKy.Checked == true)
            {
                radNgayKyGanNhat.Checked = false;
                radNgayKyXaNhat.Checked = false;
            }
        }

        private void numLocLuongCoBan_ValueChanged(object sender, EventArgs e)
        {
            if (numLocLuongCoBan.Value != 0)
            {
                radLuongCoBanLonNhat.Checked = false;
                radLuongCoBanNhoNhat.Checked = false;
            }
        }

        private void numLocLuongDongBaoHiem_ValueChanged(object sender, EventArgs e)
        {
            if (numLocLuongDongBaoHiem.Value != 0)
            {
                radLuongDongBaoHiemLonNhat.Checked = false;
                radLuongDongBaoHiemNhoNhat.Checked = false;
            }
        }

        private void radNgayBatDauGanNhat_CheckedChanged(object sender, EventArgs e)
        {
            if (radNgayBatDauXaNhat.Checked)
            {
                dtLocNgayBatDau.Checked = false;
            }
        }

        private void radNgayBatDauXaNhat_CheckedChanged(object sender, EventArgs e)
        {
            if (radNgayBatDauGanNhat.Checked)
            {
                dtLocNgayBatDau.Checked = false;
            }
        }

        private void radNgayKetThucGanNhat_CheckedChanged(object sender, EventArgs e)
        {
            if (radNgayKetThucGanNhat.Checked)
            {
                dtLocNgayKetThuc.Checked = false;
            }
        }

        private void radNgayKetThucXaNhat_CheckedChanged(object sender, EventArgs e)
        {
            if (radNgayKetThucXaNhat.Checked)
            {
                dtLocNgayKetThuc.Checked = false;
            }
        }

        private void radNgayKyGanNhat_CheckedChanged(object sender, EventArgs e)
        {
            if (radNgayKyGanNhat.Checked)
            {
                dtLocNgayKy.Checked = false;
            }
        }

        private void radNgayKyXaNhat_CheckedChanged(object sender, EventArgs e)
        {
            if (radNgayKyXaNhat.Checked)
            {
                dtLocNgayKy.Checked = false;
            }
        }
        private void radNgayChuaKy_CheckedChanged(object sender, EventArgs e)
        {
            if (radNgayChuaKy.Checked)
            {
                dtLocNgayKy.Checked = false;
            }
        }
        private void radLuongCoBanNhoNhat_CheckedChanged(object sender, EventArgs e)
        {
            if (radLuongCoBanNhoNhat.Checked)
            {
                numLocLuongCoBan.Value = 0;
            }
        }

        private void radLuongCoBanLonNhat_CheckedChanged(object sender, EventArgs e)
        {
            if (radLuongCoBanLonNhat.Checked)
            {
                numLocLuongCoBan.Value = 0;
            }
        }

        private void radLuongDongBaoHiemNhoNhat_CheckedChanged(object sender, EventArgs e)
        {
            if (radLuongDongBaoHiemNhoNhat.Checked)
            {
                numLocLuongDongBaoHiem.Value = 0;
            }
        }

        private void radLuongDongBaoHiemLonNhat_CheckedChanged(object sender, EventArgs e)
        {
            if (radLuongDongBaoHiemLonNhat.Checked)
            {
                numLocLuongDongBaoHiem.Value = 0;
            }
        }
        private void dtNgayKy_CheckedChanged(object sender, EventArgs e)
        {
            if (!dtNgayKy.Checked)
            {
                cboNguoiKy.SelectedIndex = -1;
            }
        }
        private void picTimKiem_Click(object sender, EventArgs e)
        {
                
                bool isEmpty =
                    string.IsNullOrWhiteSpace(txtTimKiem.Text) &&
                    string.IsNullOrWhiteSpace(cboLocNguoiKy.Text) &&
                    string.IsNullOrWhiteSpace(cboLocTrangThai.Text) &&
                    !dtLocNgayBatDau.Checked &&
                    !dtLocNgayKetThuc.Checked &&
                    !dtLocNgayKy.Checked &&
                    numLocLuongCoBan.Value == 0 &&
                    numLocLuongDongBaoHiem.Value == 0 &&
                    numLocGioCongChuanNgay.Value == 0 &&
                    numLocGioCongChuanThang.Value == 0 &&
                    !chkCoThamGiaBHYT.Checked &&
                    !chkKhongThamGiaBHYT.Checked &&
                    !radLuongCoBanLonNhat.Checked &&
                    !radLuongCoBanNhoNhat.Checked &&
                    !radLuongDongBaoHiemLonNhat.Checked &&
                    !radLuongDongBaoHiemNhoNhat.Checked &&
                    !radNgayBatDauGanNhat.Checked &&
                    !radNgayBatDauXaNhat.Checked &&
                    !radNgayKetThucGanNhat.Checked &&
                    !radNgayKetThucXaNhat.Checked &&
                    !radNgayKyGanNhat.Checked &&
                    !radNgayKyXaNhat.Checked &&
                    !radNgayChuaKy.Checked;

                if (isEmpty)
                {
                    errLocNguoiKy.SetError(cboLocNguoiKy, "Vui lòng chọn người ký để tìm kiếm!");
                    errLocTrangThai.SetError(cboLocTrangThai, "Vui lòng chọn trạng thái hợp đồng để tìm kiếm!");
                    errLocNgayBatDau.SetError(dtLocNgayBatDau, "Vui nhập ngày bắt đầu để tìm kiếm!");
                    errLocNgayKetThuc.SetError(dtLocNgayKetThuc, "Vui nhập ngày kết thúc để tìm kiếm!");
                    errLocGioCongChuanNgay.SetError(numLocGioCongChuanNgay, "Vui nhập giờ công chuẩn ngày để tìm kiếm!");
                    errLocGioCongChuanThang.SetError(numLocGioCongChuanThang, "Vui nhập giờ công chuẩn tháng để tìm kiếm!");
                    errLocNgayKy.SetError(dtLocNgayKy, "Vui nhập ngày ký để tìm kiếm!");
                    errLocLuongCoBan.SetError(numLocLuongCoBan, "Vui nhập lương cơ bản để tìm kiếm!");
                    errLocLuongDongBaoHiem.SetError(numLocLuongDongBaoHiem, "Vui nhập lương đóng bảo hiểm để tìm kiếm!");
                    errLocThamGiaBHXH.SetError(lblThamGiaBHYT, "Vui chọn có hoặc không tham gia bảo hiểm xã hội!");

                    if (radMaHopDong.Checked)
                        errTimKiem.SetError(txtTimKiem, "Vui lòng nhập mã hợp đồng để tìm kiếm!");
                    else if (radMaNhanVien.Checked)
                        errTimKiem.SetError(txtTimKiem, "Vui lòng nhập mã nhân viên để tìm kiếm!");
                    else
                        errTimKiem.SetError(txtTimKiem, "Vui lòng nhập tên nhân viên để tìm kiếm!");
                    return;
                }

                
                int? nguoiKyId = string.IsNullOrWhiteSpace(cboLocNguoiKy.Text)
                    ? (int?)null
                    : Convert.ToInt32(cboLocNguoiKy.SelectedValue);

                TrangThaiHopDong? trangThai = string.IsNullOrWhiteSpace(cboLocTrangThai.Text)
                    ? (TrangThaiHopDong?)null
                    : (TrangThaiHopDong)Convert.ToInt32(cboLocTrangThai.SelectedValue);

                DateTime? ngayBatDau = dtLocNgayBatDau.Checked ? dtLocNgayBatDau.Value.Date : (DateTime?)null;
                DateTime? ngayKetThuc = dtLocNgayKetThuc.Checked ? dtLocNgayKetThuc.Value.Date : (DateTime?)null;
                DateTime? ngayKy = dtLocNgayKy.Checked ? dtLocNgayKy.Value.Date : (DateTime?)null;

                decimal? luongCoBan = numLocLuongCoBan.Value == 0 ? (decimal?)null : numLocLuongCoBan.Value;
                decimal? luongDongBH = numLocLuongDongBaoHiem.Value == 0 ? (decimal?)null : numLocLuongDongBaoHiem.Value;

                int? gioNgay = numLocGioCongChuanNgay.Value == 0 ? (int?)null : (int)numLocGioCongChuanNgay.Value;
                int? gioThang = numLocGioCongChuanThang.Value == 0 ? (int?)null : (int)numLocGioCongChuanThang.Value;

                
                var query = ApplyScopeHopDong(
                    context.HopDong
                    .Include(h => h.NhanVien)
                    .Include(h => h.NguoiKy)
                    .AsNoTracking()
                );

                
                if (nguoiKyId.HasValue)
                    query = query.Where(x => x.NguoiKyID == nguoiKyId);

                if (trangThai.HasValue)
                    query = query.Where(x => x.TrangThai == trangThai);

                if (ngayBatDau.HasValue)
                    query = query.Where(x => x.NgayBatDau >= ngayBatDau && x.NgayBatDau < ngayBatDau.Value.AddDays(1));

                if (ngayKetThuc.HasValue)
                    query = query.Where(x => x.NgayKetThuc >= ngayKetThuc && x.NgayKetThuc < ngayKetThuc.Value.AddDays(1));

                if (ngayKy.HasValue)
                    query = query.Where(x => x.NgayKy.HasValue && x.NgayKy.Value >= ngayKy && x.NgayKy.Value < ngayKy.Value.AddDays(1));

                if (luongCoBan.HasValue)
                    query = query.Where(x => x.LuongCoBan == luongCoBan);

                if (luongDongBH.HasValue)
                    query = query.Where(x => x.LuongDongBaoHiem == luongDongBH);

                if (gioNgay.HasValue)
                    query = query.Where(x => x.GioCongChuanNgay == gioNgay);

                if (gioThang.HasValue)
                    query = query.Where(x => x.GioCongChuanThang == gioThang);

                
                if (chkCoThamGiaBHYT.Checked && !chkKhongThamGiaBHYT.Checked)
                    query = query.Where(x => x.ThamGiaBHXH == true);
                else if (!chkCoThamGiaBHYT.Checked && chkKhongThamGiaBHYT.Checked)
                    query = query.Where(x => x.ThamGiaBHXH == false);

                
                if (radNgayChuaKy.Checked)
                    query = query.Where(x => x.NgayKy == null);

                
                if (query.Any())
                {
                    if (radLuongCoBanLonNhat.Checked)
                    {
                        var max = query.Max(x => x.LuongCoBan);
                        query = query.Where(x => x.LuongCoBan == max);
                    }

                    if (radLuongCoBanNhoNhat.Checked)
                    {
                        var min = query.Min(x => x.LuongCoBan);
                        query = query.Where(x => x.LuongCoBan == min);
                    }

                    if (radLuongDongBaoHiemLonNhat.Checked)
                    {
                        var max = query.Max(x => x.LuongDongBaoHiem);
                        query = query.Where(x => x.LuongDongBaoHiem == max);
                    }

                    if (radLuongDongBaoHiemNhoNhat.Checked)
                    {
                        var min = query.Min(x => x.LuongDongBaoHiem);
                        query = query.Where(x => x.LuongDongBaoHiem == min);
                    }

                    if (radNgayBatDauXaNhat.Checked)
                    {
                        var max = query.Max(x => x.NgayBatDau);
                        query = query.Where(x => x.NgayBatDau == max);
                    }

                    if (radNgayBatDauGanNhat.Checked)
                    {
                        var min = query.Min(x => x.NgayBatDau);
                        query = query.Where(x => x.NgayBatDau == min);
                    }
                }

                
                if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                {
                    if (radMaHopDong.Checked)
                    {
                        query = query.Where(x => x.MaHopDong.Contains(txtTimKiem.Text));
                    }
                    else if (radMaNhanVien.Checked)
                    {
                        query = query.Where(x => x.NhanVien.MaNhanVien.Contains(txtTimKiem.Text));
                    }
                    else
                    {
                        query = query.Where(x => x.NhanVien.HoVaTen.Contains(txtTimKiem.Text));
                    }
                }

                
                var list = query.Select(x => new DanhSachHopDong
                {
                    ID = x.ID,
                    NhanVienID = x.NhanVienID,
                    HoVaTen = x.NhanVien.HoVaTen,
                    MaNhanVien = x.NhanVien.MaNhanVien,
                    MaHopDong = x.MaHopDong,
                    NguoiKyID = x.NguoiKyID,
                    NgayBatDau = x.NgayBatDau,
                    NgayKetThuc = x.NgayKetThuc,
                    NgayKy = x.NgayKy,
                    GioCongChuanNgay = x.GioCongChuanNgay,
                    GioCongChuanThang = x.GioCongChuanThang,
                    LuongCoBan = x.LuongCoBan,
                    LuongDongBaoHiem = x.LuongDongBaoHiem,
                    TenNguoiKy = x.NguoiKy.HoVaTen,
                    TrangThaiText = enumHelper.GetEnumDescription(x.TrangThai),
                    TrangThai = (int)x.TrangThai,
                    ThamGiaBHXH = x.ThamGiaBHXH
                }).ToList();

                if (list.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy hợp đồng phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    bindingSource.DataSource = list;
                }
            
        }

        private void picHuyTimKiem_Click(object sender, EventArgs e)
        {
            dtLocNgayBatDau.Checked = false;
            dtLocNgayKetThuc.Checked = false;
            dtLocNgayKy.Checked = false;

            numLocLuongCoBan.Value = 0;
            numLocLuongDongBaoHiem.Value = 0;
            numLocGioCongChuanNgay.Value = 0;
            numLocGioCongChuanThang.Value = 0;

            cboLocNguoiKy.SelectedIndex = -1;
            cboLocTrangThai.SelectedIndex = -1;

            txtTimKiem.Clear();

            radNgayBatDauGanNhat.Checked = false;
            radNgayBatDauXaNhat.Checked = false;

            radNgayKetThucGanNhat.Checked = false;
            radNgayBatDauXaNhat.Checked = false;

            radNgayKyGanNhat.Checked = false;
            radNgayKyXaNhat.Checked = false;
            radNgayChuaKy.Checked = false;

            chkCoThamGiaBHYT.Checked = false;
            chkKhongThamGiaBHYT.Checked = false;

            radLuongCoBanLonNhat.Checked = false;
            radLuongCoBanNhoNhat.Checked = false;

            radLuongDongBaoHiemLonNhat.Checked = false;
            radLuongDongBaoHiemNhoNhat.Checked = false;

            frmHopDong_Load(sender, e);
        }

        private void picTimKiem_MouseEnter(object sender, EventArgs e)
        {
            picTimKiem.BackColor = WinColor.Bisque;
            picTimKiem.Cursor = Cursors.Hand;
        }

        private void picTimKiem_MouseLeave(object sender, EventArgs e)
        {
            picTimKiem.BackColor = WinColor.Transparent;
        }

        private void picHuyTimKiem_MouseEnter(object sender, EventArgs e)
        {
            picHuyTimKiem.BackColor = WinColor.Bisque;
            picHuyTimKiem.Cursor = Cursors.Hand;
        }

        private void picHuyTimKiem_MouseLeave(object sender, EventArgs e)
        {
            picHuyTimKiem.BackColor = WinColor.Transparent;
        }
        private void LoadTreeHopDong()
        {
            tvHopDong.Nodes.Clear();

            TreeNode root = new TreeNode("HỢP ĐỒNG NHÂN VIÊN");
            root.ImageIndex = 0;
            root.SelectedImageIndex = 0;

            var nhanViens = ApplyScopeNhanVien(context.NhanVien)
                .Include(nv => nv.HopDong)
                .AsNoTracking()
                .ToList();

            foreach (var nv in nhanViens)
            {
                TreeNode nodeNV = new TreeNode($"{nv.MaNhanVien} - {nv.HoVaTen}");
                nodeNV.Tag = nv.ID;
                nodeNV.ImageIndex = 1;
                nodeNV.SelectedImageIndex = 1;

                foreach (var hd in nv.HopDong)
                {
                    TreeNode nodeHD = new TreeNode($"{hd.MaHopDong} - {hd.TrangThai}");

                    nodeHD.Tag = hd.ID;
                    nodeHD.ImageIndex = 2;
                    nodeHD.SelectedImageIndex = 2;

                    nodeNV.Nodes.Add(nodeHD);
                }

                root.Nodes.Add(nodeNV);
            }

            tvHopDong.Nodes.Add(root);
            root.Expand();
        }

        private void tvHopDong_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Level == 2)
            {
                int maHopDong = (int)e.Node.Tag;

                var hd = context.HopDong
                    .AsNoTracking()
                    .FirstOrDefault(x => x.ID == maHopDong);

                if (hd == null) return;

                dtNgayBatDau.Value = hd.NgayBatDau;
                dtNgayKetThuc.Value = hd.NgayKetThuc;
                if (hd.NgayKy.HasValue)
                {
                    dtNgayKy.Checked = true;
                    dtNgayKy.Value = hd.NgayKy.Value;
                }
                else
                {
                    dtNgayKy.Value = DateTime.Today;
                    dtNgayKy.Checked = false;
                }
                cboMaNhanVien.SelectedValue = hd.NhanVienID;
                cboHoVaTen.SelectedValue = hd.NhanVienID;
                if (hd.NguoiKyID.HasValue)
                {
                    cboNguoiKy.SelectedValue = hd.NguoiKyID;
                }
                else
                {
                    cboNguoiKy.SelectedIndex = -1;
                }

                numLuongCoBan.Value = hd.LuongCoBan;
                if (hd.LuongDongBaoHiem.HasValue)
                {
                    numLuongDongBaoHiem.Value = hd.LuongDongBaoHiem.Value;
                }
                else
                {
                    numLuongDongBaoHiem.Value = 0;
                }
                numGioCongChuanNgay.Value = hd.GioCongChuanNgay;
                numGioCongChuanThang.Value = hd.GioCongChuanThang;
                chkThamGiaBHXH.Checked = hd.ThamGiaBHXH;
                txtMaHopDong.Text = hd.MaHopDong;
            }
        }
        // Do binding không nhận false ở NgayKy nên phải làm tay
        private void dgvHienThi_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHienThi.CurrentRow == null)
                return;

            var value = dgvHienThi.CurrentRow.Cells["NgayKy"].Value;

            if (value == DBNull.Value || value == null)
            {
                dtNgayKy.Checked = false;
            }
            else
            {
                dtNgayKy.Checked = false;
                dtNgayKy.Value = Convert.ToDateTime(value);
            }
        }

        private void btnKyHopPDong_Click(object sender, EventArgs e)
        {
            frmKyHopDong kyHopDong = new frmKyHopDong();

            if (Convert.ToInt32(dgvHienThi.CurrentRow.Cells["TrangThai"].Value.ToString()) != (int)TrangThaiHopDong.ChuaKy)
            {
                MessageBox.Show("Chỉ xử ký hợp đồng chưa ký", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                kyHopDong.hopDongID = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["HopDongID"].Value.ToString());
                if (kyHopDong.ShowDialog() == DialogResult.OK)
                {
                    frmHopDong_Load(sender, e);
                }
            }
        }

        private void btnHuyHopDong_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["HopDongID"].Value.ToString());
            HopDong hd = context.HopDong.Find(id);
            if (hd == null)
            {
                MessageBox.Show("Hợp đồng không tồn tại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            else if (hd.TrangThai != TrangThaiHopDong.ChuaKy)
            {
                MessageBox.Show("Chỉ có thể hủy hợp đồng chưa ký", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn hủy hợp đồng " + txtMaHopDong.Text + " của nhân viên " + cboMaNhanVien.Text + " - " + cboHoVaTen.Text + " không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                hd.TrangThai = TrangThaiHopDong.DaHuy;
                context.HopDong.Update(hd);

                context.SaveChanges();
                frmHopDong_Load(sender, e);
            }
        }

        private void btnCapNhatPhuCap_Click(object sender, EventArgs e)
        {
            frmChiTietPhuCapHopDong chiTietPhuCap = new frmChiTietPhuCapHopDong();

            if (Convert.ToInt32(dgvHienThi.CurrentRow.Cells["TrangThai"].Value.ToString()) != (int)TrangThaiHopDong.ChuaKy)
            {
                MessageBox.Show("Chỉ xử ký hợp đồng chưa ký", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                chiTietPhuCap.hopDongID = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["HopDongID"].Value.ToString());
                if (chiTietPhuCap.ShowDialog() == DialogResult.OK)
                {
                    frmHopDong_Load(sender, e);
                }
            }
        }
        private void LoadPhuCapHopDong(int hopDongID)
        {
            var phuCap = context.ChiTietPhuCapHopDong
                .Where(t => t.HopDongID == hopDongID)
                .Select(t => new
                {
                    t.ID,
                    TenPhuCap = t.PhuCapHopDong.TenPhuCap,
                    t.SoTien
                })
                .ToList();

            dgvPhuCapHopDong.DataSource = phuCap;
        }

        private void dgvHienThi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvHienThi.CurrentRow != null)
            {
                int hopDongID = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["HopDongID"].Value);
                LoadPhuCapHopDong(hopDongID);
            }
        }
        private void LoadTinhTrangHopDong()
        {
            int tongHopDong = dgvHienThi.Rows.Count;
            int soChuaKy = dgvHienThi.Rows.Cast<DataGridViewRow>()
                .Count(r => Convert.ToInt32(r.Cells["TrangThai"].Value) == (int)TrangThaiHopDong.ChuaKy);
            int soDaKy = dgvHienThi.Rows.Cast<DataGridViewRow>()
                .Count(r => Convert.ToInt32(r.Cells["TrangThai"].Value) == (int)TrangThaiHopDong.DaKy);
            int soHetHan = dgvHienThi.Rows.Cast<DataGridViewRow>()
                .Count(r => Convert.ToInt32(r.Cells["TrangThai"].Value) == (int)TrangThaiHopDong.HetHan);
            int soDaHuy = dgvHienThi.Rows.Cast<DataGridViewRow>()
                .Count(r => Convert.ToInt32(r.Cells["TrangThai"].Value) == (int)TrangThaiHopDong.DaHuy);

            float phanTramChuaKy = tongHopDong == 0 ? 0 : (soChuaKy * 100f / tongHopDong);
            float phanTramDaKy = tongHopDong == 0 ? 0 : (soDaKy * 100f / tongHopDong);
            float phanTramHetHan = tongHopDong == 0 ? 0 : (soHetHan * 100f / tongHopDong);
            float phanTramDaHuy = tongHopDong == 0 ? 0 : (soDaHuy * 100f / tongHopDong);

            progressChuaKy.Value = tongHopDong == 0 ? 0 : ((int)phanTramChuaKy);
            progressDaKy.Value = tongHopDong == 0 ? 0 : ((int)phanTramDaKy);
            progressHetHan.Value = tongHopDong == 0 ? 0 : ((int)phanTramHetHan);
            progressDaHuy.Value = tongHopDong == 0 ? 0 : ((int)phanTramDaHuy);

            lblTongHopDong.Text = tongHopDong.ToString();
            lblChuaKy.Text = soChuaKy.ToString();
            lblDaKy.Text = soDaKy.ToString();
            lblHetHan.Text = soHetHan.ToString();
            lblDaHuy.Text = soDaHuy.ToString();

            lblPhanTramChuaKy.Text = $"{phanTramChuaKy:F2}%";
            lblPhanTramDaKy.Text = $"{phanTramDaKy:F2}%";
            lblPhanTramHetHan.Text = $"{phanTramHetHan:F2}%";
            lblPhanTramDaHuy.Text = $"{phanTramDaHuy:F2}%";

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

                var dsMaHopDong = context.HopDong.Select(x => x.MaHopDong).ToHashSet();

                var dsNhanVien = context.NhanVien.Select(x => x.ID).ToHashSet();

                table = importValidator.ValidateHopDong(table, dsMaHopDong, dsNhanVien);

                if (table == null)
                    return;

                frmPreviewImport f = new frmPreviewImport(table);
                f.SaveFunction = importService.SaveHopDong;

                if (f.ShowDialog() == DialogResult.OK)
                {
                    LogActionThongTin("Nhập Excel hợp đồng", $"File: {dlg.FileName}, Số bản ghi: {table.Rows.Count}");
                    frmHopDong_Load(sender, e);

                }
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu ra Excel";
            saveFileDialog.Filter = "Excel|*.xlsx";
            saveFileDialog.FileName = "HopDong_" + DateTime.Now.ToString("yyyy_MM_dd") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // SHEET 1 - HOP DONG

                    DataTable tableHopDong = new DataTable();

                    tableHopDong.Columns.AddRange(new DataColumn[13]
                    {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("MaNhanVien", typeof(string)),
                        new DataColumn("HoTenNhanVien", typeof(string)),
                        new DataColumn("MaHopDong", typeof(string)),
                        new DataColumn("NgayBatDau", typeof(DateTime)),
                        new DataColumn("NgayKetThuc", typeof(DateTime)),
                        new DataColumn("GioCongChuanNgay", typeof(int)),
                        new DataColumn("GioCongChuanThang", typeof(int)),
                        new DataColumn("LuongCoBan", typeof(decimal)),
                        new DataColumn("LuongDongBaoHiem", typeof(decimal)),
                        new DataColumn("ThamGiaBHXH", typeof(bool)),
                        new DataColumn("NguoiKy", typeof(string)),
                        new DataColumn("TrangThai", typeof(string))
                    });

                    var hopDong = ApplyScopeHopDong(
                        context.HopDong
                            .Include(p => p.NhanVien)
                            .Include(p => p.NguoiKy)
                            .AsNoTracking()
                    ).ToList();

                    foreach (var p in hopDong)
                    {
                        tableHopDong.Rows.Add(p.ID, p.NhanVien.MaNhanVien, p.NhanVien.HoVaTen, p.MaHopDong, p.NgayBatDau, p.NgayKetThuc, p.GioCongChuanNgay, p.GioCongChuanThang, p.LuongCoBan, p.LuongDongBaoHiem, p.ThamGiaBHXH, p.NguoiKy?.HoVaTen, enumHelper.GetEnumDescription(p.TrangThai));
                    }
                    // SHEET 2 - CHI TIET PHU CAP
                    DataTable tablePhuCap = new DataTable();

                    tablePhuCap.Columns.AddRange(new DataColumn[]
                    {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("MaHopDong", typeof(string)),
                        new DataColumn("MaNhanVien", typeof(string)),
                        new DataColumn("HoVaTen", typeof(string)),
                        new DataColumn("TenPhuCap", typeof(string)),
                        new DataColumn("MoTa", typeof(string)),
                        new DataColumn("SoTien", typeof(decimal))
                    });

                    var chiTiet = context.ChiTietPhuCapHopDong
                        .Include(p => p.HopDong)
                            .ThenInclude(h => h.NhanVien)
                        .Include(p => p.PhuCapHopDong)
                        .AsNoTracking()
                        .Where(p => hopDong.Select(h => h.ID).Contains(p.HopDongID))
                        .ToList();

                    foreach (var p in chiTiet)
                    {
                        tablePhuCap.Rows.Add(p.ID, p.HopDong.MaHopDong, p.HopDong.NhanVien.MaNhanVien, p.HopDong.NhanVien.HoVaTen, p.PhuCapHopDong.TenPhuCap, p.PhuCapHopDong.MoTa, p.SoTien);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet1 = wb.Worksheets.Add(tableHopDong, "HopDong");
                        sheet1.Columns().AdjustToContents();

                        var sheet2 = wb.Worksheets.Add(tablePhuCap, "ChiTietPhuCap");
                        sheet2.Columns().AdjustToContents();

                        wb.SaveAs(saveFileDialog.FileName);
                    }

                    MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LogActionThongTin("Xuất Excel hợp đồng", $"File: {saveFileDialog.FileName}, Số bản ghi: {bindingSource.Count}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnTaiTemplate_Click(object sender, EventArgs e)
        {
            SaveFileDialog save = new SaveFileDialog();
            save.Title = "Tải template import hợp đồng";
            save.Filter = "Excel File (*.xlsx)|*.xlsx";
            save.FileName = "Template_Import_HopDong.xlsx";

            if (save.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add("HopDongTemplate");

                        string[] headers =
                        {
                            "MaHopDong",
                            "NhanVienID",
                            "NgayBatDau",
                            "NgayKetThuc",
                            "GioCongChuanNgay",
                            "GioCongChuanThang",
                            "LuongCoBan",
                            "ThamGiaBHXH",
                            "LuongDongBaoHiem"
                        };

                        // Header
                        for (int i = 0; i < headers.Length; i++)
                        {
                            sheet.Cell(1, i + 1).Value = headers[i];
                        }

                        // Dữ liệu mẫu
                        sheet.Cell(2, 1).Value = "HD001";
                        sheet.Cell(2, 2).Value = "1";
                        sheet.Cell(2, 3).Value = "2024-01-01";
                        sheet.Cell(2, 4).Value = "2025-01-01";
                        sheet.Cell(2, 5).Value = "8";
                        sheet.Cell(2, 6).Value = "192";
                        sheet.Cell(2, 7).Value = "8000000";
                        sheet.Cell(2, 8).Value = "TRUE";
                        sheet.Cell(2, 9).Value = "15000000";

                        // Style header
                        sheet.Range(1, 1, 1, headers.Length).Style.Font.Bold = true;
                        sheet.Range(1, 1, 1, headers.Length).Style.Fill.BackgroundColor = XLColor.LightGray;

                        sheet.Columns().AdjustToContents();

                        wb.SaveAs(save.FileName);

                        MessageBox.Show("Đã tải template thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        // Áp dụng scope
        private IQueryable<HopDong> ApplyScopeHopDong(IQueryable<HopDong> query)
        {
            Scope scope = phanQuyenHelper.GetScope(context, "HOPDONG");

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
                        return query.Where(h => h.NhanVien.PhongBanID == nvHienTai.PhongBanID);

                    return query.Where(h => false);

                case Scope.CANHAN:
                    if (NguoiDungHienTai.NhanVienID != null)
                        return query.Where(h => h.NhanVienID == NguoiDungHienTai.NhanVienID);

                    return query.Where(h => false);

                default:
                    return query.Where(h => false);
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

        private async void btnXuatWord_Click(object sender, EventArgs e)
        {
            if (dgvHienThi.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hợp đồng cần in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy HopDongID từ dòng đang chọn
            DanhSachHopDong hopDongDangChon = (DanhSachHopDong)dgvHienThi.CurrentRow.DataBoundItem;

            SaveFileDialog hopThoaiLuu = new SaveFileDialog
            {
                Filter = "Tệp Word (*.docx)|*.docx",
                FileName = $"Hợp Đồng Lao Động - {hopDongDangChon.MaHopDong} của nhân viên {hopDongDangChon.HoVaTen}.docx"
            };

            if (hopThoaiLuu.ShowDialog() == DialogResult.OK)
            {
                string duongDanFileMau = Path.Combine(Application.StartupPath,"Templates", "HopDong_Template_v2.docx");

                await XuatHopDongRaWordEF(duongDanFileMau, hopThoaiLuu.FileName, hopDongDangChon.ID);
            }
        }

        private async Task XuatHopDongRaWordEF(string duongDanFileMau, string duongDanFileDich, int hopDongID)
        {
            try
            {
                if (!File.Exists(duongDanFileMau))
                {
                    MessageBox.Show($"Không tìm thấy file mẫu: {duongDanFileMau}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var hopDong = await context.HopDong
                    .Include(h => h.NhanVien)
                    .Include(h => h.NguoiKy)
                    .Include(h => h.NhanVien.ChucVu)
                    .Include(h => h.ChiTietPhuCapHopDong)
                        .ThenInclude(ct => ct.PhuCapHopDong)
                    .FirstOrDefaultAsync(h => h.ID == hopDongID);

                if (hopDong == null)
                {
                    MessageBox.Show($"Không tìm thấy hợp đồng có ID: {hopDongID}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Copy file mẫu
                File.Copy(duongDanFileMau, duongDanFileDich, true);

                using var taiLieuWord = WordprocessingDocument.Open(duongDanFileDich, true);
                var noiDungChinh = taiLieuWord.MainDocumentPart.Document.Body;

                // Tạo chuỗi phụ cấp
                string danhSachPhuCapText = "";
                foreach (var ct in hopDong.ChiTietPhuCapHopDong)
                {
                    if (ct.PhuCapHopDong != null)
                        danhSachPhuCapText += $"- {ct.PhuCapHopDong.TenPhuCap}: {ct.SoTien:N0} đ\n";
                }

                foreach (var doanVanBan in noiDungChinh.Descendants<WText>())
                {
                    string vanBanCu = doanVanBan.Text;

                    // Thay các trường cơ bản
                    vanBanCu = vanBanCu.Replace("{MaHopDong}", hopDong.MaHopDong);
                    vanBanCu = vanBanCu.Replace("{MaNhanVien}", hopDong.NhanVien?.MaNhanVien ?? "");
                    vanBanCu = vanBanCu.Replace("{HoVaTen}", hopDong.NhanVien?.HoVaTen ?? "");
                    vanBanCu = vanBanCu.Replace("{NgaySinh}", hopDong.NhanVien.NgaySinh.ToString("dd/MM/yyyy"));
                    vanBanCu = vanBanCu.Replace("{CCCD}", hopDong.NhanVien?.CCCD ?? "");
                    vanBanCu = vanBanCu.Replace("{DiaChi}", hopDong.NhanVien?.DiaChi ?? "");
                    vanBanCu = vanBanCu.Replace("{SoDienThoai}", hopDong.NhanVien?.SoDienThoai ?? "");
                    vanBanCu = vanBanCu.Replace("{TenChucVu}", hopDong.NhanVien?.ChucVu?.TenChucVu ?? "");
                    vanBanCu = vanBanCu.Replace("{GioCongChuanNgay}", hopDong.GioCongChuanNgay.ToString());
                    vanBanCu = vanBanCu.Replace("{GioCongChuanThang}", hopDong.GioCongChuanThang.ToString());
                    vanBanCu = vanBanCu.Replace("{LuongCoBan}", hopDong.LuongCoBan.ToString("N0"));
                    vanBanCu = vanBanCu.Replace("{LuongDongBaoHiem}", (hopDong.LuongDongBaoHiem ?? 0).ToString("N0"));
                    vanBanCu = vanBanCu.Replace("{ThamGiaBHXH}", hopDong.ThamGiaBHXH ? "Có" : "Không");
                    vanBanCu = vanBanCu.Replace("{NgayHomNay}", DateTime.Now.ToString("dd/MM/yyyy"));
                    vanBanCu = vanBanCu.Replace("{NgayBatDau}", hopDong.NgayBatDau.ToString("dd/MM/yyyy"));
                    vanBanCu = vanBanCu.Replace("{NgayKetThuc}", hopDong.NgayKetThuc.ToString("dd/MM/yyyy"));

                    // Thêm phụ cấp
                    vanBanCu = vanBanCu.Replace("{DanhSachPhuCap}", danhSachPhuCapText.Trim());


                    doanVanBan.Text = vanBanCu;
                }

                taiLieuWord.MainDocumentPart.Document.Save();

                MessageBox.Show($"Đã xuất hợp đồng ra file Word thành công!\n\nFile: {duongDanFileDich}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LogActionThongTin("Xuất Word hợp đồng", $"File: {duongDanFileDich}, Số bản ghi: {bindingSource.Count}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi khi xuất file Word:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

}
