using DO_AN_QLNS_TL.Helpers;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public class BangLuong
    {
        public int ID { get; set; }

        public int Thang { get; set; }
        public int Nam { get; set; }
        public TrangThaiBangLuong TrangThai { get; set; }
        public virtual ObservableCollectionListSource<BangLuongChiTiet> BangLuongChiTiet { get; } = new();
    }
    [NotMapped]
    public class DanhSachBangLuong
    {
        public int ID { get; set; }

        public int Thang { get; set; }
        public int Nam { get; set; }
        public int TrangThai { get; set; }
        public string TrangThaiText { get; set; }
        public decimal? TongTien { get; set; }
    }
}
