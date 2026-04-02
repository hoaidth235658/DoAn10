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

namespace DO_AN_QLNS_TL.Reports
{
    public partial class frmPhieuLuongCaNhan : baseForm, IHandleShortcut
    {
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "PHIEULUONGCANHAN";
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
        QLNS_TLDataSet.DanhSachBangLuongChiTietDataTable dataTable = new QLNS_TLDataSet.DanhSachBangLuongChiTietDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net8.0-windows", "Reports");

        public frmPhieuLuongCaNhan()
        {
            InitializeComponent();
        }
        private void frmPhieuLuongCaNhan_Load(object sender, EventArgs e)
        {
            LayNamThang();
            LayPhongBan();
            phanQuyenHelper.ApDungQuyen(this, context, "PHIEULUONGCANHAN");

            LoadNhanVien();

            //btnLocKetQua_Click(sender, e);
        }
        private void LayNamThang()
        {
            cboThang.Items.AddRange(Enumerable.Range(1, 12).Cast<object>().ToArray());
            cboNam.Items.AddRange(Enumerable.Range(2020, 10).Cast<object>().ToArray());

            cboThang.SelectedItem = DateTime.Now.Month;
            cboNam.SelectedItem = DateTime.Now.Year;
        }
        private void LayPhongBan()
        {
            Scope scope = phanQuyenHelper.GetScope(context, "PHIEULUONGCANHAN");

            NhanVien nvHienTai = null;
            if (NguoiDungHienTai.NhanVienID != null)
            {
                nvHienTai = context.NhanVien
                    .AsNoTracking()
                    .FirstOrDefault(x => x.ID == NguoiDungHienTai.NhanVienID);
            }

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

            var list = queryPhongBan
                .Select(pb => new
                {
                    pb.ID,
                    pb.TenPhongBan
                })
                .ToList();

            cboPhongBan.DataSource = list;
            cboPhongBan.DisplayMember = "TenPhongBan";
            cboPhongBan.ValueMember = "ID";
            if (pbID != -1)
                cboPhongBan.SelectedValue = pbID;
            else
                cboPhongBan.SelectedIndex = pbID;
        }

        private void LoadNhanVien()
        {
            var query = ApplyScope(context.NhanVien.AsQueryable());

            if (cboPhongBan.Text != "")
            {
                var item = cboPhongBan.SelectedItem;

                int pbID = (int)item.GetType().GetProperty("ID").GetValue(item);
                query = query.Where(x => x.PhongBanID == pbID);
            }

            var list = query.Select(x => new
            {
                x.ID,
                x.MaNhanVien,
                x.HoVaTen
            }).ToList();

            cboHoVaTen.DataSource = list;
            cboHoVaTen.DisplayMember = "HoVaTen";
            cboHoVaTen.ValueMember = "ID";

            cboMaNhanVien.DataSource = list;
            cboMaNhanVien.DisplayMember = "MaNhanVien";
            cboMaNhanVien.ValueMember = "ID";
        }

