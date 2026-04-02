using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DO_AN_QLNS_TL.Forms.frmNhanVien;
using DO_AN_QLNS_TL.Helpers;

namespace DO_AN_QLNS_TL.Data
{
    public class NhanVien
    {
        public int ID { get; set; }
        public string MaNhanVien { get; set; }
        public string? HinhAnh { get; set; }
        public string HoVaTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public GioiTinh GioiTinh { get; set; }
        public string CCCD { get; set; }
        public string Email { get; set; }
        public string SoDienThoai { get; set; }
        public string SoTaiKhoan { get; set; } 
        public string DiaChi { get; set; }
        public DateTime NgayVaoLam { get; set; }
        public TrangThaiNhanVien? TrangThai {get; set;}
        public int PhongBanID { get; set; }
        public int ChucVuID { get; set; }
        public int NganHangID { get; set; }
        public virtual PhongBan PhongBan { get; set; } = null!;
        public virtual ChucVu ChucVu { get; set; } = null!;
        public virtual NganHang NganHang { get; set; } = null!;
        public virtual ObservableCollectionListSource<ChamCong> ChamCong { get; } = new();
        public virtual ObservableCollectionListSource<HopDong> HopDong { get; } = new();    
        public virtual ObservableCollectionListSource<BangLuongChiTiet> BangLuongChiTiet { get; } = new();
        public virtual ObservableCollectionListSource<TrinhDoHocVan> TrinhDoHocVan { get; } = new();
        public virtual ObservableCollectionListSource<ChungChi> ChungChi { get; } = new();
        public virtual ObservableCollectionListSource<QuanHeGiaDinh> QuanHeGiaDinh { get; } = new();
        public virtual ObservableCollectionListSource<TaiKhoan> TaiKhoan { get; } = new();
        public virtual ObservableCollectionListSource<Thuong> Thuong { get; } = new();
        public virtual ObservableCollectionListSource<KhauTru> KhauTru { get; } = new();
        public virtual ObservableCollectionListSource<ThongTinNghi> ThongTinNghi { get; } = new();
    }
    [NotMapped]
    public class DanhSachNhanVien
    {
        public int ID { get; set; }
        public string MaNhanVien { get; set; }
        public string? HinhAnh { get; set; }
        public Image? HinhAnhThumb { get; set; }
        public string HoVaTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public int GioiTinh { get; set; }
        public string GioiTinhText { get; set; }
        public string CCCD { get; set; }
        public string Email { get; set; }
        public string SoDienThoai { get; set; }
        public string SoTaiKhoan { get; set; }
        public string DiaChi { get; set; }
        public DateTime NgayVaoLam { get; set; }
        public int TrangThai { get; set; }   // dùng cho logic
        public string TrangThaiText { get; set; }           // dùng cho hiển thị
        public int PhongBanID { get; set; }
        public string TenPhongBan { get; set; }
        public int ChucVuID { get; set; }
        public string TenChucVu { get; set; }
        public int NganHangID { get; set; }
        public string TenNganHang { get; set; }
        public virtual PhongBan PhongBan { get; set; } = null!;
        public virtual ChucVu ChucVu { get; set; } = null!;
        public virtual NganHang NganHang { get; set; } = null!;
    }
}
