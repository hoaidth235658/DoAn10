using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public class ChamCong
    {
        public int ID { get; set; }
        public int BangCongID { get; set; }
        public int NhanVienID { get; set; }
        public DateTime NgayCong { get; set; }
        public int CaLamID { get; set; }
        public TimeSpan? GioVao { get; set; }
        public TimeSpan? GioRa { get; set; }
        public double? SoGioLam { get; set; }
        public double? SoGioOT { get; set; }
        public virtual NhanVien NhanVien { get; set; } = null!;
        public virtual BangCong BangCong { get; set; } = null!;
        public virtual CaLam CaLam { get; set; } = null!;
    }

}
