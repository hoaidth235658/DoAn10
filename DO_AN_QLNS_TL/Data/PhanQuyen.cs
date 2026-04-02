using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public  class PhanQuyen
    {
        public int ID { get; set; }
        public int NhomQuyenID { get; set; }
        public int ChucNangID { get; set; }
        public bool Xem { get; set; }
        public bool Them { get; set; }
        public bool Sua { get; set; }
        public bool Xoa { get; set; }
        public bool Khac { get; set; }

        public virtual NhomQuyen NhomQuyen { get; set; } = null!;
        public virtual ChucNang ChucNang { get; set; } = null!;
    }
}
