using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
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

namespace DO_AN_QLNS_TL.Forms.Tabs
{
    public partial class frmBangLuong : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        bool xuLyThem = false;
        int id;

        BindingSource bindingSource = new BindingSource();
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "BANGLUONG";
            switch (e.KeyCode)
            {
                case Keys.N:
                    if (canExecuteHelper.CanExecuteCoQuyen(btnTaoBangLuong, context, maChucNang, "Them"))
                        btnTaoBangLuong.PerformClick();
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
            cboThang.Enabled = giaTri;
            cboNam.Enabled = giaTri;

            grpTimKiem.Enabled = !giaTri;
            btnTaoBangLuong.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        private void LayTrangThaiVaoComboBox()
        {
            // Load dữ liệu cho ComboBox Trạng Thái
            var listcboTrangThai = Enum.GetValues(typeof(TrangThaiBangLuong))
               .Cast<TrangThaiBangLuong>()
               .Select(x => new
               {
                   Value = (int)x,
                   Text = enumHelper.GetEnumDescription(x)
               }).ToList();

            cboTrangThai.DataSource = listcboTrangThai;
            cboTrangThai.DisplayMember = "Text";
            cboTrangThai.ValueMember = "Value";
        }
        public frmBangLuong()
        {
            InitializeComponent();
        }
        private void frmBangLuong_Load(object sender, EventArgs e)
        {
            // Thêm trạng thái vào combobox
            LayTrangThaiVaoComboBox();

            // Đặt mặc định cho cboNam và cboThang
            var dsNam = Enumerable.Range(DateTime.Now.Year - 5, 6).Reverse().ToList();
            var dsThang = Enumerable.Range(1, 12).ToList();

            cboNam.DataSource = dsNam;
            cboThang.DataSource = dsThang;

            // Đặt mặc định chọn tìm kiếm theo ID chuyên ngành
            radNam.Checked = true;

            BatTatChucNang(false);

            List<DanhSachBangLuong> bl = new List<DanhSachBangLuong>();
            bl = context.BangLuong.Select(x => new DanhSachBangLuong
            {
                ID = x.ID,
                Nam = x.Nam,
                Thang = x.Thang,
                TrangThai = (int)x.TrangThai,
                TrangThaiText = enumHelper.GetEnumDescription(x.TrangThai),
                TongTien = context.BangLuongChiTiet
                    .Where(ct => ct.BangLuongID == x.ID)
                    .Sum(ct => (decimal?)ct.TongLuongThucLinh) ?? 0

            }).OrderByDescending(x => x.Nam)
            .ThenByDescending(x => x.Thang)
            .ToList();

            bindingSource.DataSource = bl;

            cboNam.DataBindings.Clear();
            cboNam.DataBindings.Add("SelectedItem", bindingSource, "Nam", false, DataSourceUpdateMode.Never);

            cboThang.DataBindings.Clear();
            cboThang.DataBindings.Add("SelectedItem", bindingSource, "Thang", false, DataSourceUpdateMode.Never);

            cboTrangThai.DataBindings.Clear();
            cboTrangThai.DataBindings.Add("SelectedValue", bindingSource, "TrangThai", false, DataSourceUpdateMode.Never);

            dgvHienThi.DataSource = bindingSource;

            // Xóa hết các lỗi
            errNam.Clear();
            errThang.Clear();
            errTimKiem.Clear();

            // Load tình trạng bảng lương
            LoadTinhTrangBangLuong();


            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "BANGLUONG");

        }

        private void btnTaoBangLuong_Click(object sender, EventArgs e)
        {
            cboNam.SelectedIndex = -1;
            cboThang.SelectedIndex = -1;

            xuLyThem = true;
            BatTatChucNang(true);
        }

