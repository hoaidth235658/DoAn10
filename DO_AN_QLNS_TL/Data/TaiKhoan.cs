using DO_AN_QLNS_TL.Helpers;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public class TaiKhoan
    {
        public int ID { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string? MatKhauTam { get; set; }
        public DateTime? HanSuDung { get; set; }
        public bool TrangThaiTaiKhoan { get; set; }
        public int? NhanVienID { get; set; }
        public int NhomQuyenID { get; set; }
        public FontType FontType { get; set; } = FontType.SegoeUI;
        public ThemeType ThemeType { get; set; } = ThemeType.MacDinh;
        public float FontSize { get; set; } = 9;
        public virtual NhomQuyen NhomQuyen { get; set; } = null!;
        public virtual NhanVien NhanVien { get; set; } = null!;
        public virtual ObservableCollectionListSource<NhatKyHeThong> NhatKyHeThong { get; } = new();
    }
    [NotMapped]
    public class DanhSachTaiKhoan
    {
        public int ID { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string? MatKhauTam { get; set; }
        public DateTime? HanSuDung { get; set; }
        public bool TrangThaiTaiKhoan { get; set; }
        public int? NhanVienID { get; set; }
        public string? MaNhanVien { get; set; }
        public string? HoVaTen { get; set; }
        public int NhomQuyenID { get; set; }
        public string TenNhomQuyen { get; set; }
        public FontType FontType { get; set; } = FontType.SegoeUI;
        public ThemeType ThemeType { get; set; } = ThemeType.MacDinh;
        public float FontSize { get; set; } = 9;
        public virtual NhomQuyen NhomQuyen { get; set; } = null!;
        public virtual NhanVien NhanVien { get; set; } = null!;
    }
}
