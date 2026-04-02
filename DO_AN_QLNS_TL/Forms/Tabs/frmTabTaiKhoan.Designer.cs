namespace DO_AN_QLNS_TL.Forms.Tabs
{
    partial class frmTabTaiKhoan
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
            lblNhomQuyen = new Label();
            lblTaiKhoan = new Label();
            picNhomQuyen = new PictureBox();
            picTaiKhoan = new PictureBox();
            pnTaiKhoan = new Panel();
            pnNhomQuyen = new Panel();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)picNhomQuyen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picTaiKhoan).BeginInit();
            pnTaiKhoan.SuspendLayout();
            pnNhomQuyen.SuspendLayout();
            SuspendLayout();
            // 
            // lblNhomQuyen
            // 
            lblNhomQuyen.AutoSize = true;
            lblNhomQuyen.BackColor = Color.Transparent;
            lblNhomQuyen.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNhomQuyen.ForeColor = Color.Navy;
            lblNhomQuyen.Location = new Point(11, 71);
            lblNhomQuyen.Name = "lblNhomQuyen";
            lblNhomQuyen.Size = new Size(115, 23);
            lblNhomQuyen.TabIndex = 3;
            lblNhomQuyen.Text = "Nhóm Quyền";
            lblNhomQuyen.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTaiKhoan
            // 
            lblTaiKhoan.AutoSize = true;
            lblTaiKhoan.BackColor = Color.Transparent;
            lblTaiKhoan.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTaiKhoan.ForeColor = Color.Navy;
            lblTaiKhoan.Location = new Point(20, 71);
            lblTaiKhoan.Name = "lblTaiKhoan";
            lblTaiKhoan.Size = new Size(88, 23);
            lblTaiKhoan.TabIndex = 3;
            lblTaiKhoan.Text = "Tài Khoản";
            lblTaiKhoan.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picNhomQuyen
            // 
            picNhomQuyen.BackColor = Color.Transparent;
            picNhomQuyen.Image = Properties.Resources.nhóm_quyên;
            picNhomQuyen.Location = new Point(16, 8);
            picNhomQuyen.Name = "picNhomQuyen";
            picNhomQuyen.Size = new Size(105, 58);
            picNhomQuyen.SizeMode = PictureBoxSizeMode.Zoom;
            picNhomQuyen.TabIndex = 3;
            picNhomQuyen.TabStop = false;
            picNhomQuyen.Click += picNhomQuyen_Click;
            picNhomQuyen.MouseEnter += picNhomQuyen_MouseEnter;
            picNhomQuyen.MouseLeave += picNhomQuyen_MouseLeave;
            // 
            // picTaiKhoan
            // 
            picTaiKhoan.BackColor = Color.Transparent;
            picTaiKhoan.Image = Properties.Resources.taikhoan_ico;
            picTaiKhoan.Location = new Point(12, 8);
            picTaiKhoan.Name = "picTaiKhoan";
            picTaiKhoan.Size = new Size(105, 58);
            picTaiKhoan.SizeMode = PictureBoxSizeMode.Zoom;
            picTaiKhoan.TabIndex = 3;
            picTaiKhoan.TabStop = false;
            picTaiKhoan.Click += picTaiKhoan_Click;
            picTaiKhoan.MouseEnter += picTaiKhoan_MouseEnter;
            picTaiKhoan.MouseLeave += picTaiKhoan_MouseLeave;
            // 
            // pnTaiKhoan
            // 
            pnTaiKhoan.Controls.Add(picTaiKhoan);
            pnTaiKhoan.Controls.Add(lblTaiKhoan);
            pnTaiKhoan.Dock = DockStyle.Left;
            pnTaiKhoan.Location = new Point(0, 0);
            pnTaiKhoan.Name = "pnTaiKhoan";
            pnTaiKhoan.Size = new Size(131, 100);
            pnTaiKhoan.TabIndex = 5;
            pnTaiKhoan.Tag = "theme";
            // 
            // pnNhomQuyen
            // 
            pnNhomQuyen.Controls.Add(lblNhomQuyen);
            pnNhomQuyen.Controls.Add(picNhomQuyen);
            pnNhomQuyen.Dock = DockStyle.Left;
            pnNhomQuyen.Location = new Point(131, 0);
            pnNhomQuyen.Name = "pnNhomQuyen";
            pnNhomQuyen.Size = new Size(139, 100);
            pnNhomQuyen.TabIndex = 6;
            pnNhomQuyen.Tag = "theme";
            // 
            // panel1
            // 
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1600, 100);
            panel1.TabIndex = 7;
            panel1.Tag = "theme";
            // 
            // frmTabTaiKhoan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1600, 100);
            Controls.Add(pnNhomQuyen);
            Controls.Add(pnTaiKhoan);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 9F);
            Name = "frmTabTaiKhoan";
            Text = "frmTabTaiKhoan";
            Load += frmTabTaiKhoan_Load;
            ((System.ComponentModel.ISupportInitialize)picNhomQuyen).EndInit();
            ((System.ComponentModel.ISupportInitialize)picTaiKhoan).EndInit();
            pnTaiKhoan.ResumeLayout(false);
            pnTaiKhoan.PerformLayout();
            pnNhomQuyen.ResumeLayout(false);
            pnNhomQuyen.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label lblNhomQuyen;
        private Label lblTaiKhoan;
        private PictureBox picNhomQuyen;
        private PictureBox picTaiKhoan;
        private Panel pnTaiKhoan;
        private Panel pnNhomQuyen;
        private Panel panel1;
    }
}