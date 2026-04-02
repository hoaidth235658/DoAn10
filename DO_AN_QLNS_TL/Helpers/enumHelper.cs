using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Helpers
{
    // Trạng thái nhân viên
    public enum TrangThaiNhanVien
    {
        [Description("Chờ ký hợp đồng")]
        ChoKyHopDong = 1,

        [Description("Đang làm")]
        DangLam = 2,

        [Description("Tạm nghỉ")]
        TamNghi = 3,

        [Description("Nghỉ việc")]
        NghiViec = 4
    }

    public enum TrangThaiHopDong
    {
        [Description("Chưa ký")]
        ChuaKy = 1,

        [Description("Đã ký")]
        DaKy = 2,

        [Description("Hết hạn")]
        HetHan = 3,

        [Description("Đã hủy")]
        DaHuy = 4,
    }
    public enum TrangThaiBangCong
    {
        [Description("Chờ mở chấm công")]
        ChoMoChamCong = 1,

        [Description("Đang mở")]
        DangMo = 2,

        [Description("Đã khóa")]
        DaKhoa = 3,

        [Description("Đã tính lương")]
        DaTinhLuong = 4,

        [Description("Đã thanh toán")]
        DaThanhToan = 5,
    }
    public enum Scope
    {
        NONE,
        CANHAN,
        PHONGBAN,
        TATCA
    }
    public enum TrangThaiBangLuong
    {
        [Description("Chờ mở bảng lương")]
        ChoMoBangLuong = 1,

        [Description("Đang tính")]
        DangTinh = 2,

        [Description("Đã tính lương")]
        DaTinhLuong = 3,

        [Description("Đã thanh toán")]
        DaThanhToan = 4
    }
    public enum LoaiNghi
    {
        [Description("Nghỉ phép")]
        NghiPhep = 1,

        [Description("Nghỉ không lương")]
        NghiKhongLuong = 2,

    }
    public enum TrangThaiDuyetNghi
    {
        [Description("Chờ duyệt")]
        ChoDuyet = 1,

        [Description("Đã duyệt")]
        DaDuyet = 2,

        [Description("Từ chối")]
        TuChoi = 3,

    }
    public enum LoaiGhiLog
    {
        [Description("Thông tin")]
        ThongTin = 1,

        [Description("Cảnh báo")]
        CanhBao = 2,

    }
    public enum GioiTinh
    {
        [Description("Nam")]
        Nam = 1,

        [Description("Nữ")]
        Nữ = 2,

    }
    public enum FontType
    {
        [Description("Segoe UI")]
        SegoeUI = 1,

        [Description("Arial")]
        Arial = 2,

        [Description("Tahoma")]
        Tahoma = 3,

    }
    public enum ThemeType
    {
        [Description("Mặc định")]
        MacDinh = 1,

        [Description("Sáng")]
        Sang = 2,

        [Description("Tối")]
        Toi = 3,

    }
    public static class enumHelper
    {
        // Phương thức lấy mô tả từ Enum
        public static string GetEnumDescription(Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attr = field.GetCustomAttributes(typeof(DescriptionAttribute), false)
                            .FirstOrDefault() as DescriptionAttribute;
            return attr != null ? attr.Description : value.ToString();
        }
    }
}
