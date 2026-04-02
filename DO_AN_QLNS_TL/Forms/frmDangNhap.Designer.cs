namespace DO_AN_QLNS_TL.Forms
{
    partial class frmDangNhap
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDangNhap));
            txtTenDangNhap = new TextBox();
            txtMatKhau = new TextBox();
            picNen = new Krypton.Toolkit.KryptonPictureBox();
            btnThoat = new Button();
            btnDangNhap = new Button();
            picDuocXem = new Krypton.Toolkit.KryptonPictureBox();
            picKhongDuocXem = new Krypton.Toolkit.KryptonPictureBox();
            lblQuenMatKhau = new Label();
            errTenDangNhap = new ErrorProvider(components);
            errMatKhau = new ErrorProvider(components);
            pnBody = new Panel();
            ((System.ComponentModel.ISupportInitialize)picNen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picDuocXem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picKhongDuocXem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errTenDangNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errMatKhau).BeginInit();
            pnBody.SuspendLayout();
            SuspendLayout();
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.BackColor = Color.White;
            txtTenDangNhap.Font = new Font("Segoe UI", 9F);
            txtTenDangNhap.ForeColor = Color.Black;
            txtTenDangNhap.Location = new Point(598, 340);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.PlaceholderText = "Nhập tên đăng nhập...";
            txtTenDangNhap.Size = new Size(283, 27);
            txtTenDangNhap.TabIndex = 0;
            // 
            // txtMatKhau
            // 
            txtMatKhau.BackColor = Color.White;
            txtMatKhau.Font = new Font("Segoe UI", 9F);
            txtMatKhau.Location = new Point(598, 417);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PasswordChar = '●';
            txtMatKhau.PlaceholderText = "Nhập mật khẩu...";
            txtMatKhau.Size = new Size(283, 27);
            txtMatKhau.TabIndex = 1;
            // 
            // picNen
            // 
            picNen.Image = Properties.Resources.nền_đăng_nhập;
            picNen.Location = new Point(0, 0);
            picNen.Name = "picNen";
            picNen.Size = new Size(1024, 770);
            picNen.SizeMode = PictureBoxSizeMode.Zoom;
            picNen.TabIndex = 0;
            picNen.TabStop = false;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.FromArgb(239, 107, 72);
            btnThoat.FlatAppearance.BorderSize = 0;
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnThoat.ForeColor = Color.White;
            btnThoat.Location = new Point(754, 489);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(127, 37);
            btnThoat.TabIndex = 3;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnDangNhap
            // 
            btnDangNhap.BackColor = Color.FromArgb(239, 107, 72);
            btnDangNhap.FlatAppearance.BorderSize = 0;
            btnDangNhap.FlatStyle = FlatStyle.Flat;
            btnDangNhap.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDangNhap.ForeColor = Color.White;
            btnDangNhap.Location = new Point(598, 489);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(127, 37);
            btnDangNhap.TabIndex = 2;
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.UseVisualStyleBackColor = false;
            btnDangNhap.Click += btnDangNhap_Click;
            // 
            // picDuocXem
            // 
            picDuocXem.Image = Properties.Resources.không_được_xem;
            picDuocXem.Location = new Point(852, 417);
            picDuocXem.Name = "picDuocXem";
            picDuocXem.Size = new Size(29, 24);
            picDuocXem.SizeMode = PictureBoxSizeMode.Zoom;
            picDuocXem.TabIndex = 6;
            picDuocXem.TabStop = false;
            picDuocXem.Click += picDuocXem_Click;
            picDuocXem.MouseEnter += picDuocXem_MouseEnter;
            // 
            // picKhongDuocXem
            // 
            picKhongDuocXem.Image = Properties.Resources.được_xem;
            picKhongDuocXem.Location = new Point(852, 417);
            picKhongDuocXem.Name = "picKhongDuocXem";
            picKhongDuocXem.Size = new Size(29, 24);
            picKhongDuocXem.SizeMode = PictureBoxSizeMode.Zoom;
            picKhongDuocXem.TabIndex = 7;
            picKhongDuocXem.TabStop = false;
            picKhongDuocXem.Click += picKhongDuocXem_Click;
            picKhongDuocXem.MouseEnter += picKhongDuocXem_MouseEnter;
            // 
            // lblQuenMatKhau
            // 
            lblQuenMatKhau.AutoSize = true;
            lblQuenMatKhau.ForeColor = SystemColors.ButtonHighlight;
            lblQuenMatKhau.Location = new Point(772, 449);
            lblQuenMatKhau.Name = "lblQuenMatKhau";
            lblQuenMatKhau.Size = new Size(109, 20);
            lblQuenMatKhau.TabIndex = 4;
            lblQuenMatKhau.Text = "Quên mật khẩu";
            lblQuenMatKhau.Click += lblQuenMatKhau_Click;
            lblQuenMatKhau.MouseEnter += lblQuenMatKhau_MouseEnter;
            lblQuenMatKhau.MouseLeave += lblQuenMatKhau_MouseLeave;
            // 
            // errTenDangNhap
            // 
            errTenDangNhap.ContainerControl = this;
            // 
            // errMatKhau
            // 
            errMatKhau.ContainerControl = this;
            // 
            // pnBody
            // 
            pnBody.Controls.Add(picDuocXem);
            pnBody.Controls.Add(picKhongDuocXem);
            pnBody.Controls.Add(lblQuenMatKhau);
            pnBody.Controls.Add(txtTenDangNhap);
            pnBody.Controls.Add(txtMatKhau);
            pnBody.Controls.Add(btnThoat);
            pnBody.Controls.Add(btnDangNhap);
            pnBody.Controls.Add(picNen);
            pnBody.Dock = DockStyle.Fill;
            pnBody.Location = new Point(0, 0);
            pnBody.Name = "pnBody";
            pnBody.Size = new Size(1006, 674);
            pnBody.TabIndex = 8;
            // 
            // frmDangNhap
            // 
            AcceptButton = btnDangNhap;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnThoat;
            ClientSize = new Size(1006, 674);
            Controls.Add(pnBody);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmDangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ĐĂNG NHẬP HỆ THỐNG";
            Load += frmDangNhap_Load;
            ((System.ComponentModel.ISupportInitialize)picNen).EndInit();
            ((System.ComponentModel.ISupportInitialize)picDuocXem).EndInit();
            ((System.ComponentModel.ISupportInitialize)picKhongDuocXem).EndInit();
            ((System.ComponentModel.ISupportInitialize)errTenDangNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)errMatKhau).EndInit();
            pnBody.ResumeLayout(false);
            pnBody.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private TextBox txtTenDangNhap;
        private TextBox txtMatKhau;
        private Krypton.Toolkit.KryptonPictureBox picNen;
        private Button btnThoat;
        private Button btnDangNhap;
        private Krypton.Toolkit.KryptonPictureBox picDuocXem;
        private Krypton.Toolkit.KryptonPictureBox picKhongDuocXem;
        private Label lblQuenMatKhau;
        private ErrorProvider errTenDangNhap;
        private ErrorProvider errMatKhau;
        private Panel pnBody;
    }
}