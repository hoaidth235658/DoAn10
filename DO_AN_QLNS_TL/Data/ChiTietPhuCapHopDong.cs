using DO_AN_QLNS_TL.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public class ChiTietPhuCapHopDong
    {
        public int ID { get; set; }
        public int HopDongID { get; set; }
        public int PhuCapHopDongID { get; set; }
        public decimal SoTien { get; set; }
        public virtual HopDong HopDong { get; set; } = null!;
        public virtual PhuCapHopDong PhuCapHopDong { get; set; } = null!;
    }
    [NotMapped]
    public class DanhSachChiTietPhuCapHopDong
    {
        public int ID { get; set; }
        public int HopDongID { get; set; }
        public string MaHopDong { get; set; }
        public string MaNhanVien { get; set; }
        public string HoVaTen { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc {  get; set; }
        public decimal LuongCoBan { get; set; }
        public string TrangThai { get; set; }
        public int PhuCapID { get; set; }
        public string TenPhuCap { get; set; }
        public string? MoTa { get; set; }
        public decimal SoTien { get; set; }
    }
}
