using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public class PhanQuyenView
    {
        public int ID { get; set; }
        public string TenChucNang { get; set; }
        public string MaChucNang { get; set; }  

        public bool Xem { get; set; }
        public bool Them { get; set; }
        public bool Sua { get; set; }
        public bool Xoa { get; set; }
        public bool Khac { get; set; }
    }
    
}
