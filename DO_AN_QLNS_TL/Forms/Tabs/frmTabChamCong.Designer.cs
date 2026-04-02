namespace DO_AN_QLNS_TL.Forms.Tabs
{
    partial class frmTabChamCong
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
            picBangCong = new PictureBox();
            lblBangCong = new Label();
            lblCaLam = new Label();
            picCaLam = new PictureBox();
            picChamCongHienTai = new PictureBox();
            lblChamCong = new Label();
            pnCaLam = new Panel();
            pnChamCong = new Panel();
            pnBangCong = new Panel();
            pnCheckInOut = new Panel();
            lblCheckInOut = new Label();
            picCheckInOut = new PictureBox();
            panel2 = new Panel();
            ((System.ComponentModel.ISupportInitialize)picBangCong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picCaLam).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picChamCongHienTai).BeginInit();
            pnCaLam.SuspendLayout();
            pnChamCong.SuspendLayout();
            pnBangCong.SuspendLayout();
            pnCheckInOut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCheckInOut).BeginInit();
            SuspendLayout();
            // 
            // picBangCong
            // 
            picBangCong.BackColor = Color.Transparent;
            picBangCong.Image = Properties.Resources.bảng_coogn_1;
            picBangCong.Location = new Point(6, 8);
            picBangCong.Name = "picBangCong";
            picBangCong.Size = new Size(105, 58);
            picBangCong.SizeMode = PictureBoxSizeMode.Zoom;
            picBangCong.TabIndex = 3;
            picBangCong.TabStop = false;
            picBangCong.Click += picBangCong_Click;
            picBangCong.MouseEnter += picBangCong_MouseEnter;
            picBangCong.MouseLeave += picBangCong_MouseLeave;
            // 
            // lblBangCong
            // 
            lblBangCong.AutoSize = true;
            lblBangCong.BackColor = Color.Transparent;
            lblBangCong.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBangCong.ForeColor = Color.Navy;
            lblBangCong.Location = new Point(9, 71);
            lblBangCong.Name = "lblBangCong";
            lblBangCong.Size = new Size(98, 23);
            lblBangCong.TabIndex = 3;
            lblBangCong.Text = "Bảng Công";
            lblBangCong.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCaLam
            // 
            lblCaLam.AutoSize = true;
            lblCaLam.BackColor = Color.Transparent;
            lblCaLam.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCaLam.ForeColor = Color.Navy;
            lblCaLam.Location = new Point(24, 71);
            lblCaLam.Name = "lblCaLam";
            lblCaLam.Size = new Size(69, 23);
            lblCaLam.TabIndex = 4;
            lblCaLam.Text = "Ca Làm";
            lblCaLam.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picCaLam
            // 
            picCaLam.BackColor = Color.Transparent;
            picCaLam.Image = Properties.Resources.ca_làm_1;
            picCaLam.Location = new Point(6, 8);
            picCaLam.Name = "picCaLam";
            picCaLam.Size = new Size(105, 58);
            picCaLam.SizeMode = PictureBoxSizeMode.Zoom;
            picCaLam.TabIndex = 5;
            picCaLam.TabStop = false;
            picCaLam.Click += picCaLam_Click;
            picCaLam.MouseEnter += picCaLam_MouseEnter;
            picCaLam.MouseLeave += picCaLam_MouseLeave;
            // 
            // picChamCongHienTai
            // 
            picChamCongHienTai.BackColor = Color.Transparent;
            picChamCongHienTai.Image = Properties.Resources.chấm_công_1;
            picChamCongHienTai.Location = new Point(8, 8);
            picChamCongHienTai.Name = "picChamCongHienTai";
            picChamCongHienTai.Size = new Size(105, 58);
            picChamCongHienTai.SizeMode = PictureBoxSizeMode.Zoom;
            picChamCongHienTai.TabIndex = 3;
            picChamCongHienTai.TabStop = false;
            picChamCongHienTai.Click += picChamCongHienTai_Click;
            picChamCongHienTai.MouseEnter += picChamCongHienTai_MouseEnter;
            picChamCongHienTai.MouseLeave += picChamCongHienTai_MouseLeave;
            // 
            // lblChamCong
            // 
            lblChamCong.AutoSize = true;
            lblChamCong.BackColor = Color.Transparent;
            lblChamCong.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChamCong.ForeColor = Color.Navy;
            lblChamCong.Location = new Point(9, 71);
            lblChamCong.Name = "lblChamCong";
            lblChamCong.Size = new Size(103, 23);
            lblChamCong.TabIndex = 3;
            lblChamCong.Text = "Chấm Công";
            lblChamCong.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnCaLam
            // 
            pnCaLam.Controls.Add(lblCaLam);
            pnCaLam.Controls.Add(picCaLam);
            pnCaLam.Dock = DockStyle.Left;
            pnCaLam.Location = new Point(236, 0);
            pnCaLam.Name = "pnCaLam";
            pnCaLam.Size = new Size(118, 100);
            pnCaLam.TabIndex = 9;
            pnCaLam.Tag = "theme";
            // 
            // pnChamCong
            // 
            pnChamCong.Controls.Add(picChamCongHienTai);
            pnChamCong.Controls.Add(lblChamCong);
            pnChamCong.Dock = DockStyle.Left;
            pnChamCong.Location = new Point(114, 0);
            pnChamCong.Name = "pnChamCong";
            pnChamCong.Size = new Size(122, 100);
            pnChamCong.TabIndex = 8;
            pnChamCong.Tag = "theme";
            // 
            // pnBangCong
            // 
            pnBangCong.Controls.Add(picBangCong);
            pnBangCong.Controls.Add(lblBangCong);
            pnBangCong.Dock = DockStyle.Left;
            pnBangCong.Location = new Point(0, 0);
            pnBangCong.Name = "pnBangCong";
            pnBangCong.Size = new Size(114, 100);
            pnBangCong.TabIndex = 7;
            pnBangCong.Tag = "theme";
            // 
            // pnCheckInOut
            // 
            pnCheckInOut.Controls.Add(lblCheckInOut);
            pnCheckInOut.Controls.Add(picCheckInOut);
            pnCheckInOut.Dock = DockStyle.Left;
            pnCheckInOut.Location = new Point(354, 0);
            pnCheckInOut.Name = "pnCheckInOut";
            pnCheckInOut.Size = new Size(165, 100);
            pnCheckInOut.TabIndex = 10;
            pnCheckInOut.Tag = "theme";
            // 
            // lblCheckInOut
            // 
            lblCheckInOut.AutoSize = true;
            lblCheckInOut.BackColor = Color.Transparent;
            lblCheckInOut.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCheckInOut.ForeColor = Color.Navy;
            lblCheckInOut.Location = new Point(3, 71);
            lblCheckInOut.Name = "lblCheckInOut";
            lblCheckInOut.Size = new Size(159, 23);
            lblCheckInOut.TabIndex = 4;
            lblCheckInOut.Text = "CheckIn/CheckOut";
            lblCheckInOut.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picCheckInOut
            // 
            picCheckInOut.BackColor = Color.Transparent;
            picCheckInOut.Image = Properties.Resources.checkincheckout;
            picCheckInOut.Location = new Point(30, 8);
            picCheckInOut.Name = "picCheckInOut";
            picCheckInOut.Size = new Size(105, 58);
            picCheckInOut.SizeMode = PictureBoxSizeMode.Zoom;
            picCheckInOut.TabIndex = 5;
            picCheckInOut.TabStop = false;
            picCheckInOut.Click += picCheckInOut_Click;
            picCheckInOut.MouseEnter += picCheckInOut_MouseEnter;
            picCheckInOut.MouseLeave += picCheckInOut_MouseLeave;
            // 
            // panel2
            // 
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1600, 100);
            panel2.TabIndex = 11;
            panel2.Tag = "theme";
            // 
            // frmTabChamCong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1600, 100);
            Controls.Add(pnCheckInOut);
            Controls.Add(pnCaLam);
            Controls.Add(pnChamCong);
            Controls.Add(pnBangCong);
            Controls.Add(panel2);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.Black;
            Name = "frmTabChamCong";
            Text = "frmTabChamCong";
            Load += frmTabChamCong_Load;
            ((System.ComponentModel.ISupportInitialize)picBangCong).EndInit();
            ((System.ComponentModel.ISupportInitialize)picCaLam).EndInit();
            ((System.ComponentModel.ISupportInitialize)picChamCongHienTai).EndInit();
            pnCaLam.ResumeLayout(false);
            pnCaLam.PerformLayout();
            pnChamCong.ResumeLayout(false);
            pnChamCong.PerformLayout();
            pnBangCong.ResumeLayout(false);
            pnBangCong.PerformLayout();
            pnCheckInOut.ResumeLayout(false);
            pnCheckInOut.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCheckInOut).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox picBangCong;
        private Label lblBangCong;
        private Label lblCaLam;
        private PictureBox picCaLam;
        private PictureBox picChamCongHienTai;
        private Label lblChamCong;
        private Panel pnCaLam;
        private Panel pnChamCong;
        private Panel pnBangCong;
        private Panel pnCheckInOut;
        private Label lblCheckInOut;
        private PictureBox picCheckInOut;
        private Panel panel2;
    }
}