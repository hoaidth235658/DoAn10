using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public class TrinhDoHocVan
    {
        public int ID { get; set; }
        public int NamTotNghiep { get; set; }
        public int TruongHocID { get; set; }
        public int NhanVienID { get; set; }
        public int LoaiBangCapID { get; set; }
        public int ChuyenNganhID { get; set; }

        public virtual TruongHoc TruongHoc { get; set; } = null!;
        public virtual NhanVien NhanVien { get; set; } = null!;
        public virtual LoaiBangCap LoaiBangCap { get; set; } = null!;
        public virtual ChuyenNganh ChuyenNganh { get; set; } = null!;

    }
    [NotMapped]
    public class DanhSachTrinhDoHocVan
    {
        public int ID { get; set; }
        public int NamTotNghiep { get; set; }
        public int TruongHocID { get; set; }
        public string TenTruong { get; set; }    
        public int NhanVienID { get; set; }
        public string HoVaTen { get; set; }
        public string MaNhanVien { get; set; }
        public int LoaiBangCapID { get; set; }
        public string TenLoaiBangCap { get; set; }
        public int ChuyenNganhID { get; set; }
        public string TenChuyenNganh { get; set; }

        public virtual TruongHoc TruongHoc { get; set; } = null!;
        public virtual NhanVien NhanVien { get; set; } = null!;
        public virtual LoaiBangCap LoaiBangCap { get; set; } = null!;
        public virtual ChuyenNganh ChuyenNganh { get; set; } = null!;

    }
}
