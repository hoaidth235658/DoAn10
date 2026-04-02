namespace DO_AN_QLNS_TL.Forms
{
    partial class frmCapNhatNgayCong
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCapNhatNgayCong));
            calendarNgayCong = new Krypton.Toolkit.KryptonMonthCalendar();
            groupBox1 = new GroupBox();
            radCaToi = new Krypton.Toolkit.KryptonRadioButton();
            radCaChieu = new Krypton.Toolkit.KryptonRadioButton();
            radCaSang = new Krypton.Toolkit.KryptonRadioButton();
            dtGioKetThuc = new Krypton.Toolkit.KryptonDateTimePicker();
            dtGioBatDau = new Krypton.Toolkit.KryptonDateTimePicker();
            kryptonLabel3 = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            groupBox2 = new GroupBox();
            picThoat = new PictureBox();
            kryptonLabel11 = new Krypton.Toolkit.KryptonLabel();
            picHuy = new PictureBox();
            picXacNhan = new PictureBox();
            kryptonLabel7 = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel4 = new Krypton.Toolkit.KryptonLabel();
            errGioBatDau = new ErrorProvider(components);
            errGioKetThuc = new ErrorProvider(components);
            panel1 = new Panel();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picThoat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHuy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picXacNhan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errGioBatDau).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errGioKetThuc).BeginInit();
            SuspendLayout();
            // 
            // calendarNgayCong
            // 
            calendarNgayCong.Enabled = false;
            calendarNgayCong.Location = new Point(1, 1);
            calendarNgayCong.Name = "calendarNgayCong";
            calendarNgayCong.Size = new Size(293, 218);
            calendarNgayCong.TabIndex = 0;
            calendarNgayCong.TodayFormat = "dd/MM/yy";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radCaToi);
            groupBox1.Controls.Add(radCaChieu);
            groupBox1.Controls.Add(radCaSang);
            groupBox1.Location = new Point(300, 1);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(317, 56);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Tag = "theme";
            groupBox1.Text = "Ca làm";
            // 
            // radCaToi
            // 
            radCaToi.Enabled = false;
            radCaToi.Location = new Point(237, 22);
            radCaToi.Name = "radCaToi";
            radCaToi.Size = new Size(80, 31);
            radCaToi.TabIndex = 0;
            radCaToi.Values.Text = "Ca tối";
            radCaToi.CheckedChanged += radCaToi_CheckedChanged;
            // 
            // radCaChieu
            // 
            radCaChieu.Enabled = false;
            radCaChieu.Location = new Point(126, 22);
            radCaChieu.Name = "radCaChieu";
            radCaChieu.Size = new Size(215, 31);
            radCaChieu.TabIndex = 0;
            radCaChieu.Values.Text = "Ca chiều";
            radCaChieu.CheckedChanged += radCaChieu_CheckedChanged;
            // 
            // radCaSang
            // 
            radCaSang.Enabled = false;
            radCaSang.Location = new Point(16, 22);
            radCaSang.Name = "radCaSang";
            radCaSang.Size = new Size(215, 31);
            radCaSang.TabIndex = 0;
            radCaSang.Values.Text = "Ca sáng";
            radCaSang.CheckedChanged += radCaSang_CheckedChanged;
            // 
            // dtGioKetThuc
            // 
            dtGioKetThuc.CalendarTodayDate = new DateTime(2026, 2, 8, 0, 0, 0, 0);
            dtGioKetThuc.CustomFormat = "HH:mm";
            dtGioKetThuc.Format = DateTimePickerFormat.Custom;
            dtGioKetThuc.Location = new Point(154, 69);
            dtGioKetThuc.Name = "dtGioKetThuc";
            dtGioKetThuc.ShowUpDown = true;
            dtGioKetThuc.Size = new Size(119, 25);
            dtGioKetThuc.TabIndex = 13;
            // 
            // dtGioBatDau
            // 
            dtGioBatDau.CalendarTodayDate = new DateTime(2026, 2, 8, 0, 0, 0, 0);
            dtGioBatDau.CustomFormat = "HH:mm";
            dtGioBatDau.Format = DateTimePickerFormat.Custom;
            dtGioBatDau.Location = new Point(154, 35);
            dtGioBatDau.Name = "dtGioBatDau";
            dtGioBatDau.ShowUpDown = true;
            dtGioBatDau.Size = new Size(119, 25);
            dtGioBatDau.TabIndex = 14;
            // 
            // kryptonLabel3
            // 
            kryptonLabel3.Location = new Point(12, 66);
            kryptonLabel3.Name = "kryptonLabel3";
            kryptonLabel3.Size = new Size(160, 31);
            kryptonLabel3.TabIndex = 11;
            kryptonLabel3.Values.Text = "Giờ kết thúc (*):";
            // 
            // kryptonLabel1
            // 
            kryptonLabel1.Location = new Point(12, 32);
            kryptonLabel1.Name = "kryptonLabel1";
            kryptonLabel1.Size = new Size(160, 31);
            kryptonLabel1.TabIndex = 12;
            kryptonLabel1.Values.Text = "Giờ bắt đầu (*):";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dtGioBatDau);
            groupBox2.Controls.Add(kryptonLabel1);
            groupBox2.Controls.Add(dtGioKetThuc);
            groupBox2.Controls.Add(kryptonLabel3);
            groupBox2.Location = new Point(300, 60);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(317, 108);
            groupBox2.TabIndex = 15;
            groupBox2.TabStop = false;
            groupBox2.Tag = "theme";
            groupBox2.Text = "Thời gian làm việc";
            // 
            // picThoat
            // 
            picThoat.Image = Properties.Resources.icon_thoát;
            picThoat.Location = new Point(516, 180);
            picThoat.Name = "picThoat";
            picThoat.Size = new Size(25, 25);
            picThoat.SizeMode = PictureBoxSizeMode.Zoom;
            picThoat.TabIndex = 25;
            picThoat.TabStop = false;
            picThoat.Click += picThoat_Click;
            picThoat.MouseEnter += picThoat_MouseEnter;
            picThoat.MouseLeave += picThoat_MouseLeave;
            // 
            // kryptonLabel11
            // 
            kryptonLabel11.Location = new Point(545, 177);
            kryptonLabel11.Name = "kryptonLabel11";
            kryptonLabel11.Size = new Size(50, 31);
            kryptonLabel11.TabIndex = 23;
            kryptonLabel11.Values.Text = "Thoát";
            // 
            // picHuy
            // 
            picHuy.Image = Properties.Resources.icon_hủy;
            picHuy.Location = new Point(438, 180);
            picHuy.Name = "picHuy";
            picHuy.Size = new Size(25, 25);
            picHuy.SizeMode = PictureBoxSizeMode.Zoom;
            picHuy.TabIndex = 27;
            picHuy.TabStop = false;
            picHuy.Click += picHuy_Click;
            picHuy.MouseEnter += picHuy_MouseEnter;
            picHuy.MouseLeave += picHuy_MouseLeave;
            // 
            // picXacNhan
            // 
            picXacNhan.Image = Properties.Resources.duye;
            picXacNhan.Location = new Point(327, 180);
            picXacNhan.Name = "picXacNhan";
            picXacNhan.Size = new Size(25, 25);
            picXacNhan.SizeMode = PictureBoxSizeMode.Zoom;
            picXacNhan.TabIndex = 28;
            picXacNhan.TabStop = false;
            picXacNhan.Click += picXacNhan_Click;
            picXacNhan.MouseEnter += picXacNhan_MouseEnter;
            picXacNhan.MouseLeave += picXacNhan_MouseLeave;
            // 
            // kryptonLabel7
            // 
            kryptonLabel7.Location = new Point(464, 177);
            kryptonLabel7.Name = "kryptonLabel7";
            kryptonLabel7.Size = new Size(39, 31);
            kryptonLabel7.TabIndex = 24;
            kryptonLabel7.Values.Text = "Hủy";
            // 
            // kryptonLabel4
            // 
            kryptonLabel4.Location = new Point(352, 177);
            kryptonLabel4.Name = "kryptonLabel4";
            kryptonLabel4.Size = new Size(74, 31);
            kryptonLabel4.TabIndex = 26;
            kryptonLabel4.Values.Text = "Xác nhận";
            // 
            // errGioBatDau
            // 
            errGioBatDau.ContainerControl = this;
            // 
            // errGioKetThuc
            // 
            errGioKetThuc.ContainerControl = this;
            // 
            // panel1
            // 
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(625, 217);
            panel1.TabIndex = 29;
            panel1.Tag = "theme";
            // 
            // frmCapNhatNgayCong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(625, 217);
            Controls.Add(picThoat);
            Controls.Add(kryptonLabel11);
            Controls.Add(picHuy);
            Controls.Add(picXacNhan);
            Controls.Add(kryptonLabel7);
            Controls.Add(kryptonLabel4);
            Controls.Add(groupBox1);
            Controls.Add(calendarNgayCong);
            Controls.Add(groupBox2);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            Name = "frmCapNhatNgayCong";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cập nhật ngày công";
            Load += frmCapNhatNgayCong_Load;
            KeyDown += frmCapNhatNgayCong_KeyDown;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picThoat).EndInit();
            ((System.ComponentModel.ISupportInitialize)picHuy).EndInit();
            ((System.ComponentModel.ISupportInitialize)picXacNhan).EndInit();
            ((System.ComponentModel.ISupportInitialize)errGioBatDau).EndInit();
            ((System.ComponentModel.ISupportInitialize)errGioKetThuc).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Krypton.Toolkit.KryptonMonthCalendar calendarNgayCong;
        private GroupBox groupBox1;
        private Krypton.Toolkit.KryptonRadioButton radCaToi;
        private Krypton.Toolkit.KryptonRadioButton radCaChieu;
        private Krypton.Toolkit.KryptonRadioButton radCaSang;
        private Krypton.Toolkit.KryptonDateTimePicker dtGioKetThuc;
        private Krypton.Toolkit.KryptonDateTimePicker dtGioBatDau;
        private Krypton.Toolkit.KryptonLabel kryptonLabel3;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private GroupBox groupBox2;
        private PictureBox picThoat;
        private Krypton.Toolkit.KryptonLabel kryptonLabel11;
        private PictureBox picHuy;
        private PictureBox picXacNhan;
        private Krypton.Toolkit.KryptonLabel kryptonLabel7;
        private Krypton.Toolkit.KryptonLabel kryptonLabel4;
        private ErrorProvider errGioBatDau;
        private ErrorProvider errGioKetThuc;
        private Panel panel1;
    }
}