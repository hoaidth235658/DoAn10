using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public class ChuyenNganh
    {
        public int ID { get; set; }
        public string TenChuyenNganh { get; set; }
        public virtual ObservableCollectionListSource<TrinhDoHocVan> TrinhDoHocVans { get; } = new();
    }
}
