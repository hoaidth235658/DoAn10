using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using DocumentFormat.OpenXml.Presentation;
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

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmBangCong : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        bool xuLyThem = false;
        int id;

        BindingSource bindingSource = new BindingSource();
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "BANGCONG";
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
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        public frmBangCong()
        {
            InitializeComponent();
        }
        private void LayTrangThaiVaoComboBox()
        {
            // Load dữ liệu cho ComboBox Trạng Thái
            var listcboTrangThai = Enum.GetValues(typeof(TrangThaiBangCong))
               .Cast<TrangThaiBangCong>()
               .Select(x => new
               {
                   Value = (int)x,
                   Text = enumHelper.GetEnumDescription(x)
               }).ToList();

            cboTrangThai.DataSource = listcboTrangThai;
            cboTrangThai.DisplayMember = "Text";
            cboTrangThai.ValueMember = "Value";
        }

        private void frmBangCong_Load(object sender, EventArgs e)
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

            List<DanhSachBangCong> bc = new List<DanhSachBangCong>();
            bc = context.BangCong.Select(x => new DanhSachBangCong
            {
                ID = x.ID,
                Nam = x.Nam,
                Thang = x.Thang,
                TrangThai = (int)x.TrangThai,
                TrangThaiText = enumHelper.GetEnumDescription(x.TrangThai),
            }).OrderByDescending(x => x.Nam)
            .ThenByDescending(x => x.Thang)
            .ToList();

            bindingSource.DataSource = bc;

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

            // Load tình trạng bảng công 
            LoadTinhTrangBangCong();


            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "BANGCONG");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            cboNam.SelectedIndex = -1;
            cboThang.SelectedIndex = -1;

            xuLyThem = true;
            BatTatChucNang(true);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["BangCongID"].Value.ToString());
            BangCong bc = context.BangCong.Find(id);
            if (bc == null)
            {
                MessageBox.Show("Bảng công không tồn tại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            else if (bc.TrangThai != TrangThaiBangCong.ChoMoChamCong)
            {
                MessageBox.Show("Chỉ có thể sửa bảng công chờ mở chấm công", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            var bangCong = context.BangCong
                .FirstOrDefault(x => x.Thang == thang && x.Nam == nam);

            if (bangCong != null)
            {
                errNam.SetError(cboNam, "Bảng công tháng này đã tồn tại!");
                errThang.SetError(cboThang, "Bảng công tháng này đã tồn tại!");
                kiemTra = false;
            }

            if (kiemTra)
            {
                if (xuLyThem)
                {
                    BangCong bc = new BangCong();
                    bc.Nam = Convert.ToInt32(cboNam.Text);
                    bc.Thang = Convert.ToInt32(cboThang.Text);
                    bc.TrangThai = TrangThaiBangCong.ChoMoChamCong;
                    context.BangCong.Add(bc);

                    context.SaveChanges();
                    LogActionThongTin("Thêm bảng công", $"Tháng/Năm: {bc.Thang}/{bc.Nam}, Trạng thái: {bc.TrangThai}");
                }
            
                else
                {
                    BangCong bc = context.BangCong.Find(id);
                    if (bc != null)
                    {
                        bc.Nam = Convert.ToInt32(cboNam.Text);
                        bc.Thang = Convert.ToInt32(cboThang.Text);
                        bc.TrangThai = TrangThaiBangCong.ChoMoChamCong;
                        context.BangCong.Update(bc);
                    }
                    context.SaveChanges();

                    LogActionThongTin("Sửa bảng công", $"ID: {bc.ID}, Tháng/Năm: {bc.Thang}/{bc.Nam}, Trạng thái: {bc.TrangThai}");
            }
                frmBangCong_Load(sender, e);
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["BangCongID"].Value);
                var bc = context.BangCong
                                .Include(b => b.ChamCong) 
                                .FirstOrDefault(b => b.ID == id);

                if (bc == null)
                {
                    MessageBox.Show("Bảng công không tồn tại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                bool kiemTra = true;

                if (bc.TrangThai != TrangThaiBangCong.ChoMoChamCong)
                {
                    MessageBox.Show("Chỉ có thể xóa bảng công chờ mở chấm công", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    kiemTra = false;
                }

                if(kiemTra)
                {
                    //Kiểm tra thời gian tồn tại >= 5 năm
                    if (DateTime.Now.Year - bc.Nam < 5)
                    {
                        MessageBox.Show("Chỉ có thể xóa bảng công đã tồn tại ít nhất 5 năm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                if (MessageBox.Show($"Bạn có chắc chắn muốn xóa bảng công {bc.Thang}/{bc.Nam} cùng tất cả dữ liệu liên quan không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // Xóa chi tiết chấm công
                    if (bc.ChamCong.Any())
                        context.ChamCong.RemoveRange(bc.ChamCong);

                    // Xóa bảng công chính
                    context.BangCong.Remove(bc);

                    //  Xóa luôn chi tiết bảng lương liên quan tháng/năm này
                    var listBangLuong = context.BangLuong
                                        .Include(bl => bl.BangLuongChiTiet)
                                        .Where(bl => bl.Thang == bc.Thang && bl.Nam == bc.Nam)
                                        .ToList();

                    foreach (var bl in listBangLuong)
                    {
                        if (bl.BangLuongChiTiet.Any())
                            context.BangLuongChiTiet.RemoveRange(bl.BangLuongChiTiet);

                        context.BangLuong.Remove(bl);
                    }

                    context.SaveChanges();

                    LogActionCanhBao("Xóa bảng công", $"ID: {bc.ID}, Tháng/Năm: {bc.Thang}/{bc.Nam} và chi tiết bảng lương liên quan");
                    frmBangCong_Load(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmBangCong_Load(sender, e);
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
                List<BangCong> bc = new List<BangCong>();
                if (radNam.Checked)
                {
                    int nam;
                    if (int.TryParse(txtTimKiem.Text, out nam))
                    {
                        bc = context.BangCong.Where(c => c.Nam == nam).ToList();
                    }
                }
                else
                {
                    int thang;
                    if (int.TryParse(txtTimKiem.Text, out thang))
                    {
                        bc = context.BangCong.Where(c => c.Thang == thang).ToList();
                    }
                }
                if (bc.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy bảng công phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    bindingSource.DataSource = bc;
                }
            }
        }

        private void picHuyTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            frmBangCong_Load(sender, e);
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
        private void LoadTinhTrangBangCong()
        {
            int tongBangCong = dgvHienThi.Rows.Count;
            int soChoMoChamCong = dgvHienThi.Rows.Cast<DataGridViewRow>()
                .Count(r => Convert.ToInt32(r.Cells["TrangThai"].Value) == (int)TrangThaiBangCong.ChoMoChamCong);
            int soDangMo = dgvHienThi.Rows.Cast<DataGridViewRow>()
                .Count(r => Convert.ToInt32(r.Cells["TrangThai"].Value) == (int)TrangThaiBangCong.DangMo);
            int soDaKhoa = dgvHienThi.Rows.Cast<DataGridViewRow>()
                .Count(r => Convert.ToInt32(r.Cells["TrangThai"].Value) == (int)TrangThaiBangCong.DaKhoa);
            int soDaTinhLuong = dgvHienThi.Rows.Cast<DataGridViewRow>()
                .Count(r => Convert.ToInt32(r.Cells["TrangThai"].Value) == (int)TrangThaiBangCong.DaTinhLuong);
            int soDaThanhToan = dgvHienThi.Rows.Cast<DataGridViewRow>()
                .Count(r => Convert.ToInt32(r.Cells["TrangThai"].Value) == (int)TrangThaiBangCong.DaThanhToan);

            float phanTramChoMoChamCong = tongBangCong == 0 ? 0 : (soChoMoChamCong * 100f / tongBangCong);
            float phanTramDangMo = tongBangCong == 0 ? 0 : (soDangMo * 100f / tongBangCong);
            float phanTramDaKhoa = tongBangCong == 0 ? 0 : (soDaKhoa * 100f / tongBangCong);
            float phanTramDaTinhLuong = tongBangCong == 0 ? 0 : (soDaTinhLuong * 100f / tongBangCong);
            float phanTramDaThanhToan = tongBangCong == 0 ? 0 : (soDaThanhToan * 100f / tongBangCong);

            progressChoMoChamCong.Value = tongBangCong == 0 ? 0 : ((int)phanTramChoMoChamCong);
            progressDaMo.Value = tongBangCong == 0 ? 0 : ((int)phanTramDangMo);
            progressDaKhoa.Value = tongBangCong == 0 ? 0 : ((int)phanTramDaKhoa);
            progressDaTinhLuong.Value = tongBangCong == 0 ? 0 : ((int)phanTramDaTinhLuong);
            progressDaThanhToan.Value = tongBangCong == 0 ? 0 : ((int)phanTramDaThanhToan);

            lblTongBangCong.Text = tongBangCong.ToString();
            lblChoMoChamCong.Text = soChoMoChamCong.ToString();
            lblDaMo.Text = soDangMo.ToString();
            lblDaKhoa.Text = soDaKhoa.ToString();
            lblDaTinhLuong.Text = soDaTinhLuong.ToString();
            lblDaThanhToan.Text = soDaThanhToan.ToString();

            lblPhanTramChoMoChamCong.Text = $"{phanTramChoMoChamCong:F2}%";
            lblPhanTramDaMo.Text = $"{phanTramDangMo:F2}%";
            lblPhanTramDaKhoa.Text = $"{phanTramDaKhoa:F2}%";
            lblPhanTramDaTinhLuong.Text = $"{phanTramDaTinhLuong:F2}%";
            lblPhanTramDaThanhToan.Text = $"{phanTramDaThanhToan:F2}%";

        }

        private void btnMoChamCong_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["BangCongID"].Value.ToString());

            BangCong bangCong = context.BangCong.Find(id);

            if (bangCong == null)
                return;

            if (bangCong.TrangThai != TrangThaiBangCong.ChoMoChamCong)
            {
                MessageBox.Show("Chỉ có thể mở bảng công ở trạng thái chờ chấm công!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            bangCong.TrangThai = TrangThaiBangCong.DangMo;

            context.SaveChanges();

            MessageBox.Show("Đã tạo bảng chấm công " + bangCong.Thang + "/" + bangCong.Nam, "Mở bảng công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LogActionThongTin("Mở chấm công", $"ID: {bangCong.ID}, Tháng/Năm: {bangCong.Thang}/{bangCong.Nam}");

            frmBangCong_Load(sender, e);
        }

        private void btnKhoaChamCong_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["BangCongID"].Value.ToString());

            BangCong bangCong = context.BangCong.Find(id);

            if (bangCong == null)
                return;
            if (bangCong.TrangThai != TrangThaiBangCong.DangMo)
            {
                MessageBox.Show("Chỉ có thể khóa bảng công khi bảng công đang ở trạng thái đang mở!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmXacNhanMatKhau _frmXacNhanMatKhau = new frmXacNhanMatKhau();
            if (_frmXacNhanMatKhau.ShowDialog() == DialogResult.OK)
            {

                // Cập nhật trạng thái
                bangCong.TrangThai = TrangThaiBangCong.DaKhoa;
                context.BangCong.Update(bangCong);
                context.SaveChanges();

                MessageBox.Show("Đã khóa bảng công " + cboThang.Text + "/" + cboNam.Text, "Khóa bảng công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LogActionThongTin("Khóa bảng công", $"ID: {bangCong.ID}, Tháng/Năm: {bangCong.Thang}/{bangCong.Nam}");
            }
            frmBangCong_Load(sender, e);
        }


        private void btnXacNhanDaThanhToan_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["BangCongID"].Value.ToString());

            BangCong bangCong = context.BangCong.Find(id);

            if (bangCong == null)
                return;
            if (bangCong.TrangThai != TrangThaiBangCong.DaTinhLuong)
            {
                MessageBox.Show("Chỉ có thể xác nhận đã thanh toán bảng công khi ở trạng thái đã tính lương!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmXacNhanMatKhau _frmXacNhanMatKhau = new frmXacNhanMatKhau();
            if (_frmXacNhanMatKhau.ShowDialog() == DialogResult.OK)
            {
                // Cập nhật trạng thái
                bangCong.TrangThai = TrangThaiBangCong.DaThanhToan;
                context.BangCong.Update(bangCong);
                context.SaveChanges();

                MessageBox.Show("Đã xác nhận thanh toán cho bảng công" + cboThang.Text + "/" + cboNam.Text, "Khóa bảng công", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            frmBangCong_Load(sender, e);
        }

        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["BangCongID"].Value);

            frmChamCong f = new frmChamCong(id);

            frmChinh frm = (frmChinh)this.ParentForm;
            frm.OpenChildForm(f);
        }

        private void dgvHienThi_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnXemChiTiet_Click(sender, e);
        }
    }
}
