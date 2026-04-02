using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public class ChucVu
    {
        public int ID { get; set; }
        public string TenChucVu { get; set; }
        public string MaChucVu { get; set; }   
        public virtual ObservableCollectionListSource<NhanVien> NhanVien { get; } = new();
    }
}
