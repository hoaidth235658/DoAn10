using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public class Thuong
    {
        public int ID { get; set; }
        public int NhanVienID { get; set; }

        public int Thang { get; set; }
        public int Nam { get; set; }

        public decimal SoTien { get; set; }
        public string LyDo { get; set; }

        public DateTime NgayTao { get; set; }
        public virtual NhanVien NhanVien { get; set; } = null!;

    }

    [NotMapped]
    public class DanhSachThuong
    {
        public int ID { get; set; }
        public int NhanVienID { get; set; }
        public string MaNhanVien { get; set; }
        public string HoVaTen { get; set; }

        public int Thang { get; set; }
        public int Nam { get; set; }

        public decimal SoTien { get; set; }
        public string LyDo { get; set; }

        public DateTime NgayTao { get; set; }

    }
}
