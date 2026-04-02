using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public class TruongHoc
    {
        public int ID { get; set; }
        public string TenTruong { get; set; }
        public string DiaChi { get; set; }
        public virtual ObservableCollectionListSource<TrinhDoHocVan> TrinhDoHocVan { get; } = new();
    }
}
