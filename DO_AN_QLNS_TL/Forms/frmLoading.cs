using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmLoading : Form
    {
        public frmLoading()
        {
            InitializeComponent();
        }

        private async void frmLoading_Load(object sender, EventArgs e)
        {
            await Task.Delay(3000);

            this.Hide();

            frmChinh main = new frmChinh();
            main.ShowDialog();

            this.Close();
        }
    }
}
