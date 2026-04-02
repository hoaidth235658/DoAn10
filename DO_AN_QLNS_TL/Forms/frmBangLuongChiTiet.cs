using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Forms.Tabs;
using DO_AN_QLNS_TL.Helpers;
using DO_AN_QLNS_TL.Migrations;
using DocumentFormat.OpenXml.Presentation;
using DocumentFormat.OpenXml.Vml;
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
using WinColor = System.Drawing.Color;
using NhanVien = DO_AN_QLNS_TL.Data.NhanVien;

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmBangLuongChiTiet : baseForm, IHandleShortcut
    {
        private int bangLuongID;
        private int thangLuong;
        private int namLuong;
        private List<ThueTNCN> bangThue;

        QLNS_TLContext context = new QLNS_TLContext();
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "BANGLUONGCHITIET";
            switch (e.KeyCode)
            {
                case Keys.N:
                    if (canExecuteHelper.CanExecuteCoQuyen(btnThem, context, maChucNang, "Them"))
                        btnThem.PerformClick();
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
        
        public frmBangLuongChiTiet(int id, int thangLuong, int namLuong)
        {
            InitializeComponent();
            bangLuongID = id;
            this.thangLuong = thangLuong;
            this.namLuong = namLuong;
        }
        public frmBangLuongChiTiet()
        {
            InitializeComponent();
        }
        private void LayPhongBanVaoComboBox()
        {
            var phongBan = context.PhongBan.ToList();
            cboPhongBan.DataSource = phongBan;
            cboPhongBan.DisplayMember = "TenPhongBan";
            cboPhongBan.ValueMember = "ID";
            cboPhongBan.SelectedIndex = -1;
        }

        private void frmBangLuongChiTiet_Load(object sender, EventArgs e)
        {
            dgvHienThi.AutoGenerateColumns = false;

            // DataSource cho cboNam vs cboThang
            cboThang.DataSource = Enumerable.Range(1, 12).ToList();
            cboThang.SelectedItem = thangLuong != 0 ? thangLuong : DateTime.Now.Month;

            cboNam.DataSource = Enumerable.Range(DateTime.Now.Year - 5, 10).ToList();
            cboNam.SelectedItem = namLuong != 0 ? namLuong : DateTime.Now.Year;

            // Load thuế
            bangThue = context.ThueTNCN.OrderBy(x => x.ThuNhapTu).ToList();

            // Đặt mặt định tìm kiếm theo nhân viên
            radMaNhanVien.Checked = true;

            // Tắt tính năng tính lương với bảng công khác trạng thái đang mở
            var bl = context.BangLuong.Find(bangLuongID);
            if(bl != null && bl.TrangThai != TrangThaiBangLuong.DangTinh)
            {
                btnThem.Enabled = false;
            }    

            LayPhongBanVaoComboBox();
            LoadBangLuong();
        }
        private void LoadBangLuong()
        {
            int thang = (int)cboThang.SelectedItem;
            int nam = (int)cboNam.SelectedItem;
            int? phongBanID = cboPhongBan.SelectedIndex >= 0 ? (int?)cboPhongBan.SelectedValue : null;

            // Load phòng ban
            if (NguoiDungHienTai.PhongBanID != null)
            {
                cboPhongBan.SelectedValue = NguoiDungHienTai.PhongBanID;
            }

            // Lấy scope
            Scope scope = phanQuyenHelper.GetScope(context, "BANGLUONGCHITIET");

            // Nhân viên hiện tại
            NhanVien nvHienTai = null;
            if (NguoiDungHienTai.NhanVienID != null)
                nvHienTai = context.NhanVien.FirstOrDefault(x => x.ID == NguoiDungHienTai.NhanVienID);

            // Lấy tất cả nhân viên có bảng lương tháng/năm
            var nhanVien = context.BangLuongChiTiet
                .Include(x => x.NhanVien)
                .Where(x => x.BangLuong.Thang == thang && x.BangLuong.Nam == nam)
                .Select(x => x.NhanVien)
                .Distinct();


            // APPLY SCOPE
            if (scope == Scope.PHONGBAN && nvHienTai?.PhongBanID != null)
            {
                int pbID = nvHienTai.PhongBanID;
                nhanVien = nhanVien.Where(nv => nv.PhongBanID == pbID);
            }
            else if (scope == Scope.CANHAN && nvHienTai != null)
            {
                nhanVien = nhanVien.Where(nv => nv.ID == nvHienTai.ID);
            }
            else if (scope == Scope.NONE)
            {
                // Không cho xem ai cả
                nhanVien = nhanVien.Where(nv => false);
            }

            // Lấy danh sách nhân viên sau scope
            var nvIDs = nhanVien.Select(nv => nv.ID).ToList();

            // Lấy bảng lương chi tiết
            var dsBangLuong = context.BangLuongChiTiet
                .Include(x => x.NhanVien)
                .Include(x => x.HopDong)
                .Include(x => x.BangLuong)
                .Where(x => x.BangLuong.Thang == thang && x.BangLuong.Nam == nam)
                .Where(x => nvIDs.Contains(x.NhanVienID))
                .Where(x => phongBanID == null || x.NhanVien.PhongBanID == phongBanID)
                .Select(x => new DanhSachBangLuongChiTiet
                {
                    ID = x.ID,
                    NhanVienID = x.NhanVienID,
                    MaNhanVien = x.NhanVien.MaNhanVien,
                    HoTenNhanVien = x.NhanVien.HoVaTen,
                    HopDongID = x.HopDongID,
                    MaHopDong = x.HopDong != null ? x.HopDong.MaHopDong : "",
                    GioCongChuanNgay = x.HopDong != null ? x.HopDong.GioCongChuanNgay : 0,
                    GioCongChuanThang = x.HopDong != null ? x.HopDong.GioCongChuanThang : 0,
                    BangLuongID = x.BangLuongID,
                    LuongCoBan = x.LuongCoBan,
                    SoNgayCong = x.SoNgayCong,
                    TongGioCong = x.TongGioCong,
                    TongGioOT = x.TongGioOT,
                    LuongChinh = x.LuongChinh,
                    LuongOT = x.LuongOT,
                    TongPhuCap = x.TongPhuCap,
                    TongThuong = x.TongThuong,
                    TongKhauTru = x.TongKhauTru,
                    ThueTNCN = x.ThueTNCN,
                    SoNguoiPhuThuoc = x.SoNguoiPhuThuoc,
                    TongGiamTru = x.TongGiamTru,
                    LuongDongBaoHiem = x.LuongDongBaoHiem,
                    BaoHiemNhanVien = x.BaoHiemNhanVien,
                    TongThuNhap = x.TongThuNhap,
                    TongLuongThucLinh = x.TongLuongThucLinh,
                    NgayTinh = x.NgayTinh
                })
                .OrderBy(x => x.HoTenNhanVien)
                .ToList();

            dgvHienThi.DataSource = dsBangLuong;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            int thang = (int)cboThang.SelectedItem;
            int nam = (int)cboNam.SelectedItem;
            BangLuong bl = context.BangLuong.FirstOrDefault(x => x.Thang == thang && x.Nam == nam);
            if (bl == null)
            {
                MessageBox.Show("Bảng lương không tồn tại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            try
            {
                TinhLuongThang(thang, nam);
                MessageBox.Show("Tính lương thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LogActionThongTin("Tính lương tháng", $"Tháng/Năm: {thang}/{nam}");
                LoadBangLuong();


            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void TinhLuongThang(int thang, int nam)
        {
            using var tran = context.Database.BeginTransaction();
            try
            {
                var dsNhanVien = context.ChamCong
                    .Where(x => x.NgayCong.Month == thang && x.NgayCong.Year == nam)
                    .Select(x => x.NhanVienID)
                    .Distinct()
                    .ToList();

                // Xóa lương cũ
                var bangLuongCu = context.BangLuongChiTiet
                    .Where(x => x.BangLuong.Thang == thang && x.BangLuong.Nam == nam && dsNhanVien.Contains(x.NhanVienID))
                    .ToList();

                context.BangLuongChiTiet.RemoveRange(bangLuongCu);
                context.SaveChanges();

                // Load dữ liệu phụ trợ
                var dsHopDong = context.HopDong
                    .Where(x => x.TrangThai == TrangThaiHopDong.DaKy)
                    .ToList();

                var dsChamCong = context.ChamCong
                    .Where(x => x.NgayCong.Month == thang && x.NgayCong.Year == nam)
                    .ToList();

                var dsPhuCap = context.ChiTietPhuCapHopDong.ToList();
                var dsThuong = context.Thuong.Where(x => x.Thang == thang && x.Nam == nam).ToList();
                var dsKhauTru = context.KhauTru.Where(x => x.Thang == thang && x.Nam == nam).ToList();

                // Load người phụ thuộc
                var dsNguoiPhuThuoc = context.QuanHeGiaDinh
                    .Where(x => x.LaNguoiPhuThuoc)
                    .ToList();

                var bangLuong = context.BangLuong
                    .FirstOrDefault(b => b.Thang == thang && b.Nam == nam);

                foreach (var nvID in dsNhanVien)
                {
                    var hopDong = dsHopDong.FirstOrDefault(x => x.NhanVienID == nvID);
                    if (hopDong == null) continue;

                    var chamCongNV = dsChamCong.Where(x => x.NhanVienID == nvID).ToList();

                    double tongGioLam = chamCongNV.Sum(x => x.SoGioLam ?? 0);
                    int soNgayCong = (int)(tongGioLam / 8);
                    double tongGioOT = chamCongNV.Sum(x => x.SoGioOT ?? 0);

                    decimal luongCoBan = hopDong.LuongCoBan;
                    decimal luongGio = hopDong.LuongCoBan / hopDong.GioCongChuanThang;

                    decimal luongChinh = (decimal)tongGioLam * luongGio;
                    decimal luongOT = (decimal)tongGioOT * luongGio * 1.5m;

                    decimal tongPhuCap = dsPhuCap
                        .Where(x => x.HopDongID == hopDong.ID)
                        .Sum(x => (decimal?)x.SoTien) ?? 0;

                    decimal tongThuong = dsThuong
                        .Where(x => x.NhanVienID == nvID)
                        .Sum(x => (decimal?)x.SoTien) ?? 0;

                    decimal tongKhauTru = dsKhauTru
                        .Where(x => x.NhanVienID == nvID)
                        .Sum(x => (decimal?)x.SoTien) ?? 0;

                    decimal luongDongBaoHiem = hopDong.LuongDongBaoHiem ?? 0;
                    decimal baoHiemNhanVien = luongDongBaoHiem * 0.105m;

                    decimal tongThuNhap = luongChinh + luongOT + tongPhuCap + tongThuong;

                    // Người phụ thuộc
                    int soNguoiPhuThuoc = dsNguoiPhuThuoc
                        .Count(x => x.NhanVienID == nvID);

                    // Theo Nghị quyết 954 / 2020 / UBTVQH14
                    decimal giamTruBanThan = 11000000m;
                    decimal giamTruNguoiPhuThuoc = soNguoiPhuThuoc * 4400000m;

                    decimal tongGiamTru = giamTruBanThan + giamTruNguoiPhuThuoc;

                    // Thu nhập chịu thuế
                    decimal thuNhapChiuThue = tongThuNhap  - tongKhauTru  - baoHiemNhanVien  - tongGiamTru;

                    if (thuNhapChiuThue < 0)
                        thuNhapChiuThue = 0;

                    decimal thueTNCN = TinhThue(thuNhapChiuThue);

                    decimal tongLuongThucLinh = tongThuNhap - tongKhauTru  - baoHiemNhanVien - thueTNCN;

                    var bl = new BangLuongChiTiet
                    {
                        NhanVienID = nvID,
                        HopDongID = hopDong.ID,
                        BangLuongID = bangLuong.ID,

                        LuongCoBan = luongCoBan,
                        SoNgayCong = soNgayCong,
                        TongGioCong = tongGioLam,
                        TongGioOT = tongGioOT,

                        LuongChinh = luongChinh,
                        LuongOT = luongOT,

                        TongPhuCap = tongPhuCap,
                        TongThuong = tongThuong,
                        TongKhauTru = tongKhauTru,

                        LuongDongBaoHiem = luongDongBaoHiem,
                        BaoHiemNhanVien = baoHiemNhanVien,

                        TongThuNhap = tongThuNhap,
                        ThueTNCN = thueTNCN,
                        TongLuongThucLinh = tongLuongThucLinh,

                        SoNguoiPhuThuoc = soNguoiPhuThuoc,
                        TongGiamTru = tongGiamTru,

                        NgayTinh = DateTime.Now
                    };

                    context.BangLuongChiTiet.Add(bl);
                }

                context.SaveChanges();
                tran.Commit();

                MessageBox.Show("Tính lương thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBangLuong();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
        // Tính thuế
        decimal TinhThue(decimal thuNhapChiuThue)
        {
            decimal thue = 0;
            foreach (var b in bangThue)
            {
                if (thuNhapChiuThue > b.ThuNhapTu)
                {
                    decimal thuNhapTinh = Math.Min(thuNhapChiuThue, b.ThuNhapDen) - b.ThuNhapTu;
                    thue += thuNhapTinh * b.ThueSuat / 100m;
                }
                if (thuNhapChiuThue <= b.ThuNhapDen) break;
            }
            return thue;
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmBangLuongChiTiet_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                frmBangLuong f = new frmBangLuong();

                frmChinh frm = (frmChinh)this.ParentForm;
                frm.OpenChildForm(f);
            }
        }

        private void picTimKiem_Click(object sender, EventArgs e)
        {
            string timKiem = txtTimKiem.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(timKiem))
            {
                errTimKiem.SetError(txtTimKiem, "Nhập thông tin cần tìm!");
                return;
            }

            errTimKiem.Clear();
            foreach (DataGridViewRow row in dgvHienThi.Rows)
            {
                if (row.IsNewRow) continue;

                bool match = false;

                if (radMaNhanVien.Checked)
                {
                    string maNV = row.Cells["MaNhanVien"].Value?.ToString().ToLower() ?? "";

                    if (maNV.Contains(timKiem))
                        match = true;
                }
                else if (radTenNhanVien.Checked)
                {
                    string tenNV = row.Cells["HoVaTen"].Value?.ToString().ToLower() ?? "";

                    if (tenNV.Contains(timKiem))
                        match = true;
                }

                row.Visible = match;
            }
        }

        private void picHuyTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();

            foreach (DataGridViewRow row in dgvHienThi.Rows)
            {
                row.Visible = true;
            }
        }
        private void picTimKiem_MouseEnter(object sender, EventArgs e)
        {
            picTimKiem.BackColor = WinColor.Bisque;
            picTimKiem.Cursor = Cursors.Hand;
        }

        private void picHuyTimKiem_MouseEnter(object sender, EventArgs e)
        {
            picHuyTimKiem.BackColor = WinColor.Bisque;
            picHuyTimKiem.Cursor = Cursors.Hand;
        }

        private void picTimKiem_MouseLeave(object sender, EventArgs e)
        {
            picTimKiem.BackColor = WinColor.Transparent;
        }

        private void picHuyTimKiem_MouseLeave(object sender, EventArgs e)
        {
            picHuyTimKiem.BackColor = WinColor.Transparent;
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            int thang = (int)cboThang.SelectedItem;
            int nam = (int)cboNam.SelectedItem;
            int? phongBanID = cboPhongBan.SelectedIndex >= 0 ? (int?)cboPhongBan.SelectedValue : null;

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Title = "Xuất bảng lương chi tiết ra Excel",
                Filter = "Tệp tin Excel|*.xls;*.xlsx",
                FileName = $"BangLuongChiTiet_{thang}_{nam}.xlsx"
            };

            if (saveFileDialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                // Lấy scope
                Scope scope = phanQuyenHelper.GetScope(context, "BANGLUONGCHITIET");

                // Nhân viên hiện tại
                NhanVien nvHienTai = null;
                if (NguoiDungHienTai.NhanVienID != null)
                    nvHienTai = context.NhanVien.FirstOrDefault(x => x.ID == NguoiDungHienTai.NhanVienID);

                // Lấy tất cả nhân viên có bảng lương
                var nhanVien = context.BangLuongChiTiet
                    .Include(x => x.NhanVien)
                    .Where(x => x.BangLuong.Thang == thang && x.BangLuong.Nam == nam)
                    .Select(x => x.NhanVien)
                    .Distinct();

                // APPLY SCOPE
                if (scope == Scope.PHONGBAN && nvHienTai?.PhongBanID != null)
                {
                    int pbID = nvHienTai.PhongBanID;
                    nhanVien = nhanVien.Where(nv => nv.PhongBanID == pbID);
                }
                else if (scope == Scope.CANHAN && nvHienTai != null)
                {
                    nhanVien = nhanVien.Where(nv => nv.ID == nvHienTai.ID);
                }
                else if (scope == Scope.NONE)
                {
                    nhanVien = nhanVien.Where(nv => false);
                }

                var nvIDs = nhanVien.Select(nv => nv.ID).ToList();

                // Lấy bảng lương chi tiết
                var dsBangLuong = context.BangLuongChiTiet
                    .Include(x => x.NhanVien)
                    .Include(x => x.HopDong)
                    .Include(x => x.BangLuong)
                    .Where(x => x.BangLuong.Thang == thang && x.BangLuong.Nam == nam)
                    .Where(x => nvIDs.Contains(x.NhanVienID))
                    .Where(x => phongBanID == null || x.NhanVien.PhongBanID == phongBanID)
                    .Select(x => new DanhSachBangLuongChiTiet
                    {
                        MaNhanVien = x.NhanVien.MaNhanVien,
                        HoTenNhanVien = x.NhanVien.HoVaTen,
                        MaHopDong = x.HopDong != null ? x.HopDong.MaHopDong : "",
                        GioCongChuanNgay = x.HopDong != null ? x.HopDong.GioCongChuanNgay : 0,
                        GioCongChuanThang = x.HopDong != null ? x.HopDong.GioCongChuanThang : 0,
                        SoNgayCong = x.SoNgayCong,
                        TongGioCong = x.TongGioCong,
                        TongGioOT = x.TongGioOT,
                        LuongCoBan = x.LuongCoBan,
                        LuongChinh = x.LuongChinh,
                        LuongOT = x.LuongOT,
                        TongPhuCap = x.TongPhuCap,
                        TongThuong = x.TongThuong,
                        TongKhauTru = x.TongKhauTru,
                        LuongDongBaoHiem = x.LuongDongBaoHiem,
                        BaoHiemNhanVien = x.BaoHiemNhanVien,
                        TongThuNhap = x.TongThuNhap,
                        ThueTNCN = x.ThueTNCN,
                        TongLuongThucLinh = x.TongLuongThucLinh,
                        NgayTinh = x.NgayTinh
                    })
                    .OrderBy(x => x.HoTenNhanVien)
                    .ToList();

                // Chuyển sang DataTable để export
                DataTable table = new DataTable();
                table.Columns.AddRange(new DataColumn[]
                {
                    new DataColumn("MaNhanVien", typeof(string)),
                    new DataColumn("HoTenNhanVien", typeof(string)),
                    new DataColumn("MaHopDong", typeof(string)),
                    new DataColumn("GioCongChuanNgay", typeof(decimal)),
                    new DataColumn("GioCongChuanThang", typeof(decimal)),
                    new DataColumn("SoNgayCong", typeof(int)),
                    new DataColumn("TongGioCong", typeof(double)),
                    new DataColumn("TongGioOT", typeof(double)),
                    new DataColumn("LuongCoBan", typeof(decimal)),
                    new DataColumn("LuongChinh", typeof(decimal)),
                    new DataColumn("LuongOT", typeof(decimal)),
                    new DataColumn("TongPhuCap", typeof(decimal)),
                    new DataColumn("TongThuong", typeof(decimal)),
                    new DataColumn("TongKhauTru", typeof(decimal)),
                    new DataColumn("LuongDongBaoHiem", typeof(decimal)),
                    new DataColumn("BaoHiemNhanVien", typeof(decimal)),
                    new DataColumn("TongThuNhap", typeof(decimal)),
                    new DataColumn("ThueTNCN", typeof(decimal)),
                    new DataColumn("TongLuongThucLinh", typeof(decimal)),
                    new DataColumn("NgayTinh", typeof(DateTime))
                });

                foreach (var p in dsBangLuong)
                {
                    table.Rows.Add(
                        p.MaNhanVien,
                        p.HoTenNhanVien,
                        p.MaHopDong,
                        p.GioCongChuanNgay,
                        p.GioCongChuanThang,
                        p.SoNgayCong,
                        p.TongGioCong,
                        p.TongGioOT,
                        p.LuongCoBan,
                        p.LuongChinh,
                        p.LuongOT,
                        p.TongPhuCap,
                        p.TongThuong,
                        p.TongKhauTru,
                        p.LuongDongBaoHiem,
                        p.BaoHiemNhanVien,
                        p.TongThuNhap,
                        p.ThueTNCN,
                        p.TongLuongThucLinh,
                        p.NgayTinh
                    );
                }

                // Xuất ra Excel
                using (var wb = new ClosedXML.Excel.XLWorkbook())
                {
                    var sheet = wb.Worksheets.Add(table, "BangLuongChiTiet");
                    sheet.Columns().AdjustToContents();
                    wb.SaveAs(saveFileDialog.FileName);
                }

                MessageBox.Show("Đã xuất bảng lương chi tiết ra Excel thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LogActionThongTin("Xuất bảng lương chi tiết ra Excel", $"Tháng/Năm: {thang}/{nam}, File: {saveFileDialog.FileName}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
