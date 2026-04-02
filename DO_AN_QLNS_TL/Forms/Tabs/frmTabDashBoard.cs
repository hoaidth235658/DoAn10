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
    public partial class frmTabDashBoard : baseForm
    {
        private frmChinh _frmChinh;
        public frmTabDashBoard(frmChinh frm)
        {
            InitializeComponent();
            _frmChinh = frm;
        }

        private void frmTabDashBoard_Load(object sender, EventArgs e)
        {
            lblChaoMung.Left = (pnChaoMung.Width - lblChaoMung.Width) / 2;
        }
    }
}
