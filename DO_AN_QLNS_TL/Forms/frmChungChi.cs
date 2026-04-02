using ClosedXML.Excel;
using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using DO_AN_QLNS_TL.Migrations;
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
using NhanVien = DO_AN_QLNS_TL.Data.NhanVien;

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmChungChi : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        bool xuLyThem = false;
        int id;

        private bool dangDongBo = false;

        BindingSource bindingSource = new BindingSource();
        public frmChungChi()
        {
            InitializeComponent();
        }
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "CHUNGCHI";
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
        public void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            cboMaNhanVien.Enabled = giaTri;
            cboHoVaTen.Enabled = giaTri;
            cboLoaiChungChi.Enabled = giaTri;
            dtNgayHetHan.Enabled = giaTri;
            dtNgayCap.Enabled = giaTri;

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
        private void LayLoaiChungChiVaoComboBox()
        {
            // Load dữ liệu cho ComboBox Loại bằng cấp

            cboLoaiChungChi.DataSource = context.LoaiChungChi.ToList();
            cboLoaiChungChi.DisplayMember = "TenLoaiChungChi";
            cboLoaiChungChi.ValueMember = "ID";
            cboLoaiChungChi.SelectedIndex = -1;

            cboLocLoaiChungChi.DataSource = context.LoaiChungChi.ToList();
            cboLocLoaiChungChi.DisplayMember = "TenLoaiChungChi";
            cboLocLoaiChungChi.ValueMember = "ID";
            cboLocLoaiChungChi.SelectedIndex = -1;
        }
        private void frmChungChi_Load(object sender, EventArgs e)
        {
            // Tắt tự động tạo cột cho DataGridView
            dgvHienThi.AutoGenerateColumns = false;

            // Load dữ liệu cho ComboBox
            LayNhanVienVaoComboBox();
            LayLoaiChungChiVaoComboBox();

            // Load dữ liệu cho DataGridView
            BatTatChucNang(false);

            var query = ApplyScopeChungChi(
                context.ChungChi
                    .Include(t => t.NhanVien)
                    .Include(t => t.LoaiChungChi)
                    .AsNoTracking()
            );
            var cc = query.Select(t => new DanhSachChungChi
            {
                ID = t.ID,
                NgayCap = t.NgayCap,
                NgayHetHan = t.NgayHetHan,
                NhanVienID = t.NhanVienID,
                HoVaTen = t.NhanVien.HoVaTen,
                MaNhanVien = t.NhanVien.MaNhanVien,
                LoaiChungChiID = t.LoaiChungChiID,
                TenLoaiChungChi = t.LoaiChungChi.TenLoaiChungChi
            }).ToList();

            bindingSource.DataSource = cc;

            cboMaNhanVien.DataBindings.Clear();
            cboMaNhanVien.DataBindings.Add("SelectedValue", bindingSource, "NhanVienID", false, DataSourceUpdateMode.Never);

            cboHoVaTen.DataBindings.Clear();
            cboHoVaTen.DataBindings.Add("SelectedValue", bindingSource, "NhanVienID", false, DataSourceUpdateMode.Never);

            cboLoaiChungChi.DataBindings.Clear();
            cboLoaiChungChi.DataBindings.Add("SelectedValue", bindingSource, "LoaiChungChiID", false, DataSourceUpdateMode.Never);

            dtNgayCap.DataBindings.Clear();
            dtNgayCap.DataBindings.Add("Value", bindingSource, "NgayCap", false, DataSourceUpdateMode.Never);

            dgvHienThi.DataSource = bindingSource;

            // Đặt mặc định chọn tìm kiếm theo Mã nhân viên
            radChungChiID.Checked = true;

            cboLocLoaiChungChi.Text = "";

            // Xóa các lỗi
            errMaNhanVien.Clear();
            errHoVaTen.Clear();
            errLoaiChungChi.Clear();
            errNgayCap.Clear();
            errLocLoaiChungChi.Clear();
            errLocNgayCap.Clear();
            errLocNgayHetHan.Clear();
            errTimKiem.Clear();

            // Load TreeView
            LoadTreeChungChi();

            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "CHUNGCHI");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            cboMaNhanVien.SelectedIndex = -1;
            cboHoVaTen.SelectedIndex = -1;
            cboLoaiChungChi.SelectedIndex = -1;
            dtNgayCap.Value = DateTime.Now;
            dtNgayHetHan.Value = DateTime.Now;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["ChungChiID"].Value.ToString());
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
            if (string.IsNullOrWhiteSpace(cboLoaiChungChi.Text))
            {
                errLoaiChungChi.SetError(cboLoaiChungChi, "Loại chứng chỉ không được để trống");
                kiemTra = false;
            }
            else
            {
                errLoaiChungChi.Clear();
            }
            if (string.IsNullOrWhiteSpace(dtNgayCap.Text))
            {
                errNgayCap.SetError(dtNgayCap, "Ngày cấp chứng chỉ không được để trống");
                kiemTra = false;
            }
            else
            {
                errNgayCap.Clear();
            }
            if (dtNgayCap.Checked == true)
            {
                if (dtNgayCap.Value > dtNgayHetHan.Value)
                {
                    errNgayCap.SetError(dtNgayCap, "Ngày cấp chứng chỉ không được lớn hơn ngày hết hạn");
                    kiemTra = false;
                }
            }
            else
            {
                errNgayCap.Clear();
            }

            if (kiemTra)
            {
                if (xuLyThem)
                {
                    ChungChi cc = new ChungChi();
                    cc.NhanVienID = Convert.ToInt32(cboMaNhanVien.SelectedValue);
                    cc.LoaiChungChiID = Convert.ToInt32(cboLoaiChungChi.SelectedValue);
                    cc.NgayCap = dtNgayCap.Value;
                    cc.NgayHetHan = dtNgayHetHan.Checked ? dtNgayHetHan.Value : (DateTime?)null;
                    context.ChungChi.Add(cc);

                    context.SaveChanges();
                    LogActionThongTin("Thêm chứng chỉ", $"NV={cboMaNhanVien.Text} - {cboHoVaTen.Text}, Loại: {cboLoaiChungChi.Text}, Ngày cấp: {dtNgayCap.Value.ToShortDateString()}");
                }
                else
                {
                    ChungChi cc = context.ChungChi.Find(id);
                    if (cc != null)
                    {
                        cc.NhanVienID = Convert.ToInt32(cboMaNhanVien.SelectedValue);
                        cc.LoaiChungChiID = Convert.ToInt32(cboLoaiChungChi.SelectedValue);
                        cc.NgayCap = dtNgayCap.Value;
                        cc.NgayHetHan = dtNgayHetHan.Checked ? dtNgayHetHan.Value : (DateTime?)null;
                        context.ChungChi.Update(cc);
                    }
                    context.SaveChanges();
                    LogActionThongTin("Sửa chứng chỉ", $"NV={cboMaNhanVien.Text} - {cboHoVaTen.Text}, Loại: {cboLoaiChungChi.Text}, Ngày cấp: {dtNgayCap.Value.ToShortDateString()}");
                }
                frmChungChi_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa chứng chỉ của nhân viên " + cboMaNhanVien.Text + " - " + cboHoVaTen.Text + " không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["ChungChiID"].Value.ToString());
                    ChungChi cc = context.ChungChi.Find(id);
                    if (cc != null)
                    {
                        context.ChungChi.Remove(cc);
                    }
                    context.SaveChanges();
                    LogActionCanhBao("Xóa chứng chỉ", $"NV={cboMaNhanVien.Text} - {cboHoVaTen.Text}, Loại: {cboLoaiChungChi.Text}, Ngày cấp: {dtNgayCap.Value.ToShortDateString()}");
                    frmChungChi_Load(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmChungChi_Load(sender, e);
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

        private void picTimKiem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboLocLoaiChungChi.Text) && !dtLocNgayCap.Checked && !dtLocNgayHetHan.Checked && string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                errLocLoaiChungChi.SetError(cboLocLoaiChungChi, "Vui lòng chọn loại chứng chỉ để tìm kiếm!");
                errLocNgayCap.SetError(dtLocNgayCap, "Vui lòng nhập ngày cấp chứng chỉ để tìm kiếm!");
                errLocNgayHetHan.SetError(dtLocNgayHetHan, "Vui nhập ngày hết hạn để tìm kiếm!");

                if (radChungChiID.Checked)
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập ID chứng chỉ để tìm kiếm!");
                else if (radMaNhanVien.Checked)
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập mã nhân viên để tìm kiếm!");
                else
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập tên nhân viên để tìm kiếm!");
            }
            else
            {
                int? loaiChungChiId = string.IsNullOrWhiteSpace(cboLocLoaiChungChi.Text) ? (int?)null : Convert.ToInt32(cboLocLoaiChungChi.SelectedValue);
                DateTime? ngayCap = dtLocNgayCap.Checked ? dtLocNgayCap.Value : (DateTime?)null;
                DateTime? ngayHetHan = dtLocNgayHetHan.Checked ? dtLocNgayHetHan.Value : (DateTime?)null;

                var query = ApplyScopeChungChi(
                    context.ChungChi
                        .Include(c => c.NhanVien)
                        .Include(c => c.LoaiChungChi)
                        .AsNoTracking()
                );

                if (loaiChungChiId.HasValue)
                {
                    query = query.Where(cc => cc.LoaiChungChiID == loaiChungChiId.Value);
                }
                if (ngayCap.HasValue)
                {
                    query = query.Where(cc => cc.NgayCap.Date == ngayCap.Value.Date);
                }
                if (ngayHetHan.HasValue)
                {
                    query = query.Where(cc => cc.NgayHetHan.HasValue && cc.NgayHetHan.Value.Date == ngayHetHan.Value.Date);
                }
                if (radChungChiID.Checked)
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

                var list = query.Select(c => new DanhSachChungChi
                {
                    ID = c.ID,
                    NhanVienID = c.NhanVienID,
                    HoVaTen = c.NhanVien.HoVaTen,
                    MaNhanVien = c.NhanVien.MaNhanVien,
                    LoaiChungChiID = c.LoaiChungChiID,
                    TenLoaiChungChi = c.LoaiChungChi.TenLoaiChungChi,
                    NgayCap = c.NgayCap,
                    NgayHetHan = c.NgayHetHan
                }).ToList();

                if (list.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy chứng chỉ phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            cboLocLoaiChungChi.Text = "";
            dtLocNgayCap.Checked = false;
            dtLocNgayHetHan.Checked = false;
            frmChungChi_Load(sender, e);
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
        private void LoadTreeChungChi()
        {
            tvChungChi.Nodes.Clear();

            TreeNode root = new TreeNode("CHỨNG CHỈ NHÂN VIÊN");
            root.ImageIndex = 0;
            root.SelectedImageIndex = 0;

            var list = ApplyScopeChungChi(
                    context.ChungChi
                        .Include(c => c.NhanVien)
                        .Include(c => c.LoaiChungChi)
                        .AsNoTracking()
               ).ToList();

            var nhanViens = list
                .GroupBy(c => c.NhanVien)
                .Select(g => new
                {
                    NhanVien = g.Key,
                    ChungChi = g.ToList()
                }).ToList();

            foreach (var nv in nhanViens)
            {
                TreeNode nodeNV = new TreeNode($"{nv.NhanVien.MaNhanVien} - {nv.NhanVien.HoVaTen}");
                nodeNV.Tag = nv.NhanVien.ID;
                nodeNV.ImageIndex = 1;
                nodeNV.SelectedImageIndex = 1;

                foreach (var cc in nv.ChungChi)
                {
                    TreeNode nodeCC = new TreeNode($"{cc.LoaiChungChi.TenLoaiChungChi}");

                    nodeCC.Tag = cc.ID;
                    nodeCC.ImageIndex = 2;
                    nodeCC.SelectedImageIndex = 2;

                    nodeNV.Nodes.Add(nodeCC);
                }

                root.Nodes.Add(nodeNV);
            }

            tvChungChi.Nodes.Add(root);
            root.Expand();
        }

        private void tvChungChi_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Level == 2)
            {
                int chungChiID = (int)e.Node.Tag;

                var cc = context.ChungChi
                    .AsNoTracking()
                    .FirstOrDefault(x => x.ID == chungChiID);

                if (cc == null) return;

                cboLoaiChungChi.SelectedValue = cc.LoaiChungChiID;
                dtNgayCap.Value = cc.NgayCap;
                if (cc.NgayHetHan.HasValue)
                {
                    dtNgayHetHan.Checked = true;
                    dtNgayHetHan.Value = cc.NgayHetHan.Value;
                }
                else
                {
                    dtNgayHetHan.Checked = false;
                }
                cboMaNhanVien.SelectedValue = cc.NhanVienID;
                cboHoVaTen.SelectedValue = cc.NhanVienID;
            }
        }

        private void dgvHienThi_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHienThi.CurrentRow == null)
                return;

            var value = dgvHienThi.CurrentRow.Cells["NgayHetHan"].Value;

            if (value == DBNull.Value || value == null)
            {
                dtNgayHetHan.Checked = false;
            }
            else
            {
                dtNgayHetHan.Checked = true;
                dtNgayHetHan.Value = Convert.ToDateTime(value);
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

                var dsLoaiChungChi = context.LoaiChungChi.Select(x => x.ID).ToHashSet();

                table = importValidator.ValidateChungChi(table, dsNhanVien, dsLoaiChungChi);
                if (table == null)
                    return;

                frmPreviewImport f = new frmPreviewImport(table);
                f.SaveFunction = importService.SaveChungChi;

                if (f.ShowDialog() == DialogResult.OK)
                {
                    LogActionThongTin("Nhập Excel chứng chỉ", $"File: {dlg.FileName}, Số bản ghi: {table.Rows.Count}");
                    frmChungChi_Load(sender, e);

                }
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu tệp ra tệp tin Excel";
            saveFileDialog.Filter = "Tệp tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "ChungChi" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[6]
                    {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("MaNhanVien", typeof(string)),
                        new DataColumn("HoVaTen", typeof(string)),
                        new DataColumn("LoaiChungChi", typeof(string)),
                        new DataColumn("NgayCap", typeof(DateTime)),
                        new DataColumn("NgayHetHan", typeof(DateTime)),
                    });

                    var chungChi = ApplyScopeChungChi(context.ChungChi
                        .Include(p => p.NhanVien)
                        .Include(P => P.LoaiChungChi))
                        .ToList();
                    if (chungChi != null)
                    {
                        foreach (var p in chungChi)
                            table.Rows.Add(p.ID, p.NhanVien.MaNhanVien, p.NhanVien.HoVaTen, p.LoaiChungChiID, p.NgayCap, p.NgayHetHan);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "ChungChi");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ra tệp tin Excel thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LogActionThongTin("Xuất Excel chứng chỉ", $"File: {saveFileDialog.FileName}, Số bản ghi: {chungChi.Count}");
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
            saveFileDialog.Title = "Tải template import chứng chỉ";
            saveFileDialog.Filter = "Excel File|*.xlsx";
            saveFileDialog.FileName = "Template_Import_ChungChi.xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add("ChungChiTemplate");

                        // Header
                        sheet.Cell(1, 1).Value = "NhanVienID";
                        sheet.Cell(1, 2).Value = "LoaiChungChiID";
                        sheet.Cell(1, 3).Value = "NgayCap";
                        sheet.Cell(1, 4).Value = "NgayHetHan";

                        // Dữ liệu mẫu
                        sheet.Cell(2, 1).Value = "NV01";
                        sheet.Cell(2, 2).Value = "1";
                        sheet.Cell(2, 3).Value = "11/11/2025";
                        sheet.Cell(2, 4).Value = "11/11/2027";

                        sheet.Cell(3, 1).Value = "NV05";
                        sheet.Cell(3, 2).Value = "2";
                        sheet.Cell(3, 3).Value = "11/01/2025";
                        sheet.Cell(3, 4).Value = "11/11/2026";

                        sheet.Columns().AdjustToContents();

                        // Style header
                        sheet.Range(1, 1, 1, 4).Style.Font.Bold = true;
                        sheet.Range(1, 1, 1, 4).Style.Fill.BackgroundColor = XLColor.LightGray;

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
        private IQueryable<ChungChi> ApplyScopeChungChi(IQueryable<ChungChi> query)
        {
            Scope scope = phanQuyenHelper.GetScope(context, "CHUNGCHI");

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
