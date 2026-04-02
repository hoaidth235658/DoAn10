using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public class NganHang
    {
        public int ID { get; set; }
        public string TenNganHang { get; set; }
        public string TenVietTat { get; set; } 
        public ObservableCollectionListSource<NhanVien> NhanVien { get; } = new();
    }
}
