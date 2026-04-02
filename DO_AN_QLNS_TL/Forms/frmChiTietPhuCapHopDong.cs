using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Permissions;

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmChiTietPhuCapHopDong : baseForm
    {
        public frmChiTietPhuCapHopDong()
        {
            InitializeComponent();
        }
        QLNS_TLContext context = new QLNS_TLContext();
        bool xuLyThem = false;
        int id;
        public int hopDongID;

        BindingSource bindingSource = new BindingSource();
        public void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            numSoTienPhuCap.Enabled = giaTri;
            cboPhuCap.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        public void LoadThongTinHopDong()
        {
            var data = context.HopDong
            .Include(h => h.NhanVien)
            .AsNoTracking()
            .Where(hd => hd.ID == hopDongID)
            .Select(h => new
            {
                h.MaHopDong,
                h.NgayBatDau,
                h.NgayKetThuc,
                h.ThamGiaBHXH,
                h.LuongCoBan,
                h.LuongDongBaoHiem,
                h.TrangThai,
                HoVaTen = h.NhanVien.HoVaTen,
                MaNhanVien = h.NhanVien.MaNhanVien
            })
        .FirstOrDefault();

            if (data == null) return;

            txtMaHopDong.Text = data.MaHopDong;
            txtHoVaTen.Text = data.HoVaTen;
            txtMaNhanVien.Text = data.MaNhanVien;

            dtNgayBatDau.Value = data.NgayBatDau;
            dtNgayKetThuc.Value = data.NgayKetThuc;

            numLuongCoBan.Value = data.LuongCoBan;
            txtTrangThai.Text = enumHelper.GetEnumDescription(data.TrangThai);
        }
        private void LayPhuCapVaoComboBox()
        {
            // Load dữ liệu cho ComboBox Người ký
            var phucap = context.PhuCapHopDong.Select(n => new
            {
                ID = n.ID,
                TenPhuCap = n.TenPhuCap,
                MoTa = n.MoTa
            }).ToList();

            cboPhuCap.DataSource = phucap;
            cboPhuCap.DisplayMember = "TenPhuCap";
            cboPhuCap.ValueMember = "ID";
            cboPhuCap.SelectedIndex = -1;
        }
        private void frmChiTietPhuCapHopDong_Load(object sender, EventArgs e)
        {
            // Load dữ liệu cho DataGridView
            BatTatChucNang(false);

            // Load thông tin của hợp đồng cần ký
            LoadThongTinHopDong();

            // Load cboNguoiKy
            LayPhuCapVaoComboBox();

            // Tắt tự động tạo cột cho DataGridView
            dgvHienThi.AutoGenerateColumns = false;

            // Xóa thông tin trên mô tả
            txtMoTa.Clear();

            List<DanhSachChiTietPhuCapHopDong> pc = new List<DanhSachChiTietPhuCapHopDong>();
            pc = context.ChiTietPhuCapHopDong.AsNoTracking().Select(t => new DanhSachChiTietPhuCapHopDong
            {
                ID = t.ID,
                HopDongID = t.HopDongID,
                MaHopDong = t.HopDong.MaHopDong,
                HoVaTen = t.HopDong.NhanVien.HoVaTen,
                MaNhanVien = t.HopDong.NhanVien.MaNhanVien,
                TrangThai = enumHelper.GetEnumDescription(t.HopDong.TrangThai),
                NgayBatDau = t.HopDong.NgayBatDau,
                NgayKetThuc = t.HopDong.NgayKetThuc,
                LuongCoBan = t.HopDong.LuongCoBan,
                PhuCapID = t.PhuCapHopDongID,
                TenPhuCap = t.PhuCapHopDong.TenPhuCap,
                MoTa = t.PhuCapHopDong.MoTa,
                SoTien = t.SoTien,
            }).ToList();

            pc = pc.Where(x => x.HopDongID == hopDongID).ToList();
            bindingSource.DataSource = pc;

            cboPhuCap.DataBindings.Clear();
            cboPhuCap.DataBindings.Add("SelectedValue", bindingSource, "PhuCapID", false, DataSourceUpdateMode.Never);

            numSoTienPhuCap.DataBindings.Clear();
            numSoTienPhuCap.DataBindings.Add("Value", bindingSource, "SoTien", false, DataSourceUpdateMode.Never);

            dgvHienThi.DataSource = bindingSource;

            // Xóa hết các lỗi
            errSoTien.Clear();
            errTenPhuCap.Clear();
        }

        private void cboPhuCap_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cboPhuCap.SelectedItem != null)
            {
                dynamic item = cboPhuCap.SelectedItem;
                txtMoTa.Text = item.MoTa;
            }
            
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            BatTatChucNang(true);
            xuLyThem = true;
            cboPhuCap.SelectedIndex = -1;
            numSoTienPhuCap.Value = 0;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["ChiTietPhuCapHopDongID"].Value.ToString());
        }
        private bool KiemTraPhuCapDaTonTai(int hopDongID, int phuCapID)
        {
            return context.ChiTietPhuCapHopDong
                .Any(t => t.HopDongID == hopDongID && t.PhuCapHopDongID == phuCapID);
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            bool kiemTra = true;
            if (string.IsNullOrWhiteSpace(cboPhuCap.Text))
            {
                errTenPhuCap.SetError(cboPhuCap, "Phụ cấp không được để trống!");
                kiemTra = false;
            }
            else
            {
                errTenPhuCap.Clear();
            }
            if (numSoTienPhuCap.Value <= 0)
            {
                errSoTien.SetError(numSoTienPhuCap, "Số tiền phụ cấp không thể nhỏ hơn hoặc bằng 0!");
                kiemTra = false;
            }
            if (KiemTraPhuCapDaTonTai(hopDongID, Convert.ToInt32(cboPhuCap.SelectedValue)))
            {
                errTenPhuCap.SetError(cboPhuCap, "Phụ cấp "+ cboPhuCap.Text +" đã tồn tại! Hãy kiểm tra lại");
                kiemTra = false;
            }
            else
            {
                errTenPhuCap.Clear();
            }
            if (kiemTra)
            {
                if (xuLyThem)
                {
                    ChiTietPhuCapHopDong ct = new ChiTietPhuCapHopDong();
                    ct.PhuCapHopDongID = Convert.ToInt32(cboPhuCap.SelectedValue);
                    ct.HopDongID = hopDongID;
                    ct.SoTien = numSoTienPhuCap.Value;

                    context.ChiTietPhuCapHopDong.Add(ct);

                    context.SaveChanges();
                    LogActionThongTin("Thêm phụ cấp", $"Hợp đồng: {txtMaHopDong.Text}, NV: {txtHoVaTen.Text} ({txtMaNhanVien.Text}), " +  $"Phụ cấp: {cboPhuCap.Text}, Số tiền: {numSoTienPhuCap.Value}");
                }
                else
                {
                    ChiTietPhuCapHopDong ct = context.ChiTietPhuCapHopDong.Find(id);
                    if (ct != null)
                    {
                        ct.PhuCapHopDongID = Convert.ToInt32(cboPhuCap.SelectedValue);
                        ct.HopDongID = hopDongID;
                        ct.SoTien = numSoTienPhuCap.Value;

                        context.ChiTietPhuCapHopDong.Update(ct);
                        LogActionThongTin("Sửa phụ cấp", $"Hợp đồng: {txtMaHopDong.Text}, NV: {txtHoVaTen.Text} ({txtMaNhanVien.Text}), " +  $"Phụ cấp: {cboPhuCap.Text}, Số tiền: {numSoTienPhuCap.Value}");
                    }
                    context.SaveChanges();
                }
                frmChiTietPhuCapHopDong_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["ChiTietPhuCapHopDongID"].Value.ToString());
            ChiTietPhuCapHopDong ct = context.ChiTietPhuCapHopDong.Find(id);
            if (ct == null)
            {
                MessageBox.Show("Hợp đồng không tồn tại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn phụ cấp " + cboPhuCap.Text + " của hợp đồng " + txtMaHopDong.Text + " của nhân viên " + txtMaNhanVien.Text + " - " + txtHoVaTen.Text + " không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                context.ChiTietPhuCapHopDong.Remove(ct);

                context.SaveChanges();
                LogActionThongTin("Xóa phụ cấp", $"Hợp đồng: {txtMaHopDong.Text}, NV: {txtHoVaTen.Text} ({txtMaNhanVien.Text}), " + $"Phụ cấp: {cboPhuCap.Text}, Số tiền: {numSoTienPhuCap.Value}");
                frmChiTietPhuCapHopDong_Load(sender, e);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmChiTietPhuCapHopDong_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnHoanTat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
