using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public class ChungChi
    {
        public int ID { get; set; }
        public DateTime NgayCap { get; set; }
        public DateTime? NgayHetHan { get; set; }
        public int NhanVienID { get; set; }
        public int LoaiChungChiID { get; set; }
        public virtual NhanVien NhanVien { get; set; } = null!;
        public virtual LoaiChungChi LoaiChungChi { get; set; } = null!;
    }
    public class DanhSachChungChi
    {
        public int ID { get; set; }
        public DateTime NgayCap { get; set; }
        public DateTime? NgayHetHan { get; set; }
        public int NhanVienID { get; set; }
        public string HoVaTen { get; set; }
        public string MaNhanVien { get; set; }
        public int LoaiChungChiID { get; set; }
        public string TenLoaiChungChi { get; set; }
        public virtual NhanVien NhanVien { get; set; } = null!;
        public virtual LoaiChungChi LoaiChungChi { get; set; } = null!;
    }
}
