using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public class PhongBan
    {
        public int ID { get; set; }
        public string TenPhongBan { get; set; }
        public string DiaChi { get; set; }
        public virtual ObservableCollectionListSource<NhanVien> NhanVien { get; } = new();
    }
}
