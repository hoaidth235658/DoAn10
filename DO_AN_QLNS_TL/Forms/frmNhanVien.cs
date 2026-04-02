using ClosedXML.Excel;
using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using DocumentFormat.OpenXml.Wordprocessing;
using Krypton.Toolkit;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using static DO_AN_QLNS_TL.Forms.frmNhanVien;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using WinColor = System.Drawing.Color;
using WinFont = System.Drawing.Font;

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmNhanVien : baseForm, IHandleShortcut
    {
        public frmNhanVien()
        {
            InitializeComponent();
        }
        QLNS_TLContext context = new QLNS_TLContext();
        bool xuLyThem = false;
        int id;
        string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
        BindingSource bindingSource = new BindingSource();
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "NHANVIEN";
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

        // Chuẩn bị biến hỗ trợ zoom ảnh
        float zoomFactor = 1.0f;
        const float ZOOM_STEP = 0.1f;
        const float ZOOM_MAX = 3.0f;
        const float ZOOM_MIN = 0.3f;

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnThoat.Enabled = giaTri;
            txtMaNhanVien.Enabled = giaTri;
            txtHoVaTen.Enabled = giaTri;
            cboGioiTinh.Enabled = giaTri;
            dtNgaySinh.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;
            txtEmail.Enabled = giaTri;
            txtSoDienThoai.Enabled = giaTri;
            txtCCCD.Enabled = giaTri;
            dtNgayVaoLam.Enabled = giaTri;
            cboPhongBan.Enabled = giaTri;
            cboChucVu.Enabled = giaTri;
            txtSoTaiKhoan.Enabled = giaTri;
            cboNganHang.Enabled = giaTri;

            grpTimKiem.Enabled = !giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnThem.Enabled = !giaTri;
            btnThem.Enabled = !giaTri;
            picZoomIn.Enabled = !giaTri;
            picZoomOut.Enabled = !giaTri;
            picXoayAnh.Enabled = !giaTri;
            picXoaAnh.Enabled = !giaTri;
        }
        private void LayPhongBanVaoComboBox()
        {
            Scope scope = phanQuyenHelper.GetScope(context, "NHANVIEN");

            NhanVien nvHienTai = null;
            if (NguoiDungHienTai.NhanVienID != null)
            {
                nvHienTai = context.NhanVien
                    .AsNoTracking()
                    .FirstOrDefault(x => x.ID == NguoiDungHienTai.NhanVienID);
            }

            var queryPhongBan = context.PhongBan.AsQueryable();

            switch (scope)
            {
                case Scope.TATCA:
                    break;

                case Scope.PHONGBAN:
                case Scope.CANHAN:
                    if (nvHienTai?.PhongBanID != null)
                    {
                        int pbID = nvHienTai.PhongBanID;
                        queryPhongBan = queryPhongBan.Where(pb => pb.ID == pbID);
                    }
                    else
                    {
                        queryPhongBan = queryPhongBan.Where(pb => false);
                    }
                    break;

                default:
                    queryPhongBan = queryPhongBan.Where(pb => false);
                    break;
            }

            var list = queryPhongBan
                .Select(pb => new
                {
                    pb.ID,
                    pb.TenPhongBan
                })
                .ToList();

            cboPhongBan.DataSource = queryPhongBan.ToList();
            cboPhongBan.DisplayMember = "TenPhongBan";
            cboPhongBan.ValueMember = "ID";
            cboPhongBan.SelectedIndex = -1;

            // Load dữ liệu cho ComboBox Lọc Phòng Ban
            cboLocPhongBan.DataSource = queryPhongBan.ToList();
            cboLocPhongBan.DisplayMember = "TenPhongBan";
            cboLocPhongBan.ValueMember = "ID";
            cboLocPhongBan.SelectedIndex = -1;
        }
        private void LayChucVuVaoComboBox()
        {
            //Load dữ liệu cho ComboBox Chức Vụ
            var queryChucVu = context.ChucVu;
            cboChucVu.DataSource = queryChucVu.ToList();
            cboChucVu.DisplayMember = "TenChucVu";
            cboChucVu.ValueMember = "ID";
            cboChucVu.SelectedIndex = -1;

            // Load dữ liệu cho ComboBox Lọc Chức Vụ
            cboLocChucVu.DataSource = queryChucVu.ToList();
            cboLocChucVu.DisplayMember = "TenChucVu";
            cboLocChucVu.ValueMember = "ID";
            cboLocChucVu.SelectedIndex = -1;
        }
        private void LayNganHangVaoComboBox()
        {
            // Load dữ liệu cho ComboBox Ngân Hàng
            cboNganHang.DataSource = context.NganHang.ToList();
            cboNganHang.DisplayMember = "TenVietTat";
            cboNganHang.ValueMember = "ID";
            cboNganHang.SelectedIndex = -1;
        }
        private void LayTrangThaiVaoComboBox()
        {
            // Load dữ liệu cho ComboBox Trạng Thái
            var list = Enum.GetValues(typeof(TrangThaiNhanVien))
               .Cast<TrangThaiNhanVien>()
               .Select(x => new
               {
                   Value = (int)x,
                   Text = enumHelper.GetEnumDescription(x)
               })
               .ToList();
            cboTrangThai.DataSource = list;
            cboTrangThai.DisplayMember = "Text";
            cboTrangThai.ValueMember = "Value";

            // Load dữ liệu cho ComboBox Lọc Trạng Thái
            var list2 = Enum.GetValues(typeof(TrangThaiNhanVien))
               .Cast<TrangThaiNhanVien>()
               .Select(x => new
               {
                   Value = (int)x,
                   Text = enumHelper.GetEnumDescription(x)
               })
               .ToList();
            cboLocTrangThai.DataSource = list2;
            cboLocTrangThai.DisplayMember = "Text";
            cboLocTrangThai.ValueMember = "Value";
            cboLocTrangThai.SelectedIndex = -1;
        }
        private void LayGioiTinhVaoComboBox()
        {
            // Load dữ liệu cho ComboBox Giới tính
            var list = Enum.GetValues(typeof(GioiTinh))
               .Cast<GioiTinh>()
               .Select(x => new
               {
                   Value = (int)x,
                   Text = enumHelper.GetEnumDescription(x)
               })
               .ToList();
            cboGioiTinh.DataSource = list;
            cboGioiTinh.DisplayMember = "Text";
            cboGioiTinh.ValueMember = "Value";
        }
        private bool kiemTraTrungMaNhanVien(string maNhanVien)
        {
            if (!xuLyThem)
            {
                int idHienTai = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["NhanVienID"].Value.ToString());
                var nhanVienHienTai = context.NhanVien.Find(idHienTai);
                if (nhanVienHienTai != null && nhanVienHienTai.MaNhanVien == maNhanVien)
                {
                    return false;
                }
            }
            int count = context.NhanVien.Count(nv => nv.MaNhanVien == maNhanVien);
            return count > 0;
        }
        private bool kiemTraTrungSoDienThoai(string soDienThoai)
        {
            if (!xuLyThem)
            {
                int idHienTai = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["NhanVienID"].Value.ToString());
                var nhanVienHienTai = context.NhanVien.Find(idHienTai);
                if (nhanVienHienTai != null && nhanVienHienTai.SoDienThoai == soDienThoai)
                {
                    return false;
                }
            }
            int count = context.NhanVien.Count(nv => nv.SoDienThoai == soDienThoai);
            return count > 0;
        }
        private bool kiemTraTrungCCCD(string cccd)
        {
            if (!xuLyThem)
            {
                int idHienTai = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["NhanVienID"].Value.ToString());
                var nhanVienHienTai = context.NhanVien.Find(idHienTai);
                if (nhanVienHienTai != null && nhanVienHienTai.CCCD == cccd)
                {
                    return false;
                }
            }
            int count = context.NhanVien.Count(nv => nv.CCCD == cccd);
            return count > 0;
        }
        private bool kiemTraTrungSoTaiKhoan(string soTaiKhoan)
        {
            if (!xuLyThem)
            {
                int idHienTai = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["NhanVienID"].Value.ToString());
                var nhanVienHienTai = context.NhanVien.Find(idHienTai);
                if (nhanVienHienTai != null && nhanVienHienTai.SoTaiKhoan == soTaiKhoan)
                {
                    return false;
                }
            }
            int count = context.NhanVien.Count(nv => nv.SoTaiKhoan == soTaiKhoan);
            return count > 0;
        }
        private bool kiemTraTrungEmail(string email)
        {
            if (!xuLyThem)
            {
                int idHienTai = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["NhanVienID"].Value.ToString());
                var nhanVienHienTai = context.NhanVien.Find(idHienTai);
                if (nhanVienHienTai != null && nhanVienHienTai.Email == email)
                {
                    return false;
                }
            }
            int count = context.NhanVien.Count(nv => nv.Email == email);
            return count > 0;
        }
        private bool kiemTraTrungTruongPhong(int phongBanID, int chucVuID)
        {
            var idTruongPhong = context.ChucVu
                .Where(cv => cv.MaChucVu == "TRUONG_PHONG")
                .Select(cv => cv.ID)
                .FirstOrDefault();

            if (chucVuID != idTruongPhong)
                return false;

            if (!xuLyThem)
            {
                int idHienTai = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["NhanVienID"].Value);

                var ketQuaSua = context.NhanVien.Any(nv =>
                                nv.PhongBanID == phongBanID &&
                                nv.ChucVuID == idTruongPhong &&
                                nv.ID != idHienTai);
                return ketQuaSua;
            }
            var ketQuaThem = context.NhanVien.Any(nv =>
                                nv.PhongBanID == phongBanID &&
                                nv.ChucVuID == idTruongPhong);
            return ketQuaThem;
        }
        private bool kiemTraNgayVaoLamHopLe(DateTime ngayVaoLam, DateTime ngaySinh)
        {
            int tuoi = ngayVaoLam.Year - ngaySinh.Year;
            if (ngayVaoLam < ngaySinh.AddYears(tuoi))
            {
                tuoi--;
            }
            return tuoi >= 18;
        }
        private bool kiemTraSoDienThoaiHopLe(string soDienThoai)
        {
            return Regex.IsMatch(soDienThoai, @"^\d{10}$");
        }
        private bool kiemTraCCCDHopLe(string soDienThoai)
        {
            return Regex.IsMatch(soDienThoai, @"^\d{12}$");
        }
        public bool KiemTraEmailHopLe(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return System.Text.RegularExpressions.Regex.IsMatch(email, pattern);
        }
        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            dgvHienThi.AutoGenerateColumns = false;

            // Load combobox
            LayPhongBanVaoComboBox();
            LayChucVuVaoComboBox();
            LayNganHangVaoComboBox();
            LayTrangThaiVaoComboBox();
            LayGioiTinhVaoComboBox();

            picHinhAnh.Image = Properties.Resources.anh_the;
            picHinhAnh.Parent = pnAnh;

            BatTatChucNang(false);

           // Lấy danh sách Nhân viên
            var query = context.NhanVien
                .AsNoTracking();

            // áp scope 
            query = ApplyScopeNhanVien(query);

            // Select dữ liệu
            var nv = query.Select(r => new DanhSachNhanVien
            {
                ID = r.ID,
                MaNhanVien = r.MaNhanVien,
                HoVaTen = r.HoVaTen,
                GioiTinh = (int)r.GioiTinh,
                GioiTinhText = enumHelper.GetEnumDescription(r.GioiTinh),
                NgaySinh = r.NgaySinh,
                DiaChi = r.DiaChi,
                Email = r.Email,
                SoDienThoai = r.SoDienThoai,
                CCCD = r.CCCD,
                NgayVaoLam = r.NgayVaoLam,
                TrangThai = (int)r.TrangThai,
                TrangThaiText = enumHelper.GetEnumDescription(r.TrangThai),

                PhongBanID = r.PhongBanID,
                TenPhongBan = r.PhongBan != null ? r.PhongBan.TenPhongBan : "",

                ChucVuID = r.ChucVuID,
                TenChucVu = r.ChucVu != null ? r.ChucVu.TenChucVu : "",

                NganHangID = r.NganHangID,
                TenNganHang = r.NganHang != null ? r.NganHang.TenVietTat : "",

                SoTaiKhoan = r.SoTaiKhoan,
                HinhAnh = r.HinhAnh,
                HinhAnhThumb = null
            }).ToList();

            // Load thumbnail sau
            foreach (var item in nv)
            {
                item.HinhAnhThumb = LoadThumbnail(item.HinhAnh);
            }

            bindingSource.DataSource = nv;
            dgvHienThi.DataSource = bindingSource;

            // Binding
            txtMaNhanVien.DataBindings.Clear();
            txtMaNhanVien.DataBindings.Add("Text", bindingSource, "MaNhanVien", false, DataSourceUpdateMode.Never);

            txtHoVaTen.DataBindings.Clear();
            txtHoVaTen.DataBindings.Add("Text", bindingSource, "HoVaTen", false, DataSourceUpdateMode.Never);

            cboGioiTinh.DataBindings.Clear();
            cboGioiTinh.DataBindings.Add("SelectedValue", bindingSource, "GioiTinh", false, DataSourceUpdateMode.Never);

            dtNgaySinh.DataBindings.Clear();
            dtNgaySinh.DataBindings.Add("Value", bindingSource, "NgaySinh", false, DataSourceUpdateMode.Never);

            txtDiaChi.DataBindings.Clear();
            txtDiaChi.DataBindings.Add("Text", bindingSource, "DiaChi", false, DataSourceUpdateMode.Never);

            txtEmail.DataBindings.Clear();
            txtEmail.DataBindings.Add("Text", bindingSource, "Email", false, DataSourceUpdateMode.Never);

            txtSoDienThoai.DataBindings.Clear();
            txtSoDienThoai.DataBindings.Add("Text", bindingSource, "SoDienThoai", false, DataSourceUpdateMode.Never);

            txtCCCD.DataBindings.Clear();
            txtCCCD.DataBindings.Add("Text", bindingSource, "CCCD", false, DataSourceUpdateMode.Never);

            dtNgayVaoLam.DataBindings.Clear();
            dtNgayVaoLam.DataBindings.Add("Value", bindingSource, "NgayVaoLam", false, DataSourceUpdateMode.Never);

            cboTrangThai.DataBindings.Clear();
            cboTrangThai.DataBindings.Add("SelectedValue", bindingSource, "TrangThai", false, DataSourceUpdateMode.Never);

            cboPhongBan.DataBindings.Clear();
            cboPhongBan.DataBindings.Add("SelectedValue", bindingSource, "PhongBanID", false, DataSourceUpdateMode.Never);

            cboChucVu.DataBindings.Clear();
            cboChucVu.DataBindings.Add("SelectedValue", bindingSource, "ChucVuID", false, DataSourceUpdateMode.Never);

            cboNganHang.DataBindings.Clear();
            cboNganHang.DataBindings.Add("SelectedValue", bindingSource, "NganHangID", false, DataSourceUpdateMode.Never);

            txtSoTaiKhoan.DataBindings.Clear();
            txtSoTaiKhoan.DataBindings.Add("Text", bindingSource, "SoTaiKhoan", false, DataSourceUpdateMode.Never);

            // Tree + thống kê
            LoadTreeNhanVien();
            LoadTinhTrangNhanSu();

            radMaNhanVien.Checked = true;

            // clear error
            errMaNhanVien.Clear();
            errHoVaTen.Clear();
            errGioiTinh.Clear();
            errNgaySinh.Clear();
            errDiaChi.Clear();
            errEmail.Clear();
            errSoDienThoai.Clear();
            errCCCD.Clear();
            errNgayVaoLam.Clear();
            errChucVu.Clear();
            errPhongBan.Clear();
            errNganHang.Clear();
            errSoTaiKhoan.Clear();
            errLocPhongBan.Clear();
            errTimKiem.Clear();

            // áp quyền UI
            phanQuyenHelper.ApDungQuyen(this, context, "NHANVIEN");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            BatTatChucNang(true);
            xuLyThem = true;
            txtMaNhanVien.Clear();
            txtHoVaTen.Clear();
            cboGioiTinh.SelectedIndex = 0;
            dtNgaySinh.Value = DateTime.Now;
            txtDiaChi.Clear();
            txtEmail.Clear();
            txtSoDienThoai.Clear();
            txtCCCD.Clear();
            txtSoTaiKhoan.Clear();
            dtNgayVaoLam.Value = DateTime.Now;
            cboPhongBan.SelectedIndex = -1;
            cboChucVu.SelectedIndex = -1;
            cboNganHang.SelectedIndex = -1;
            cboTrangThai.SelectedValue = (int)TrangThaiNhanVien.ChoKyHopDong;
            picHinhAnh.Image = Properties.Resources.anh_the;
            btnThemAnh.Enabled = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            BatTatChucNang(true);
            xuLyThem = false;
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["NhanVienID"].Value.ToString());
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            bool kiemTra = true;
            // Đoạn 1 - kiểm tra rỗng
            if (string.IsNullOrWhiteSpace(txtMaNhanVien.Text))
            {
                errMaNhanVien.SetError(txtMaNhanVien, "Vui lòng nhập mã nhân viên!");
                kiemTra = false;
            }
            else
            {
                errMaNhanVien.Clear();
            }

            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text))
            {
                errHoVaTen.SetError(txtHoVaTen, "Vui lòng nhập họ và tên nhân viên!");
                kiemTra = false;
            }
            else
            {
                errHoVaTen.Clear();
            }

            if (string.IsNullOrWhiteSpace(cboGioiTinh.Text))
            {
                errGioiTinh.SetError(cboGioiTinh, "Vui lòng chọn giới tính!");
                kiemTra = false;
            }
            else
            {
                errGioiTinh.Clear();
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

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                errEmail.SetError(txtEmail, "Vui lòng nhập email!");
                kiemTra = false;
            }
            else
            {
                errEmail.Clear();
            }

            if (string.IsNullOrWhiteSpace(txtSoDienThoai.Text))
            {
                errSoDienThoai.SetError(txtSoDienThoai, "Vui lòng nhập số điện thoại!");
                kiemTra = false;
            }
            else
            {
                errSoDienThoai.Clear();
            }

            if (string.IsNullOrWhiteSpace(txtCCCD.Text))
            {
                errCCCD.SetError(txtCCCD, "Vui lòng nhập CCCD!");
                kiemTra = false;
            }
            else
            {
                errCCCD.Clear();
            }

            if (string.IsNullOrWhiteSpace(cboChucVu.Text))
            {
                errChucVu.SetError(cboChucVu, "Vui lòng chọn chức vụ!");
                kiemTra = false;
            }
            else
            {
                errChucVu.Clear();
            }

            if (string.IsNullOrWhiteSpace(cboPhongBan.Text))
            {
                errPhongBan.SetError(cboPhongBan, "Vui lòng chọn phòng ban!");
                kiemTra = false;
            }
            else
            {
                errPhongBan.Clear();
            }

            if (string.IsNullOrWhiteSpace(cboNganHang.Text))
            {
                errNganHang.SetError(cboNganHang, "Vui lòng chọn ngân hàng!");
                kiemTra = false;
            }
            else
            {
                errNganHang.Clear();
            }

            if (string.IsNullOrWhiteSpace(txtSoTaiKhoan.Text))
            {
                errSoTaiKhoan.SetError(txtSoTaiKhoan, "Vui lòng nhập số tài khoản!");
                kiemTra = false;
            }
            else
            {
                errSoTaiKhoan.Clear();
            }
            if (!kiemTra)
            {
                return;
            }
            // Đoạn 2 - Kiểm tra ngày sinh
            if (dtNgaySinh.Value.Date >= DateTime.Today)
            {
                errNgaySinh.SetError(dtNgaySinh, "Ngày sinh không hợp lệ!");
                kiemTra = false;
            }
            else
            {
                errNgaySinh.Clear();
            }
            if (dtNgayVaoLam.Value <= dtNgaySinh.Value)
            {
                errNgayVaoLam.SetError(dtNgayVaoLam, "Ngày vào làm không hợp lệ!");
                kiemTra = false;
            }
            else
            {
                errNgayVaoLam.Clear();
            }

            if(!kiemTra)
            {
                return;
            } 
            
            // Đoạn 3 - kiểm tra logic
            if (kiemTraTrungMaNhanVien(txtMaNhanVien.Text))
            {
                errMaNhanVien.SetError(txtMaNhanVien, "Mã nhân viên đã tồn tại!");
                kiemTra = false;
            }
            else
            {
                errMaNhanVien.Clear();
            }
            if (kiemTraTrungSoDienThoai(txtSoDienThoai.Text))
            {
                errSoDienThoai.SetError(txtSoDienThoai, "Số điện thoại đã tồn tại!");
                kiemTra = false;
            }
            else
            {
                errSoDienThoai.Clear();
            }
            if (!kiemTraSoDienThoaiHopLe(txtSoDienThoai.Text))
            {
                errSoDienThoai.SetError(txtSoDienThoai, "Số điện thoại phải đủ 10 số và không chứa chữ cái hoặc ký tự đặc biệt");
                kiemTra = false;
            }
            else
            {
                errSoDienThoai.Clear();
            }

            if (kiemTraTrungCCCD(txtCCCD.Text))
            {
                errCCCD.SetError(txtCCCD, "CCCD đã tồn tại!");
                kiemTra = false;
            }
            else
            {
                errCCCD.Clear();
            }
            if (!kiemTraCCCDHopLe(txtCCCD.Text))
            {
                errCCCD.SetError(txtCCCD, "CCCD phải đủ 12 số và không chứa chữ cái hoặc ký tự đặc biệt");
                kiemTra = false;
            }
            else
            {
                errCCCD.Clear();
            }

            if (kiemTraTrungSoTaiKhoan(txtSoTaiKhoan.Text))
            {
                errSoTaiKhoan.SetError(txtSoTaiKhoan, "Số tài khoản đã tồn tại!");
                kiemTra = false;
            }
            else
            {
                errSoTaiKhoan.Clear();
            }
            if (kiemTraTrungEmail(txtEmail.Text))
            {
                errEmail.SetError(txtEmail, "Email đã tồn tại!");
                kiemTra = false;
            }
            else
            {
                errEmail.Clear();
            }
            if (!KiemTraEmailHopLe(txtEmail.Text))
            {
                errEmail.SetError(txtEmail, "Email không hợp lệ!");
                kiemTra = false;
            }
            else
            {
                errEmail.Clear();
            }
            

            if (kiemTraTrungTruongPhong(Convert.ToInt32(cboPhongBan.SelectedValue), Convert.ToInt32(cboChucVu.SelectedValue)))
            {
                errPhongBan.SetError(cboPhongBan, "Phòng " + cboPhongBan.Text + " đã có trưởng phòng!");
                kiemTra = false;
            }
            else
            {
                errPhongBan.Clear();
            }
            if (!kiemTraNgayVaoLamHopLe(dtNgayVaoLam.Value, dtNgaySinh.Value))
            {
                errNgayVaoLam.SetError(dtNgayVaoLam, "Ngày vào làm không hợp lệ! Nhân viên phải đủ 18 tuổi khi vào làm.");
                kiemTra = false;
            }
            else
            {
                errNgayVaoLam.Clear();
            }
            if (kiemTra)
            {
                if (xuLyThem)
                {
                    NhanVien nv = new NhanVien();
                    nv.MaNhanVien = txtMaNhanVien.Text;
                    nv.HoVaTen = txtHoVaTen.Text;
                    nv.GioiTinh = (GioiTinh)Convert.ToInt32(cboGioiTinh.SelectedValue); 
                    nv.NgaySinh = dtNgaySinh.Value;
                    nv.DiaChi = txtDiaChi.Text;
                    nv.Email = txtEmail.Text;
                    nv.SoDienThoai = txtSoDienThoai.Text;
                    nv.CCCD = txtCCCD.Text;
                    nv.TrangThai = (TrangThaiNhanVien)Convert.ToInt32(cboTrangThai.SelectedValue);
                    nv.NgayVaoLam = dtNgayVaoLam.Value;
                    nv.ChucVuID = Convert.ToInt32(cboChucVu.SelectedValue);
                    nv.PhongBanID = Convert.ToInt32(cboPhongBan.SelectedValue);
                    nv.NganHangID = Convert.ToInt32(cboNganHang.SelectedValue);
                    nv.SoTaiKhoan = txtSoTaiKhoan.Text;

                    context.NhanVien.Add(nv);

                    context.SaveChanges();
                    LogActionThongTin("Thêm nhân viên", $"Nhân viên mới: {nv.HoVaTen} ({nv.MaNhanVien}), ID: {nv.ID}");
                }
                else
                {
                    NhanVien nv = context.NhanVien.Find(id);
                    if (nv != null)
                    {
                        string oldInfo = $"MaNV: {nv.MaNhanVien}, Ten: {nv.HoVaTen}, Email: {nv.Email}, SDT: {nv.SoDienThoai}";

                        nv.MaNhanVien = txtMaNhanVien.Text;
                        nv.HoVaTen = txtHoVaTen.Text;
                        nv.GioiTinh = (GioiTinh)Convert.ToInt32(cboGioiTinh.SelectedValue);
                        nv.NgaySinh = dtNgaySinh.Value;
                        nv.DiaChi = txtDiaChi.Text;
                        nv.Email = txtEmail.Text;
                        nv.SoDienThoai = txtSoDienThoai.Text;
                        nv.CCCD = txtCCCD.Text;
                        nv.TrangThai = (TrangThaiNhanVien)Convert.ToInt32(cboTrangThai.SelectedValue);
                        nv.NgayVaoLam = dtNgayVaoLam.Value;
                        nv.ChucVuID = Convert.ToInt32(cboChucVu.SelectedValue);
                        nv.PhongBanID = Convert.ToInt32(cboPhongBan.SelectedValue);
                        nv.NganHangID = Convert.ToInt32(cboNganHang.SelectedValue);
                        nv.SoTaiKhoan = txtSoTaiKhoan.Text;
                        context.NhanVien.Update(nv);
                        LogActionThongTin("Sửa nhân viên", $"Nhân viên ID {nv.ID} đã được sửa. Thông tin cũ: {oldInfo}, Thông tin mới: MaNV: {nv.MaNhanVien}, Ten: {nv.HoVaTen}, Email: {nv.Email}, SDT: {nv.SoDienThoai}");
                    }
                    context.SaveChanges();

                }

                frmNhanVien_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;

                // Lấy ID nhân viên đang chọn
                int id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["NhanVienID"].Value);

                var nv = context.NhanVien.FirstOrDefault(n => n.ID == id);
                if (nv == null)
                {
                    MessageBox.Show("Nhân viên không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Kiểm tra điều kiện xóa: đã nghỉ >=5 năm hoặc chờ ký
                bool daNghi5Nam = context.HopDong
                    .Where(h => h.NhanVienID == nv.ID)
                    .All(h => h.NgayKetThuc <= DateTime.Now.AddYears(-5));

                bool choKyHopDong = nv.TrangThai == TrangThaiNhanVien.ChoKyHopDong;

                if (!daNghi5Nam && !choKyHopDong)
                {
                    MessageBox.Show("Chỉ có thể xóa nhân viên đã nghỉ việc >= 5 năm hoặc đang ở trạng thái chờ ký hợp đồng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Xác nhận
                if (MessageBox.Show($"Bạn có chắc chắn muốn xóa nhân viên {nv.HoVaTen} ({nv.MaNhanVien}) không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                //  Xóa bảng con theo ID để tránh load nhiều 
                // ChamCong
                var ccIDs = context.ChamCong.Where(c => c.NhanVienID == nv.ID).Select(c => c.ID).ToList();
                context.ChamCong.RemoveRange(ccIDs.Select(id => new ChamCong { ID = id }));

                // HopDong + BangLuongChiTiet + ChiTietPhuCapHopDong
                var hopDongIDs = context.HopDong.Where(h => h.NhanVienID == nv.ID).Select(h => h.ID).ToList();
                if (hopDongIDs.Any())
                {
                    var blcIDs = context.BangLuongChiTiet.Where(b => hopDongIDs.Contains(b.HopDongID))
                                                        .Select(b => b.ID).ToList();
                    var pccIDs = context.ChiTietPhuCapHopDong.Where(p => hopDongIDs.Contains(p.HopDongID))
                                                             .Select(p => p.ID).ToList();

                    context.BangLuongChiTiet.RemoveRange(blcIDs.Select(id => new BangLuongChiTiet { ID = id }));
                    context.ChiTietPhuCapHopDong.RemoveRange(pccIDs.Select(id => new ChiTietPhuCapHopDong { ID = id }));
                    context.HopDong.RemoveRange(hopDongIDs.Select(id => new HopDong { ID = id }));
                }

                // Các bảng con khác
                var tdIDs = context.TrinhDoHocVan.Where(t => t.NhanVienID == nv.ID).Select(t => t.ID).ToList();
                var ccIDs2 = context.ChungChi.Where(c => c.NhanVienID == nv.ID).Select(c => c.ID).ToList();
                var qhIDs = context.QuanHeGiaDinh.Where(q => q.NhanVienID == nv.ID).Select(q => q.ID).ToList();
                var tkIDs = context.TaiKhoan.Where(t => t.NhanVienID == nv.ID).Select(t => t.ID).ToList();
                var thuongIDs = context.Thuong.Where(t => t.NhanVienID == nv.ID).Select(t => t.ID).ToList();
                var khauTruIDs = context.KhauTru.Where(k => k.NhanVienID == nv.ID).Select(k => k.ID).ToList();
                var nghiIDs = context.ThongTinNghi.Where(t => t.NhanVienID == nv.ID).Select(t => t.ID).ToList();

                context.TrinhDoHocVan.RemoveRange(tdIDs.Select(id => new TrinhDoHocVan { ID = id }));
                context.ChungChi.RemoveRange(ccIDs2.Select(id => new ChungChi { ID = id }));
                context.QuanHeGiaDinh.RemoveRange(qhIDs.Select(id => new QuanHeGiaDinh { ID = id }));
                context.TaiKhoan.RemoveRange(tkIDs.Select(id => new TaiKhoan { ID = id }));
                context.Thuong.RemoveRange(thuongIDs.Select(id => new Thuong { ID = id }));
                context.KhauTru.RemoveRange(khauTruIDs.Select(id => new KhauTru { ID = id }));
                context.ThongTinNghi.RemoveRange(nghiIDs.Select(id => new ThongTinNghi { ID = id }));

                // Xóa nhân viên
                context.NhanVien.Remove(new NhanVien { ID = nv.ID });
                context.SaveChanges();

                // Log
                LogActionCanhBao("Xóa nhân viên", $"Nhân viên đã xóa: {nv.HoVaTen} ({nv.MaNhanVien}), ID: {nv.ID}");

                // Load lại form
                frmNhanVien_Load(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default; 
            }
        }
        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmNhanVien_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }
        private Image LoadThumbnail(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return null;

            string path = Path.Combine(imagesFolder, fileName);
            if (!File.Exists(path))
                return null;

            using (var img = Image.FromFile(path))
            {
                return new Bitmap(img, 24, 24);
            }
        }

        private void btnThemAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Cập nhật hình ảnh nhân viên";
            openFileDialog.Filter = "Tập tin hình ảnh|*.jpg;*jpeg;*.png;*.gif;*.bmp";
            openFileDialog.Multiselect = false;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }
                string ext = Path.GetExtension(openFileDialog.FileName);
                string fileName = Guid.NewGuid().ToString() + ext;
                string fileSavePath = Path.Combine(imagesFolder, fileName);

                File.Copy(openFileDialog.FileName, fileSavePath, true);


                id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["NhanVienID"].Value.ToString());
                NhanVien nv = context.NhanVien.Find(id);
                if (nv != null)
                {
                    nv.HinhAnh = fileName;
                    context.NhanVien.Update(nv);
                }

                context.SaveChanges();
                frmNhanVien_Load(sender, e);
            }
        }

        // Cập nhật nút Thêm/Đổi ảnh dựa trên trạng thái hình ảnh
        private void CapNhatNutDoiAnh(string hinhAnh)
        {
            btnThemAnh.Text = string.IsNullOrWhiteSpace(hinhAnh) ? "Thêm ảnh" : "Đổi ảnh";
        }
        private void LoadAnhNhanVien(string tenAnh)
        {
            picHinhAnh.Image?.Dispose();
            picHinhAnh.Image = null;

            if (string.IsNullOrWhiteSpace(tenAnh))
            {
                picHinhAnh.Image = Properties.Resources.anh_the;
                return;
            }

            string path = Path.Combine(imagesFolder, tenAnh);
            if (!File.Exists(path))
            {
                picHinhAnh.Image = Properties.Resources.anh_the;
                return;
            }

            byte[] bytes = File.ReadAllBytes(path);
            using (var ms = new MemoryStream(bytes))
            {
                picHinhAnh.Image = Image.FromStream(ms);
            }
        }
        private void dgvHienThi_SelectionChanged(object sender, EventArgs e)
        {
            if (bindingSource.Current == null) return;

            var nv = bindingSource.Current as DanhSachNhanVien;
            if (nv == null) return;

            CapNhatNutDoiAnh(nv.HinhAnh);
            LoadAnhNhanVien(nv.HinhAnh);
        }

        private void picXoaAnh_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa ảnh không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["NhanVienID"].Value.ToString());
                NhanVien nv = context.NhanVien.Find(id);
                if (nv != null)
                {
                    nv.HinhAnh = null;
                    context.NhanVien.Update(nv);
                }
                context.SaveChanges();
                frmNhanVien_Load(sender, e);
            }

        }

        private void picXoayAnh_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current == null) return;

            var nv = bindingSource.Current as DanhSachNhanVien;
            if (nv == null) return;

            if (string.IsNullOrWhiteSpace(nv.HinhAnh)) return;

            string path = Path.Combine(imagesFolder, nv.HinhAnh);
            if (!File.Exists(path)) return;

            byte[] bytes = File.ReadAllBytes(path);
            using (var ms = new MemoryStream(bytes))
            using (var img = Image.FromStream(ms))
            {
                img.RotateFlip(RotateFlipType.Rotate90FlipNone);
                img.Save(path);
            }

            LoadAnhNhanVien(nv.HinhAnh);
        }
        private void ApDungZoom()
        {
            if (picHinhAnh.Image == null) return;

            picHinhAnh.Width = (int)(pnAnh.Width * zoomFactor);
            picHinhAnh.Height = (int)(pnAnh.Height * zoomFactor);
        }

        private void picZoomIn_Click(object sender, EventArgs e)
        {
            if (zoomFactor >= ZOOM_MAX) return;

            zoomFactor += ZOOM_STEP;
            ApDungZoom();
        }

        private void picZoomOut_Click(object sender, EventArgs e)
        {
            if (zoomFactor <= ZOOM_MIN) return;

            zoomFactor -= ZOOM_STEP;
            ApDungZoom();
        }

        private void picXoaAnh_MouseEnter(object sender, EventArgs e)
        {
            picXoaAnh.BackColor = WinColor.Bisque;
            picXoaAnh.Cursor = Cursors.Hand;
        }

        private void picXoayAnh_MouseEnter(object sender, EventArgs e)
        {
            picXoayAnh.BackColor = WinColor.Bisque;
            picXoayAnh.Cursor = Cursors.Hand;
        }

        private void picZoomOut_MouseEnter(object sender, EventArgs e)
        {
            picZoomOut.BackColor = WinColor.Bisque;
            picZoomOut.Cursor = Cursors.Hand;
        }

        private void picZoomIn_MouseEnter(object sender, EventArgs e)
        {
            picZoomIn.BackColor = WinColor.Bisque;
            picZoomIn.Cursor = Cursors.Hand;
        }

        private void picXoaAnh_MouseLeave(object sender, EventArgs e)
        {
            picXoaAnh.BackColor = WinColor.Transparent;
        }

        private void picXoayAnh_MouseLeave(object sender, EventArgs e)
        {
            picXoayAnh.BackColor = WinColor.Transparent;
        }

        private void picZoomOut_MouseLeave(object sender, EventArgs e)
        {
            picZoomOut.BackColor = WinColor.Transparent;
        }

        private void picZoomIn_MouseLeave(object sender, EventArgs e)
        {
            picZoomIn.BackColor = WinColor.Transparent;
        }

        private void LoadTreeNhanVien()
        {
            tvNhanVien.Nodes.Clear();

            TreeNode root = new TreeNode("CÔNG TY");
            root.ImageIndex = 0;
            root.SelectedImageIndex = 0;

            // Lấy nhân viên đã scope
            var nhanVien = ApplyScopeNhanVien(context.NhanVien)
                .Include(nv => nv.ChucVu)
                .AsNoTracking()
                .ToList();

            var phongBans = context.PhongBan
                .AsNoTracking()
                .ToList();

            foreach (var pb in phongBans)
            {
                TreeNode nodePhong = new TreeNode(pb.TenPhongBan);
                nodePhong.Tag = pb.ID;
                nodePhong.ImageIndex = 1;
                nodePhong.SelectedImageIndex = 1;

                // lọc nhân viên theo phòng
                var dsNV = nhanVien.Where(nv => nv.PhongBanID == pb.ID).ToList();

                // trưởng phòng
                var truongPhong = dsNV.FirstOrDefault(nv => nv.ChucVu?.MaChucVu == "TRUONG_PHONG");

                if (truongPhong != null)
                {
                    TreeNode nodeTP = new TreeNode($"{truongPhong.MaNhanVien} - {truongPhong.HoVaTen} (Trưởng phòng)");
                    nodeTP.Tag = truongPhong.ID;
                    nodeTP.ImageIndex = 3;
                    nodeTP.SelectedImageIndex = 3;
                    nodeTP.NodeFont = new WinFont(tvNhanVien.Font, FontStyle.Bold);

                    nodePhong.Nodes.Add(nodeTP);
                }

                // nhân viên còn lại
                foreach (var nv in dsNV.Where(nv => truongPhong == null || nv.ID != truongPhong.ID))
                {
                    TreeNode nodeNV = new TreeNode($"{nv.MaNhanVien} - {nv.HoVaTen}");
                    nodeNV.Tag = nv.ID;
                    nodeNV.ImageIndex = 2;
                    nodeNV.SelectedImageIndex = 2;

                    nodePhong.Nodes.Add(nodeNV);
                }

                // chỉ add nếu có nhân viên
                if (nodePhong.Nodes.Count > 0)
                {
                    root.Nodes.Add(nodePhong);
                }
            }

            tvNhanVien.Nodes.Add(root);
            root.Expand();
        }

        private void tvNhanVien_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Level == 2)
            {
                int nhanVienId = (int)e.Node.Tag;

                var nv = context.NhanVien
                    .AsNoTracking()
                    .FirstOrDefault(x => x.ID == nhanVienId);

                if (nv == null) return;

                txtMaNhanVien.Text = nv.MaNhanVien;
                txtHoVaTen.Text = nv.HoVaTen;
                cboGioiTinh.SelectedValue = (int)nv.GioiTinh;
                dtNgaySinh.Value = nv.NgaySinh;
                txtDiaChi.Text = nv.DiaChi;
                txtEmail.Text = nv.Email;
                txtSoDienThoai.Text = nv.SoDienThoai;
                txtCCCD.Text = nv.CCCD;
                dtNgayVaoLam.Value = nv.NgayVaoLam;
                cboTrangThai.SelectedValue = (int)nv.TrangThai;
                cboChucVu.SelectedValue = nv.ChucVuID;
                cboPhongBan.SelectedValue = nv.PhongBanID;
                cboNganHang.SelectedValue = nv.NganHangID;
                txtSoTaiKhoan.Text = nv.SoTaiKhoan;

                LoadAnhNhanVien(nv.HinhAnh);
            }
        }
        private void LoadTinhTrangNhanSu()
        {
            int tongNhanVien = dgvHienThi.Rows.Count;
            int soChoKyHopDong = dgvHienThi.Rows.Cast<DataGridViewRow>()
                .Count(r => Convert.ToInt32(r.Cells["TrangThai"].Value) == (int)TrangThaiNhanVien.ChoKyHopDong);
            int soDangLamViec = dgvHienThi.Rows.Cast<DataGridViewRow>()
                .Count(r => Convert.ToInt32(r.Cells["TrangThai"].Value) == (int)TrangThaiNhanVien.DangLam);
            int soTamNghi = dgvHienThi.Rows.Cast<DataGridViewRow>()
                .Count(r => Convert.ToInt32(r.Cells["TrangThai"].Value) == (int)TrangThaiNhanVien.TamNghi);
            int soNghiViec = dgvHienThi.Rows.Cast<DataGridViewRow>()
                .Count(r => Convert.ToInt32(r.Cells["TrangThai"].Value) == (int)TrangThaiNhanVien.NghiViec);

            float phanTramChoKyHopDong = tongNhanVien == 0 ? 0 : (soChoKyHopDong * 100f / tongNhanVien);
            float phanTramDangLamViec = tongNhanVien == 0 ? 0 : (soDangLamViec * 100f / tongNhanVien);
            float phanTramTamNghi = tongNhanVien == 0 ? 0 : (soTamNghi * 100f / tongNhanVien);
            float phanTramNghiViec = tongNhanVien == 0 ? 0 : (soNghiViec * 100f / tongNhanVien);

            progressChoKyHopDong.Value = tongNhanVien == 0 ? 0 : ((int)phanTramChoKyHopDong);
            progressDangLam.Value = tongNhanVien == 0 ? 0 : ((int)phanTramDangLamViec);
            progressTamNghi.Value = tongNhanVien == 0 ? 0 : ((int)phanTramTamNghi);
            progressNghiViec.Value = tongNhanVien == 0 ? 0 : ((int)phanTramNghiViec);

            lblTongNhanVien.Text = tongNhanVien.ToString();
            lblChoKyHopDong.Text = soChoKyHopDong.ToString();
            lblDangLamViec.Text = soDangLamViec.ToString();
            lblTamNghi.Text = soTamNghi.ToString();
            lblNghiViec.Text = soNghiViec.ToString();

            lblPhanTramChoKyHopDong.Text = $"{phanTramChoKyHopDong:F2}%";
            lblPhanTramDangLamViec.Text = $"{phanTramDangLamViec:F2}%";
            lblPhanTramTamNghi.Text = $"{phanTramTamNghi:F2}%";
            lblPhanTramNghiViec.Text = $"{phanTramNghiViec:F2}%";

        }

        private void picTimKiem_Click(object sender, EventArgs e)
        {
            // --- Kiểm tra điều kiện ---
            if (string.IsNullOrWhiteSpace(txtTimKiem.Text) && !radDiaChi.Checked &&
                !chkLuongTheoHopDongCaoNhat.Checked && !chkLuongTheoHopDongThapNhat.Checked &&
                !chkHopDongDaKyNhieuNhat.Checked && !chkSoHopDongDaKyItNhat.Checked &&
                !chkSoNguoiPhuThuocNhieuNhat.Checked && !chkSoNguoiPhuThuocItNhat.Checked &&
                string.IsNullOrWhiteSpace(cboLocChucVu.Text) && string.IsNullOrWhiteSpace(cboLocPhongBan.Text) &&
                string.IsNullOrWhiteSpace(cboLocTrangThai.Text))
            {
                errTimKiem.SetError(txtTimKiem, "Vui lòng nhập điều kiện tìm kiếm!");
                return;
            }
            else
            {
                errTimKiem.Clear();
            }

            // Lấy danh sách cơ bản
            var nvQuery = context.NhanVien
                .Include(n => n.PhongBan)
                .Include(n => n.ChucVu)
                .Include(n => n.NganHang)
                .Include(n => n.HopDong)
                .Include(n => n.QuanHeGiaDinh)
                .AsNoTracking();

            nvQuery = ApplyScopeNhanVien(nvQuery);

            // Text search
            if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                if (radMaNhanVien.Checked)
                    nvQuery = nvQuery.Where(n => n.MaNhanVien.Contains(txtTimKiem.Text));
                else if (radDiaChi.Checked)
                    nvQuery = nvQuery.Where(n => n.DiaChi.Contains(txtTimKiem.Text));
                else
                    nvQuery = nvQuery.Where(n => n.HoVaTen.Contains(txtTimKiem.Text));
            }

            // ComboBox filter
            if (cboLocPhongBan.Text != "")
                nvQuery = nvQuery.Where(n => n.PhongBanID == Convert.ToInt32(cboLocPhongBan.SelectedValue));

            if (cboLocChucVu.Text !=  "")
                nvQuery = nvQuery.Where(n => n.ChucVuID == Convert.ToInt32(cboLocChucVu.SelectedValue));

            if (cboLocTrangThai.Text != "")
                nvQuery = nvQuery.Where(n => (int)n.TrangThai == Convert.ToInt32(cboLocTrangThai.SelectedValue));

            // Load danh sách tạm để tính Max/Min 
            var nvList = nvQuery.ToList();

            // Tính số người phụ thuộc Max/Min 
            int maxNguoiPT = nvList.Select(n => n.QuanHeGiaDinh.Count(q => q.LaNguoiPhuThuoc == true))
                        .DefaultIfEmpty(0) 
                        .Max();

            int minNguoiPT = nvList.Select(n => n.QuanHeGiaDinh.Count(q => q.LaNguoiPhuThuoc == true))
                                    .DefaultIfEmpty(0)
                                    .Min();

            if (chkSoNguoiPhuThuocNhieuNhat.Checked)
                nvList = nvList.Where(n => n.QuanHeGiaDinh.Count(q => q.LaNguoiPhuThuoc) == maxNguoiPT).ToList();

            if (chkSoNguoiPhuThuocItNhat.Checked)
                nvList = nvList.Where(n => n.QuanHeGiaDinh.Count(q => q.LaNguoiPhuThuoc) == minNguoiPT).ToList();

            // Hợp đồng đã ký
            int maxHD = nvList.Select(n => n.HopDong.Count(h => h.TrangThai == TrangThaiHopDong.DaKy))
                                          .DefaultIfEmpty(0)
                                          .Max();

            int minHD = nvList.Select(n => n.HopDong.Count(h => h.TrangThai == TrangThaiHopDong.DaKy))
                              .DefaultIfEmpty(0)
                              .Min();

            if (chkHopDongDaKyNhieuNhat.Checked)
                nvList = nvList.Where(n => n.HopDong.Count(h => h.TrangThai == TrangThaiHopDong.DaKy) == maxHD).ToList();

            if (chkSoHopDongDaKyItNhat.Checked)
                nvList = nvList.Where(n => n.HopDong.Count(h => h.TrangThai == TrangThaiHopDong.DaKy) == minHD).ToList();

            // Lọc lương 
            decimal maxLuong = nvList.Select(n => n.HopDong.Where(h => h.TrangThai == TrangThaiHopDong.DaKy)
                                                .Select(h => h.LuongCoBan)
                                                .DefaultIfEmpty(0))
                                     .SelectMany(x => x)
                                     .DefaultIfEmpty(0)
                                     .Max();

            decimal minLuong = nvList.Select(n => n.HopDong.Where(h => h.TrangThai == TrangThaiHopDong.DaKy)
                                                            .Select(h => h.LuongCoBan)
                                                            .DefaultIfEmpty(0))
                                     .SelectMany(x => x)
                                     .DefaultIfEmpty(0)
                                     .Min();

            if (chkLuongTheoHopDongCaoNhat.Checked)
                nvList = nvList.Where(n => n.HopDong.Where(h => h.TrangThai == TrangThaiHopDong.DaKy)
                                                   .Any(h => h.LuongCoBan == maxLuong)).ToList();

            if (chkLuongTheoHopDongThapNhat.Checked)
                nvList = nvList.Where(n => n.HopDong.Where(h => h.TrangThai == TrangThaiHopDong.DaKy)
                                                   .Any(h => h.LuongCoBan == minLuong)).ToList();

            //  Chuyển sang DanhSachNhanVien 
            var dsnv = nvList.Select(r => new DanhSachNhanVien
            {
                ID = r.ID,
                MaNhanVien = r.MaNhanVien,
                HoVaTen = r.HoVaTen,
                GioiTinh = (int)r.GioiTinh,
                GioiTinhText = enumHelper.GetEnumDescription(r.GioiTinh),
                NgaySinh = r.NgaySinh,
                DiaChi = r.DiaChi,
                Email = r.Email,
                SoDienThoai = r.SoDienThoai,
                CCCD = r.CCCD,
                NgayVaoLam = r.NgayVaoLam,
                TrangThai = (int)r.TrangThai,
                TrangThaiText = enumHelper.GetEnumDescription(r.TrangThai),
                PhongBanID = r.PhongBanID,
                TenPhongBan = r.PhongBan.TenPhongBan,
                ChucVuID = r.ChucVuID,
                TenChucVu = r.ChucVu.TenChucVu,
                NganHangID = r.NganHangID,
                TenNganHang = r.NganHang.TenVietTat,
                SoTaiKhoan = r.SoTaiKhoan,
                HinhAnh = r.HinhAnh,
                HinhAnhThumb = LoadThumbnail(r.HinhAnh)
            }).ToList();

            if (!dsnv.Any())
                MessageBox.Show("Không tìm thấy nhân viên phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            bindingSource.DataSource = dsnv;
        }

        private void picHuyTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            cboLocTrangThai.SelectedIndex = -1;
            cboLocPhongBan.SelectedIndex = -1;
            cboLocChucVu.SelectedIndex = -1;
            chkHopDongDaKyNhieuNhat.Checked = false;
            chkSoHopDongDaKyItNhat.Checked = false;
            chkLuongTheoHopDongThapNhat.Checked = false;
            chkLuongTheoHopDongCaoNhat.Checked = false;
            chkSoNguoiPhuThuocItNhat.Checked = false;
            chkSoNguoiPhuThuocNhieuNhat.Checked = false;
            frmNhanVien_Load(sender, e);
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

        private void btnNhapExcel_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Excel Files|*.xlsx;*.xls";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                string path = dlg.FileName;
                DataTable table = excelHelper.ReadExcel(dlg.FileName);

                if (table == null)
                {
                    return;
                }

                var dsMaNV = context.NhanVien.Select(x => x.MaNhanVien).ToHashSet();
                var dsCCCD = context.NhanVien.Select(x => x.CCCD).ToHashSet();
                var dsEmail = context.NhanVien.Select(x => x.Email).ToHashSet();

                var dsPhongBan = context.PhongBan.Select(x => x.ID).ToHashSet();
                var dsChucVu = context.ChucVu.Select(x => x.ID).ToHashSet();
                var dsNganHang = context.NganHang.Select(x => x.ID).ToHashSet();

                table = importValidator.ValidateNhanVien(table, dsMaNV, dsCCCD, dsEmail, dsPhongBan, dsChucVu, dsNganHang);
                if (table == null)
                    return;

                frmPreviewImport f = new frmPreviewImport(table);
                f.SaveFunction = importService.SaveNhanVien;

                if (f.ShowDialog() == DialogResult.OK)
                {
                    LogActionThongTin("Nhập Excel nhân viên", $"Người dùng đã nhập dữ liệu từ Excel: {path}");
                    frmNhanVien_Load(sender, e);

                }
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu tệp ra tệp tin Excel";
            saveFileDialog.Filter = "Tệp tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "NhanVien" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[14]
                    {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("MaNhanVien", typeof(string)),
                        new DataColumn("HoVaTen", typeof(string)),
                        new DataColumn("NgaySinh", typeof(DateTime)),
                        new DataColumn("GioiTinh", typeof(string)),
                        new DataColumn("CCCD", typeof(string)),
                        new DataColumn("SoDienThoai", typeof(string)),
                        new DataColumn("SoTaiKhoan", typeof(string)),
                        new DataColumn("DiaChi", typeof(string)),
                        new DataColumn("NgayVaoLam", typeof(DateTime)),
                        new DataColumn("TrangThai", typeof(string)),
                        new DataColumn("PhongBan", typeof(string)),
                        new DataColumn("ChucVu", typeof(string)),
                        new DataColumn("NganHang", typeof(string)),
                    });

                    var nhanVien = ApplyScopeNhanVien(context.NhanVien)
                        .Select(p => new
                        {
                            p.ID,
                            p.MaNhanVien,
                            p.HoVaTen,
                            p.NgaySinh,
                            p.GioiTinh,
                            p.CCCD,
                            p.SoDienThoai,
                            p.SoTaiKhoan,
                            p.DiaChi,
                            p.NgayVaoLam,
                            TrangThai = enumHelper.GetEnumDescription(p.TrangThai),
                            PhongBan = p.PhongBan.TenPhongBan,
                            ChucVu = p.ChucVu.TenChucVu,
                            NganHang = p.NganHang.TenVietTat
                        }).ToList();
                    if (nhanVien != null)
                    {
                        foreach (var p in nhanVien)
                            table.Rows.Add(p.ID, p.MaNhanVien, p.HoVaTen, p.NgaySinh, p.GioiTinh, p.CCCD, p.SoDienThoai, p.SoTaiKhoan, p.DiaChi, p.NgayVaoLam, p.TrangThai, p.PhongBan, p.ChucVu, p.NganHang);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "NhanVien");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ra tệp tin Excel thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LogActionThongTin("Xuất Excel nhân viên", $"Người dùng xuất dữ liệu nhân viên ra file {saveFileDialog.FileName}");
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
            SaveFileDialog save = new SaveFileDialog();
            save.Title = "Tải template import nhân viên";
            save.Filter = "Excel File (*.xlsx)|*.xlsx";
            save.FileName = "Template_Import_NhanVien.xlsx";

            if (save.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add("NhanVienTemplate");

                        // Header
                        string[] headers =
                        {
                            "MaNhanVien",
                            "HoVaTen",
                            "NgaySinh",
                            "GioiTinh",
                            "CCCD",
                            "Email",
                            "DiaChi",
                            "SoTaiKhoan",
                            "SoDienThoai",
                            "NgayVaoLam",
                            "PhongBanID",
                            "ChucVuID",
                            "NganHangID"
                        };

                        for (int i = 0; i < headers.Length; i++)
                        {
                            sheet.Cell(1, i + 1).Value = headers[i];
                        }

                        // Dòng dữ liệu mẫu
                        sheet.Cell(2, 1).Value = "NV001";
                        sheet.Cell(2, 2).Value = "Nguyen Van A";
                        sheet.Cell(2, 3).Value = "1999-05-10";
                        sheet.Cell(2, 4).Value = "1";
                        sheet.Cell(2, 5).Value = "123456789012";
                        sheet.Cell(2, 6).Value = "vana@gmail.com";
                        sheet.Cell(2, 7).Value = "An Giang";
                        sheet.Cell(2, 8).Value = "15896211";
                        sheet.Cell(2, 9).Value = "0912345678";
                        sheet.Cell(2, 10).Value = "2024-01-01";
                        sheet.Cell(2, 11).Value = "1";
                        sheet.Cell(2, 12).Value = "2";
                        sheet.Cell(2, 13).Value = "1";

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

        // Hàm chạy Scope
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
