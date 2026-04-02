using DO_AN_QLNS_TL.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Helpers
{
    public static class loggerHelper
    {
        private static QLNS_TLContext context = new QLNS_TLContext();

        public static void Log(int? taiKhoanID, LoaiGhiLog loai, string hanhDong, string moTa = "")
        {
            try
            {
                var log = new NhatKyHeThong
                {
                    TaiKhoanID = taiKhoanID,
                    HanhDong = hanhDong,
                    ThoiGian = DateTime.Now,
                    Loai = loai,
                    MoTa = moTa
                };

                context.NhatKyHeThong.Add(log);
                context.SaveChanges();
            }
            catch
            {
                // tránh lỗi hệ thống khi ghi log
            }
        }
    }
}
