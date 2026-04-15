using DO_AN_QLNS_TL.Data;
using DocumentFormat.OpenXml.InkML;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DO_AN_QLNS_TL.Helpers;

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmThongKeLuong : baseForm
    {
        QLNS_TLContext context = new QLNS_TLContext();
        private int namHienTai = DateTime.Now.Year;

        private readonly OxyColor[] colors = new OxyColor[]
        {
            OxyColor.FromRgb(46, 46, 153),
            OxyColor.FromRgb(70, 90, 200),
            OxyColor.FromRgb(239, 107, 72),
            OxyColor.FromRgb(255, 140, 100),
            OxyColor.FromRgb(120, 120, 120),
            OxyColor.FromRgb(255, 255, 255)
        };
        public frmThongKeLuong()
        {
            InitializeComponent();
        }

        private void frmThongKeLuong_Load(object sender, EventArgs e)
        {
            LoadThongKeTheoNam();
        }
        private void LoadThongKeTheoNam()
        {
            lblNam.Text = $"Năm {namHienTai}";

            VeTongLuongTheoThang(namHienTai);
            VeTopLuong(namHienTai);
            VeCoCauLuong(namHienTai);
            VeKhauTru(namHienTai);
        }

        private void btnSau_Click(object sender, EventArgs e)
        {
            namHienTai--;
            LoadThongKeTheoNam();
        }

        private void btnTruoc_Click(object sender, EventArgs e)
        {
            namHienTai++;
            LoadThongKeTheoNam();
        }
        private void VeTongLuongTheoThang(int nam)
        {
            var data = context.BangLuongChiTiet
                .Where(x => x.NgayTinh.Year == nam)
                .GroupBy(x => x.NgayTinh.Month)
                .Select(g => new
                {
                    Thang = g.Key,
                    TongLuong = g.Sum(x => x.TongLuongThucLinh)
                })
                .OrderBy(x => x.Thang)
                .ToList();

            bool laNenToi = NguoiDungHienTai.ThemeType == ThemeType.Toi;
            OxyColor mainColor = laNenToi ? OxyColors.White : OxyColor.FromRgb(46, 46, 153);

            var model = new PlotModel { Title = $"Tổng lương năm {nam}" };

            var line = new LineSeries
            {
                Color = colors[0],
                MarkerType = MarkerType.Circle,
                MarkerSize = 5,
                MarkerStroke = laNenToi ? OxyColors.White : colors[0],
                MarkerFill = colors[1]
            };

            foreach (var item in data)
            {
                line.Points.Add(new DataPoint(item.Thang, (double)item.TongLuong));
            }

            // Trục X
            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Minimum = 1,
                Maximum = 12,
                Title = "Tháng",
                AxislineColor = mainColor,
                TextColor = mainColor,
                TicklineColor = mainColor,
                TitleColor = mainColor
            });

            // Trục Y
            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "VNĐ",
                StringFormat = "#,0 ₫",
                AxislineColor = mainColor,
                TextColor = mainColor,
                TicklineColor = mainColor,
                TitleColor = mainColor
            });

            model.PlotAreaBorderColor = OxyColors.Transparent;
            model.TitleColor = mainColor;
            model.TextColor = mainColor;

            model.Series.Add(line);
            plotLuongTheoThang.Model = model;
        }
        private void VeTopLuong(int nam)
        {
            var data = context.BangLuongChiTiet
                .Where(x => x.NgayTinh.Year == nam)
                .GroupBy(x => x.NhanVien.HoVaTen)
                .Select(g => new
                {
                    Ten = g.Key,
                    TongLuong = g.Sum(x => x.TongLuongThucLinh)
                })
                .OrderByDescending(x => x.TongLuong)
                .Take(5)
                .ToList();

            bool laNenToi = NguoiDungHienTai.ThemeType == ThemeType.Toi;
            OxyColor mainColor = laNenToi ? OxyColors.White : OxyColor.FromRgb(46, 46, 153);

            var model = new PlotModel { Title = "Top 5 thu nhập cao nhất" };

            var bar = new BarSeries
            {
                LabelPlacement = LabelPlacement.Inside,
                LabelFormatString = "{0:#,0} ₫",
                StrokeThickness = 1,
                StrokeColor = laNenToi ? OxyColors.White : OxyColors.Transparent,
                TextColor = OxyColors.White 
            };

            int i = 0;
            foreach (var item in data)
            {
                bar.Items.Add(new BarItem
                {
                    Value = (double)item.TongLuong,
                    Color = colors[i++ % colors.Length]
                });
            }

            // Trục y 
            model.Axes.Add(new CategoryAxis
            {
                Position = AxisPosition.Left,
                ItemsSource = data.Select(x => x.Ten).ToList(),
                AxislineColor = mainColor,
                TextColor = mainColor,
                TicklineColor = mainColor
            });

            // Trục x
            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                StringFormat = "#,0 ₫",
                AxislineColor = mainColor,
                TextColor = mainColor,
                TicklineColor = mainColor,
                TitleColor = mainColor
            });

            model.PlotAreaBorderColor = OxyColors.Transparent;
            model.TitleColor = mainColor;
            model.TextColor = mainColor;

            model.Series.Add(bar);
            plotTopLuong.Model = model;
        }
        private void VeCoCauLuong(int nam)
        {
            var data = context.BangLuongChiTiet
                .Where(x => x.NgayTinh.Year == nam)
                .ToList();

            if (!data.Any()) return;

            bool laNenToi = NguoiDungHienTai.ThemeType == ThemeType.Toi;
            OxyColor mainColor = laNenToi ? OxyColors.White : OxyColor.FromRgb(46, 46, 153);
            var model = new PlotModel { Title = "Cơ cấu thu nhập" };

            var pie = new PieSeries
            {
                InsideLabelColor = OxyColors.White,
                StrokeThickness = 2,
                Stroke = laNenToi ? OxyColors.White : OxyColors.Transparent,
                AngleSpan = 360,
                StartAngle = 0,
                 
                InsideLabelFormat = "{1:0}%", 
                OutsideLabelFormat = "{0}",      
                TickDistance = 12,             
                TextColor = mainColor               
            };

            pie.Slices.Add(new PieSlice("Lương chính", (double)data.Sum(x => x.LuongChinh)) { Fill = colors[0] });
            pie.Slices.Add(new PieSlice("OT", (double)data.Sum(x => x.LuongOT)) { Fill = colors[1] });
            pie.Slices.Add(new PieSlice("Phụ cấp", (double)data.Sum(x => x.TongPhuCap)) { Fill = colors[2] });
            pie.Slices.Add(new PieSlice("Thưởng", (double)data.Sum(x => x.TongThuong)) { Fill = colors[3] });

            model.Series.Add(pie);

            model.PlotAreaBorderColor = OxyColors.Transparent;
            model.TitleColor = mainColor;
            model.TextColor = mainColor;

            plotCoCauLuong.Model = model;
        }
        private void VeKhauTru(int nam)
        {
            var data = context.BangLuongChiTiet
                .Where(x => x.NgayTinh.Year == nam)
                .ToList();

            bool laNenToi = NguoiDungHienTai.ThemeType == ThemeType.Toi;
            var model = new PlotModel { Title = "Khấu trừ" };

            var pie = new PieSeries
            {
                InsideLabelColor = OxyColors.White,
                StrokeThickness = 2,
                Stroke = laNenToi ? OxyColors.White : colors[0],
                AngleSpan = 360,
                StartAngle = 0
            };

            pie.Slices.Add(new PieSlice("Thuế", (double)data.Sum(x => x.ThueTNCN)) { Fill = colors[2] });
            pie.Slices.Add(new PieSlice("Bảo hiểm", (double)data.Sum(x => x.BaoHiemNhanVien)) { Fill = colors[1] });
            pie.Slices.Add(new PieSlice("Khác", (double)data.Sum(x => x.TongKhauTru)) { Fill = colors[4] });

            model.Series.Add(pie);

            model.PlotAreaBorderColor = OxyColors.Transparent;
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                model.TitleColor = colors[0];
            else
                model.TitleColor = colors[5];
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                model.TextColor = OxyColor.FromRgb(46, 46, 153);
            else
                model.TextColor = OxyColor.FromRgb(255, 255, 255);

            plotKhauTru.Model = model;
        }
    }
}
