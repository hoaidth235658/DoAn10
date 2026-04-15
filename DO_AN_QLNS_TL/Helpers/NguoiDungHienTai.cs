using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Helpers
{
    // Lớp này hỗ trợ lưu thông tin của người dùng khi đăng nhập vào hệ thống
    public class NguoiDungHienTai
    {
        public static int TaiKhoanID { get; set; }
        public static int? NhanVienID { get; set; }
        public static int? PhongBanID { get; set; }
        public static int NhomQuyenID { get; set; }
        public static string TenDangNhap { get; set; }
        public static ThemeType ThemeType { get; set; }
        public static string? HoTenNhanVien { get; set; }

        public static void Reset()
        {
            TaiKhoanID = 0;
            NhanVienID = null;
            NhomQuyenID = 0;
            TenDangNhap = "";
            HoTenNhanVien = null;
        }
    }
}
