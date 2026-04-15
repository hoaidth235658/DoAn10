using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public class QuanHeGiaDinh
    {
        public int ID { get; set; }
        public string HoTenNguoiThan { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string? SoDienThoai { get; set; }
        public bool LaNguoiPhuThuoc { get; set; }
        public int QuanHeID { get; set; }
        public int NhanVienID { get; set; }
        public string? UrlQuyetDinh { get; set; }
        public virtual NhanVien NhanVien { get; set; } = null!;
        public virtual QuanHe QuanHe { get; set; } = null!;
    }
    [NotMapped]
    public class DanhSachQuanHeGiaDinh
    {
        public int ID { get; set; }
        public string HoTenNguoiThan { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string? SoDienThoai { get; set; }
        public bool LaNguoiPhuThuoc { get; set; }
        public int QuanHeID { get; set; }
        public string TenQuanHe { get; set; }
        public int NhanVienID { get; set; }
        public string MaNhanVien { get; set; }
        public string HoTenNhanVien { get; set; }
        public string? UrlQuyetDinh { get; set; }
    }
}
