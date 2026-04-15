using DocumentFormat.OpenXml.InkML;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;
using DO_AN_QLNS_TL.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using DO_AN_QLNS_TL.Helpers;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmThongKeNhanSu : baseForm
    {
        QLNS_TLContext context = new QLNS_TLContext();
        private readonly OxyColor mauChinh = OxyColor.FromRgb(46, 46, 153);
        private readonly OxyColor mauPhu = OxyColor.FromRgb(239, 107, 72);
        public frmThongKeNhanSu()
        {
            InitializeComponent();
        }

        private void frmThongKeNhanSu_Load(object sender, EventArgs e)
        {
            VeTrangThaiNhanVien();
            VePhongBan();
            VeTrinhDoHocVan();
            VeChungChi();
        }
        private void VeTrangThaiNhanVien()
        {
            var data = context.NhanVien
            .GroupBy(x => x.TrangThai)
            .Select(g => new
            {
                TrangThai = enumHelper.GetEnumDescription(g.Key),
                SoLuong = g.Count()
            }).ToList();

            bool laNenToi = NguoiDungHienTai.ThemeType == ThemeType.Toi;

            var model = new PlotModel { Title = "Trạng thái nhân viên" };
            var pie = new PieSeries {
                InsideLabelColor = OxyColors.White,
                StrokeThickness = 2,
                Stroke = laNenToi ? OxyColors.White : colors[0],
                AngleSpan = 360,
                StartAngle = 0
            };

            int i = 0;
            foreach (var item in data)
            {
                string ten = item.TrangThai?.ToString() ?? "Không xác định";

                pie.Slices.Add(new PieSlice(ten, item.SoLuong)
                {
                    Fill = colors[i % colors.Length]
                });

                i++;
            }
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                model.TitleColor = OxyColor.FromRgb(46, 46, 153);
            else
                model.TitleColor = OxyColor.FromRgb(255, 255, 255);
            model.PlotAreaBorderColor = OxyColors.Transparent;

            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                model.TextColor = OxyColor.FromRgb(46, 46, 153);
            else
                model.TextColor = OxyColor.FromRgb(255, 255, 255);

            model.Series.Add(pie);
            plotTrangThaiNhanVien.Model = model;
        }
        private void VePhongBan()
        {
            var data = context.NhanVien
                .GroupBy(x => x.PhongBan.TenPhongBan)
                .Select(g => new
                {
                    TenPhong = g.Key,
                    SoLuong = g.Count()
                }).ToList();

            bool laNenToi = NguoiDungHienTai.ThemeType == ThemeType.Toi;
            var model = new PlotModel { Title = "Nhân viên theo phòng ban" };
            var pie = new PieSeries {
                InsideLabelColor = OxyColors.White,
                StrokeThickness = 2,
                Stroke = laNenToi ? OxyColors.White : colors[0],
                AngleSpan = 360,
                StartAngle = 0
            };

            int i = 0;
            foreach (var item in data)
            {
                pie.Slices.Add(new PieSlice(item.TenPhong, item.SoLuong)
                {
                    Fill = colors[i % colors.Length]
                });

                i++;
            }

            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                model.TitleColor = OxyColor.FromRgb(46, 46, 153);
            else
                model.TitleColor = OxyColor.FromRgb(255, 255, 255);
            model.PlotAreaBorderColor = OxyColors.Transparent;

            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                model.TextColor = OxyColor.FromRgb(46, 46, 153);
            else
                model.TextColor = OxyColor.FromRgb(255, 255, 255);
            model.Series.Add(pie);
            plotPhongBan.Model = model;
        }
        private void VeTrinhDoHocVan()
        {
            var data = context.TrinhDoHocVan
                .GroupBy(x => x.LoaiBangCap.TenLoaiBangCap)
                .Select(g => new
                {
                    Ten = g.Key,
                    SoLuong = g.Count()
                }).ToList();

            bool laNenToi = NguoiDungHienTai.ThemeType == ThemeType.Toi;
            var model = new PlotModel { Title = "Trình độ học vấn" };
            var pie = new PieSeries 
            {
                InsideLabelColor = OxyColors.White,
                StrokeThickness = 2,
                Stroke = laNenToi ? OxyColors.White : colors[0],
                AngleSpan = 360,
                StartAngle = 0
            };

            int i = 0;
            foreach (var item in data)
            {
                pie.Slices.Add(new PieSlice(item.Ten, item.SoLuong)
                {
                    Fill = colors[i % colors.Length]
                });

                i++;
            }

            model.Series.Add(pie);
            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                model.TitleColor = OxyColor.FromRgb(46, 46, 153);
            else
                model.TitleColor = OxyColor.FromRgb(255, 255, 255);
            model.PlotAreaBorderColor = OxyColors.Transparent;

            if (NguoiDungHienTai.ThemeType != ThemeType.Toi)
                model.TextColor = OxyColor.FromRgb(46, 46, 153);
            else
                model.TextColor = OxyColor.FromRgb(255, 255, 255);
            plotTrinhDoHocVan.Model = model;

        }
        private void VeChungChi()
        {
            var data = context.ChungChi
                .GroupBy(x => x.LoaiChungChi.TenLoaiChungChi)
                .Select(g => new
                {
                    Ten = g.Key,
                    SoLuong = (double)g.Count()
                }).ToList();
            data = data.OrderByDescending(x => x.SoLuong).ToList();

            bool laNenToi = NguoiDungHienTai.ThemeType == ThemeType.Toi;
            OxyColor mainColor = laNenToi ? OxyColors.White : OxyColor.FromRgb(46, 46, 153);

            var model = new PlotModel { Title = "Thống kê Chứng chỉ" };

            var bar = new BarSeries
            {
                StrokeColor = laNenToi ? OxyColors.White : OxyColors.Transparent,
                StrokeThickness = 1,
                LabelPlacement = LabelPlacement.Inside,
                LabelFormatString = "{0}",
                TextColor = OxyColors.White 
            };

            int i = 0;
            foreach (var item in data)
            {
                bar.Items.Add(new BarItem
                {
                    Value = item.SoLuong,
                    Color = colors[i % colors.Length]
                });
                i++;
            }

            // Cấu hình Trục Y 
            model.Axes.Add(new CategoryAxis
            {
                Position = AxisPosition.Left,
                ItemsSource = data.Select(x => x.Ten).ToList(),
                AxislineColor = mainColor,
                TextColor = mainColor,
                TicklineColor = mainColor,
                TitleColor = mainColor
            });

            // Cấu hình Trục X 
            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                MinimumPadding = 0,
                AbsoluteMinimum = 0,
                AxislineColor = mainColor,
                TextColor = mainColor,
                TicklineColor = mainColor,
                Title = "Số lượng",
                TitleColor = mainColor
            });

            // Thiết lập màu sắc tổng thể cho Model
            model.PlotAreaBorderColor = OxyColors.Transparent;
            model.TitleColor = mainColor;
            model.TextColor = mainColor;

            model.Series.Add(bar);
            plotChungChi.Model = model;
        }
        private readonly OxyColor[] colors = new OxyColor[]
        {
            OxyColor.FromRgb(46, 46, 153),   // xanh đậm
            OxyColor.FromRgb(70, 90, 200),   // xanh sáng hơn
            OxyColor.FromRgb(239, 107, 72),  // cam chính
            OxyColor.FromRgb(255, 140, 100), // cam nhạt
            OxyColor.FromRgb(120, 120, 120), // xám trung tính
            OxyColor.FromRgb(255, 255, 255)
        };
    }
}
