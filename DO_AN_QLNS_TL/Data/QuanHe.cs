using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public class QuanHe
    {
        public int ID { get; set; }
        public string TenQuanHe { get; set; }
        public virtual ObservableCollectionListSource<QuanHeGiaDinh> QuanHeGiaDinh { get; } = new();
    }
}
