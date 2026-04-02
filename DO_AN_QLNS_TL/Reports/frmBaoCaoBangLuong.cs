using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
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
using static DO_AN_QLNS_TL.Reports.QLNS_TLDataSet;

namespace DO_AN_QLNS_TL.Reports
{
    public partial class frmBaoCaoBangLuong : baseForm, IHandleShortcut
    {
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "BAOCAOBANGLUONG";
            switch (e.KeyCode)
            {
                case Keys.F:
                    if (canExecuteHelper.CanExecuteCoQuyen(btnLocKetQua, context, maChucNang, "Them"))
                        btnLocKetQua.PerformClick();
                    break;

                case Keys.Z:
                    btnHuyBo.PerformClick();
                    break;

                case Keys.Q:
                    btnThoat.PerformClick();
                    break;
            }

            e.Handled = true;
        }

        QLNS_TLContext context = new QLNS_TLContext();
        QLNS_TLDataSet.DanhSachBangLuongChiTietDataTable danhSachBangLuongDataTable = new QLNS_TLDataSet.DanhSachBangLuongChiTietDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net8.0-windows", "Reports");
        public frmBaoCaoBangLuong()
        {
            InitializeComponent();
        }
        private void LayPhongBanVaoComboBox()
        {
            Scope scope = phanQuyenHelper.GetScope(context, "BAOCAOBANGLUONG");

            NhanVien nvHienTai = null;
            if (NguoiDungHienTai.NhanVienID != null)
                nvHienTai = context.NhanVien.AsNoTracking().FirstOrDefault(x => x.ID == NguoiDungHienTai.NhanVienID);

            var queryPhongBan = context.PhongBan.AsQueryable();
            int pbID = -1;

            switch (scope)
            {
                case Scope.TATCA:
                    break;
                case Scope.PHONGBAN:
                case Scope.CANHAN:
                    if (nvHienTai?.PhongBanID != null)
                    {
                        pbID = nvHienTai.PhongBanID;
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

            var list = queryPhongBan.Select(pb => new { pb.ID, pb.TenPhongBan }).ToList();

            cboPhongBan.DataSource = list;
            cboPhongBan.DisplayMember = "TenPhongBan";
            cboPhongBan.ValueMember = "ID";

            if (pbID != -1)
                cboPhongBan.SelectedValue = pbID;
            else
                cboPhongBan.SelectedIndex = -1;
        }

        private void LayNamThangVaoComboBox()
        {
            cboThang.Items.AddRange(Enumerable.Range(1, 12).Cast<object>().ToArray());
            cboNam.Items.AddRange(Enumerable.Range(2020, 10).Cast<object>().ToArray());

            cboThang.SelectedItem = DateTime.Now.Month;
            cboNam.SelectedItem = DateTime.Now.Year;

        }
        private void frmBaoCaoBangLuong_Load(object sender, EventArgs e)
        {
            LayNamThangVaoComboBox();
            LayPhongBanVaoComboBox();

            // Mặc định check tất cả trạng thái bảng lương
            chkDangTinh.Checked = false;
            chkDaTinhLuong.Checked = false;
            chkDaThanhToan.Checked = false;
            chkTatCaBangLuong.Checked = true;

            chkDangTinh.Enabled = false;
            chkDaTinhLuong.Enabled = false;
            chkDaThanhToan.Enabled = false;

            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "BAOCAOBANGLUONG");

            btnLocKetQua_Click(sender, e);
        }

        private void btnLocKetQua_Click(object sender, EventArgs e)
        {
            int thang = Convert.ToInt32(cboThang.SelectedItem);
            int nam = Convert.ToInt32(cboNam.SelectedItem);
            string phongBanText = cboPhongBan.SelectedIndex != -1 ? cboPhongBan.Text : "Tất cả";

            // Log hành động lọc
            LogActionThongTin("Lọc báo cáo bảng lương", $"Người dùng lọc báo cáo bảng lương - Tháng/Năm: {thang}/{nam}, Phòng ban: {phongBanText}");

            // Lấy danh sách nhân viên theo scope báo cáo bảng lương
            var queryNhanVien = ApplyScopeBaoCaoBangLuong(context.NhanVien.AsQueryable());
            var nhanVienDuocPhep = queryNhanVien.Select(nv => nv.ID).ToList();

            // Lấy dữ liệu bảng lương chi tiết
            var query = context.BangLuongChiTiet
                .Include(b => b.NhanVien)
                .Include(b => b.HopDong)
                .Include(b => b.BangLuong)
                .Include(b => b.NhanVien.NganHang)
                .Where(x => x.BangLuong.Thang == thang && x.BangLuong.Nam == nam)
                .Where(x => nhanVienDuocPhep.Contains(x.NhanVienID));

            // Lọc phòng ban
            if (cboPhongBan.SelectedIndex != -1)
            {
                int phongBanID = Convert.ToInt32(cboPhongBan.SelectedValue);
                query = query.Where(x => x.NhanVien.PhongBanID == phongBanID);
            }

            // Lọc theo trạng thái bảng lương
            if (!chkTatCaBangLuong.Checked)
            {
                var trangThaiList = new System.Collections.Generic.List<TrangThaiBangLuong>();
                if (chkDangTinh.Checked) trangThaiList.Add(TrangThaiBangLuong.DangTinh);
                if (chkDaTinhLuong.Checked) trangThaiList.Add(TrangThaiBangLuong.DaTinhLuong);
                if (chkDaThanhToan.Checked) trangThaiList.Add(TrangThaiBangLuong.DaThanhToan);

                query = query.Where(x => trangThaiList.Contains(x.BangLuong.TrangThai));
            }

            var data = query.Select(x => new
            {
                x.ID,
                x.NhanVienID,
                MaNhanVien = x.NhanVien.MaNhanVien,
                HoTenNhanVien = x.NhanVien.HoVaTen,
                x.HopDongID,
                MaHopDong = x.HopDong.MaHopDong,
                x.BangLuongID,
                x.LuongCoBan,
                x.SoNgayCong,
                x.TongGioCong,
                x.TongGioOT,
                x.LuongChinh,
                x.LuongOT,
                x.TongPhuCap,
                x.TongThuong,
                x.TongKhauTru,
                x.ThueTNCN,
                x.LuongDongBaoHiem,
                x.BaoHiemNhanVien,
                x.SoNguoiPhuThuoc,
                x.TongGiamTru,
                x.TongThuNhap,
                x.TongLuongThucLinh,
                x.NgayTinh,
                SoTaiKhoan = x.NhanVien.SoTaiKhoan,
                TenNganHang = x.NhanVien.NganHang.TenNganHang,
            }).ToList();

            danhSachBangLuongDataTable.Clear();
            foreach (var row in data)
            {
                danhSachBangLuongDataTable.AddDanhSachBangLuongChiTietRow(
                    row.ID,
                    row.NhanVienID,
                    row.MaNhanVien,
                    row.HoTenNhanVien,
                    row.HopDongID,
                    row.MaHopDong,
                    row.BangLuongID,
                    row.LuongCoBan,
                    row.SoNgayCong,
                    row.TongGioCong,
                    row.TongGioOT,
                    row.LuongChinh,
                    row.LuongOT,
                    row.TongPhuCap,
                    row.TongThuong,
                    row.TongKhauTru,
                    row.ThueTNCN,
                    row.LuongDongBaoHiem,
                    row.BaoHiemNhanVien,
                    row.SoNguoiPhuThuoc,
                    row.TongGiamTru,
                    row.TongThuNhap,
                    row.TongLuongThucLinh,
                    row.NgayTinh,
                    row.SoTaiKhoan,
                    row.TenNganHang
                );
            }

            ReportDataSource rds = new ReportDataSource();
            rds.Name = "DanhSachBangLuongChiTiet";
            rds.Value = danhSachBangLuongDataTable;

            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(rds);
            reportViewer.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptBaoCaoBangLuong.rdlc");

            string moTa = $"Tháng {thang}/{nam}";
            if (cboPhongBan.SelectedIndex != -1)
                moTa += " - PB: " + cboPhongBan.Text;

            ReportParameter[] param = new ReportParameter[]
            {
                new ReportParameter("MoTaKetQuaHienThi", moTa),
                new ReportParameter("TongBanGhi", "Tổng bản ghi: " + data.Count),
            };

            reportViewer.LocalReport.SetParameters(param);
            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 100;
            reportViewer.RefreshReport();
        }
        private IQueryable<NhanVien> ApplyScopeBaoCaoBangLuong(IQueryable<NhanVien> query)
        {
            Scope scope = phanQuyenHelper.GetScope(context, "BAOCAOBANGLUONG");

            NhanVien nvHienTai = null;
            if (NguoiDungHienTai.NhanVienID != null)
                nvHienTai = context.NhanVien.AsNoTracking().FirstOrDefault(x => x.ID == NguoiDungHienTai.NhanVienID);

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

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmBaoCaoBangLuong_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void chkTatCaBangLuong_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTatCaBangLuong.Checked)
            {
                chkDangTinh.Checked = false;
                chkDaTinhLuong.Checked = false;
                chkDaThanhToan.Checked = false;

                chkDangTinh.Enabled = false;
                chkDaTinhLuong.Enabled = false;
                chkDaThanhToan.Enabled = false;
            }
            else
            {
                chkDangTinh.Enabled = true;
                chkDaTinhLuong.Enabled = true;
                chkDaThanhToan.Enabled = true;
            }
        }
    }
}
    
