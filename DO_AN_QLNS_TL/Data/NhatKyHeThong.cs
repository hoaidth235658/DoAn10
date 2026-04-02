using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using DO_AN_QLNS_TL.Helpers;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace DO_AN_QLNS_TL.Data
{
    public class NhatKyHeThong
    {
        public int ID { get; set; }
        public int? TaiKhoanID { get; set; }
        public string HanhDong { get; set; }
        public LoaiGhiLog Loai { get; set; }
        public DateTime ThoiGian { get; set; } = DateTime.Now;
        public string? MoTa { get; set; }
        public virtual TaiKhoan TaiKhoan { get; set; } = null!;

    }
    [NotMapped]
    public class DanhSachNhatKyHeThong
    {
        public int ID { get; set; }
        public int? TaiKhoanID { get; set; }
        public string? TenTaiKhoan { get; set; } 
        public string HanhDong { get; set; }
        public LoaiGhiLog Loai { get; set; }
        public string LoaiText { get; set; }
        public DateTime ThoiGian { get; set; } = DateTime.Now;
        public string? MoTa { get; set; }
        public virtual TaiKhoan TaiKhoan { get; set; } = null!;

    }
}
