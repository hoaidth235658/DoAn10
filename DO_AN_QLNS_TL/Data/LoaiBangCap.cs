using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public class LoaiBangCap
    {
        public int ID { get; set; }
        public string TenLoaiBangCap { get; set; } 
        public virtual ObservableCollection<TrinhDoHocVan> TrinhDoHocVan { get;} = new();
    }
}
