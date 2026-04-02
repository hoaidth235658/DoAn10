using DO_AN_QLNS_TL.Data;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;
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
    public partial class frmThongKeHopDong : baseForm
    {
        QLNS_TLContext context = new QLNS_TLContext();
        private int namHienTai = DateTime.Now.Year;

        private readonly OxyColor[] colors = new OxyColor[]
        {
            OxyColor.FromRgb(46, 46, 153),
            OxyColor.FromRgb(70, 90, 200),
            OxyColor.FromRgb(239, 107, 72),
            OxyColor.FromRgb(255, 140, 100),
            OxyColor.FromRgb(120, 120, 120)
        };
        public frmThongKeHopDong()
        {
            InitializeComponent();
        }

        private void frmThongKeHopDong_Load(object sender, EventArgs e)
        {
            VeTrangThaiHopDong();
            VeHopDongSapHetHan();
            CanhBaoHopDong();
        }
        private void VeTrangThaiHopDong()
        {
            var data = context.HopDong
                .GroupBy(x => x.TrangThai)
                .Select(g => new
                {
                    TrangThai = enumHelper.GetEnumDescription(g.Key),
                    SoLuong = g.Count()
                })
                .ToList();

            var model = new PlotModel { Title = "Trạng thái hợp đồng" };

            var pie = new PieSeries
            {
                InsideLabelColor = OxyColors.White,
                StrokeThickness = 0
            };

            int i = 0;
            foreach (var item in data)
            {
                pie.Slices.Add(new PieSlice(item.TrangThai, item.SoLuong)
                {
                    Fill = colors[i++ % colors.Length]
                });
            }

            // format %
            pie.InsideLabelFormat = "{1:0.##}%";
            pie.TrackerFormatString = "{0}\n{1} hợp đồng";

            model.Series.Add(pie);

            model.PlotAreaBorderColor = OxyColors.Transparent;
            model.TitleColor = colors[0];

            plotTrangThaiHopDong.Model = model;
        }
        private void VeHopDongSapHetHan()
        {
            var today = DateTime.Now;
            var future = today.AddDays(30);

            var data = context.HopDong
                .Where(x => x.NgayKetThuc >= today && x.NgayKetThuc <= future)
                .GroupBy(x => x.NhanVien.HoVaTen)
                .Select(g => new
                {
                    Ten = g.Key,
                    SoLuong = g.Count()
                })
                .ToList();

            var model = new PlotModel { Title = "HĐ sắp hết hạn (30 ngày)" };

            var bar = new BarSeries
            {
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
                    Color = colors[i++ % colors.Length]
                });
            }

            model.Series.Add(bar);

            model.Axes.Add(new CategoryAxis
            {
                Position = AxisPosition.Left,
                ItemsSource = data.Select(x => x.Ten).ToList()
            });

            model.PlotAreaBorderColor = OxyColors.Transparent;
            model.TitleColor = colors[0];

            plotHopDongSapHetHan.Model = model;
        }
        private void CanhBaoHopDong()
        {
            var count = context.HopDong
                .Count(x => x.NgayKetThuc <= DateTime.Now.AddDays(30)
                         && x.NgayKetThuc >= DateTime.Now);

            if (count > 0)
            {
                MessageBox.Show($"Có {count} hợp đồng sắp hết hạn!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

    }
}
