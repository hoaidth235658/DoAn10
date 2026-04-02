namespace DO_AN_QLNS_TL.Forms.Tabs
{
    partial class frmTabHeThong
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
            lblMatKhauHeThong = new Label();
            picMatKhauHeThong = new PictureBox();
            lblPhanQuyen = new Label();
            picPhanQuyen = new PictureBox();
            lblChucNang = new Label();
            picChucNang = new PictureBox();
            pnMatKhauHeThong = new Panel();
            pnChucNang = new Panel();
            pnPhanQuyen = new Panel();
            panel1 = new Panel();
            pnNhatKyHeThong = new Panel();
            lblNhatKyHeThong = new Label();
            picNhatKyHeThong = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picMatKhauHeThong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPhanQuyen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picChucNang).BeginInit();
            pnMatKhauHeThong.SuspendLayout();
            pnChucNang.SuspendLayout();
            pnPhanQuyen.SuspendLayout();
            pnNhatKyHeThong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picNhatKyHeThong).BeginInit();
            SuspendLayout();
            // 
            // lblMatKhauHeThong
            // 
            lblMatKhauHeThong.AutoSize = true;
            lblMatKhauHeThong.BackColor = Color.Transparent;
            lblMatKhauHeThong.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMatKhauHeThong.ForeColor = Color.Navy;
            lblMatKhauHeThong.Location = new Point(9, 71);
            lblMatKhauHeThong.Name = "lblMatKhauHeThong";
            lblMatKhauHeThong.Size = new Size(170, 23);
            lblMatKhauHeThong.TabIndex = 3;
            lblMatKhauHeThong.Text = "Mật Khẩu Hệ Thống";
            lblMatKhauHeThong.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picMatKhauHeThong
            // 
            picMatKhauHeThong.BackColor = Color.Transparent;
            picMatKhauHeThong.Image = Properties.Resources.mật_khẩu;
            picMatKhauHeThong.Location = new Point(42, 8);
            picMatKhauHeThong.Name = "picMatKhauHeThong";
            picMatKhauHeThong.Size = new Size(105, 58);
            picMatKhauHeThong.SizeMode = PictureBoxSizeMode.Zoom;
            picMatKhauHeThong.TabIndex = 3;
            picMatKhauHeThong.TabStop = false;
            picMatKhauHeThong.Click += picMatKhauHeThong_Click;
            picMatKhauHeThong.MouseEnter += picMatKhauHeThong_MouseEnter;
            picMatKhauHeThong.MouseLeave += picMatKhauHeThong_MouseLeave;
            // 
            // lblPhanQuyen
            // 
            lblPhanQuyen.AutoSize = true;
            lblPhanQuyen.BackColor = Color.Transparent;
            lblPhanQuyen.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPhanQuyen.ForeColor = Color.Navy;
            lblPhanQuyen.Location = new Point(6, 71);
            lblPhanQuyen.Name = "lblPhanQuyen";
            lblPhanQuyen.Size = new Size(105, 23);
            lblPhanQuyen.TabIndex = 4;
            lblPhanQuyen.Text = "Phân Quyền";
            lblPhanQuyen.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picPhanQuyen
            // 
            picPhanQuyen.BackColor = Color.Transparent;
            picPhanQuyen.Image = Properties.Resources.phân_quyền;
            picPhanQuyen.Location = new Point(6, 8);
            picPhanQuyen.Name = "picPhanQuyen";
            picPhanQuyen.Size = new Size(105, 58);
            picPhanQuyen.SizeMode = PictureBoxSizeMode.Zoom;
            picPhanQuyen.TabIndex = 5;
            picPhanQuyen.TabStop = false;
            picPhanQuyen.Click += picPhanQuyen_Click;
            picPhanQuyen.MouseEnter += picPhanQuyen_MouseEnter;
            picPhanQuyen.MouseLeave += picPhanQuyen_MouseLeave;
            // 
            // lblChucNang
            // 
            lblChucNang.AutoSize = true;
            lblChucNang.BackColor = Color.Transparent;
            lblChucNang.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChucNang.ForeColor = Color.Navy;
            lblChucNang.Location = new Point(9, 71);
            lblChucNang.Name = "lblChucNang";
            lblChucNang.Size = new Size(98, 23);
            lblChucNang.TabIndex = 3;
            lblChucNang.Text = "Chức Năng";
            lblChucNang.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picChucNang
            // 
            picChucNang.BackColor = Color.Transparent;
            picChucNang.Image = Properties.Resources.mật_khẩu_hệ_thống;
            picChucNang.Location = new Point(6, 8);
            picChucNang.Name = "picChucNang";
            picChucNang.Size = new Size(105, 58);
            picChucNang.SizeMode = PictureBoxSizeMode.Zoom;
            picChucNang.TabIndex = 3;
            picChucNang.TabStop = false;
            picChucNang.Click += picChucNang_Click;
            picChucNang.MouseEnter += picChucNang_MouseEnter;
            picChucNang.MouseLeave += picChucNang_MouseLeave;
            // 
            // pnMatKhauHeThong
            // 
            pnMatKhauHeThong.Controls.Add(picMatKhauHeThong);
            pnMatKhauHeThong.Controls.Add(lblMatKhauHeThong);
            pnMatKhauHeThong.Dock = DockStyle.Left;
            pnMatKhauHeThong.Location = new Point(0, 0);
            pnMatKhauHeThong.Name = "pnMatKhauHeThong";
            pnMatKhauHeThong.Size = new Size(185, 100);
            pnMatKhauHeThong.TabIndex = 4;
            pnMatKhauHeThong.Tag = "theme";
            // 
            // pnChucNang
            // 
            pnChucNang.Controls.Add(picChucNang);
            pnChucNang.Controls.Add(lblChucNang);
            pnChucNang.Dock = DockStyle.Left;
            pnChucNang.Location = new Point(185, 0);
            pnChucNang.Name = "pnChucNang";
            pnChucNang.Size = new Size(120, 100);
            pnChucNang.TabIndex = 5;
            pnChucNang.Tag = "theme";
            // 
            // pnPhanQuyen
            // 
            pnPhanQuyen.Controls.Add(lblPhanQuyen);
            pnPhanQuyen.Controls.Add(picPhanQuyen);
            pnPhanQuyen.Dock = DockStyle.Left;
            pnPhanQuyen.Location = new Point(305, 0);
            pnPhanQuyen.Name = "pnPhanQuyen";
            pnPhanQuyen.Size = new Size(118, 100);
            pnPhanQuyen.TabIndex = 6;
            pnPhanQuyen.Tag = "theme";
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
            // pnNhatKyHeThong
            // 
            pnNhatKyHeThong.Controls.Add(lblNhatKyHeThong);
            pnNhatKyHeThong.Controls.Add(picNhatKyHeThong);
            pnNhatKyHeThong.Dock = DockStyle.Left;
            pnNhatKyHeThong.Location = new Point(423, 0);
            pnNhatKyHeThong.Name = "pnNhatKyHeThong";
            pnNhatKyHeThong.Size = new Size(166, 100);
            pnNhatKyHeThong.TabIndex = 8;
            pnNhatKyHeThong.Tag = "theme";
            // 
            // lblNhatKyHeThong
            // 
            lblNhatKyHeThong.AutoSize = true;
            lblNhatKyHeThong.BackColor = Color.Transparent;
            lblNhatKyHeThong.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNhatKyHeThong.ForeColor = Color.Navy;
            lblNhatKyHeThong.Location = new Point(6, 71);
            lblNhatKyHeThong.Name = "lblNhatKyHeThong";
            lblNhatKyHeThong.Size = new Size(156, 23);
            lblNhatKyHeThong.TabIndex = 4;
            lblNhatKyHeThong.Text = "Nhật Ký Hệ Thống";
            lblNhatKyHeThong.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picNhatKyHeThong
            // 
            picNhatKyHeThong.BackColor = Color.Transparent;
            picNhatKyHeThong.Image = Properties.Resources.NHẬT_KUS;
            picNhatKyHeThong.Location = new Point(32, 8);
            picNhatKyHeThong.Name = "picNhatKyHeThong";
            picNhatKyHeThong.Size = new Size(105, 58);
            picNhatKyHeThong.SizeMode = PictureBoxSizeMode.Zoom;
            picNhatKyHeThong.TabIndex = 5;
            picNhatKyHeThong.TabStop = false;
            picNhatKyHeThong.Click += picNhatKyHeThong_Click;
            picNhatKyHeThong.MouseEnter += picNhatKyHeThong_MouseEnter;
            picNhatKyHeThong.MouseLeave += picNhatKyHeThong_MouseLeave;
            // 
            // frmTabHeThong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1600, 100);
            Controls.Add(pnNhatKyHeThong);
            Controls.Add(pnPhanQuyen);
            Controls.Add(pnChucNang);
            Controls.Add(pnMatKhauHeThong);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 9F);
            Name = "frmTabHeThong";
            Text = "frmTabHeThong";
            Load += frmTabHeThong_Load;
            ((System.ComponentModel.ISupportInitialize)picMatKhauHeThong).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPhanQuyen).EndInit();
            ((System.ComponentModel.ISupportInitialize)picChucNang).EndInit();
            pnMatKhauHeThong.ResumeLayout(false);
            pnMatKhauHeThong.PerformLayout();
            pnChucNang.ResumeLayout(false);
            pnChucNang.PerformLayout();
            pnPhanQuyen.ResumeLayout(false);
            pnPhanQuyen.PerformLayout();
            pnNhatKyHeThong.ResumeLayout(false);
            pnNhatKyHeThong.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picNhatKyHeThong).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblMatKhauHeThong;
        private PictureBox picMatKhauHeThong;
        private Label lblChucNang;
        private PictureBox picChucNang;
        private Label lblPhanQuyen;
        private PictureBox picPhanQuyen;
        private Panel pnMatKhauHeThong;
        private Panel pnChucNang;
        private Panel pnPhanQuyen;
        private Panel panel1;
        private Panel pnNhatKyHeThong;
        private Label lblNhatKyHeThong;
        private PictureBox picNhatKyHeThong;
    }
}