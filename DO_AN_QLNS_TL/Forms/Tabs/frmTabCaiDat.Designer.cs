namespace DO_AN_QLNS_TL.Forms.Tabs
{
    partial class frmTabCaiDat
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            lblCaiDatFontThem = new Label();
            picCaiDatFontThem = new PictureBox();
            pnCaiDatFontThem = new Panel();
            ((System.ComponentModel.ISupportInitialize)picCaiDatFontThem).BeginInit();
            pnCaiDatFontThem.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(206, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1394, 100);
            panel1.TabIndex = 10;
            panel1.Tag = "theme";
            // 
            // lblCaiDatFontThem
            // 
            lblCaiDatFontThem.AutoSize = true;
            lblCaiDatFontThem.BackColor = Color.Transparent;
            lblCaiDatFontThem.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCaiDatFontThem.ForeColor = Color.Navy;
            lblCaiDatFontThem.Location = new Point(7, 71);
            lblCaiDatFontThem.Name = "lblCaiDatFontThem";
            lblCaiDatFontThem.Size = new Size(193, 23);
            lblCaiDatFontThem.TabIndex = 3;
            lblCaiDatFontThem.Tag = "lbNavy";
            lblCaiDatFontThem.Text = "Cài Đặt Font Và Theme";
            lblCaiDatFontThem.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picCaiDatFontThem
            // 
            picCaiDatFontThem.BackColor = Color.Transparent;
            picCaiDatFontThem.Image = Properties.Resources.fontthem;
            picCaiDatFontThem.Location = new Point(51, 8);
            picCaiDatFontThem.Name = "picCaiDatFontThem";
            picCaiDatFontThem.Size = new Size(105, 58);
            picCaiDatFontThem.SizeMode = PictureBoxSizeMode.Zoom;
            picCaiDatFontThem.TabIndex = 3;
            picCaiDatFontThem.TabStop = false;
            picCaiDatFontThem.Click += picCaiDatFontThem_Click;
            // 
            // pnCaiDatFontThem
            // 
            pnCaiDatFontThem.Controls.Add(picCaiDatFontThem);
            pnCaiDatFontThem.Controls.Add(lblCaiDatFontThem);
            pnCaiDatFontThem.Dock = DockStyle.Left;
            pnCaiDatFontThem.Location = new Point(0, 0);
            pnCaiDatFontThem.Name = "pnCaiDatFontThem";
            pnCaiDatFontThem.Size = new Size(206, 100);
            pnCaiDatFontThem.TabIndex = 8;
            pnCaiDatFontThem.Tag = "theme";
            // 
            // frmTabCaiDat
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1600, 100);
            Controls.Add(panel1);
            Controls.Add(pnCaiDatFontThem);
            Font = new Font("Segoe UI", 9F);
            Name = "frmTabCaiDat";
            Text = "frmTabCaiDat";
            Load += frmTabCaiDat_Load;
            ((System.ComponentModel.ISupportInitialize)picCaiDatFontThem).EndInit();
            pnCaiDatFontThem.ResumeLayout(false);
            pnCaiDatFontThem.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblCaiDatFontThem;
        private PictureBox picCaiDatFontThem;
        private Panel pnCaiDatFontThem;
    }
}