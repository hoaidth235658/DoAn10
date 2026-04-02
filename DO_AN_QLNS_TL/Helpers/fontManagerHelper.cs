using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Helpers
{
    public static class fontManagerHelper
    {
        // Font mặc định
        public static Font CurrentFont = new Font("Segoe UI", 10);

        public static void ApplyFont(Control parent)
        {
            parent.Font = new Font(CurrentFont.FontFamily, parent.Font.Size, parent.Font.Style);

            foreach (Control ctrl in parent.Controls)
            {
                ApplyFont(ctrl);
            }
        }
    }
}
