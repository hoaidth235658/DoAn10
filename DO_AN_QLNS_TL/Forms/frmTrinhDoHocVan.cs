using ClosedXML.Excel;
using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using DO_AN_QLNS_TL.Migrations;
using DocumentFormat.OpenXml.Spreadsheet;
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
using XLColor = ClosedXML.Excel.XLColor;
using NhanVien = DO_AN_QLNS_TL.Data.NhanVien;

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmTrinhDoHocVan : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        bool xuLyThem = false;
        int id;

        private bool dangDongBo = false;

        BindingSource bindingSource = new BindingSource();
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "TRINHDOHOCVAN";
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
        public frmTrinhDoHocVan()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            cboMaNhanVien.Enabled = giaTri;
            cboHoVaTen.Enabled = giaTri;
            cboLoaiBangCap.Enabled = giaTri;
            cboChuyenNganh.Enabled = giaTri;
            cboTruongHoc.Enabled = giaTri;
            dtNamTotNghiep.Enabled = giaTri;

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
        private void LayLoaiBangCapVaoComboBox()
        {
            // Load dữ liệu cho ComboBox Loại bằng cấp

            cboLoaiBangCap.DataSource = context.LoaiBangCap.ToList();
            cboLoaiBangCap.DisplayMember = "TenLoaiBangCap";
            cboLoaiBangCap.ValueMember = "ID";
            cboLoaiBangCap.SelectedIndex = -1;

            cboLocLoaiBangCap.DataSource = context.LoaiBangCap.ToList();
            cboLocLoaiBangCap.DisplayMember = "TenLoaiBangCap";
            cboLocLoaiBangCap.ValueMember = "ID";
            cboLocLoaiBangCap.SelectedIndex = -1;
        }
        private void LayTruongHocVaoComboBox()
        {
            // Load dữ liệu cho ComboBox Trường học
            var truongHoc = context.TruongHoc.ToList();

            cboTruongHoc.DataSource = context.TruongHoc.ToList();
            cboTruongHoc.DisplayMember = "TenTruong";
            cboTruongHoc.ValueMember = "ID";
            cboTruongHoc.SelectedIndex = -1;

            cboLocTruongHoc.DataSource = context.TruongHoc.ToList();
            cboLocTruongHoc.DisplayMember = "TenTruong";
            cboLocTruongHoc.ValueMember = "ID";
            cboLocTruongHoc.SelectedIndex = -1;
        }
        private void LayChuyenNganhVaoComboBox()
        {
            // Load dữ liệu cho ComboBox Chuyên ngành
            var chuyenNganh = context.ChuyenNganh.ToList();

            cboChuyenNganh.DataSource = chuyenNganh;
            cboChuyenNganh.DisplayMember = "TenChuyenNganh";
            cboChuyenNganh.ValueMember = "ID";
            cboChuyenNganh.SelectedIndex = -1;

            cboLocChuyenNganh.DataSource = chuyenNganh;
            cboLocChuyenNganh.DisplayMember = "TenChuyenNganh";
            cboLocChuyenNganh.ValueMember = "ID";
            cboLocChuyenNganh.SelectedIndex = -1;
        }
        private void frmTrinhDoHocVan_Load(object sender, EventArgs e)
        {
            // Tắt tự động tạo cột cho DataGridView
            dgvHienThi.AutoGenerateColumns = false;

            // Load dữ liệu cho ComboBox
            LayNhanVienVaoComboBox();
            LayLoaiBangCapVaoComboBox();
            LayTruongHocVaoComboBox();
            LayChuyenNganhVaoComboBox();

            // Load dữ liệu cho DataGridView
            BatTatChucNang(false);

            //List<DanhSachTrinhDoHocVan> tdhv = new List<DanhSachTrinhDoHocVan>();
            //tdhv = context.TrinhDoHocVan.AsNoTracking().Select(t => new DanhSachTrinhDoHocVan
            var query = ApplyScopeTrinhDoHocVan(
                context.TrinhDoHocVan
                    .Include(t => t.NhanVien)
                    .Include(t => t.LoaiBangCap)
                    .Include(t => t.ChuyenNganh)
                    .Include(t => t.TruongHoc)
                    .AsNoTracking()
            );
            var tdhv = query.Select(t => new DanhSachTrinhDoHocVan
            {
                ID = t.ID,
                NamTotNghiep = t.NamTotNghiep,
                TruongHocID = t.TruongHocID,
                TenTruong = t.TruongHoc.TenTruong,
                NhanVienID = t.NhanVienID,
                HoVaTen = t.NhanVien.HoVaTen,
                MaNhanVien = t.NhanVien.MaNhanVien,
                LoaiBangCapID = t.LoaiBangCapID,
                TenLoaiBangCap = t.LoaiBangCap.TenLoaiBangCap,
                ChuyenNganhID = t.ChuyenNganhID,
                TenChuyenNganh = t.ChuyenNganh.TenChuyenNganh
            }).ToList();

            bindingSource.DataSource = tdhv;

            cboMaNhanVien.DataBindings.Clear();
            cboMaNhanVien.DataBindings.Add("SelectedValue", bindingSource, "NhanVienID", false, DataSourceUpdateMode.Never);

            cboHoVaTen.DataBindings.Clear();
            cboHoVaTen.DataBindings.Add("SelectedValue", bindingSource, "NhanVienID", false, DataSourceUpdateMode.Never);

            cboLoaiBangCap.DataBindings.Clear();
            cboLoaiBangCap.DataBindings.Add("SelectedValue", bindingSource, "LoaiBangCapID", false, DataSourceUpdateMode.Never);

            cboTruongHoc.DataBindings.Clear();
            cboTruongHoc.DataBindings.Add("SelectedValue", bindingSource, "TruongHocID", false, DataSourceUpdateMode.Never);

            cboChuyenNganh.DataBindings.Clear();
            cboChuyenNganh.DataBindings.Add("SelectedValue", bindingSource, "ChuyenNganhID", false, DataSourceUpdateMode.Never);

            dtNamTotNghiep.DataBindings.Clear();
            Binding bdNamTotNghiep = new Binding("Value", bindingSource, "NamTotNghiep", true, DataSourceUpdateMode.OnPropertyChanged);

            // Khi load dữ liệu (int -> DateTime)
            bdNamTotNghiep.Format += (s, e) =>
            {
                if (e.Value != null)
                {
                    int nam = (int)e.Value;
                    e.Value = new DateTime(nam, 1, 1);
                }
            };

            // Khi lưu dữ liệu (DateTime -> int)
            bdNamTotNghiep.Parse += (s, e) =>
            {
                if (e.Value != null)
                {
                    DateTime dt = (DateTime)e.Value;
                    e.Value = dt.Year;
                }
            };
            dtNamTotNghiep.DataBindings.Add(bdNamTotNghiep);

            dgvHienThi.DataSource = bindingSource;

            // Đặt mặc định chọn tìm kiếm theo Mã nhân viên
            radTrinhDoID.Checked = true;

            cboLocTruongHoc.Text = "";
            cboLocLoaiBangCap.Text = "";
            cboLocChuyenNganh.Text = "";

            // Xóa các lỗi
            errMaNhanVien.Clear();
            errHoVaTen.Clear();
            errLoaiBangCap.Clear();
            errTruongHoc.Clear();
            errNamTotNghiep.Clear();
            errChuyenNganh.Clear();
            errLocChuyenNganh.Clear();
            errLocTruongHoc.Clear();
            errLocLoaiBangCap.Clear();
            errLocNamTotNghiep.Clear();
            errTimKiem.Clear();

            // Load TreeView
            LoadTreeTrinhDoHocVan();

            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "TRINHDOHOCVAN");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            cboMaNhanVien.SelectedIndex = -1;
            cboHoVaTen.SelectedIndex = -1;
            cboLoaiBangCap.SelectedIndex = -1;
            cboTruongHoc.SelectedIndex = -1;
            cboChuyenNganh.SelectedIndex = -1;
            dtNamTotNghiep.SetDate(DateTime.Now);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["TrinhDoHocVanID"].Value.ToString());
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
            if (string.IsNullOrWhiteSpace(cboLoaiBangCap.Text))
            {
                errLoaiBangCap.SetError(cboLoaiBangCap, "Loại bằng cấp không được để trống");
                kiemTra = false;
            }
            else
            {
                errLoaiBangCap.Clear();
            }
            if (string.IsNullOrWhiteSpace(cboTruongHoc.Text))
            {
                errTruongHoc.SetError(cboTruongHoc, "Trường học không được để trống");
                kiemTra = false;
            }
            else
            {
                errTruongHoc.Clear();
            }
            if (string.IsNullOrWhiteSpace(dtNamTotNghiep.Text))
            {
                errNamTotNghiep.SetError(dtNamTotNghiep, "Năm tốt nghiệp không được để trống");
                kiemTra = false;
            }
            else
            {
                errNamTotNghiep.Clear();
            }
            if (string.IsNullOrWhiteSpace(cboChuyenNganh.Text))
            {
                errChuyenNganh.SetError(cboChuyenNganh, "Chuyên ngành không được để trống");
                kiemTra = false;
            }
            else
            {
                errChuyenNganh.Clear();
            }
            if (dtNamTotNghiep.Value.Year > DateTime.Now.Year)
            {
                errNamTotNghiep.SetError(dtNamTotNghiep, "Năm tốt nghiệp không được lớn hơn năm hiện tại");
                kiemTra = false;
            }
            else
            {
                errNamTotNghiep.Clear();
            }
            if (kiemTra)
            {
                if (xuLyThem)
                {
                    TrinhDoHocVan tdhv = new TrinhDoHocVan();
                    tdhv.NhanVienID = Convert.ToInt32(cboMaNhanVien.SelectedValue);
                    tdhv.LoaiBangCapID = Convert.ToInt32(cboLoaiBangCap.SelectedValue);
                    tdhv.TruongHocID = Convert.ToInt32(cboTruongHoc.SelectedValue);
                    tdhv.ChuyenNganhID = Convert.ToInt32(cboChuyenNganh.SelectedValue);
                    tdhv.NamTotNghiep = dtNamTotNghiep.Value.Year;
                    context.TrinhDoHocVan.Add(tdhv);

                    context.SaveChanges();
                    LogActionThongTin("Thêm Trình độ học vấn", $"Thêm Trình độ học vấn cho nhân viên {cboMaNhanVien.Text} - {cboHoVaTen.Text}, {cboLoaiBangCap.Text}, {cboChuyenNganh.Text}, {cboTruongHoc.Text}, năm {tdhv.NamTotNghiep}");
                }
                else
                {
                    TrinhDoHocVan tdhv = context.TrinhDoHocVan.Find(id);
                    if (tdhv != null)
                    {
                        string oldInfo = $"NV: {tdhv.NhanVien.MaNhanVien} - {tdhv.NhanVien.HoVaTen}, " +
                         $"Loại bằng cấp: {tdhv.LoaiBangCap.TenLoaiBangCap}, " +
                         $"Chuyên ngành: {tdhv.ChuyenNganh.TenChuyenNganh}, " +
                         $"Trường: {tdhv.TruongHoc.TenTruong}, " +
                         $"Năm TN: {tdhv.NamTotNghiep}";

                        tdhv.NhanVienID = Convert.ToInt32(cboMaNhanVien.SelectedValue);
                        tdhv.LoaiBangCapID = Convert.ToInt32(cboLoaiBangCap.SelectedValue);
                        tdhv.TruongHocID = Convert.ToInt32(cboTruongHoc.SelectedValue);
                        tdhv.ChuyenNganhID = Convert.ToInt32(cboChuyenNganh.SelectedValue);
                        tdhv.NamTotNghiep = dtNamTotNghiep.Value.Year;
                        context.TrinhDoHocVan.Update(tdhv);

                        context.SaveChanges();
                        string newInfo = $"NV: {cboMaNhanVien.Text} - {cboHoVaTen.Text}, " +
                         $"Loại bằng cấp: {cboLoaiBangCap.Text}, " +
                         $"Chuyên ngành: {cboChuyenNganh.Text}, " +
                         $"Trường: {cboTruongHoc.Text}, " +
                         $"Năm TN: {tdhv.NamTotNghiep}";

                        // Ghi log sửa
                        LogActionThongTin("Sửa Trình độ học vấn", $"Sửa Trình độ học vấn (ID {tdhv.ID}):\nCũ -> {oldInfo}\nMới -> {newInfo}");
                    }
                    
                }
                frmTrinhDoHocVan_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa trình độ học vấn của nhân viên " + cboMaNhanVien.Text + " - " + cboHoVaTen.Text + " không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["TrinhDoHocVanID"].Value.ToString());
                    TrinhDoHocVan tdhv = context.TrinhDoHocVan.Find(id);
                    if (tdhv != null)
                    {
                        context.TrinhDoHocVan.Remove(tdhv);
                        context.SaveChanges();
                        LogActionCanhBao("Xóa Trình độ học vấn", $"Xóa Trình độ học vấn (ID {tdhv.ID}) của nhân viên {cboMaNhanVien.Text} - {cboHoVaTen.Text}: {tdhv.LoaiBangCap.TenLoaiBangCap}, {tdhv.ChuyenNganh.TenChuyenNganh}, {tdhv.TruongHoc.TenTruong}, năm {tdhv.NamTotNghiep}");
                    }
                    
                    frmTrinhDoHocVan_Load(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmTrinhDoHocVan_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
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

        private void picTimKiem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboLocChuyenNganh.Text) && string.IsNullOrWhiteSpace(cboLocTruongHoc.Text) && string.IsNullOrWhiteSpace(cboLocLoaiBangCap.Text) && string.IsNullOrWhiteSpace(dtLocNamTotNghiep.Text) && !dtLocNamTotNghiep.Checked && string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                errLocChuyenNganh.SetError(cboLocChuyenNganh, "Vui lòng chọn chuyên ngành để tìm kiếm!");
                errLocLoaiBangCap.SetError(cboLocLoaiBangCap, "Vui lòng chọn loại bằng cấp để tìm kiếm!");
                errLocTruongHoc.SetError(cboLocTruongHoc, "Vui lòng chọn trường học để tìm kiếm!");
                errLocNamTotNghiep.SetError(dtLocNamTotNghiep, "Vui lòng nhập năm tốt nghiệp để tìm kiếm!");
                if (radTrinhDoID.Checked)
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập ID trình độ để tìm kiếm!");
                else if (radMaNhanVien.Checked)
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập mã nhân viên để tìm kiếm!");
                else
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập tên nhân viên để tìm kiếm!");
            }
            else
            {
                int? chuyenNganhId = string.IsNullOrWhiteSpace(cboLocChuyenNganh.Text) ? (int?)null : Convert.ToInt32(cboLocChuyenNganh.SelectedValue);
                int? loaiBangCapId = string.IsNullOrWhiteSpace(cboLocLoaiBangCap.Text) ? (int?)null : Convert.ToInt32(cboLocLoaiBangCap.SelectedValue);
                int? truongHocId = string.IsNullOrWhiteSpace(cboLocTruongHoc.Text) ? (int?)null : Convert.ToInt32(cboLocTruongHoc.SelectedValue);
                int? namTotNghiep = dtLocNamTotNghiep.Checked ? dtLocNamTotNghiep.Value.Year : (int?)null;

                var query = ApplyScopeTrinhDoHocVan(
                    context.TrinhDoHocVan
                        .Include(t => t.LoaiBangCap)
                        .Include(t => t.ChuyenNganh)
                        .Include(t => t.TruongHoc)
                        .Include(t => t.NhanVien)
                        .AsNoTracking()
                );
                if (chuyenNganhId.HasValue)
                {
                    query = query.Where(tdhv => tdhv.ChuyenNganhID == chuyenNganhId.Value);
                }
                if (loaiBangCapId.HasValue)
                {
                    query = query.Where(tdhv => tdhv.LoaiBangCapID == loaiBangCapId.Value);
                }
                if (truongHocId.HasValue)
                {
                    query = query.Where(tdhv => tdhv.TruongHocID == truongHocId.Value);
                }
                if (namTotNghiep.HasValue)
                {
                    query = query.Where(tdhv => tdhv.NamTotNghiep == namTotNghiep);
                }
                if (radTrinhDoID.Checked)
                {
                    int id;
                    if (int.TryParse(txtTimKiem.Text, out id))
                    {
                        query = query.Where(t => t.ID == id);
                    }
                }
                else if (radMaNhanVien.Checked)
                {
                    query = query.Where(t => t.NhanVien.MaNhanVien.Contains(txtTimKiem.Text));
                }
                else
                {
                    query = query.Where(t => t.NhanVien.HoVaTen.Contains(txtTimKiem.Text));
                }

                var list = query.Select(t => new DanhSachTrinhDoHocVan
                {
                    ID = t.ID,
                    NamTotNghiep = t.NamTotNghiep,
                    TruongHocID = t.TruongHocID,
                    TenTruong = t.TruongHoc.TenTruong,
                    NhanVienID = t.NhanVienID,
                    HoVaTen = t.NhanVien.HoVaTen,
                    MaNhanVien = t.NhanVien.MaNhanVien,
                    LoaiBangCapID = t.LoaiBangCapID,
                    TenLoaiBangCap = t.LoaiBangCap.TenLoaiBangCap,
                    ChuyenNganhID = t.ChuyenNganhID,
                    TenChuyenNganh = t.ChuyenNganh.TenChuyenNganh
                }).ToList();

                if (list.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy trình độ học vấn phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            cboLocTruongHoc.Text = "";
            cboLocLoaiBangCap.Text = "";
            cboLocChuyenNganh.Text = "";
            dtLocNamTotNghiep.Checked = false;
            frmTrinhDoHocVan_Load(sender, e);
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
        private void LoadTreeTrinhDoHocVan()
        {
            tvTrinhDoHocVan.Nodes.Clear();

            TreeNode root = new TreeNode("TRÌNH ĐỘ NHÂN VIÊN");
            root.ImageIndex = 0;
            root.SelectedImageIndex = 0;

            var list = ApplyScopeTrinhDoHocVan(
                    context.TrinhDoHocVan
                        .Include(t => t.NhanVien)
                        .Include(t => t.LoaiBangCap)
                        .Include(t => t.ChuyenNganh)
                        .AsNoTracking()
                ).ToList();

            var nhanViens = list
                .GroupBy(t => t.NhanVien)
                .Select(g => new
                {
                    NhanVien = g.Key,
                    TrinhDoHocVan = g.ToList()
                }).ToList();

            foreach (var nv in nhanViens)
            {
                TreeNode nodeNV = new TreeNode($"{nv.NhanVien.MaNhanVien} - {nv.NhanVien.HoVaTen}");
                nodeNV.Tag = nv.NhanVien.ID;
                nodeNV.ImageIndex = 1;
                nodeNV.SelectedImageIndex = 1;

                foreach (var tdhv in nv.TrinhDoHocVan)
                {
                    TreeNode nodeTDHV = new TreeNode($"{tdhv.LoaiBangCap.TenLoaiBangCap} - {tdhv.ChuyenNganh.TenChuyenNganh}");

                    nodeTDHV.Tag = tdhv.ID;
                    nodeTDHV.ImageIndex = 2;
                    nodeTDHV.SelectedImageIndex = 2;

                    nodeNV.Nodes.Add(nodeTDHV);
                }

                root.Nodes.Add(nodeNV);
            }

            tvTrinhDoHocVan.Nodes.Add(root);
            root.Expand();
        }

        private void tvTrinhDoHocVan_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Level == 2)
            {
                int trinhDoHocVanID = (int)e.Node.Tag;

                var tdhv = context.TrinhDoHocVan
                    .AsNoTracking()
                    .FirstOrDefault(x => x.ID == trinhDoHocVanID);

                if (tdhv == null) return;

                cboChuyenNganh.SelectedValue = tdhv.ChuyenNganhID;
                cboLoaiBangCap.SelectedValue = tdhv.LoaiBangCapID;
                cboTruongHoc.SelectedValue = tdhv.TruongHocID;
                cboMaNhanVien.SelectedValue = tdhv.NhanVienID;
                cboHoVaTen.SelectedValue = tdhv.NhanVienID;
                dtNamTotNghiep.Value = new DateTime(tdhv.NamTotNghiep, 1, 1);
            }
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
                var dsTruongHoc = context.TruongHoc.Select(x => x.ID).ToHashSet();
                var dsLoaiBangCap = context.LoaiBangCap.Select(x => x.ID).ToHashSet();
                var dsChuyenNganh = context.ChuyenNganh.Select(x => x.ID).ToHashSet();

                table = importValidator.ValidateTrinhDoHocVan(table, dsNhanVien, dsTruongHoc, dsLoaiBangCap, dsChuyenNganh);
                if (table == null)
                    return;

                frmPreviewImport f = new frmPreviewImport(table);
                f.SaveFunction = importService.SaveTrinhDoHocVan;

                if (f.ShowDialog() == DialogResult.OK)
                {
                    LogActionThongTin("Nhập excel trình độ học vấn", $"Nhập trình độ học vấn từ Excel: {dlg.FileName}");
                    frmTrinhDoHocVan_Load(sender, e);

                }
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu tệp ra tệp tin Excel";
            saveFileDialog.Filter = "Tệp tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "TrinhDoHocVan" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[7]
                    {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("MaNhanVien", typeof(string)),
                        new DataColumn("HoVaTen", typeof(string)),
                        new DataColumn("ChuyenNganh", typeof(string)),
                        new DataColumn("LoaiBangCap", typeof(string)),
                        new DataColumn("TruongHoc", typeof(string)),
                        new DataColumn("NamTotNghiep", typeof(int)),
                    });

                    var trinhDoHocVan = ApplyScopeTrinhDoHocVan(
                        context.TrinhDoHocVan
                            .Include(p => p.NhanVien)
                            .Include(p => p.ChuyenNganh)
                            .Include(p => p.TruongHoc)
                            .Include(p => p.LoaiBangCap)
                            .AsNoTracking()
                    ).ToList();

                    if (trinhDoHocVan != null)
                    {
                        foreach (var p in trinhDoHocVan)
                            table.Rows.Add(p.ID, p.NhanVien.MaNhanVien, p.NhanVien.HoVaTen, p.ChuyenNganh.TenChuyenNganh, p.LoaiBangCap.TenLoaiBangCap, p.TruongHoc.TenTruong, p.NamTotNghiep);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "TrinhDoHocVan");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ra tệp tin Excel thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LogActionThongTin("Xuất trình độ học vấn", $"Xuất trình độ học vấn ra Excel: {saveFileDialog.FileName}");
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
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Tải template import trình độ học vấn";
            saveFileDialog.Filter = "Excel File|*.xlsx";
            saveFileDialog.FileName = "Template_Import_TrinhDoHocVan.xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add("TrinhDoHocVanTemplate");

                        // Header
                        sheet.Cell(1, 1).Value = "NhanVienID";
                        sheet.Cell(1, 2).Value = "ChuyenNganhID";
                        sheet.Cell(1, 3).Value = "LoaiBangCapID";
                        sheet.Cell(1, 4).Value = "TruongHocID";
                        sheet.Cell(1, 5).Value = "NamTotNghiep";

                        // Dữ liệu mẫu
                        sheet.Cell(2, 1).Value = "1";
                        sheet.Cell(2, 2).Value = "2";
                        sheet.Cell(2, 3).Value = "3";
                        sheet.Cell(2, 4).Value = "1";
                        sheet.Cell(2, 5).Value = "2025";

                        sheet.Cell(3, 1).Value = "2";
                        sheet.Cell(3, 2).Value = "3";
                        sheet.Cell(3, 3).Value = "1";
                        sheet.Cell(3, 4).Value = "4";
                        sheet.Cell(3, 5).Value = "2026";

                        // Style header
                        sheet.Range(1, 1, 1, 5).Style.Font.Bold = true;
                        sheet.Range(1, 1, 1, 5).Style.Fill.BackgroundColor = XLColor.LightGray;

                        sheet.Columns().AdjustToContents();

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
        // Áp dụng scope
        private IQueryable<TrinhDoHocVan> ApplyScopeTrinhDoHocVan(IQueryable<TrinhDoHocVan> query)
        {
            Scope scope = phanQuyenHelper.GetScope(context, "TRINHDOHOCVAN");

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
