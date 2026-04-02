using DO_AN_QLNS_TL.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public class BangLuongChiTiet
    {
        public int ID { get; set; }
        public int NhanVienID { get; set; }
        public int HopDongID { get; set; }
        public int BangLuongID { get; set; }
        public decimal LuongCoBan { get; set; }
        public int SoNgayCong { get; set; }
        public double TongGioCong { get; set; }
        public double TongGioOT { get; set; }
        public decimal LuongChinh { get; set; }
        public decimal LuongOT { get; set; }
        public decimal TongPhuCap { get; set; }
        public decimal TongThuong { get; set; }
        public decimal TongKhauTru { get; set; }
        public decimal ThueTNCN { get; set; }
        public decimal LuongDongBaoHiem { get; set; }
        public decimal BaoHiemNhanVien { get; set; }
        public int SoNguoiPhuThuoc { get; set; }
        public decimal TongGiamTru { get; set; }
        public decimal TongThuNhap { get; set; }       // trước thuế
        public decimal TongLuongThucLinh { get; set; } // sau thuế
        public DateTime NgayTinh { get; set; }
        public virtual NhanVien NhanVien { get; set; }
        public virtual HopDong HopDong { get; set; }
        public virtual BangLuong BangLuong { get; set; } = null!;
    }
    [NotMapped]
    public class DanhSachBangLuongChiTiet
    {
        public int ID { get; set; }
        public int NhanVienID { get; set; }
        public string MaNhanVien { get; set; }
        public string HoTenNhanVien { get; set; }
        public int HopDongID { get; set; }
        public string MaHopDong { get; set; }
        public decimal GioCongChuanNgay { get; set; }
        public decimal GioCongChuanThang { get; set; }
        public int BangLuongID { get; set; }
        public decimal LuongCoBan { get; set; }
        public int SoNgayCong { get; set; }
        public double TongGioCong { get; set; }
        public double TongGioOT { get; set; }
        public decimal LuongChinh { get; set; }
        public decimal LuongOT { get; set; }
        public decimal TongPhuCap { get; set; }
        public decimal TongThuong { get; set; }
        public decimal TongKhauTru { get; set; }
        public decimal ThueTNCN { get; set; }
        public decimal LuongDongBaoHiem { get; set; }
        public decimal BaoHiemNhanVien { get; set; }
        public int SoNguoiPhuThuoc { get; set; }
        public decimal TongGiamTru { get; set; }
        public decimal TongThuNhap { get; set; }       // trước thuế
        public decimal TongLuongThucLinh { get; set; } // sau thuế
        public DateTime NgayTinh { get; set; }
        public virtual NhanVien NhanVien { get; set; }
        public virtual HopDong HopDong { get; set; }
        public virtual BangLuong BangLuong { get; set; } = null!;
    }
}
