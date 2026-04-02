using DO_AN_QLNS_TL.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DO_AN_QLNS_TL.Helpers;

namespace DO_AN_QLNS_TL.Forms.Tabs
{
    public partial class frmTabCaiDat : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        private frmChinh _frmChinh;
        public frmTabCaiDat(frmChinh frm)
        {
            InitializeComponent();
            _frmChinh = frm;
        }
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.D1 && phanQuyenHelper.CoQuyen(context, "CAIDAT", "Xem"))
            {
                picCaiDatFontThem_Click(null, null);
            }

            e.SuppressKeyPress = true;
        }

        private void frmTabCaiDat_Load(object sender, EventArgs e)
        {
            // Phân quyền danh mục
            if (!phanQuyenHelper.CoQuyen(context, "CAIDAT", "Xem"))
            {
                pnCaiDatFontThem.Visible = false;
            }

            // Bật màu cho lbl
            if (pnCaiDatFontThem.Visible)
            {
                lblCaiDatFontThem.BackColor = Color.FromArgb(239, 107, 72);
                lblCaiDatFontThem.ForeColor = Color.White;
            }
        }

        private void picCaiDatFontThem_Click(object sender, EventArgs e)
        {
            _frmChinh.OpenChildForm(new frmCaiDat());
            lblCaiDatFontThem.BackColor = Color.FromArgb(239, 107, 72);
            lblCaiDatFontThem.ForeColor = Color.White;
        }
    }
}
