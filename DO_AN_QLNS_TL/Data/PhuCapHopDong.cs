using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public class PhuCapHopDong
    {
        public int ID { get; set; }
        public string TenPhuCap { get; set; }
        public string? MoTa { get; set; }
        public virtual ObservableCollectionListSource<ChiTietPhuCapHopDong> ChiTietPhuCapHopDong { get; } = new();
    }
}
