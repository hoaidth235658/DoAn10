using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Helpers
{
    public static class themeManagerHelper
    {
        public static Color BackColor = Color.White;
        public static Color ForeColor = Color.Black;

        // Theme mặc định
        public static Color DefaultBackColor = SystemColors.Control;
        public static Color DefaultForeColor = Color.Black;

        public static Font DefaultFont = new Font ("Segoe UI", 9);

        public static void ApplyThemePanelOnly(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl.Tag?.ToString() == "theme")
                {
                    ctrl.BackColor = BackColor;
                    ctrl.ForeColor = ForeColor;
                }
               

                if (ctrl is KryptonLabel kl)
                {
                    kl.StateCommon.ShortText.Color1 = ForeColor;
                    kl.StateCommon.ShortText.Color2 = ForeColor;
                }
                if (ctrl is Label lb)
                {
                    if(BackColor == Color.FromArgb(45, 45, 48))
                    {
                        lb.ForeColor = ForeColor;
                    }
                    if(BackColor != Color.FromArgb(45, 45, 48) && lb.Tag == "XinChao")
                    {
                        lb.ForeColor = Color.FromArgb(39, 39, 128);
                    }

                }

                if (ctrl is KryptonRadioButton kr)
                {
                    kr.StateCommon.ShortText.Color1 = ForeColor;
                    kr.StateCommon.ShortText.Color2 = ForeColor;
                }

                if (ctrl is KryptonButton kb)
                {
                    kb.StateCommon.Content.ShortText.Color1 = ForeColor;
                    kb.StateCommon.Content.ShortText.Color2 = ForeColor;

                    kb.StateCommon.Back.Color1 = BackColor;
                    kb.StateCommon.Back.Color2 = BackColor;
                }

                if (ctrl is KryptonTextBox tb)
                {
                    tb.StateCommon.Content.Color1 = ForeColor;
                    tb.StateCommon.Back.Color1 = BackColor;

                    tb.StateDisabled.Back.Color1 = Color.LightGray;
                    tb.StateDisabled.Content.Color1 = Color.Gray;  
                }
                if (ctrl is KryptonCheckBox ck)
                {
                    ck.StateCommon.ShortText.Color1 = ForeColor;
                }

                if (ctrl is KryptonComboBox kc)
                {
                    kc.StateCommon.ComboBox.Content.Color1 = ForeColor;
                    kc.StateCommon.ComboBox.Back.Color1 = BackColor;

                    // màu khi disable
                    kc.StateDisabled.ComboBox.Content.Color1 = Color.LightGray; // nền khi disable
                    kc.StateDisabled.ComboBox.Content.Color1 = Color.Gray;   // chữ khi disable
                }

                if (ctrl is KryptonDataGridView kdv)
                {
                    kdv.RowHeadersVisible = false;

                    kdv.StateCommon.Background.Color1 = BackColor;
                    kdv.StateCommon.Background.Color2 = BackColor;

                    kdv.StateCommon.DataCell.Back.Color1 = BackColor;
                    kdv.StateCommon.DataCell.Back.Color2 = BackColor;

                    kdv.StateCommon.DataCell.Content.Color1 = ForeColor;
                    kdv.StateCommon.DataCell.Content.Color2 = ForeColor;

                    if (BackColor == Color.FromArgb(45, 45, 48)) // Dark mode
                    {
                        kdv.StateCommon.HeaderColumn.Back.Color1 = Color.FromArgb(60, 60, 65); // xám đậm
                        kdv.StateCommon.HeaderColumn.Back.Color2 = Color.FromArgb(60, 60, 65);

                        kdv.StateCommon.HeaderColumn.Content.Color1 = Color.White;
                        kdv.StateCommon.HeaderColumn.Content.Color2 = Color.White;
                    }

                    if (BackColor == Color.FromArgb(45, 45, 48))// Dark mode
                    {
                        kdv.StateSelected.DataCell.Back.Color1 = Color.FromArgb(70, 70, 90); // xám xanh đậm
                        kdv.StateSelected.DataCell.Back.Color2 = Color.FromArgb(70, 70, 90);

                        kdv.StateSelected.DataCell.Content.Color1 = Color.White;
                        kdv.StateSelected.DataCell.Content.Color2 = Color.White;
                    }
                    else 
                    {
                        kdv.StateSelected.DataCell.Back.Color1 = Color.FromArgb(200, 230, 255); // xanh nhạt
                        kdv.StateSelected.DataCell.Back.Color2 = Color.FromArgb(200, 230, 255);

                        kdv.StateSelected.DataCell.Content.Color1 = Color.Black;
                        kdv.StateSelected.DataCell.Content.Color2 = Color.Black;
                    }
                }

                ApplyThemePanelOnly(ctrl);
            }
        }
    }
}
