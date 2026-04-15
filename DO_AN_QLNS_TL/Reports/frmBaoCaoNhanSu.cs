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
    public partial class frmBaoCaoNhanSu : baseForm, IHandleShortcut
    {
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "BAOCAONHANSU";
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
        QLNS_TLDataSet.DanhSachNhanVienDataTable danhSachNhanVienDataTable = new QLNS_TLDataSet.DanhSachNhanVienDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net8.0-windows", "Reports");
        public frmBaoCaoNhanSu()
        {
            InitializeComponent();
        }
        private void LayPhongBanVaoComboBox()
        {
            Scope scope = phanQuyenHelper.GetScope(context, "BAOCAOCHAMCONG");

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
        private void LayChucVuVaoComboBox()
        {
            var chucVu = context.ChucVu.ToList();
            cboChucVu.DataSource = chucVu;
            cboChucVu.DisplayMember = "TenChucVu";
            cboChucVu.ValueMember = "ID";
            cboChucVu.SelectedIndex = -1;
        }
        private void frmBaoCaoNhanSu_Load(object sender, EventArgs e)
        {
            // Load Combox
            LayPhongBanVaoComboBox();
            LayChucVuVaoComboBox();

            //Đặt mặc định
            chkTatCaNhanVien.Checked = true;
            chkChoKyHopDong.Checked = false;
            chkDangLam.Checked = false;
            chkTamNghi.Checked = false;
            chkNghiViec.Checked = false;
            chkChoKyHopDong.Enabled = false;
            chkDangLam.Enabled = false;
            chkTamNghi.Enabled = false;
            chkNghiViec.Enabled = false;

            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "BAOCAONHANSU");

            btnLocKetQua_Click(sender, e);
        }

        private void btnLocKetQua_Click(object sender, EventArgs e)
        {
            var query = ApplyScopeBaoCaoNhanSu(context.NhanVien).Select(x => new DanhSachNhanVien
            {
                ID = x.ID,
                MaNhanVien = x.MaNhanVien,
                HoVaTen = x.HoVaTen,
                NgaySinh = x.NgaySinh,
                GioiTinh = (int)x.GioiTinh,
                GioiTinhText = enumHelper.GetEnumDescription(x.GioiTinh),
                TenPhongBan = x.PhongBan.TenPhongBan,
                TenChucVu = x.ChucVu.TenChucVu,
                PhongBanID = x.PhongBanID,
                ChucVuID = x.ChucVuID,
                NgayVaoLam = x.NgayVaoLam,
                TrangThai = (int)x.TrangThai,
                TrangThaiText = enumHelper.GetEnumDescription(x.TrangThai)
            });

            string moTa = "";

            if (!chkTatCaNhanVien.Checked)
            {
                if (chkChoKyHopDong.Checked)
                {
                    query = query.Where(x => x.TrangThai == 0);
                    moTa += "Chờ ký hợp đồng, ";
                }
                if (chkDangLam.Checked)
                {
                    query = query.Where(x => x.TrangThai == 1);
                    moTa += "Đang làm, ";
                }
                if (chkTamNghi.Checked)
                {
                    query = query.Where(x => x.TrangThai == 2);
                    moTa += "Tạm nghỉ, ";
                }
                if (chkNghiViec.Checked)
                {
                    query = query.Where(x => x.TrangThai == 3);
                    moTa += "Nghỉ việc, ";
                }
            }
            else
            {
                moTa = "Tất cả nhân viên, ";
            }

            if (cboPhongBan.Text != "")
            {
                int phongBanID = Convert.ToInt32(cboPhongBan.SelectedValue);
                query = query.Where(x => x.PhongBanID == phongBanID);
                moTa += "Phòng ban: " + cboPhongBan.Text + ", ";
            }

            if (cboChucVu.Text != "")
            {
                int chucVuID = Convert.ToInt32(cboChucVu.SelectedValue);
                query = query.Where(x => x.ChucVuID == chucVuID);
                moTa += "Chức vụ: " + cboChucVu.Text + ", ";
            }

            var data = query.ToList();

            danhSachNhanVienDataTable.Clear();
            foreach (var row in data)
            {
                danhSachNhanVienDataTable.AddDanhSachNhanVienRow(
                    row.ID,
                    row.MaNhanVien,
                    row.HinhAnh,
                    row.HoVaTen,
                    row.NgaySinh,
                    enumHelper.GetEnumDescription((GioiTinh)row.GioiTinh),
                    row.CCCD,
                    row.Email,
                    row.SoDienThoai,
                    row.SoTaiKhoan,
                    row.DiaChi,
                    row.NgayVaoLam,
                    row.TrangThai,
                    row.TrangThaiText,
                    row.PhongBanID,
                    row.TenPhongBan,
                    row.ChucVuID,
                    row.TenChucVu,
                    row.NganHangID,
                    row.TenNganHang

                );
            }
            LogActionThongTin("Lọc báo cáo nhân sự", $"Người dùng lọc báo cáo nhân sự: {moTa.TrimEnd(',', ' ')}. Tổng nhân viên: {data.Count}");

            ReportDataSource rds = new ReportDataSource();
            rds.Name = "DanhSachNhanVien";
            rds.Value = danhSachNhanVienDataTable;

            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(rds);

            reportViewer.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptBaoCaoNhanSu.rdlc");

            ReportParameter[] param = new ReportParameter[]
            {
                new ReportParameter("MoTaKetQuaHienThi", "(" + moTa.TrimEnd(',', ' ') + ")"),
                new ReportParameter("TongNhanVien", "Tổng nhân viên thuộc danh sách: " + data.Count.ToString())
            };

            reportViewer.LocalReport.SetParameters(param);

            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 100;

            reportViewer.RefreshReport();
        }

        private void chkTatCaNhanVien_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTatCaNhanVien.Checked)
            {
                chkChoKyHopDong.Checked = false;
                chkDangLam.Checked = false;
                chkTamNghi.Checked = false;
                chkNghiViec.Checked = false;

                chkChoKyHopDong.Enabled = false;
                chkDangLam.Enabled = false;
                chkTamNghi.Enabled = false;
                chkNghiViec.Enabled = false;
            }
            else
            {
                chkChoKyHopDong.Enabled = true;
                chkDangLam.Enabled = true;
                chkTamNghi.Enabled = true;
                chkNghiViec.Enabled = true;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }
        private IQueryable<NhanVien> ApplyScopeBaoCaoNhanSu(IQueryable<NhanVien> query)
        {
            Scope scope = phanQuyenHelper.GetScope(context, "BAOCAONHANSU");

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

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmBaoCaoNhanSu_Load(sender, e);
        }
    }
}
