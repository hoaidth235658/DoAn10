using DO_AN_QLNS_TL.Data;
using DocumentFormat.OpenXml.InkML;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Helpers
{
    public static class canExecuteHelper
    {
        public static bool CanExecuteCoQuyen(ToolStripButton ctrl,QLNS_TLContext context, string maChucNang, string action)
        {
            // check quyền
            if (!phanQuyenHelper.CoQuyen(context, maChucNang, action))
                return false;

            // check UI
            if (!ctrl.Enabled || !ctrl.Visible)
                return false;

            return true;
        }
        public static bool CanExecuteKhongQuyen(ToolStripButton ctrl)
        {
            // check UI
            if (!ctrl.Enabled || !ctrl.Visible)
                return false;

            return true;
        }
        public static bool CanExecuteKhongQuyen(Button ctrl)
        {
            // check UI
            if (!ctrl.Enabled || !ctrl.Visible)
                return false;

            return true;
        }
        public static bool CanExecuteKhongQuyen(PictureBox ctrl)
        {
            // check UI
            if (!ctrl.Enabled || !ctrl.Visible)
                return false;

            return true;
        }
    }
}
