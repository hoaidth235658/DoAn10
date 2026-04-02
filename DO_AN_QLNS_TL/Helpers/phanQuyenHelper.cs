using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Migrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Helpers
{
    public static class phanQuyenHelper
    {
        // Hàm áp dụng toàn quyền
        public static void ApDungQuyen(Form form, QLNS_TLContext context, string maChucNang)
        {
            var chucNang = context.ChucNang
                .FirstOrDefault(c => c.MaChucNang == maChucNang);

            if (chucNang == null)
                return;

            var quyen = context.PhanQuyen
                .FirstOrDefault(p =>
                    p.NhomQuyenID == NguoiDungHienTai.NhomQuyenID &&
                    p.ChucNangID == chucNang.ID);

            if (quyen == null)
                return;

            if (!quyen.Xem)
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                form.Close();
                return;
            }

            foreach (Control ctrl in form.Controls)
            {
                KiemTraControl(ctrl, quyen);

                if (ctrl is ToolStrip tool)
                {
                    foreach (ToolStripItem item in tool.Items)
                    {
                        KiemTraToolStripItem(item, quyen);
                    }
                }
            }
        }
        // Hàm kiểm tra các control cần phân quyền
        private static void KiemTraControl(Control ctrl, PhanQuyen quyen)
        {
            if (ctrl.Tag != null)
            {
                string tag = ctrl.Tag.ToString().Trim().ToLower();

                switch (tag)
                {
                    case "them":
                        ctrl.Visible = quyen.Them;
                        break;

                    case "sua":
                        ctrl.Visible = quyen.Sua;
                        break;

                    case "xoa":
                        ctrl.Visible = quyen.Xoa;
                        break;

                    case "khac":
                        ctrl.Visible = quyen.Khac;
                        break;
                }
            }

            foreach (Control child in ctrl.Controls)
            {
                KiemTraControl(child, quyen);
            }
        }
        // Hàm kiểm tra một quyền
        public static bool CoQuyen(QLNS_TLContext context, string maChucNang, string hanhDong = null)
        {
            int nhomQuyenID = NguoiDungHienTai.NhomQuyenID;

            var pq = context.PhanQuyen
                .FirstOrDefault(x => x.NhomQuyenID == nhomQuyenID &&
                                     x.ChucNang.MaChucNang == maChucNang);

            if (pq == null) return false;

            // Nếu không truyền hành động thi dùng cho scope (cột Khac)
            if (string.IsNullOrEmpty(hanhDong))
                return pq.Khac; 

            switch (hanhDong.ToUpper())
            {
                case "XEM": return pq.Xem;
                case "THEM": return pq.Them;
                case "SUA": return pq.Sua;
                case "XOA": return pq.Xoa;
                case "KHAC": return pq.Khac;
                default: return false;
            }
        }
        // Vì các button ở trên ToolStrip nên cần tạo hàm kiểm tra control này
        private static void KiemTraToolStripItem(ToolStripItem item, PhanQuyen quyen)
        {
            if (item.Tag != null)
            {
                string tag = item.Tag.ToString().Trim().ToLower();

                switch (tag)
                {
                    case "them":
                        item.Visible = quyen.Them;
                        break;

                    case "sua":
                        item.Visible = quyen.Sua;
                        break;

                    case "xoa":
                        item.Visible = quyen.Xoa;
                        break;

                    case "khac":
                        item.Visible = quyen.Khac;
                        break;
                }
            }
        }
        // Hỗ trợ cho xem phạm vi
        public static Scope GetScope(QLNS_TLContext context, string maChucNang)
        {
            int nhomQuyenID = NguoiDungHienTai.NhomQuyenID;

            var ds = context.PhanQuyen
                .Where(x => x.NhomQuyenID == nhomQuyenID &&
                            x.ChucNang.MaChucNang.StartsWith(maChucNang + "_SCOPE_") &&
                            x.Khac)
                .Select(x => x.ChucNang.MaChucNang)
                .ToList();

            if (ds.Contains(maChucNang + "_SCOPE_TATCA"))
                return Scope.TATCA;

            if (ds.Contains(maChucNang + "_SCOPE_PHONGBAN"))
                return Scope.PHONGBAN;

            if (ds.Contains(maChucNang + "_SCOPE_CANHAN"))
                return Scope.CANHAN;

            return Scope.NONE;
        }
    }
    
}