        private void cboHoVaTen_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboHoVaTen.SelectedValue != null)
                cboMaNhanVien.SelectedValue = cboHoVaTen.SelectedValue;
        }

        private void cboMaNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMaNhanVien.SelectedValue != null)
                cboHoVaTen.SelectedValue = cboMaNhanVien.SelectedValue;
        }

        private void cboPhongBan_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadNhanVien();
        }

        private void btnLocKetQua_Click(object sender, EventArgs e)
        {
            if (cboHoVaTen.SelectedValue == null) return;

            int thang = Convert.ToInt32(cboThang.SelectedItem);
            int nam = Convert.ToInt32(cboNam.SelectedItem);
            int nvID = Convert.ToInt32(cboHoVaTen.SelectedValue);

            var bangLuong = context.BangLuongChiTiet
                .Include(x => x.NhanVien)
                .Include(x => x.HopDong)
                .Include(x => x.BangLuong)
                .Include(x => x.NhanVien.NganHang)
                .Where(x => x.NhanVienID == nvID)
                .Where(x => x.BangLuong.Thang == thang && x.BangLuong.Nam == nam).SingleOrDefault();

            if (bangLuong == null)
            {
                MessageBox.Show("Không có dữ liệu lương!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var data = context.BangLuongChiTiet
                .Include(x => x.NhanVien)
                .Include(x => x.HopDong)
                .Include(x => x.BangLuong)
                .Include(x => x.NhanVien.NganHang)
                .Where(x => x.NhanVienID == nvID)
                .Where(x => x.BangLuong.Thang == thang && x.BangLuong.Nam == nam)
                .Select(x => new
                {
                    x.ID,
                    x.NhanVienID,
                    x.NhanVien.MaNhanVien,
                    x.NhanVien.HoVaTen,
                    x.HopDongID,
                    x.HopDong.MaHopDong,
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
                    x.NhanVien.SoTaiKhoan,
                    x.NhanVien.NganHang.TenNganHang,
                }).ToList();

            dataTable.Clear();

            foreach (var row in data)
            {
                dataTable.AddDanhSachBangLuongChiTietRow(
                    row.ID,
                    row.NhanVienID,
                    row.MaNhanVien,
                    row.HoVaTen,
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
            LogActionThongTin("Lọc phiếu lương cá nhân", $"Người dùng xem phiếu lương cá nhân: {cboHoVaTen.Text} ({cboMaNhanVien.Text}), Tháng {thang}/{nam}, Tổng bản ghi: {data.Count}");

            ReportDataSource rds = new ReportDataSource
            {
                Name = "DanhSachBangLuongChiTiet",
                Value = dataTable
            };

            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(rds);
            reportViewer.LocalReport.ReportPath = System.IO.Path.Combine(reportsFolder, "rptPhieuLuongCaNhan.rdlc");

            ReportParameter[] param = new ReportParameter[]
            {
                new ReportParameter("HoTenNhanVien", cboHoVaTen.Text),
                new ReportParameter("MaNhanVien", cboMaNhanVien.Text),
                new ReportParameter("ThangNam", $"Tháng {thang}/{nam}"),
                new ReportParameter("SoTaiKhoan", bangLuong.NhanVien.SoTaiKhoan),
                new ReportParameter("TenNganHang", bangLuong.NhanVien.NganHang.TenNganHang),
                new ReportParameter("MaHopDong", bangLuong.HopDong.MaHopDong),
                new ReportParameter("LuongCoBan", bangLuong.LuongCoBan.ToString("#,##0")),
                new ReportParameter("SoNguoiPhuThuoc", bangLuong.SoNguoiPhuThuoc.ToString()),
                new ReportParameter("TongGiamTru", bangLuong.TongGiamTru.ToString("#,##0")),
                new ReportParameter("LuongDongBaoHiem", bangLuong.LuongDongBaoHiem.ToString("#,##0")),
                new ReportParameter("BaoHiemNhanVien", bangLuong.BaoHiemNhanVien.ToString("#,##0")),
                new ReportParameter("SoNgayCong", bangLuong.SoNgayCong.ToString()),
                new ReportParameter("TongGioCong", bangLuong.TongGioCong.ToString()),
                new ReportParameter("TongGioOT", bangLuong.TongGioOT.ToString()),
                new ReportParameter("PhuCap", bangLuong.TongPhuCap.ToString("#,##0")),
                new ReportParameter("KhauTru", bangLuong.TongKhauTru.ToString("#,##0")),
                new ReportParameter("Thuong", bangLuong.TongThuong.ToString ()),
            };

            reportViewer.LocalReport.SetParameters(param);

            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 100;
            reportViewer.RefreshReport();
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmPhieuLuongCaNhan_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }
        private IQueryable<NhanVien> ApplyScope(IQueryable<NhanVien> query)
        {
            Scope scope = phanQuyenHelper.GetScope(context, "PHIEULUONGCANHAN");

            switch (scope)
            {
                case Scope.TATCA:
                    return query;

                case Scope.PHONGBAN:
                    var pbID = context.NhanVien
                        .Where(x => x.ID == NguoiDungHienTai.NhanVienID)
                        .Select(x => x.PhongBanID)
                        .FirstOrDefault();

                    return query.Where(x => x.PhongBanID == pbID);

                case Scope.CANHAN:
                    return query.Where(x => x.ID == NguoiDungHienTai.NhanVienID);

                default:
                    return query.Where(x => false);
            }
        }

    }
}
