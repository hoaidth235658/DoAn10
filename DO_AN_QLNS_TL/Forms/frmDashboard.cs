using DO_AN_QLNS_TL.Data;
using Microsoft.EntityFrameworkCore;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using DO_AN_QLNS_TL.Helpers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmDashboard : baseForm
    {
        private QLNS_TLContext context = new QLNS_TLContext();

        public frmDashboard()
        {
            InitializeComponent();
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            LoadCard();
            CanGiuaCard();
            VeNhanVienTheoThang();
        }
        private void LoadCard()
        {
            var dangLam = context.NhanVien.Count(x => x.TrangThai == TrangThaiNhanVien.DangLam);

            var tamNghi = context.NhanVien.Count(x => x.TrangThai == TrangThaiNhanVien.TamNghi);

            var sapHetHan = context.HopDong
                .Count(x => x.NgayKetThuc <= DateTime.Now.AddDays(30)
                         && x.NgayKetThuc >= DateTime.Now);

            var phongBan = context.PhongBan.Count();

            var nhanVienMoi = context.NhanVien
                .Count(x => (x.NgayVaoLam.Month == DateTime.Now.Month)
                         && x.NgayVaoLam.Year == DateTime.Now.Year);

            var hopDongHieuLuc = context.HopDong
                .Count(x => x.NgayBatDau <= DateTime.Now
                         && x.NgayKetThuc >= DateTime.Now);

            flowLayoutPanelTop.Controls.Clear();

            flowLayoutPanelTop.Controls.Add(TaoCard("Nhân viên đang làm", dangLam.ToString(), Color.FromArgb(46, 46, 153)));
            flowLayoutPanelTop.Controls.Add(TaoCard("Nhân viên tạm nghỉ", tamNghi.ToString(), Color.FromArgb(239, 107, 72)));
            flowLayoutPanelTop.Controls.Add(TaoCard("Nhân viên mới", nhanVienMoi.ToString(), Color.FromArgb(46, 46, 153)));
            flowLayoutPanelTop.Controls.Add(TaoCard("Phòng ban", phongBan.ToString(), Color.FromArgb(239, 107, 72)));
            flowLayoutPanelTop.Controls.Add(TaoCard("Hợp đồng hiệu lực", hopDongHieuLuc.ToString(), Color.FromArgb(46, 46, 153)));
            flowLayoutPanelTop.Controls.Add(TaoCard("Hợp đồng sắp hết hạn", sapHetHan.ToString(), Color.FromArgb(239, 107, 72)));

        }

        private Panel TaoCard(string title, string value, Color bgColor)
        {
            Panel p = new Panel();
            p.Width = 220;
            p.Height = 100;
            p.BackColor = bgColor;
            p.Margin = new Padding(10);

            Label lblValue = new Label();
            lblValue.Text = value;
            lblValue.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblValue.ForeColor = Color.White;
            lblValue.Location = new Point(15, 20);
            lblValue.AutoSize = true;

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 10);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(15, 60);
            lblTitle.AutoSize = true;

            p.Controls.Add(lblValue);
            p.Controls.Add(lblTitle);

            // hover effect
            p.MouseEnter += (s, e) => p.BackColor = ControlPaint.Light(bgColor);
            p.MouseLeave += (s, e) => p.BackColor = bgColor;

            return p;
        }
        private void VeNhanVienTheoThang()
        {
            var data = context.NhanVien
                .Where(x => x.NgayVaoLam != null)
                .GroupBy(x => x.NgayVaoLam.Month)
                .Select(g => new
                {
                    Thang = g.Key,
                    SoLuong = g.Count()
                })
                .OrderBy(x => x.Thang)
                .ToList();

            var model = new PlotModel { Title = "Biến động nhân sự theo tháng" };

            bool laNenToi = NguoiDungHienTai.ThemeType == ThemeType.Toi;
            OxyColor mainColor = laNenToi ? OxyColors.White : OxyColor.FromRgb(46, 46, 153);
            OxyColor subColor = laNenToi ? OxyColor.FromRgb(200, 200, 200) : OxyColor.FromRgb(46, 46, 153);

            var line = new LineSeries
            {
                Color = laNenToi ? OxyColor.FromRgb(255, 255, 255) : OxyColor.FromRgb(46, 46, 153),
                MarkerType = MarkerType.Circle,
                MarkerSize = 4,
                MarkerFill = OxyColor.FromRgb(239, 107, 72)
            };

            

            foreach (var item in data)
            {
                line.Points.Add(new DataPoint(item.Thang, item.SoLuong));
            }

            model.Series.Add(line);

            // trục Y
            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Số nhân viên",
                MinimumPadding = 0,
                AbsoluteMinimum = 0,
                AxislineColor = mainColor,
                TextColor = mainColor,
                TitleColor = mainColor,
                TicklineColor = mainColor
            });

            // trục X
            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Tháng",
                Minimum = 1,
                Maximum = 12,
                MajorStep = 1,
                AxislineColor = mainColor,
                TextColor = mainColor,
                TitleColor = mainColor,
                TicklineColor = mainColor
            });

            model.PlotAreaBorderColor = OxyColors.Transparent;
            if (!laNenToi)
                model.TitleColor = OxyColor.FromRgb(46, 46, 153);
            else
                model.TitleColor = OxyColor.FromRgb(255, 255, 255);

            if (!laNenToi)
                model.TextColor = OxyColor.FromRgb(46, 46, 153);
            else
                model.TextColor = OxyColor.FromRgb(255, 255, 255);
            plotNhanSu.Model = model;
        }
        private void flowLayoutPanelTop_Resize(object sender, EventArgs e)
        {
            CanGiuaCard();
        }

        private void CanGiuaCard()
        {
            if (flowLayoutPanelTop.Controls.Count == 0) return;

            int tongChieuRong = 0;

            foreach (Control c in flowLayoutPanelTop.Controls)
            {
                tongChieuRong += c.Width + c.Margin.Left + c.Margin.Right;
            }

            int space = flowLayoutPanelTop.ClientSize.Width - tongChieuRong;

            if (space > 0)
            {
                flowLayoutPanelTop.Padding = new Padding(space / 2, 10, 0, 10);
            }
            else
            {
                flowLayoutPanelTop.Padding = new Padding(10);
            }
        }
    }
}
