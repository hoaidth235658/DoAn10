using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Presentation;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinColor = System.Drawing.Color;
using WinFont = System.Drawing.Font;

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmCheckInOut : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        public frmCheckInOut()
        {
            InitializeComponent();
        }
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "CHECKINCHECKOUT";
            switch (e.KeyCode)
            {
                case Keys.I:
                    if (canExecuteHelper.CanExecuteKhongQuyen(btnCheckIn))
                        btnCheckIn.PerformClick();
                    break;

                case Keys.O:
                    if (canExecuteHelper.CanExecuteKhongQuyen(btnCheckOut))
                        btnCheckOut.PerformClick();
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
        void LoadForm()
        {
            dtNgayHienTai.Value = DateTime.Now.Date;
            dtGioHienTai.Value = DateTime.Now;

            TimeSpan gioHienTai = DateTime.Now.TimeOfDay;

            var dsCa = context.CaLam.ToList();

            CaLam caHienTai = null;

            foreach (var ca in dsCa)
            {
                if (gioHienTai >= ca.GioBatDau && gioHienTai < ca.GioKetThuc)
                {
                    caHienTai = ca;
                    break;
                }
            }

            if (caHienTai == null)
            {
                MessageBox.Show("Hiện không nằm trong ca làm việc!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnCheckIn.Enabled = false;
            }
            else
            {
                if (caHienTai.TenCaLam == "Ca sáng")
                    radCaSang.Checked = true;
                else if (caHienTai.TenCaLam == "Ca chiều")
                    radCaChieu.Checked = true;
                else if (caHienTai.TenCaLam == "Ca tối")
                    radCaToi.Checked = true;


                KiemTraChamCong(caHienTai.ID);
            }

        }
        void LoadBangChamCongNhanVien()
        {
            int nhanVienID = NguoiDungHienTai.NhanVienID ?? 0;
            if (nhanVienID == 0) return;

            dgvHienThi.Rows.Clear();

            DateTime homNay = DateTime.Today;
            int thang = homNay.Month;
            int nam = homNay.Year;

            double tongGio = 0;
            double tongOT = 0;

            // Lấy danh sách chấm công của nhân viên trong tháng
            var dsChamCong = context.ChamCong
                .Where(x => x.NhanVienID == nhanVienID
                            && x.NgayCong.Month == thang
                            && x.NgayCong.Year == nam)
                .ToList();

            var dsCa = context.CaLam.ToList();

            var hopDong = context.HopDong
                .Where(hd =>
                    hd.NhanVienID == nhanVienID &&
                    hd.TrangThai == TrangThaiHopDong.DaKy &&
                    hd.NgayBatDau <= homNay &&
                    (hd.NgayKetThuc == null || hd.NgayKetThuc >= homNay))
                .OrderByDescending(hd => hd.NgayBatDau)
                .FirstOrDefault();

            double gioChuanNgay = hopDong.GioCongChuanNgay;

            for (int day = 1; day <= homNay.Day; day++)
            {
                DateTime ngay = new DateTime(nam, thang, day);
                double tongGioNgay = 0;

                foreach (var ca in dsCa)
                {
                    var cc = dsChamCong.FirstOrDefault(x =>
                        x.NgayCong.Date == ngay.Date &&
                        x.CaLamID == ca.ID);

                    if (cc == null)
                    {
                        dgvHienThi.Rows.Add(ngay.ToString("dd/MM/yyyy"), ca.TenCaLam, "-", "-", "Nghỉ");
                    }
                    else
                    {
                        string checkIn = cc.GioVao?.ToString(@"hh\:mm") ?? "-";
                        string checkOut = cc.GioRa?.ToString(@"hh\:mm") ?? "-";
                        string trangThai = "";
                        double soGioLam = 0;

                        if (cc.GioVao != null && cc.GioRa != null)
                        {
                            TimeSpan gioBatDau = ca.GioBatDau;
                            TimeSpan gioKetThuc = ca.GioKetThuc;
                            TimeSpan gioVao = cc.GioVao.Value;
                            TimeSpan gioRa = cc.GioRa.Value;

                            TimeSpan batDauTinh = gioVao > gioBatDau ? gioVao : gioBatDau;
                            TimeSpan ketThucTinh = gioRa < gioKetThuc ? gioRa : gioKetThuc;

                            if (ketThucTinh > batDauTinh)
                                soGioLam = (ketThucTinh - batDauTinh).TotalHours;

                            tongGio += soGioLam;
                            tongGioNgay += soGioLam;

                            trangThai = "Đi làm";
                        }
                        else if (cc.GioVao != null && cc.GioRa == null)
                        {
                            trangThai = "Thiếu CheckOut";
                        }

                        int row = dgvHienThi.Rows.Add(ngay.ToString("dd/MM/yyyy"), ca.TenCaLam, checkIn, checkOut, trangThai);

                        if (trangThai == "Đi làm")
                            dgvHienThi.Rows[row].DefaultCellStyle.BackColor = WinColor.LightGreen;

                        if (trangThai.Contains("Thiếu"))
                            dgvHienThi.Rows[row].DefaultCellStyle.BackColor = WinColor.Khaki;
                    }
                }

                // Tính OT: tổng giờ > gioChuanNgay
                double tongOTNgay = tongGioNgay > gioChuanNgay ? tongGioNgay - gioChuanNgay : 0;
                tongOT += tongOTNgay;

                //  Lưu OT xuống ca tối (ca 3) nếu có ---
                var ccToi = dsChamCong.FirstOrDefault(x =>
                    x.NhanVienID == nhanVienID &&
                    x.NgayCong.Date == ngay.Date &&
                    x.CaLamID == 3);

                if (ccToi != null)
                {
                    ccToi.SoGioOT = Math.Round(tongOTNgay, 2);
                }
            }
            // Lưu lại 
            context.SaveChanges(); 

            // Sắp xếp theo ngày giảm dần
            dgvHienThi.Sort(dgvHienThi.Columns["Ngay"], ListSortDirection.Descending);

            txtTongGioCong.Text = tongGio.ToString("0.00");
            txtOT.Text = tongOT.ToString("0.00");
        }
        void KiemTraChamCong(int caLamID)
        {
            int? nhanVienID = NguoiDungHienTai.NhanVienID;

            DateTime ngay = DateTime.Now.Date;

            var chamCong = context.ChamCong
                .FirstOrDefault(x =>
                    x.NhanVienID == nhanVienID &&
                    x.NgayCong.Date == ngay.Date &&
                    x.CaLamID == caLamID);

            if (chamCong != null)
            {
                if (chamCong.GioVao != null)
                    btnCheckIn.Enabled = false;

                if (chamCong.GioRa != null)
                    btnCheckOut.Enabled = false;
            }

        }

        private void frmCheckInOut_Load(object sender, EventArgs e)
        {
            LoadForm();
            LoadBangChamCongNhanVien();


            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "CHECKINCHECKOUT");
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            dtGioHienTai.Value = DateTime.Now;
        }
        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            int nhanVienID = NguoiDungHienTai.NhanVienID ?? 0;

            if (nhanVienID == 0)
            {
                MessageBox.Show("Không xác định được nhân viên!", "Check out", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DateTime ngay = DateTime.Now.Date;
            TimeSpan gioRa = DateTime.Now.TimeOfDay;
            int caLamID = 0;

            // Check hợp đồng
            var hopDong = context.HopDong
                .Where(hd => hd.NhanVienID == nhanVienID &&
                             hd.TrangThai == TrangThaiHopDong.DaKy)
                .OrderByDescending(hd => hd.NgayBatDau)
                .FirstOrDefault();

            if (hopDong == null ||
                ngay < hopDong.NgayBatDau ||
                (hopDong.NgayKetThuc != null && ngay > hopDong.NgayKetThuc))
            {
                MessageBox.Show("Bạn không có hợp đồng hợp lệ hôm nay!", "Check out", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Lấy dữ liệu chưa check out
            var chamCong = context.ChamCong
                .Where(x =>
                    x.NhanVienID == nhanVienID &&
                    x.NgayCong.Date == ngay &&
                    x.GioVao != null &&
                    x.GioRa == null)
                .OrderByDescending(x => x.GioVao)
                .FirstOrDefault();

            if (chamCong == null)
            {
                MessageBox.Show("Bạn chưa check in!", "Check out", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Cập nhật
            chamCong.GioRa = gioRa;
            caLamID = chamCong.CaLamID;

            context.SaveChanges();

            MessageBox.Show("Check out thành công!", "Check out", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LogActionThongTin("Check out", $"Ca: {caLamID}, Ngày: {ngay:dd/MM/yyyy}, GioRa: {gioRa}");

            btnCheckOut.Enabled = false;

            LoadBangChamCongNhanVien();
        }
        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            int nhanVienID = NguoiDungHienTai.NhanVienID ?? 0;

            if (nhanVienID == 0)
            {
                MessageBox.Show("Không xác định được nhân viên!", "Check in", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DateTime ngay = DateTime.Now.Date;
            TimeSpan gioVao = DateTime.Now.TimeOfDay;

            int caLamID = radCaSang.Checked ? 1 :
                          radCaChieu.Checked ? 2 : 3;

            // Check lại hợp đồng
            var hopDong = context.HopDong
                .Where(hd => hd.NhanVienID == nhanVienID &&
                             hd.TrangThai == TrangThaiHopDong.DaKy)
                .OrderByDescending(hd => hd.NgayBatDau)
                .FirstOrDefault();

            if (hopDong == null ||
                ngay < hopDong.NgayBatDau ||
                (hopDong.NgayKetThuc != null && ngay > hopDong.NgayKetThuc))
            {
                MessageBox.Show("Bạn không có hợp đồng hợp lệ hôm nay!", "Check in", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Không cho check in 2 lần
            var daCheckIn = context.ChamCong.Any(x =>
                x.NhanVienID == nhanVienID &&
                x.NgayCong.Date == ngay &&
                x.CaLamID == caLamID &&
                x.GioVao != null);

            if (daCheckIn)
            {
                MessageBox.Show("Bạn đã check in ca này rồi!", "Check in", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var bangCong = context.BangCong
                .FirstOrDefault(bc => bc.Thang == ngay.Month
                                   && bc.Nam == ngay.Year);

            if (bangCong == null)
            {
                bangCong = new BangCong
                {
                    Thang = ngay.Month,
                    Nam = ngay.Year
                };

                context.BangCong.Add(bangCong);
                context.SaveChanges();
            }

            ChamCong cc = new ChamCong
            {
                NhanVienID = nhanVienID,
                CaLamID = caLamID,
                NgayCong = ngay,
                GioVao = gioVao,
                BangCongID = bangCong.ID
            };

            context.ChamCong.Add(cc);
            context.SaveChanges();

            MessageBox.Show("Check in thành công!", "Check in", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LogActionThongTin("Check in", $"Ca: {caLamID}, Ngày: {ngay:dd/MM/yyyy}, GioVao: {gioVao}");

            btnCheckIn.Enabled = false;

            LoadBangChamCongNhanVien();
        }
        
        
    }
}
