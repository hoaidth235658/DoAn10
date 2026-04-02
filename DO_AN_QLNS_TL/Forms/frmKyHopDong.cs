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

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmKyHopDong : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        public int hopDongID;
        public int nguoiKyID;
        public frmKyHopDong()
        {
            InitializeComponent();
        }
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            switch (e.KeyCode)
            {
                case Keys.K:
                    picKy_Click(null, null);
                    break;

                case Keys.Q:
                    picThoat_Click(null, null);
                    break;

                case Keys.Z:
                    picHuy_Click(null, null);
                    break;
            }

            e.Handled = true;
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
            chkThamGiaBHXH.Checked = data.ThamGiaBHXH;

            numLuongDongBaoHiem.Value = data.ThamGiaBHXH ? data.LuongDongBaoHiem ?? 0 : 0;
            txtTrangThai.Text = enumHelper.GetEnumDescription(data.TrangThai);
        }
        private void LayNguoiKyVaoComboBox()
        {
            // Load dữ liệu cho ComboBox Người ký
            var nguoiky = context.NhanVien.Select(n => new
            {
                ID = n.ID,
                HoVaTen = n.HoVaTen
            }).ToList();

            cboNguoiKy.DataSource = nguoiky;
            cboNguoiKy.DisplayMember = "HoVaTen";
            cboNguoiKy.ValueMember = "ID";
            cboNguoiKy.SelectedIndex = -1;
        }
        private void frmKyHopDong_Load(object sender, EventArgs e)
        {
            // Load thông tin của hợp đồng cần ký
            LoadThongTinHopDong();

            // Load cboNguoiKy
            LayNguoiKyVaoComboBox();

            // Chọn giá trị nhật định cho cboNguoiKy
            cboNguoiKy.SelectedIndex = -1;
        }

        private void picKy_Click(object sender, EventArgs e)
        {
            bool kiemTra = true;
            if (dtNgayKy.Value > dtNgayKetThuc.Value)
            {
                errNgayKy.SetError(dtNgayKy, "Ngày ký không thể lớn hơn ngày hết hạn!");
                kiemTra = false;
            }
            else
            {
                errNgayKy.Clear();
            }
            if (string.IsNullOrWhiteSpace(cboNguoiKy.Text))
            {
                errNguoiKy.SetError(cboNguoiKy, "Người ký không được để trống!");
                kiemTra = false;
            }
            else
            {
                errNguoiKy.Clear();
            }

            frmXacNhanMatKhau frmXacNhan = new frmXacNhanMatKhau();
            if (kiemTra && frmXacNhan.ShowDialog() == DialogResult.OK)
            {
                HopDong hd = context.HopDong.Find(hopDongID);
                if (hd != null)
                {
                    hd.NgayKy = dtNgayKy.Value;
                    hd.NguoiKyID = Convert.ToInt32(cboNguoiKy.SelectedValue);
                    hd.TrangThai = TrangThaiHopDong.DaKy;

                    context.HopDong.Update(hd);
                    NhanVien nv = context.NhanVien.Find(hd.NhanVienID);
                    if(nv != null)
                    {
                        nv.TrangThai = TrangThaiNhanVien.DangLam;

                        context.NhanVien.Update(nv);
                    }    
                }
                context.SaveChanges();

                this.DialogResult = DialogResult.OK;
                this.Close();

                MessageBox.Show("Ký thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void picHuy_Click(object sender, EventArgs e)
        {
            cboNguoiKy.SelectedIndex = -1;
            dtNgayKy.Value = DateTime.Now;
        }

        private void picThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void picKy_MouseEnter(object sender, EventArgs e)
        {
            picKy.BackColor = Color.Bisque;
            picKy.Cursor = Cursors.Hand;
        }

        private void picHuy_MouseEnter(object sender, EventArgs e)
        {
            picHuy.BackColor = Color.Bisque;
            picHuy.Cursor = Cursors.Hand;
        }

        private void picThoat_MouseEnter(object sender, EventArgs e)
        {
            picThoat.BackColor = Color.Bisque;
            picThoat.Cursor = Cursors.Hand;
        }

        private void picKy_MouseLeave(object sender, EventArgs e)
        {
            picKy.BackColor = Color.Transparent;
        }

        private void picHuy_MouseLeave(object sender, EventArgs e)
        {
            picHuy.BackColor = Color.Transparent;
        }

        private void picThoat_MouseLeave(object sender, EventArgs e)
        {
            picThoat.BackColor = Color.Transparent;
        }
    }
}
