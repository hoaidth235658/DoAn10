namespace DO_AN_QLNS_TL.Forms
{
    partial class frmXacNhanMatKhau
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmXacNhanMatKhau));
            groupBox1 = new GroupBox();
            txtMatKhau = new Krypton.Toolkit.KryptonTextBox();
            kryptonLabel6 = new Krypton.Toolkit.KryptonLabel();
            picKhongXemMatKhau = new Krypton.Toolkit.KryptonPictureBox();
            picDuocXemMatKhau = new Krypton.Toolkit.KryptonPictureBox();
            lblThongBao = new Krypton.Toolkit.KryptonLabel();
            errMatKhau = new ErrorProvider(components);
            picHuy = new PictureBox();
            picXacNhan = new PictureBox();
            kryptonLabel7 = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel4 = new Krypton.Toolkit.KryptonLabel();
            picThoat = new PictureBox();
            kryptonLabel11 = new Krypton.Toolkit.KryptonLabel();
            panel1 = new Panel();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picKhongXemMatKhau).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picDuocXemMatKhau).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errMatKhau).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHuy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picXacNhan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picThoat).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtMatKhau);
            groupBox1.Controls.Add(kryptonLabel6);
            groupBox1.Controls.Add(picKhongXemMatKhau);
            groupBox1.Controls.Add(picDuocXemMatKhau);
            groupBox1.Location = new Point(12, 58);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(395, 94);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Tag = "theme";
            groupBox1.Text = "Nhập mật khẩu hệ thống";
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(122, 43);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PasswordChar = '●';
            txtMatKhau.Size = new Size(203, 27);
            txtMatKhau.TabIndex = 13;
            // 
            // kryptonLabel6
            // 
            kryptonLabel6.Location = new Point(13, 41);
            kryptonLabel6.Name = "kryptonLabel6";
            kryptonLabel6.Size = new Size(136, 31);
            kryptonLabel6.TabIndex = 14;
            kryptonLabel6.Values.Text = "Mật khẩu (*):";
            // 
            // picKhongXemMatKhau
            // 
            picKhongXemMatKhau.Image = Properties.Resources.được_xem;
            picKhongXemMatKhau.Location = new Point(356, 43);
            picKhongXemMatKhau.Name = "picKhongXemMatKhau";
            picKhongXemMatKhau.Size = new Size(29, 24);
            picKhongXemMatKhau.SizeMode = PictureBoxSizeMode.Zoom;
            picKhongXemMatKhau.TabIndex = 28;
            picKhongXemMatKhau.TabStop = false;
            picKhongXemMatKhau.Click += picKhongXemMatKhau_Click;
            picKhongXemMatKhau.MouseEnter += picKhongXemMatKhau_MouseEnter;
            // 
            // picDuocXemMatKhau
            // 
            picDuocXemMatKhau.Image = Properties.Resources.không_được_xem;
            picDuocXemMatKhau.Location = new Point(356, 43);
            picDuocXemMatKhau.Name = "picDuocXemMatKhau";
            picDuocXemMatKhau.Size = new Size(29, 24);
            picDuocXemMatKhau.SizeMode = PictureBoxSizeMode.Zoom;
            picDuocXemMatKhau.TabIndex = 29;
            picDuocXemMatKhau.TabStop = false;
            picDuocXemMatKhau.Click += picDuocXemMatKhau_Click;
            picDuocXemMatKhau.MouseEnter += picDuocXemMatKhau_MouseEnter;
            // 
            // lblThongBao
            // 
            lblThongBao.Location = new Point(35, 12);
            lblThongBao.Name = "lblThongBao";
            lblThongBao.Size = new Size(349, 32);
            lblThongBao.StateCommon.ShortText.Color1 = Color.FromArgb(239, 107, 72);
            lblThongBao.StateCommon.ShortText.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThongBao.TabIndex = 14;
            lblThongBao.Values.Text = "Nhập mật khẩu hệ thống để tiếp tục";
            // 
            // errMatKhau
            // 
            errMatKhau.ContainerControl = this;
            // 
            // picHuy
            // 
            picHuy.Image = Properties.Resources.icon_hủy;
            picHuy.Location = new Point(182, 170);
            picHuy.Name = "picHuy";
            picHuy.Size = new Size(25, 25);
            picHuy.SizeMode = PictureBoxSizeMode.Zoom;
            picHuy.TabIndex = 21;
            picHuy.TabStop = false;
            picHuy.Click += picHuy_Click;
            picHuy.MouseEnter += picHuy_MouseEnter;
            picHuy.MouseLeave += picHuy_MouseLeave;
            // 
            // picXacNhan
            // 
            picXacNhan.Image = Properties.Resources.duye;
            picXacNhan.Location = new Point(71, 170);
            picXacNhan.Name = "picXacNhan";
            picXacNhan.Size = new Size(25, 25);
            picXacNhan.SizeMode = PictureBoxSizeMode.Zoom;
            picXacNhan.TabIndex = 22;
            picXacNhan.TabStop = false;
            picXacNhan.Click += picXacNhan_Click;
            picXacNhan.MouseEnter += picXacNhan_MouseEnter;
            picXacNhan.MouseLeave += picXacNhan_MouseLeave;
            // 
            // kryptonLabel7
            // 
            kryptonLabel7.Location = new Point(208, 167);
            kryptonLabel7.Name = "kryptonLabel7";
            kryptonLabel7.Size = new Size(39, 31);
            kryptonLabel7.TabIndex = 19;
            kryptonLabel7.Values.Text = "Hủy";
            // 
            // kryptonLabel4
            // 
            kryptonLabel4.Location = new Point(96, 167);
            kryptonLabel4.Name = "kryptonLabel4";
            kryptonLabel4.Size = new Size(74, 31);
            kryptonLabel4.TabIndex = 20;
            kryptonLabel4.Values.Text = "Xác nhận";
            // 
            // picThoat
            // 
            picThoat.Image = Properties.Resources.icon_thoát;
            picThoat.Location = new Point(260, 170);
            picThoat.Name = "picThoat";
            picThoat.Size = new Size(25, 25);
            picThoat.SizeMode = PictureBoxSizeMode.Zoom;
            picThoat.TabIndex = 20;
            picThoat.TabStop = false;
            picThoat.Click += picThoat_Click;
            picThoat.MouseEnter += picThoat_MouseEnter;
            picThoat.MouseLeave += picThoat_MouseLeave;
            // 
            // kryptonLabel11
            // 
            kryptonLabel11.Location = new Point(289, 167);
            kryptonLabel11.Name = "kryptonLabel11";
            kryptonLabel11.Size = new Size(50, 31);
            kryptonLabel11.TabIndex = 19;
            kryptonLabel11.Values.Text = "Thoát";
            // 
            // panel1
            // 
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(425, 217);
            panel1.TabIndex = 23;
            panel1.Tag = "theme";
            // 
            // frmXacNhanMatKhau
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(425, 217);
            Controls.Add(picThoat);
            Controls.Add(kryptonLabel11);
            Controls.Add(picHuy);
            Controls.Add(picXacNhan);
            Controls.Add(kryptonLabel7);
            Controls.Add(kryptonLabel4);
            Controls.Add(groupBox1);
            Controls.Add(lblThongBao);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmXacNhanMatKhau";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Xác nhận mật khẩu";
            Load += frmXacNhanMatKhau_Load;
            KeyDown += frmXacNhanMatKhau_KeyDown;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picKhongXemMatKhau).EndInit();
            ((System.ComponentModel.ISupportInitialize)picDuocXemMatKhau).EndInit();
            ((System.ComponentModel.ISupportInitialize)errMatKhau).EndInit();
            ((System.ComponentModel.ISupportInitialize)picHuy).EndInit();
            ((System.ComponentModel.ISupportInitialize)picXacNhan).EndInit();
            ((System.ComponentModel.ISupportInitialize)picThoat).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Krypton.Toolkit.KryptonLabel kryptonLabel6;
        private Krypton.Toolkit.KryptonTextBox txtMatKhau;
        private Krypton.Toolkit.KryptonLabel lblThongBao;
        private ErrorProvider errMatKhau;
        private PictureBox picHuy;
        private PictureBox picXacNhan;
        private Krypton.Toolkit.KryptonLabel kryptonLabel7;
        private Krypton.Toolkit.KryptonLabel kryptonLabel4;
        private PictureBox picThoat;
        private Krypton.Toolkit.KryptonLabel kryptonLabel11;
        private Krypton.Toolkit.KryptonPictureBox picKhongXemMatKhau;
        private Krypton.Toolkit.KryptonPictureBox picDuocXemMatKhau;
        private Panel panel1;
    }
}