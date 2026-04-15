using ClosedXML.Excel;
using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using DO_AN_QLNS_TL.Migrations;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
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
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using NhanVien = DO_AN_QLNS_TL.Data.NhanVien;
using WinColor = System.Drawing.Color;
using WinFont = System.Drawing.Font;

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmChamCong : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        private int bangCongID;
        private int? nhanVienID;
        private int thangMacDinh;
        private int namMacDinh;

        private bool chanSuKien = false;
        public frmChamCong(int id)
        {
            InitializeComponent();
            bangCongID = id;
        }
        public frmChamCong()
        {
            InitializeComponent();
        }
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "CHAMCONG";
            switch (e.KeyCode)
            {

                case Keys.D:
                    if (canExecuteHelper.CanExecuteCoQuyen(btnXoa, context, maChucNang, "Xoa"))
                        btnXoa.PerformClick();
                    break;

                case Keys.Z:
                    btnHuyBo.PerformClick();
                    break;

                case Keys.Q:
                    btnThoat.PerformClick();
                    break;

                case Keys.X:
                    btnXuatExcel.PerformClick();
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
        public frmChamCong(int? id, int thang, int nam)
        {
            InitializeComponent();
            nhanVienID = id;

            thangMacDinh = thang;
            namMacDinh = nam;
        }

        void TaoCot(int thang, int nam)
        {
            dgvHienThi.Columns.Clear();

            dgvHienThi.Columns.Add("ID", "ID");
            dgvHienThi.Columns.Add("MaNhanVien", "Mã nhân viên");
            dgvHienThi.Columns.Add("HoVaTen", "Họ và tên");

            int soNgay = DateTime.DaysInMonth(nam, thang);

            for (int day = 1; day <= soNgay; day++)
            {
                dgvHienThi.Columns.Add($"D{day}_S", "Sáng");
                dgvHienThi.Columns.Add($"D{day}_C", "Chiều");
                dgvHienThi.Columns.Add($"D{day}_T", "Tối");

                // Tô màu thứ 7 và chủ nhật
                DateTime date = new DateTime(nam, thang, day);

                if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                {
                    dgvHienThi.Columns[$"D{day}_S"].DefaultCellStyle.BackColor = WinColor.MistyRose;
                    dgvHienThi.Columns[$"D{day}_C"].DefaultCellStyle.BackColor = WinColor.MistyRose;
                    dgvHienThi.Columns[$"D{day}_T"].DefaultCellStyle.BackColor = WinColor.MistyRose;
                }

                // Đổi màu cho ngày hiện tại
                if (day == DateTime.Today.Day && thang == DateTime.Today.Month && nam == DateTime.Today.Year)
                {
                    dgvHienThi.Columns[$"D{day}_S"].DefaultCellStyle.BackColor = WinColor.Bisque;
                    dgvHienThi.Columns[$"D{day}_C"].DefaultCellStyle.BackColor = WinColor.Bisque;
                    dgvHienThi.Columns[$"D{day}_T"].DefaultCellStyle.BackColor = WinColor.Bisque;
                }

            }

            // Cột tổng
            dgvHienThi.Columns.Add("TongGio", "Tổng giờ");
            dgvHienThi.Columns.Add("OT", "OT");

            // Format cho chấm công
            foreach (DataGridViewColumn col in dgvHienThi.Columns)
            {
                // Căn giữa các cột giờ
                if (col.Name.StartsWith("D"))
                {
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                // In đậm cột tổng giờ và OT
                if (col.Name == "TongGio" || col.Name == "OT")
                {
                    col.DefaultCellStyle.Font = new WinFont(dgvHienThi.Font, FontStyle.Bold);
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    col.DefaultCellStyle.ForeColor = WinColor.FromArgb(239, 107, 72);
                }
            }
            // Ghim cột Mã nhân viên và Họ Tên Nhân Viên
            dgvHienThi.Columns["MaNhanVien"].Frozen = true;
            dgvHienThi.Columns["HoVaTen"].Frozen = true;

        }
        void LoadBangChamCong(int thang, int nam)
        {
            var tuNgay = new DateTime(nam, thang, 1);
            var denNgay = new DateTime(nam, thang, DateTime.DaysInMonth(nam, thang));

            // Thông tin nghỉ 
            var donNghiList = context.ThongTinNghi
            .Where(x => x.TrangThai == TrangThaiDuyetNghi.DaDuyet
                     && x.NgayBatDau <= denNgay
                     && x.NgayKetThuc >= tuNgay)
            .ToList();

            // Lấy scope
            Scope scope = phanQuyenHelper.GetScope(context, "CHAMCONG");
            
            // Nhân viên hiện tại
            NhanVien nvHienTai = null;
            if (NguoiDungHienTai.NhanVienID != null)
            {
                nvHienTai = context.NhanVien.FirstOrDefault(x => x.ID == NguoiDungHienTai.NhanVienID);
            }
            var nvTheoHopDong = context.HopDong
                .Where(hd =>
                    (hd.TrangThai == TrangThaiHopDong.DaKy || hd.TrangThai == TrangThaiHopDong.HetHan) &&
                    hd.NguoiKyID != null &&
                    hd.NgayBatDau <= denNgay &&
                    (hd.NgayKetThuc == null || hd.NgayKetThuc >= tuNgay))
                .Select(hd => hd.NhanVien)
                .Distinct();

            var nvTheoChamCong = context.ChamCong
                .Where(cc =>
                    cc.NgayCong >= tuNgay &&
                    cc.NgayCong <= denNgay &&
                    context.HopDong.Any(hd =>
                        hd.NhanVienID == cc.NhanVienID &&
                        (hd.TrangThai == TrangThaiHopDong.DaKy || hd.TrangThai == TrangThaiHopDong.HetHan) &&
                        hd.NgayBatDau <= cc.NgayCong &&
                        (hd.NgayKetThuc == null || hd.NgayKetThuc >= cc.NgayCong)))
                .Select(cc => cc.NhanVien)
                .Distinct();

            // APPLY SCOPE TRƯỚC UNION
            if (scope == Scope.PHONGBAN  && nvHienTai?.PhongBanID != null)
            {
                int phongBanID = nvHienTai.PhongBanID;

                nvTheoHopDong = nvTheoHopDong.Where(nv => nv.PhongBanID == phongBanID);
                nvTheoChamCong = nvTheoChamCong.Where(nv => nv.PhongBanID == phongBanID);
            }
            else if (scope == Scope.CANHAN && NguoiDungHienTai.NhanVienID != null)
            {
                int nvID = NguoiDungHienTai.NhanVienID.Value;

                nvTheoHopDong = nvTheoHopDong.Where(nv => nv.ID == nvID);
                nvTheoChamCong = nvTheoChamCong.Where(nv => nv.ID == nvID);
            }
            else if (scope == Scope.NONE)
            {
                nvTheoHopDong = nvTheoHopDong.Where(nv => false);
                nvTheoChamCong = nvTheoChamCong.Where(nv => false);
            }

            // UNION SAU CÙNG
            var nhanVien = nvTheoHopDong
                .Union(nvTheoChamCong)
                .Distinct()
                .ToList();

            // Load dữ liệu phụ
            var chamCongList = context.ChamCong
                .Include(x => x.CaLam)
                .Where(x => x.NgayCong >= tuNgay && x.NgayCong <= denNgay)
                .ToList();

            var hopDongList = context.HopDong.ToList();

            dgvHienThi.Rows.Clear();

            foreach (var nv in nhanVien)
            {
                int rowIndex = dgvHienThi.Rows.Add();
                var row = dgvHienThi.Rows[rowIndex];

                row.Cells["ID"].Value = nv.ID;
                row.Cells["MaNhanVien"].Value = nv.MaNhanVien;
                row.Cells["HoVaTen"].Value = nv.HoVaTen;

                double tongGio = 0;
                double tongOT = 0;

                for (int day = 1; day <= denNgay.Day; day++)
                {
                    DateTime ngay = new DateTime(nam, thang, day);

                    var hopDongHopLe = hopDongList
                    .Where(hd => hd.NhanVienID == nv.ID
                              && (hd.TrangThai == TrangThaiHopDong.DaKy || hd.TrangThai == TrangThaiHopDong.HetHan)
                              && hd.NgayBatDau <= ngay
                              && (hd.NgayKetThuc == null || hd.NgayKetThuc >= ngay))
                    .ToList();

                    double gioChuanNgay = hopDongHopLe.Any() ? hopDongHopLe.OrderByDescending(hd => hd.NgayBatDau).First().GioCongChuanNgay  : 0;

                    double tongGioNgay = 0; // Tổng giờ trong ngày
                    double tongOTNgay = 0;  // OT trong ngày

                    bool ngoaiHopDong = hopDongHopLe.Count == 0;
                    

                    if (ngoaiHopDong)
                    {
                        for (int ca = 1; ca <= 3; ca++)
                        {
                            string tenCot = $"D{day}_{(ca == 1 ? "S" : ca == 2 ? "C" : "T")}";
                            var cell = row.Cells[tenCot];

                            cell.Style.BackColor = WinColor.LightGray;
                            cell.Style.ForeColor = WinColor.DarkGray;
                            cell.ReadOnly = true;
                        }

                        continue; 
                    }

                    // Lặp qua 3 ca để tính tổng giờ
                    var gioCa = new double[3]; // mảng tạm lưu giờ của từng ca

                    for (int ca = 1; ca <= 3; ca++)
                    {
                        string tenCot = $"D{day}_{(ca == 1 ? "S" : ca == 2 ? "C" : "T")}";
                        var cc = chamCongList.FirstOrDefault(x =>
                            x.NhanVienID == nv.ID &&
                            x.NgayCong.Date == ngay.Date &&
                            x.CaLamID == ca);

                        double gioLam = 0;

                        if (cc != null && cc.GioVao.HasValue && cc.GioRa.HasValue)
                        {
                            TimeSpan batDau = cc.GioVao.Value > cc.CaLam.GioBatDau ? cc.GioVao.Value : cc.CaLam.GioBatDau;
                            TimeSpan ketThuc = cc.GioRa.Value < cc.CaLam.GioKetThuc ? cc.GioRa.Value : cc.CaLam.GioKetThuc;

                            if (ketThuc > batDau)
                                gioLam = (ketThuc - batDau).TotalHours;

                            cc.SoGioLam = Math.Round(gioLam, 2);
                            gioCa[ca - 1] = gioLam; // lưu tạm giờ của ca

                            row.Cells[tenCot].Value = Math.Round(gioLam, 2);
                        }
                    }

                    // Load nghỉ
                    var donNghi = donNghiList.FirstOrDefault(x =>
                        x.NhanVienID == nv.ID &&
                        x.NgayBatDau <= ngay &&
                        x.NgayKetThuc >= ngay);

                    if (donNghi != null)
                    {
                        bool coLuong = donNghi.LoaiNghi == LoaiNghi.NghiPhep;
                        bool khongLuong = donNghi.LoaiNghi == LoaiNghi.NghiKhongLuong;

                        for (int ca = 1; ca <= 3; ca++)
                        {
                            string tenCot = $"D{day}_{(ca == 1 ? "S" : ca == 2 ? "C" : "T")}";
                            var cell = row.Cells[tenCot];

                            if (coLuong)
                            {
                                cell.Value = "P"; 
                                cell.Style.BackColor = WinColor.LightGreen;
                                cell.Style.ForeColor = WinColor.DarkGreen;
                            }
                            if(khongLuong)
                            {
                                cell.Value = "V"; 
                                cell.Style.BackColor = WinColor.LightCoral;
                                cell.Style.ForeColor = WinColor.DarkRed;
                            }
                        }

                        // TÍNH LƯƠNG
                        if (coLuong)
                        {
                            tongGio += gioChuanNgay; // nghỉ vẫn tính lương
                        }

                        continue; // bỏ qua chấm công thật
                    }

                    // Tính tổng giờ cả ngày
                    tongGioNgay = gioCa.Sum();

                    // Tính OT cả ngày
                    tongOTNgay = tongGioNgay > gioChuanNgay ? tongGioNgay - gioChuanNgay : 0;

                    // Chỉ lưu OT xuống ca 3 (ca tối) nếu có
                    var ccToi = chamCongList.FirstOrDefault(x =>
                        x.NhanVienID == nv.ID &&
                        x.NgayCong.Date == ngay.Date &&
                        x.CaLamID == 3);

                    if (ccToi != null)
                    {
                        ccToi.SoGioOT = Math.Round(tongOTNgay, 2);
                    }

                    // cộng dồn vào tổng của NV
                    tongGio += tongGioNgay;
                    tongOT += tongOTNgay;
                }


                row.Cells["TongGio"].Value = Math.Round(tongGio, 2);
                row.Cells["OT"].Value = Math.Round(tongOT, 2);
            }
            // lưu xuống CSD
            context.SaveChanges(); 
        }
        private void frmChamCong_Load(object sender, EventArgs e)
        {
            BangCong bangCong = context.BangCong.Where(x => x.ID == bangCongID && x.TrangThai != TrangThaiBangCong.DangMo).FirstOrDefault();
            if (bangCong != null)
                chanSuKien = true;

            // Đặt mặc định tìm kiếm theo mã nhân viên
            radMaNhanVien.Checked = true;
            // Load cboThang và cboNam
            for (int i = 1; i <= 12; i++)
                cboThang.Items.Add(i);

            for (int i = DateTime.Now.Year - 2; i <= DateTime.Now.Year + 1; i++)
                cboNam.Items.Add(i);

            cboThang.SelectedItem = thangMacDinh;
            cboNam.SelectedItem = namMacDinh;

            BangCong bc = null;

            // Nếu mở từ Bảng Công
            if (bangCongID > 0)
            {
                bc = context.BangCong.Find(bangCongID);
            }
            else
            {
                // Nếu mở từ menu thì lấy theo tháng năm
                if (cboThang.SelectedItem == null || cboNam.SelectedItem == null)
                    return;

                int thang = Convert.ToInt32(cboThang.SelectedItem);
                int nam = Convert.ToInt32(cboNam.SelectedItem);

                bc = context.BangCong.FirstOrDefault(x => x.Thang == thang && x.Nam == nam);

                if (bc != null)
                    bangCongID = bc.ID;
            }

            if (bc == null)
            {
                MessageBox.Show("Không tìm thấy bảng công!");
                return;
            }

            cboThang.Items.Clear();
            cboNam.Items.Clear();

            cboThang.Items.Add(bc.Thang);
            cboNam.Items.Add(bc.Nam);

            cboThang.SelectedItem = bc.Thang;
            cboNam.SelectedItem = bc.Nam;

            TaoCot(bc.Thang, bc.Nam);
            LoadBangChamCong(bc.Thang, bc.Nam);

            dgvHienThi.Columns["ID"].Visible = false;

            // Style DataGridView
            dgvHienThi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvHienThi.ColumnHeadersHeight = 70;
            dgvHienThi.Refresh();
            dgvHienThi.EnableHeadersVisualStyles = false;

            dgvHienThi.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomCenter;
            dgvHienThi.Columns["MaNhanVien"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvHienThi.Columns["HoVaTen"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvHienThi.Columns["TongGio"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvHienThi.Columns["OT"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Format cột làm tròn 2 chữu số 
            foreach (DataGridViewColumn col in dgvHienThi.Columns)
            {
                if (col.Name.StartsWith("D") || col.Name == "TongGio" || col.Name == "OT")
                {
                    col.DefaultCellStyle.Format = "N2";
                }
            }

            // Vẽ header ngày và không bị chồng sự kiện Paint
            dgvHienThi.Paint -= dgvHienThi_Paint;
            dgvHienThi.Paint += dgvHienThi_Paint;

            // Bắt sự kiện CellClick để hiện Popup
            dgvHienThi.CellClick += dgvHienThi_CellClick;

            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "CHAMCONG");
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                frmBangCong f = new frmBangCong();

                frmChinh frm = (frmChinh)this.ParentForm;
                frm.OpenChildForm(f);
            }
        }

        private void dgvHienThi_Paint(object sender, PaintEventArgs e)
        {
            int soCot = dgvHienThi.Columns.Count;

            for (int day = 1; day <= 31; day++)
            {
                int colIndex = (day - 1) * 3 + 3;

                if (colIndex + 2 >= soCot)
                    break;

                Rectangle r1 = dgvHienThi.GetCellDisplayRectangle(colIndex, -1, true);
                Rectangle r2 = dgvHienThi.GetCellDisplayRectangle(colIndex + 1, -1, true);
                Rectangle r3 = dgvHienThi.GetCellDisplayRectangle(colIndex + 2, -1, true);

                int headerHeight = (int)(r1.Height * 0.7);
                Rectangle headerRect = new Rectangle(r1.Left, r1.Top, r1.Width + r2.Width + r3.Width, headerHeight);

                // đổi màu nền
                using (SolidBrush brush = new SolidBrush(WinColor.FromArgb(239, 107, 72)))
                {
                    e.Graphics.FillRectangle(brush, headerRect);
                }

                // Kẻ viền
                e.Graphics.DrawRectangle(Pens.White, headerRect);

                // Font đậm
                WinFont boldFont = new WinFont(dgvHienThi.Font, FontStyle.Bold);

                DateTime date = new DateTime(Convert.ToInt32(cboNam.Text), Convert.ToInt32(cboThang.Text), day);

                string ngay = date.ToString("dd/MM/yyyy");
                string thu = date.ToString("dddd", new CultureInfo("vi-VN"));

                string text = $"{ngay}\n{thu}";

                StringFormat sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };

                e.Graphics.DrawString(text, boldFont, Brushes.White, headerRect, sf);

            }
        }

        private void dgvHienThi_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (chanSuKien)
                return;

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if(!phanQuyenHelper.CoQuyen(context, "CHAMCONG", "Them"))
            {
                return;
            }

            string colName = dgvHienThi.Columns[e.ColumnIndex].Name;

            if (!colName.StartsWith("D"))
                return;

            int day = int.Parse(colName.Split('_')[0].Replace("D", ""));
            string ca = colName.Split('_')[1];

            int thang = Convert.ToInt32(cboThang.Text);
            int nam = Convert.ToInt32(cboNam.Text);

            DateTime ngayCong = new DateTime(nam, thang, day);
            int nhanVienID = Convert.ToInt32(dgvHienThi.Rows[e.RowIndex].Cells["ID"].Value);

            var hopDong = context.HopDong
            .Where(hd =>
                hd.NhanVienID == nhanVienID &&
                (hd.TrangThai == TrangThaiHopDong.DaKy || hd.TrangThai == TrangThaiHopDong.HetHan) &&
                hd.NgayBatDau <= ngayCong &&
                (hd.NgayKetThuc == null || hd.NgayKetThuc >= ngayCong))
            .OrderByDescending(hd => hd.NgayBatDau)
            .FirstOrDefault();

            if (hopDong == null)
            {
                MessageBox.Show("Nhân viên không có hợp đồng hợp lệ ngày này!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Đặt vị trí khi show
            Rectangle r = dgvHienThi.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
            frmCapNhatNgayCong f = new frmCapNhatNgayCong(nhanVienID, ngayCong, ca, bangCongID);

            // Vị trí gốc
            Point location = dgvHienThi.PointToScreen(new Point(r.X, r.Bottom));

            // Lấy kích thước màn hình chứa form
            Screen screen = Screen.FromControl(this);
            Rectangle workingArea = screen.WorkingArea;

            // Fix tràn phải
            if (location.X + f.Width > workingArea.Right)
            {
                location.X = workingArea.Right - f.Width;
            }

            // Fix tràn dưới
            if (location.Y + f.Height > workingArea.Bottom)
            {
                location.Y = workingArea.Bottom - f.Height;
            }

            // Fix tràn trái
            if (location.X < workingArea.Left)
            {
                location.X = workingArea.Left;
            }

            // Fix tràn trên
            if (location.Y < workingArea.Top)
            {
                location.Y = workingArea.Top;
            }

            f.StartPosition = FormStartPosition.Manual;
            f.Location = location;

            if (f.ShowDialog() == DialogResult.OK)
            {
                // relaod lại context
                context = new QLNS_TLContext();

                LoadBangChamCong(thang, nam);
                
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmChamCong_Load(sender, e);
        }


        private void dgvHienThi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (chanSuKien)
                return;

            // Kiểm tra đúng ô 
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string colName = dgvHienThi.Columns[e.ColumnIndex].Name;

            if (!colName.StartsWith("D"))
                return;

            // Lấy thông tin nhân viên + ca + ngày
            int nhanVienID = Convert.ToInt32(dgvHienThi.Rows[e.RowIndex].Cells["ID"].Value);

            int day = int.Parse(colName.Split('_')[0].Replace("D", ""));
            string ca = colName.Split('_')[1];

            int thang = Convert.ToInt32(cboThang.Text);
            int nam = Convert.ToInt32(cboNam.Text);

            DateTime ngay = new DateTime(nam, thang, day);

            // Lấy tên ca làm
            string tenCa = ca == "S" ? "Ca sáng" : ca == "C" ? "Ca chiều" : "Ca tối";

            var cc = context.ChamCong
            .FirstOrDefault(x =>
                x.NhanVienID == nhanVienID &&
                x.NgayCong == ngay &&
                x.CaLam.TenCaLam == tenCa);

            var chamCongNgay = context.ChamCong
                .Where(x => x.NhanVienID == nhanVienID && x.NgayCong == ngay)
                .ToList();

            var hopDong = context.HopDong
                .Where(hd =>
                    hd.NhanVienID == nhanVienID &&
                    hd.TrangThai == TrangThaiHopDong.DaKy &&
                    hd.NgayBatDau <= ngay &&
                    (hd.NgayKetThuc == null || hd.NgayKetThuc >= ngay))
                .OrderByDescending(hd => hd.NgayBatDau)
                .FirstOrDefault();
            if (hopDong == null)
                return;

            double gioChuanNgay = hopDong.GioCongChuanNgay;
            if (cc != null)
            {
                double tongGioNgay = chamCongNgay.Sum(x => x.SoGioLam ?? 0);
                double ot = tongGioNgay > gioChuanNgay ? tongGioNgay - gioChuanNgay : 0;

                string gioVao = cc.GioVao.HasValue ? cc.GioVao.Value.ToString(@"hh\:mm") : "Chưa có";
                string gioRa = cc.GioRa.HasValue ? cc.GioRa.Value.ToString(@"hh\:mm") : "Chưa có";

                string text =
                    $"Ngày: {ngay:dd/MM/yyyy}\n" +
                    $"Ca: {tenCa}\n" +
                    $"Giờ vào: {gioVao}\n" +
                    $"Giờ ra: {gioRa}\n" +
                    $"Tổng giờ: {tongGioNgay}\n" +
                    $"OT: {Math.Round(ot, 2)} giờ";

                // Vị trí hiện tooltip
                Point p = dgvHienThi.PointToClient(Cursor.Position);
                toolTip.Show(text, dgvHienThi, p.X + 10, p.Y + 10, 3000);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvHienThi.CurrentRow == null)
                return;

            string tenCot = dgvHienThi.CurrentCell.OwningColumn.Name;
            if (!tenCot.StartsWith("D"))
                return;

            // Lấy nhân viên
            int nhanVienID = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["ID"].Value.ToString());

            // Lấy ngày từ tên cột
            string[] tachNgay = tenCot.Split('_');
            int ngay = int.Parse(tachNgay[0].Replace("D", ""));

            // Lấy ca
            string kyHieuCa = tachNgay[1];
            int caLamID = kyHieuCa == "S" ? 1 : kyHieuCa == "C" ? 2 : 3;

            int nam = Convert.ToInt32(cboNam.Text);
            int thang = Convert.ToInt32(cboThang.Text);

            DateTime ngayDayDu = new DateTime(nam, thang, ngay);
            var ca = context.CaLam.FirstOrDefault(x => x.ID == caLamID);

            if (ca == null)
            {
                MessageBox.Show("Không xác định được ca làm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var chamCong = context.ChamCong
                .FirstOrDefault(x =>
                    x.NhanVienID == nhanVienID &&
                    x.NgayCong.Date == ngayDayDu.Date &&
                    x.CaLamID == ca.ID);

            if (chamCong == null)
            {
                MessageBox.Show("Không tìm thấy dữ liệu chấm công!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa chấm công này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                context.ChamCong.Remove(chamCong);
                context.SaveChanges();

                MessageBox.Show("Xóa chấm công thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LogActionThongTin("Xóa chấm công", $"Nhân viênID: {nhanVienID}, Ngày: {ngayDayDu:dd/MM/yyyy}, Ca: {caLamID}");

                frmChamCong_Load(sender, e);
            }
        }

        private void picTimKiem_Click(object sender, EventArgs e)
        {
            string timKiem = txtTimKiem.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(timKiem))
            {
                errTimKiem.SetError(txtTimKiem, "Nhập thông tin cần tìm!");
                return;
            }

            errTimKiem.Clear();
            foreach (DataGridViewRow row in dgvHienThi.Rows)
            {
                if (row.IsNewRow) continue;

                bool match = false;

                if (radMaNhanVien.Checked)
                {
                    string maNV = row.Cells["MaNhanVien"].Value?.ToString().ToLower() ?? "";

                    if (maNV.Contains(timKiem))
                        match = true;
                }
                else if (radTenNhanVien.Checked)
                {
                    string tenNV = row.Cells["HoVaTen"].Value?.ToString().ToLower() ?? "";

                    if (tenNV.Contains(timKiem))
                        match = true;
                }

                row.Visible = match;
            }
        }

        private void picHuyTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();

            foreach (DataGridViewRow row in dgvHienThi.Rows)
            {
                row.Visible = true;
            }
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

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            // Lấy tháng, năm từ combobox 
            if (cboThang.SelectedItem == null || cboNam.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn tháng/năm trước khi xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int thang = Convert.ToInt32(cboThang.SelectedItem);
            int nam = Convert.ToInt32(cboNam.SelectedItem);
            int soNgay = DateTime.DaysInMonth(nam, thang);
            var tuNgay = new DateTime(nam, thang, 1);
            var denNgay = new DateTime(nam, thang, soNgay);

            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Excel|*.xlsx";
            save.FileName = "BangChamCong_" + nam + "_" + thang.ToString("00") + ".xlsx";

            if (save.ShowDialog() != DialogResult.OK) return;

            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("ChamCong");

                    // Lấy scope
                    Scope scope = phanQuyenHelper.GetScope(context, "CHAMCONG");
                    NhanVien nvHienTai = null;
                    if (NguoiDungHienTai.NhanVienID != null)
                    {
                        nvHienTai = context.NhanVien.FirstOrDefault(x => x.ID == NguoiDungHienTai.NhanVienID);
                    }

                    // Danh sách nhân viên từ hợp đồng hợp lệ
                    var nvTheoHopDong = context.HopDong
                        .Where(hd =>
                            (hd.TrangThai == TrangThaiHopDong.DaKy || hd.TrangThai == TrangThaiHopDong.HetHan) &&
                            hd.NgayBatDau <= denNgay &&
                            (hd.NgayKetThuc == null || hd.NgayKetThuc >= tuNgay))
                        .Select(hd => hd.NhanVien)
                        .Distinct();

                    // Danh sách nhân viên từ chấm công thực tế
                    var nvTheoChamCong = context.ChamCong
                        .Where(cc => cc.NgayCong >= tuNgay && cc.NgayCong <= denNgay)
                        .Select(cc => cc.NhanVien)
                        .Distinct();

                    // Áp dụng scope
                    if (scope == Scope.PHONGBAN && nvHienTai?.PhongBanID != null)
                    {
                        int phongBanID = nvHienTai.PhongBanID;
                        nvTheoHopDong = nvTheoHopDong.Where(nv => nv.PhongBanID == phongBanID);
                        nvTheoChamCong = nvTheoChamCong.Where(nv => nv.PhongBanID == phongBanID);
                    }
                    else if (scope == Scope.CANHAN && NguoiDungHienTai.NhanVienID != null)
                    {
                        int nvID = NguoiDungHienTai.NhanVienID.Value;
                        nvTheoHopDong = nvTheoHopDong.Where(nv => nv.ID == nvID);
                        nvTheoChamCong = nvTheoChamCong.Where(nv => nv.ID == nvID);
                    }
                    else if (scope == Scope.NONE)
                    {
                        nvTheoHopDong = nvTheoHopDong.Where(nv => false);
                        nvTheoChamCong = nvTheoChamCong.Where(nv => false);
                    }

                    var nhanVien = nvTheoHopDong.Union(nvTheoChamCong).Distinct().ToList();

                    // Tạo header Excel
                    int col = 4;
                    ws.Cell(1, 1).Value = "STT";
                    ws.Cell(1, 2).Value = "Mã nhân viên";
                    ws.Cell(1, 3).Value = "Họ và tên";
                    ws.Range(1, 1, 2, 1).Merge();
                    ws.Range(1, 2, 2, 2).Merge();
                    ws.Range(1, 3, 2, 3).Merge();

                    for (int day = 1; day <= soNgay; day++)
                    {
                        DateTime ngay = new DateTime(nam, thang, day);
                        string ngaychuoi = ngay.ToString("dd/MM/yyyy");
                        string thu = ngay.ToString("dddd", new CultureInfo("vi-VN"));
                        ws.Cell(1, col).Value = ngaychuoi + "\n" + thu;
                        ws.Range(1, col, 1, col + 2).Merge();
                        ws.Cell(2, col).Value = "Sáng";
                        ws.Cell(2, col + 1).Value = "Chiều";
                        ws.Cell(2, col + 2).Value = "Tối";
                        col += 3;
                    }
                    ws.Cell(1, col).Value = "Tổng giờ";
                    ws.Range(1, col, 2, col).Merge();
                    ws.Cell(1, col + 1).Value = "OT";
                    ws.Range(1, col + 1, 2, col + 1).Merge();

                    ws.Range(1, 1, 2, col + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Range(1, 1, 2, col + 1).Style.Font.Bold = true;

                    // --- Đổ dữ liệu ---
                    int row = 3;
                    int stt = 1;
                    foreach (var nv in nhanVien)
                    {
                        double tongGioNhanVien = 0;
                        double tongOTNhanVien = 0;

                        ws.Cell(row, 1).Value = stt++;
                        ws.Cell(row, 2).Value = nv.MaNhanVien;
                        ws.Cell(row, 3).Value = nv.HoVaTen;

                        col = 4;
                        for (int day = 1; day <= soNgay; day++)
                        {
                            DateTime ngay = new DateTime(nam, thang, day);
                            double tongGioNgay = 0;

                            for (int ca = 1; ca <= 3; ca++)
                            {
                                var cc = context.ChamCong
                                    .FirstOrDefault(x =>
                                        x.NhanVienID == nv.ID &&
                                        x.NgayCong.Date == ngay.Date &&
                                        x.CaLamID == ca &&
                                        x.GioVao != null &&
                                        x.GioRa != null);

                                if (cc != null)
                                {
                                    double gio = cc.SoGioLam ?? 0;
                                    ws.Cell(row, col).Value = gio;
                                    tongGioNhanVien += gio;
                                    tongGioNgay += gio;
                                }
                                col++;
                            }

                            // Lấy giờ chuẩn ngày từ hợp đồng (mới nhất trước ngày đó)
                            var hopDong = context.HopDong
                                .Where(hd => hd.NhanVienID == nv.ID &&
                                            hd.NgayBatDau <= ngay &&
                                            (hd.NgayKetThuc == null || hd.NgayKetThuc >= ngay) &&
                                            (hd.TrangThai == TrangThaiHopDong.DaKy || hd.TrangThai == TrangThaiHopDong.HetHan))
                                .OrderByDescending(hd => hd.NgayBatDau)
                                .FirstOrDefault();

                            double gioChuanNgay = hopDong?.GioCongChuanNgay ?? 0;
                            if (tongGioNgay > gioChuanNgay)
                                tongOTNhanVien += tongGioNgay - gioChuanNgay;
                        }

                        ws.Cell(row, col).Value = Math.Round(tongGioNhanVien, 2);
                        ws.Cell(row, col + 1).Value = Math.Round(tongOTNhanVien, 2);
                        row++;
                    }

                    // Format chung
                    ws.Columns().AdjustToContents();
                    ws.Range(1, 1, row - 1, col + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Range(1, 1, row - 1, col + 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range(1, 4, 1, col + 1).Style.Alignment.WrapText = true;
                    var tableRange = ws.Range(1, 1, row - 1, col + 1);
                    tableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    tableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    ws.Range(1, 1, 2, col + 1).Style.Font.Bold = true;
                    ws.Row(1).Height = 30;
                    ws.Row(2).Height = 20;

                    wb.SaveAs(save.FileName);
                }

                MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LogActionThongTin("Xuất bảng chấm công", $"File: {save.FileName}, Tháng: {thang}/{nam}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
