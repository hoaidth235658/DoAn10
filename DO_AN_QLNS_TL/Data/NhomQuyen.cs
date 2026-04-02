using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public class NhomQuyen
    {
        public int ID { get; set; }
        public string TenNhomQuyen { get; set; }
        public string? MoTa { get; set; }
        public virtual ObservableCollectionListSource<PhanQuyen> PhanQuyen { get; } = new();
        public virtual ObservableCollectionListSource<TaiKhoan> TaiKhoan { get; } = new();
    }
}
