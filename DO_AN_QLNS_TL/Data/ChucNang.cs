using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public class ChucNang
    {
        public int ID { get; set; }
        public string TenChucNang { get; set; }
        public string MaChucNang { get; set; }
        public virtual ObservableCollectionListSource<PhanQuyen> PhanQuyen { get; } = new();
     }
}
