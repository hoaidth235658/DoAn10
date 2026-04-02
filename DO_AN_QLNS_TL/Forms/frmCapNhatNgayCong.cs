using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using DocumentFormat.OpenXml.InkML;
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
    public partial class frmCapNhatNgayCong : baseForm
    {
        QLNS_TLContext context = new QLNS_TLContext();
        int nhanVienID;
        DateTime ngayCong;
        string ca;
        int bangCongID;
        public frmCapNhatNgayCong(int nvID, DateTime ngay, string caLam, int bcID)
        {
            InitializeComponent();
            nhanVienID = nvID;
            ngayCong = ngay;
            ca = caLam;
            bangCongID = bcID;

            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void frmCapNhatNgayCong_Load(object sender, EventArgs e)
        {
            calendarNgayCong.SetDate(ngayCong);

            if (ca == "S") radCaSang.Checked = true;
            if (ca == "C") radCaChieu.Checked = true;
            if (ca == "T") radCaToi.Checked = true;
        }

        private void picXacNhan_Click(object sender, EventArgs e)
        {
            int caLamID = 0;

            if (radCaSang.Checked)
                caLamID = 1;
            else if (radCaChieu.Checked)
                caLamID = 2;
            else if (radCaToi.Checked)
                caLamID = 3;

            if (caLamID == 0)
            {
                MessageBox.Show("Vui lòng chọn ca làm!");
                return;
            }

            TimeSpan gioBatDau = dtGioBatDau.Value.TimeOfDay;
            TimeSpan gioKetThuc = dtGioKetThuc.Value.TimeOfDay;

            // Kiểm tra thời gian nhập vào có hợp lệ
            bool kiemTra = true;
            var caLam = context.CaLam.FirstOrDefault(x => x.ID == caLamID);
            if (gioBatDau < caLam.GioBatDau)
            {
                errGioBatDau.SetError(dtGioBatDau, "Giờ bắt đầu không thuộc ca làm!");
                kiemTra = false;
            }
            else
            {
                errGioBatDau.Clear();
            }
            if (gioKetThuc > caLam.GioKetThuc)
            {
                errGioKetThuc.SetError(dtGioKetThuc, "Giờ kết thúc không thuộc ca làm!");
                kiemTra = false;
            }
            else
            {
                errGioKetThuc.Clear();
            }
            if (gioKetThuc <= gioBatDau)
            {
                errGioBatDau.SetError(dtGioBatDau, "Giờ bắt đầu phải nhỏ hơn giờ kết thú!");
                errGioKetThuc.SetError(dtGioKetThuc, "Giờ kết thúc phải lớn hơn giờ bắt đầu!");
                kiemTra = false;
            }
            if (kiemTra)
            {

                double soGioLam = (gioKetThuc - gioBatDau).TotalHours;

                // kiểm tra đã có chấm công chưa
                var chamCong = context.ChamCong.FirstOrDefault(x =>
                    x.NhanVienID == nhanVienID &&
                    x.NgayCong.Date == ngayCong.Date &&
                    x.CaLamID == caLamID);

                if (chamCong == null)
                {
                    ChamCong cc = new ChamCong();
                    cc.NhanVienID = nhanVienID;
                    cc.NgayCong = ngayCong;
                    cc.CaLamID = caLamID;
                    cc.GioVao = gioBatDau;
                    cc.GioRa = gioKetThuc;
                    cc.SoGioLam = soGioLam;
                    cc.BangCongID = bangCongID;

                    context.ChamCong.Add(cc);
                    LogActionThongTin("Thêm chấm công", $"Người dùng: {NguoiDungHienTai.TaiKhoanID}, Nhân viênID: {nhanVienID}, Ngày: {ngayCong:dd/MM/yyyy}, Ca: {caLamID}, GioVao: {gioBatDau}, GioRa: {gioKetThuc}, SoGioLam: {soGioLam}");
                }
                else
                {
                    chamCong.GioVao = gioBatDau;
                    chamCong.GioRa = gioKetThuc;
                    chamCong.SoGioLam = soGioLam;
                    LogActionThongTin("Cập nhật chấm công", $"Người dùng: {NguoiDungHienTai.TaiKhoanID}, Nhân viênID: {nhanVienID}, Ngày: {ngayCong:dd/MM/yyyy}, Ca: {caLamID}, GioVao: {gioBatDau}, GioRa: {gioKetThuc}, SoGioLam: {soGioLam}");
                }

                context.SaveChanges();

                this.DialogResult = DialogResult.OK;

                this.Close();
            }
        }

        private void radCaSang_CheckedChanged(object sender, EventArgs e)
        {
            if (!radCaSang.Checked) return;

            var caLam = context.CaLam.FirstOrDefault(x => x.ID == 1);

            if (caLam != null)
            {
                dtGioBatDau.Value = DateTime.Today.Add(caLam.GioBatDau);
                dtGioKetThuc.Value = DateTime.Today.Add(caLam.GioKetThuc);
            }
        }

        private void radCaChieu_CheckedChanged(object sender, EventArgs e)
        {
            if (!radCaChieu.Checked) return;

            var caLam = context.CaLam.FirstOrDefault(x => x.ID == 2);

            if (caLam != null)
            {
                dtGioBatDau.Value = DateTime.Today.Add(caLam.GioBatDau);
                dtGioKetThuc.Value = DateTime.Today.Add(caLam.GioKetThuc);
            }
        }

        private void radCaToi_CheckedChanged(object sender, EventArgs e)
        {
            if (!radCaToi.Checked) return;

            var caLam = context.CaLam.FirstOrDefault(x => x.ID == 3);

            if (caLam != null)
            {
                dtGioBatDau.Value = DateTime.Today.Add(caLam.GioBatDau);
                dtGioKetThuc.Value = DateTime.Today.Add(caLam.GioKetThuc);
            }
        }

        private void picHuy_Click(object sender, EventArgs e)
        {
            if (ca == "S")
                radCaSang_CheckedChanged(sender, e);
            else if (ca == "C")
                radCaChieu_CheckedChanged(sender, e);
            else
                radCaToi_CheckedChanged(sender, e);
        }

        private void picThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void picXacNhan_MouseEnter(object sender, EventArgs e)
        {
            picXacNhan.BackColor = Color.Bisque;
            picXacNhan.Cursor = Cursors.Hand;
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

        private void picXacNhan_MouseLeave(object sender, EventArgs e)
        {
            picXacNhan.BackColor = Color.Transparent;
        }

        private void picHuy_MouseLeave(object sender, EventArgs e)
        {
            picHuy.BackColor = Color.Transparent;
        }

        private void picThoat_MouseLeave(object sender, EventArgs e)
        {
            picThoat.BackColor = Color.Transparent;
        }

        private void frmCapNhatNgayCong_KeyDown(object sender, KeyEventArgs e)
        {
            if (!e.Control) return;

            switch (e.KeyCode)
            {
                case Keys.Z:
                    picHuy_Click(null, null);
                    break;

                case Keys.Q:
                    picThoat_Click(null, null);
                    break;

                case Keys.A:
                    picXacNhan_Click(null, null);
                    break;

            }

            e.Handled = true;
        }
    }
}
