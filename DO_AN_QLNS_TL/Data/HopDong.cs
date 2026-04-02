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
    public class HopDong
    {
        public int ID { get; set; }
        public string MaHopDong { get; set; }
        public int NhanVienID { get; set; }
        public TrangThaiHopDong TrangThai { get; set; }
        public int GioCongChuanNgay { get; set; }
        public int GioCongChuanThang { get; set; }
        public DateTime? NgayKy { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public decimal LuongCoBan { get; set; }
        public decimal? LuongDongBaoHiem { get; set; } 
        public bool ThamGiaBHXH { get; set; }
        public int? NguoiKyID { get; set; }
        public virtual NhanVien NhanVien { get; set; } = null!;
        public virtual NhanVien NguoiKy { get; set; } = null!;
        public virtual ObservableCollectionListSource<ChiTietPhuCapHopDong> ChiTietPhuCapHopDong { get; } = new();
        public virtual ObservableCollectionListSource<BangLuongChiTiet> BangLuongChiTiet { get; } = new();
    }

    [NotMapped]
    public class DanhSachHopDong
    {
        public int ID { get; set; }
        public string MaHopDong { get; set; }
        public int NhanVienID { get; set; }
        public string MaNhanVien { get; set; }
        public string HoVaTen { get; set; }
        public int TrangThai { get; set; }   // dùng cho logic
        public string TrangThaiText { get; set; }           // dùng cho hiển thị
        public int GioCongChuanNgay { get; set; }
        public int GioCongChuanThang { get; set; }
        public DateTime? NgayKy { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public decimal LuongCoBan { get; set; }
        public decimal? LuongDongBaoHiem { get; set; }
        public bool ThamGiaBHXH { get; set; }
        public int? NguoiKyID { get; set; }
        public string? TenNguoiKy { get; set; }
    }
}
