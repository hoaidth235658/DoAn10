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
    public partial class frmBaoCaoChamCong : baseForm, IHandleShortcut
    {
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "BAOCAOCHAMCONG";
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
        QLNS_TLDataSet.DanhSachChamCongDataTable danhSachChamCongDataTable = new QLNS_TLDataSet.DanhSachChamCongDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net8.0-windows", "Reports");

        public frmBaoCaoChamCong()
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
        private void LayNamThangVaoComboBox()
        {
            // Tháng
            cboThang.Items.AddRange(Enumerable.Range(1, 12).Cast<object>().ToArray());

            // Năm
            cboNam.Items.AddRange(Enumerable.Range(2020, 10).Cast<object>().ToArray());

            cboThang.SelectedItem = DateTime.Now.Month;
            cboNam.SelectedItem = DateTime.Now.Year;

            
        }
        private void frmBaoCaoChamCong_Load(object sender, EventArgs e)
        {
            // Load combobox
            LayNamThangVaoComboBox();
            LayPhongBanVaoComboBox();

            // Đặt mặc định
            chkTatCaCaLam.Checked = true;
            chkCaSang.Checked = false;
            chkCaChieu.Checked = false;
            chkCaToi.Checked = false;

            chkCaSang.Enabled = false;
            chkCaChieu.Enabled = false;
            chkCaToi.Enabled = false;

            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "BAOCAOCHAMCONG");

            btnLocKetQua_Click(sender, e);
        }

        private void btnLocKetQua_Click(object sender, EventArgs e)
        {
            int thang = Convert.ToInt32(cboThang.SelectedItem);
            int nam = Convert.ToInt32(cboNam.SelectedItem);

            // Lấy danh sách nhân viên được phép xem báo cáo chấm công
            var queryNhanVien = ApplyScopeBaoCaoChamCong(context.NhanVien.AsQueryable());
            var nhanVienDuocPhep = queryNhanVien.Select(nv => nv.ID).ToList();

            // Filter chấm công theo scope
            var query = context.ChamCong
                .Where(x => x.NgayCong.Month == thang && x.NgayCong.Year == nam)
                .Where(x => nhanVienDuocPhep.Contains(x.NhanVienID)) 
                .Select(x => new
                {
                    x.ID,
                    x.BangCongID,
                    x.NhanVienID,
                    x.NgayCong,
                    x.CaLamID,
                    x.GioVao,
                    x.GioRa,
                    x.SoGioLam,
                    x.SoGioOT,
                    TenPhongBan = x.NhanVien.PhongBan.TenPhongBan,
                    MaNhanVien = x.NhanVien.MaNhanVien,
                    HoVaTen = x.NhanVien.HoVaTen,
                    TenCaLam = x.CaLam.TenCaLam,
                    PhongBanID = x.NhanVien.PhongBan.ID
                });

            string moTa = "";

            if (!chkTatCaCaLam.Checked)
            {
                if (chkCaSang.Checked)
                {
                    query = query.Where(x => x.CaLamID == 1);
                    moTa += "Ca sáng, ";
                }
                if (chkCaChieu.Checked)
                {
                    query = query.Where(x => x.CaLamID == 2);
                    moTa += "Ca chiều, ";
                }
                if (chkCaToi.Checked)
                {
                    query = query.Where(x => x.CaLamID == 3);
                    moTa += "Ca tối, ";
                }
            }
            else
            {
                moTa = "Tất cả ca làm ";
            }

            if (cboPhongBan.SelectedIndex != -1)
            {
                int phongBanID = Convert.ToInt32(cboPhongBan.SelectedValue);
                query = query.Where(x => x.PhongBanID == phongBanID);

                moTa += " - PB: " + cboPhongBan.Text;
            }

            var data = query.ToList();

            danhSachChamCongDataTable.Clear();
            foreach (var row in data)
            {
                danhSachChamCongDataTable.AddDanhSachChamCongRow(
                    row.ID,
                    row.BangCongID,
                    row.NhanVienID,
                    row.NgayCong,
                    row.CaLamID,
                    row.GioVao ?? TimeSpan.Zero,
                    row.GioRa ?? TimeSpan.Zero,
                    row.SoGioLam ?? 0,
                    row.SoGioOT ?? 0,
                    row.TenPhongBan,
                    row.MaNhanVien,
                    row.HoVaTen,
                    row.TenCaLam,
                    row.PhongBanID
                );
            }

            // Log hành động lọc báo cáo
            LogActionThongTin("Lọc báo cáo chấm công", $"Người dùng lọc báo cáo chấm công - Tháng/Năm: {thang}/{nam}, {moTa}");

            ReportDataSource rds = new ReportDataSource();
            rds.Name = "DanhSachChamCong";
            rds.Value = danhSachChamCongDataTable;

            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(rds);

            reportViewer.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptBaoCaoChamCong.rdlc");

            ReportParameter[] param = new ReportParameter[]
            {
                new ReportParameter("MoTaKetQuaHienThi", "Tháng " + thang.ToString() + "/" + nam.ToString() + " - " + moTa),
                new ReportParameter("TongBanGhi", "Tổng bản ghi: " + data.Count.ToString())
            };

            reportViewer.LocalReport.SetParameters(param);

            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 100;

            reportViewer.RefreshReport();
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmBaoCaoChamCong_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void chkTatCaCaLam_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTatCaCaLam.Checked)
            {
                chkCaSang.Checked = false;
                chkCaChieu.Checked = false;
                chkCaToi.Checked = false;

                chkCaSang.Enabled = false;
                chkCaChieu.Enabled = false;
                chkCaToi.Enabled = false;
            }
            else
            {
                chkCaSang.Enabled = true;
                chkCaChieu.Enabled = true;
                chkCaToi.Enabled = true;
            }
        }
        private IQueryable<NhanVien> ApplyScopeBaoCaoChamCong(IQueryable<NhanVien> query)
        {
            Scope scope = phanQuyenHelper.GetScope(context, "BAOCAOCHAMCONG");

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