        private void btnXacNhanDaThanhToan_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["BangLuongID"].Value);

            var bangLuong = context.BangLuong.Find(id);

            var bangCong = context.BangCong.Where(x => x.Thang == bangLuong.Thang && x.Nam == bangLuong.Nam);

            if (bangLuong == null)
                return;

            if (bangLuong.TrangThai != TrangThaiBangLuong.DaTinhLuong)
            {
                MessageBox.Show("Chỉ có thể xác nhận khi đã tính lương!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmXacNhanMatKhau frm = new frmXacNhanMatKhau();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                bangLuong.TrangThai = TrangThaiBangLuong.DaThanhToan;

                if (bangCong != null)
                {
                    foreach (var bc in bangCong)
                    {
                        bc.TrangThai = TrangThaiBangCong.DaThanhToan;
                    }
                }

                context.SaveChanges();

                MessageBox.Show("Đã xác nhận thanh toán bảng lương " + cboThang.Text + "/" + cboNam.Text , "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LogActionThongTin("Xác nhận đã thanh toán bảng lương", $"ID: {bangLuong.ID}, Tháng/Năm: {bangLuong.Thang}/{bangLuong.Nam}");
            }

            frmBangLuong_Load(sender, e);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["BangLuongID"].Value.ToString());
            BangLuong bl = context.BangLuong.Find(id);
            if (bl == null)
            {
                MessageBox.Show("Bảng lương không tồn tại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            else if (bl.TrangThai != TrangThaiBangLuong.ChoMoBangLuong)
            {
                MessageBox.Show("Chỉ có thể sửa bảng lương chờ mở bảng lương", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            xuLyThem = false;
            BatTatChucNang(true);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            bool kiemTra = true;
            if (string.IsNullOrWhiteSpace(cboThang.Text))
            {
                errThang.SetError(cboThang, "Tháng không được để trống");
                kiemTra = false;
            }
            else
            {
                errThang.Clear();
            }
            if (string.IsNullOrWhiteSpace(cboNam.Text))
            {
                errNam.SetError(cboNam, "Năm không được để trống");
                kiemTra = false;
            }
            else
            {
                errNam.Clear();
            }
            if (!kiemTra)
            {
                return;
            }
            int thang = Convert.ToInt32(cboThang.SelectedItem);
            int nam = Convert.ToInt32(cboNam.SelectedItem);

            var bangLuong = context.BangLuong
                .FirstOrDefault(x => x.Thang == thang && x.Nam == nam);

            if (bangLuong != null)
            {
                errNam.SetError(cboNam, "Bảng lương tháng này đã tồn tại!");
                errThang.SetError(cboThang, "Bảng lương tháng này đã tồn tại!");
                kiemTra = false;
            }

            if (kiemTra)
            {
                if (xuLyThem)
                {
                    BangLuong bl = new BangLuong();
                    bl.Nam = Convert.ToInt32(cboNam.Text);
                    bl.Thang = Convert.ToInt32(cboThang.Text);
                    bl.TrangThai = TrangThaiBangLuong.ChoMoBangLuong;
                    context.BangLuong.Add(bl);

                    context.SaveChanges();
                    LogActionThongTin("Tạo bảng lương", $"Tháng/Năm: {cboThang.Text}/{cboNam.Text}");
                }
                else
                {
                    BangLuong bl = context.BangLuong.Find(id);
                    if (bl != null)
                    {
                        bl.Nam = Convert.ToInt32(cboNam.Text);
                        bl.Thang = Convert.ToInt32(cboThang.Text);
                        bl.TrangThai = TrangThaiBangLuong.ChoMoBangLuong;
                        context.BangLuong.Update(bl);
                    }
                    context.SaveChanges();
                    LogActionThongTin("Sửa bảng lương", $"ID: {bl.ID}, Tháng/Năm: {cboThang.Text}/{cboNam.Text}");
                }
                frmBangLuong_Load(sender, e);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmBangLuong_Load(sender, e);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["BangLuongID"].Value);
                var bl = context.BangLuong
                                .Include(b => b.BangLuongChiTiet) 
                                .FirstOrDefault(b => b.ID == id);

                if (bl == null)
                {
                    MessageBox.Show("Bảng lương không tồn tại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                bool kiemTra = true;

                if (bl.TrangThai != TrangThaiBangLuong.ChoMoBangLuong)
                {
                    MessageBox.Show("Chỉ có thể xóa bảng lương chờ mở bảng lương", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    kiemTra = false;
                }

                if(kiemTra)
                {
                    // Kiểm tra thời gian tồn tại >= 5 năm
                    if (DateTime.Now.Year - bl.Nam < 5)
                    {
                        MessageBox.Show("Chỉ có thể xóa bảng lương đã tồn tại ít nhất 5 năm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                if (MessageBox.Show($"Bạn có chắc chắn muốn xóa bảng lương {bl.Thang}/{bl.Nam} cùng tất cả dữ liệu liên quan không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // Xóa tất cả chi tiết bảng lương
                    if (bl.BangLuongChiTiet.Any())
                        context.BangLuongChiTiet.RemoveRange(bl.BangLuongChiTiet);

                    // Xóa tất cả bảng công cùng Tháng/Năm
                    var listBangCong = context.BangCong
                                        .Where(bc => bc.Thang == bl.Thang && bc.Nam == bl.Nam)
                                        .ToList();
                    if (listBangCong.Any())
                        context.BangCong.RemoveRange(listBangCong);

                    // Xóa bảng lương chính
                    context.BangLuong.Remove(bl);

                    context.SaveChanges();

                    LogActionCanhBao("Xóa bảng lương", $"ID: {bl.ID}, Tháng/Năm: {bl.Thang}/{bl.Nam}");
                    frmBangLuong_Load(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void picTimKiem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                if (radNam.Checked)
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập năm cần tìm kiếm!");
                }
                else
                {
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập tháng cần tìm kiếm!");
                }
                return;
            }
            else
            {
                errTimKiem.Clear();
                List<BangLuong> bl = new List<BangLuong>();
                if (radNam.Checked)
                {
                    int nam;
                    if (int.TryParse(txtTimKiem.Text, out nam))
                    {
                        bl = context.BangLuong.Where(c => c.Nam == nam).ToList();
                    }
                }
                else
                {
                    int thang;
                    if (int.TryParse(txtTimKiem.Text, out thang))
                    {
                        bl = context.BangLuong.Where(c => c.Thang == thang).ToList();
                    }
                }
                if (bl.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy bảng lương phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    bindingSource.DataSource = bl;
                }
            }
        }

        private void picHuyTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            frmBangLuong_Load(sender, e);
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
        private void LoadTinhTrangBangLuong()
        {
            int tongBangLuong = dgvHienThi.Rows.Count;
            int soChoMoBangLuong = dgvHienThi.Rows.Cast<DataGridViewRow>()
                .Count(r => Convert.ToInt32(r.Cells["TrangThai"].Value) == (int)TrangThaiBangLuong.ChoMoBangLuong);
            int soDangTinh = dgvHienThi.Rows.Cast<DataGridViewRow>()
                .Count(r => Convert.ToInt32(r.Cells["TrangThai"].Value) == (int)TrangThaiBangLuong.DangTinh);
            int soDaTinhLuong = dgvHienThi.Rows.Cast<DataGridViewRow>()
                .Count(r => Convert.ToInt32(r.Cells["TrangThai"].Value) == (int)TrangThaiBangLuong.DaTinhLuong);
            int soDaThanhToan = dgvHienThi.Rows.Cast<DataGridViewRow>()
                .Count(r => Convert.ToInt32(r.Cells["TrangThai"].Value) == (int)TrangThaiBangLuong.DaThanhToan);

            float phanTramChoMoBangLuong = tongBangLuong == 0 ? 0 : (soChoMoBangLuong * 100f / tongBangLuong);
            float phanTramDangTinh = tongBangLuong == 0 ? 0 : (soDangTinh * 100f / tongBangLuong);
            float phanTramDaTinhLuong = tongBangLuong == 0 ? 0 : (soDaTinhLuong * 100f / tongBangLuong);
            float phanTramDaThanhToan = tongBangLuong == 0 ? 0 : (soDaThanhToan * 100f / tongBangLuong);

            progressChoMoBangLuong.Value = tongBangLuong == 0 ? 0 : ((int)phanTramChoMoBangLuong);
            progressDangTinh.Value = tongBangLuong == 0 ? 0 : ((int)phanTramDangTinh);
            progressDaTinhLuong.Value = tongBangLuong == 0 ? 0 : ((int)phanTramDaTinhLuong);
            progressDaThanhToan.Value = tongBangLuong == 0 ? 0 : ((int)phanTramDaThanhToan);

            lblTongBangLuong.Text = tongBangLuong.ToString();
            lblChoMoBangLuong.Text = soChoMoBangLuong.ToString();
            lblDangTinh.Text = soDangTinh.ToString();
            lblDaTinhLuong.Text = soDaTinhLuong.ToString();
            lblDaThanhToan.Text = soDaThanhToan.ToString();

            lblPhanTramChoMoBangLuong.Text = $"{phanTramChoMoBangLuong:F2}%";
            lblPhanTramDangTinh.Text = $"{phanTramDangTinh:F2}%";
            lblPhanTramDaTinhLuong.Text = $"{phanTramDaTinhLuong:F2}%";
            lblPhanTramDaThanhToan.Text = $"{phanTramDaThanhToan:F2}%";

        }

        private void btnMoTinhBangLuong_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["BangLuongID"].Value.ToString());

            BangLuong bangLuong = context.BangLuong.Find(id);

            if (bangLuong == null)
                return;

            if (bangLuong.TrangThai != TrangThaiBangLuong.ChoMoBangLuong)
            {
                MessageBox.Show("Chỉ có thể mở bảng lương ở trạng thái chờ mở bảng lương!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            bangLuong.TrangThai = TrangThaiBangLuong.DangTinh;

            context.SaveChanges();

            MessageBox.Show("Đã tạo bảng lương " + bangLuong.Thang + "/" + bangLuong.Nam, "Mở bảng lương", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LogActionThongTin("Mở bảng lương", $"ID: {bangLuong.ID}, Tháng/Năm: {bangLuong.Thang}/{bangLuong.Nam}");

            frmBangLuong_Load(sender, e);
        }

        private void btnXacNhanDaTinh_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["BangLuongID"].Value.ToString());

            BangLuong bangLuong = context.BangLuong.Find(id);

            if (bangLuong == null)
                return;
            if (bangLuong.TrangThai != TrangThaiBangLuong.DangTinh)
            {
                MessageBox.Show("Chỉ có thể chuyển bảng lương thành xác nhận đã tính khi đang ở trạng thái đang tính!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmXacNhanMatKhau _frmXacNhanMatKhau = new frmXacNhanMatKhau();
            if (_frmXacNhanMatKhau.ShowDialog() == DialogResult.OK)
            {

                // Cập nhật trạng thái
                bangLuong.TrangThai = TrangThaiBangLuong.DaTinhLuong;
                context.BangLuong.Update(bangLuong);
                context.SaveChanges();

                MessageBox.Show("Đã tính bảng lương " + cboThang.Text + "/" + cboNam.Text, "Tính bảng lương", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LogActionThongTin("Xác nhận đã tính bảng lương", $"ID: {bangLuong.ID}, Tháng/Năm: {bangLuong.Thang}/{bangLuong.Nam}");
            }
            frmBangLuong_Load(sender, e);
        }

        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["BangLuongID"].Value);
            int thang = Convert.ToInt32(cboThang.Text);
            int nam = Convert.ToInt32(cboNam.Text);

            frmBangLuongChiTiet f = new frmBangLuongChiTiet(id, thang, nam);

            frmChinh frm = (frmChinh)this.ParentForm;
            frm.OpenChildForm(f);
        }

        private void dgvHienThi_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnXemChiTiet_Click(sender, e);
        }
    }
}
