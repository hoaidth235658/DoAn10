using DO_AN_QLNS_TL.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public class ThongTinNghi
    {
        public int ID { get; set; }
        public LoaiNghi LoaiNghi {get; set; } // Nghỉ phép: 1 , Nghỉ không lương: 2
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public string LyDo { get; set; }
        public TrangThaiDuyetNghi TrangThai { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime NgayCapNhat { get; set; }
        public int NhanVienID { get; set; }
        public virtual NhanVien NhanVien { get; set; } = null!;
    }
    [NotMapped]
    public class DanhSachThongTinNghi
    {
        public int ID { get; set; }
        public int LoaiNghi { get; set; }
        public string LoaiDonNghiText { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public string LyDo { get; set; }
        public int TrangThai { get; set; }
        public string TrangThaiText { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime NgayCapNhat { get; set; }
        public int NhanVienID { get; set; }
        public string MaNhanVien { get; set; }
        public string HoVaTen { get; set; }
        public virtual NhanVien NhanVien { get; set; } = null!;
    }
}
