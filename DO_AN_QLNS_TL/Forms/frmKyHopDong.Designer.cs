namespace DO_AN_QLNS_TL.Forms
{
    partial class frmKyHopDong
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmKyHopDong));
            groupBox4 = new GroupBox();
            cboNguoiKy = new Krypton.Toolkit.KryptonComboBox();
            dtNgayKy = new Krypton.Toolkit.KryptonDateTimePicker();
            kryptonLabel9 = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel10 = new Krypton.Toolkit.KryptonLabel();
            groupBox2 = new GroupBox();
            kryptonLabel6 = new Krypton.Toolkit.KryptonLabel();
            numLuongCoBan = new Krypton.Toolkit.KryptonNumericUpDown();
            dtNgayKetThuc = new Krypton.Toolkit.KryptonDateTimePicker();
            dtNgayBatDau = new Krypton.Toolkit.KryptonDateTimePicker();
            kryptonLabel8 = new Krypton.Toolkit.KryptonLabel();
            lbl = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            txtTrangThai = new Krypton.Toolkit.KryptonTextBox();
            txtHoVaTen = new Krypton.Toolkit.KryptonTextBox();
            txtMaNhanVien = new Krypton.Toolkit.KryptonTextBox();
            txtMaHopDong = new Krypton.Toolkit.KryptonTextBox();
            kryptonLabel3 = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel2 = new Krypton.Toolkit.KryptonLabel();
            lblTenTrinhDo = new Krypton.Toolkit.KryptonLabel();
            groupBox1 = new GroupBox();
            chkThamGiaBHXH = new Krypton.Toolkit.KryptonCheckBox();
            kryptonLabel5 = new Krypton.Toolkit.KryptonLabel();
            numLuongDongBaoHiem = new Krypton.Toolkit.KryptonNumericUpDown();
            picKy = new PictureBox();
            errNguoiKy = new ErrorProvider(components);
            errNgayKy = new ErrorProvider(components);
            picThoat = new PictureBox();
            picHuy = new PictureBox();
            kryptonLabel4 = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel7 = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel11 = new Krypton.Toolkit.KryptonLabel();
            panel1 = new Panel();
            groupBox3 = new GroupBox();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cboNguoiKy).BeginInit();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picKy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errNguoiKy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errNgayKy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picThoat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHuy).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(cboNguoiKy);
            groupBox4.Controls.Add(dtNgayKy);
            groupBox4.Controls.Add(kryptonLabel9);
            groupBox4.Controls.Add(kryptonLabel10);
            groupBox4.Location = new Point(12, 324);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(532, 79);
            groupBox4.TabIndex = 17;
            groupBox4.TabStop = false;
            groupBox4.Tag = "theme";
            groupBox4.Text = "Thông tin ký hợp đồng";
            // 
            // cboNguoiKy
            // 
            cboNguoiKy.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNguoiKy.DropDownWidth = 207;
            cboNguoiKy.Location = new Point(118, 34);
            cboNguoiKy.Name = "cboNguoiKy";
            cboNguoiKy.Size = new Size(145, 26);
            cboNguoiKy.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboNguoiKy.TabIndex = 1;
            // 
            // dtNgayKy
            // 
            dtNgayKy.CalendarTodayDate = new DateTime(2026, 2, 8, 0, 0, 0, 0);
            dtNgayKy.CustomFormat = "dd/MM/yyyy";
            dtNgayKy.Format = DateTimePickerFormat.Custom;
            dtNgayKy.Location = new Point(370, 35);
            dtNgayKy.Name = "dtNgayKy";
            dtNgayKy.ShowUpDown = true;
            dtNgayKy.Size = new Size(145, 25);
            dtNgayKy.TabIndex = 10;
            // 
            // kryptonLabel9
            // 
            kryptonLabel9.Location = new Point(17, 32);
            kryptonLabel9.Name = "kryptonLabel9";
            kryptonLabel9.Size = new Size(136, 31);
            kryptonLabel9.TabIndex = 0;
            kryptonLabel9.Values.Text = "Người ký (*):";
            // 
            // kryptonLabel10
            // 
            kryptonLabel10.Location = new Point(286, 32);
            kryptonLabel10.Name = "kryptonLabel10";
            kryptonLabel10.Size = new Size(143, 31);
            kryptonLabel10.TabIndex = 0;
            kryptonLabel10.Values.Text = "Ngày ký:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(kryptonLabel6);
            groupBox2.Controls.Add(numLuongCoBan);
            groupBox2.Controls.Add(dtNgayKetThuc);
            groupBox2.Controls.Add(dtNgayBatDau);
            groupBox2.Controls.Add(kryptonLabel8);
            groupBox2.Controls.Add(lbl);
            groupBox2.Controls.Add(kryptonLabel1);
            groupBox2.Controls.Add(txtTrangThai);
            groupBox2.Controls.Add(txtHoVaTen);
            groupBox2.Controls.Add(txtMaNhanVien);
            groupBox2.Controls.Add(txtMaHopDong);
            groupBox2.Controls.Add(kryptonLabel3);
            groupBox2.Controls.Add(kryptonLabel2);
            groupBox2.Controls.Add(lblTenTrinhDo);
            groupBox2.Location = new Point(12, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(707, 205);
            groupBox2.TabIndex = 15;
            groupBox2.TabStop = false;
            groupBox2.Tag = "theme";
            groupBox2.Text = "Thông tin hợp đồng";
            // 
            // kryptonLabel6
            // 
            kryptonLabel6.Location = new Point(17, 33);
            kryptonLabel6.Name = "kryptonLabel6";
            kryptonLabel6.Size = new Size(136, 31);
            kryptonLabel6.TabIndex = 12;
            kryptonLabel6.Values.Text = "Mã hợp đồng (*):";
            // 
            // numLuongCoBan
            // 
            numLuongCoBan.Enabled = false;
            numLuongCoBan.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numLuongCoBan.Location = new Point(187, 161);
            numLuongCoBan.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numLuongCoBan.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numLuongCoBan.Name = "numLuongCoBan";
            numLuongCoBan.Size = new Size(145, 26);
            numLuongCoBan.TabIndex = 11;
            numLuongCoBan.ThousandsSeparator = true;
            numLuongCoBan.Value = new decimal(new int[] { 0, 0, 0, 0 });
            // 
            // dtNgayKetThuc
            // 
            dtNgayKetThuc.CalendarTodayDate = new DateTime(2026, 2, 8, 0, 0, 0, 0);
            dtNgayKetThuc.CustomFormat = "dd/MM/yyyy";
            dtNgayKetThuc.Enabled = false;
            dtNgayKetThuc.Format = DateTimePickerFormat.Custom;
            dtNgayKetThuc.Location = new Point(539, 120);
            dtNgayKetThuc.Name = "dtNgayKetThuc";
            dtNgayKetThuc.ShowUpDown = true;
            dtNgayKetThuc.Size = new Size(145, 25);
            dtNgayKetThuc.TabIndex = 9;
            // 
            // dtNgayBatDau
            // 
            dtNgayBatDau.CalendarTodayDate = new DateTime(2026, 2, 8, 0, 0, 0, 0);
            dtNgayBatDau.CustomFormat = "dd/MM/yyyy";
            dtNgayBatDau.Enabled = false;
            dtNgayBatDau.Format = DateTimePickerFormat.Custom;
            dtNgayBatDau.Location = new Point(187, 120);
            dtNgayBatDau.Name = "dtNgayBatDau";
            dtNgayBatDau.ShowUpDown = true;
            dtNgayBatDau.Size = new Size(145, 25);
            dtNgayBatDau.TabIndex = 9;
            // 
            // kryptonLabel8
            // 
            kryptonLabel8.Location = new Point(375, 159);
            kryptonLabel8.Name = "kryptonLabel8";
            kryptonLabel8.Size = new Size(143, 31);
            kryptonLabel8.TabIndex = 0;
            kryptonLabel8.Values.Text = "Trạng thái (*):";
            // 
            // lbl
            // 
            lbl.Location = new Point(375, 117);
            lbl.Name = "lbl";
            lbl.Size = new Size(143, 31);
            lbl.TabIndex = 0;
            lbl.Values.Text = "Ngày kết thúc (*):";
            // 
            // kryptonLabel1
            // 
            kryptonLabel1.Location = new Point(378, 75);
            kryptonLabel1.Name = "kryptonLabel1";
            kryptonLabel1.Size = new Size(136, 31);
            kryptonLabel1.TabIndex = 0;
            kryptonLabel1.Values.Text = "Họ và tên (*):";
            // 
            // txtTrangThai
            // 
            txtTrangThai.Enabled = false;
            txtTrangThai.Location = new Point(539, 161);
            txtTrangThai.Name = "txtTrangThai";
            txtTrangThai.Size = new Size(145, 27);
            txtTrangThai.TabIndex = 8;
            // 
            // txtHoVaTen
            // 
            txtHoVaTen.Enabled = false;
            txtHoVaTen.Location = new Point(539, 77);
            txtHoVaTen.Name = "txtHoVaTen";
            txtHoVaTen.Size = new Size(145, 27);
            txtHoVaTen.TabIndex = 8;
            // 
            // txtMaNhanVien
            // 
            txtMaNhanVien.Enabled = false;
            txtMaNhanVien.Location = new Point(187, 77);
            txtMaNhanVien.Name = "txtMaNhanVien";
            txtMaNhanVien.Size = new Size(145, 27);
            txtMaNhanVien.TabIndex = 8;
            // 
            // txtMaHopDong
            // 
            txtMaHopDong.Enabled = false;
            txtMaHopDong.Location = new Point(187, 35);
            txtMaHopDong.Name = "txtMaHopDong";
            txtMaHopDong.Size = new Size(497, 27);
            txtMaHopDong.TabIndex = 8;
            // 
            // kryptonLabel3
            // 
            kryptonLabel3.Location = new Point(17, 159);
            kryptonLabel3.Name = "kryptonLabel3";
            kryptonLabel3.Size = new Size(159, 31);
            kryptonLabel3.TabIndex = 0;
            kryptonLabel3.Values.Text = "Lương cơ bản (*):";
            // 
            // kryptonLabel2
            // 
            kryptonLabel2.Location = new Point(17, 117);
            kryptonLabel2.Name = "kryptonLabel2";
            kryptonLabel2.Size = new Size(136, 31);
            kryptonLabel2.TabIndex = 0;
            kryptonLabel2.Values.Text = "Ngày bắt đầu (*):";
            // 
            // lblTenTrinhDo
            // 
            lblTenTrinhDo.Location = new Point(17, 75);
            lblTenTrinhDo.Name = "lblTenTrinhDo";
            lblTenTrinhDo.Size = new Size(136, 31);
            lblTenTrinhDo.TabIndex = 0;
            lblTenTrinhDo.Values.Text = "Mã nhân viên (*):";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chkThamGiaBHXH);
            groupBox1.Controls.Add(kryptonLabel5);
            groupBox1.Controls.Add(numLuongDongBaoHiem);
            groupBox1.Location = new Point(12, 231);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(707, 79);
            groupBox1.TabIndex = 16;
            groupBox1.TabStop = false;
            groupBox1.Tag = "theme";
            groupBox1.Text = "Thông tin tham gia bảo hiểm xã hội";
            // 
            // chkThamGiaBHXH
            // 
            chkThamGiaBHXH.Enabled = false;
            chkThamGiaBHXH.Location = new Point(480, 33);
            chkThamGiaBHXH.Name = "chkThamGiaBHXH";
            chkThamGiaBHXH.Size = new Size(204, 31);
            chkThamGiaBHXH.TabIndex = 12;
            chkThamGiaBHXH.Values.Text = "Tham gia bảo hiểm xã hội";
            // 
            // kryptonLabel5
            // 
            kryptonLabel5.Location = new Point(17, 33);
            kryptonLabel5.Name = "kryptonLabel5";
            kryptonLabel5.Size = new Size(171, 31);
            kryptonLabel5.TabIndex = 0;
            kryptonLabel5.Values.Text = "Lương đóng bảo hiểm :";
            // 
            // numLuongDongBaoHiem
            // 
            numLuongDongBaoHiem.Enabled = false;
            numLuongDongBaoHiem.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numLuongDongBaoHiem.Location = new Point(235, 35);
            numLuongDongBaoHiem.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numLuongDongBaoHiem.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numLuongDongBaoHiem.Name = "numLuongDongBaoHiem";
            numLuongDongBaoHiem.Size = new Size(192, 26);
            numLuongDongBaoHiem.TabIndex = 11;
            numLuongDongBaoHiem.ThousandsSeparator = true;
            numLuongDongBaoHiem.Value = new decimal(new int[] { 0, 0, 0, 0 });
            // 
            // picKy
            // 
            picKy.Image = Properties.Resources.ký_hợp_đồng;
            picKy.Location = new Point(561, 338);
            picKy.Name = "picKy";
            picKy.Size = new Size(35, 35);
            picKy.SizeMode = PictureBoxSizeMode.Zoom;
            picKy.TabIndex = 18;
            picKy.TabStop = false;
            picKy.Tag = "theme";
            picKy.Click += picKy_Click;
            picKy.MouseEnter += picKy_MouseEnter;
            picKy.MouseLeave += picKy_MouseLeave;
            // 
            // errNguoiKy
            // 
            errNguoiKy.ContainerControl = this;
            // 
            // errNgayKy
            // 
            errNgayKy.ContainerControl = this;
            // 
            // picThoat
            // 
            picThoat.Image = Properties.Resources.icon_thoát;
            picThoat.Location = new Point(675, 338);
            picThoat.Name = "picThoat";
            picThoat.Size = new Size(35, 35);
            picThoat.SizeMode = PictureBoxSizeMode.Zoom;
            picThoat.TabIndex = 18;
            picThoat.TabStop = false;
            picThoat.Tag = "theme";
            picThoat.Click += picThoat_Click;
            picThoat.MouseEnter += picThoat_MouseEnter;
            picThoat.MouseLeave += picThoat_MouseLeave;
            // 
            // picHuy
            // 
            picHuy.Image = Properties.Resources.icon_hủy;
            picHuy.Location = new Point(618, 338);
            picHuy.Name = "picHuy";
            picHuy.Size = new Size(35, 35);
            picHuy.SizeMode = PictureBoxSizeMode.Zoom;
            picHuy.TabIndex = 18;
            picHuy.TabStop = false;
            picHuy.Tag = "theme";
            picHuy.Click += picHuy_Click;
            picHuy.MouseEnter += picHuy_MouseEnter;
            picHuy.MouseLeave += picHuy_MouseLeave;
            // 
            // kryptonLabel4
            // 
            kryptonLabel4.Location = new Point(564, 376);
            kryptonLabel4.Name = "kryptonLabel4";
            kryptonLabel4.Size = new Size(29, 24);
            kryptonLabel4.TabIndex = 0;
            kryptonLabel4.Tag = "theme";
            kryptonLabel4.Values.Text = "Ký";
            // 
            // kryptonLabel7
            // 
            kryptonLabel7.Location = new Point(616, 376);
            kryptonLabel7.Name = "kryptonLabel7";
            kryptonLabel7.Size = new Size(39, 24);
            kryptonLabel7.TabIndex = 0;
            kryptonLabel7.Tag = "theme";
            kryptonLabel7.Values.Text = "Hủy";
            // 
            // kryptonLabel11
            // 
            kryptonLabel11.Location = new Point(667, 376);
            kryptonLabel11.Name = "kryptonLabel11";
            kryptonLabel11.Size = new Size(50, 24);
            kryptonLabel11.TabIndex = 0;
            kryptonLabel11.Tag = "theme";
            kryptonLabel11.Values.Text = "Thoát";
            // 
            // panel1
            // 
            panel1.Controls.Add(groupBox3);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(732, 418);
            panel1.TabIndex = 19;
            panel1.Tag = "theme";
            // 
            // groupBox3
            // 
            groupBox3.Location = new Point(553, 324);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(166, 82);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Tag = "theme";
            // 
            // frmKyHopDong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(732, 418);
            Controls.Add(picHuy);
            Controls.Add(picThoat);
            Controls.Add(picKy);
            Controls.Add(groupBox4);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(kryptonLabel11);
            Controls.Add(kryptonLabel7);
            Controls.Add(kryptonLabel4);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmKyHopDong";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ký Hợp Đồng";
            Load += frmKyHopDong_Load;
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)cboNguoiKy).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picKy).EndInit();
            ((System.ComponentModel.ISupportInitialize)errNguoiKy).EndInit();
            ((System.ComponentModel.ISupportInitialize)errNgayKy).EndInit();
            ((System.ComponentModel.ISupportInitialize)picThoat).EndInit();
            ((System.ComponentModel.ISupportInitialize)picHuy).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox4;
        private Krypton.Toolkit.KryptonDateTimePicker dtNgayKy;
        private Krypton.Toolkit.KryptonLabel kryptonLabel9;
        private Krypton.Toolkit.KryptonComboBox cboNguoiKy;
        private Krypton.Toolkit.KryptonLabel kryptonLabel10;
        private GroupBox groupBox2;
        private Krypton.Toolkit.KryptonLabel kryptonLabel6;
        private Krypton.Toolkit.KryptonNumericUpDown numLuongCoBan;
        private Krypton.Toolkit.KryptonComboBox cboTrangThai;
        private Krypton.Toolkit.KryptonLabel kryptonLabel8;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonTextBox txtMaHopDong;
        private Krypton.Toolkit.KryptonLabel kryptonLabel3;
        private Krypton.Toolkit.KryptonLabel lblTenTrinhDo;
        private GroupBox groupBox1;
        private Krypton.Toolkit.KryptonCheckBox chkThamGiaBHXH;
        private Krypton.Toolkit.KryptonLabel kryptonLabel5;
        private Krypton.Toolkit.KryptonNumericUpDown numLuongDongBaoHiem;
        private PictureBox picKy;
        private ErrorProvider errNguoiKy;
        private PictureBox picHuy;
        private PictureBox picThoat;
        private ErrorProvider errNgayKy;
        private Krypton.Toolkit.KryptonLabel kryptonLabel11;
        private Krypton.Toolkit.KryptonLabel kryptonLabel7;
        private Krypton.Toolkit.KryptonLabel kryptonLabel4;
        private Krypton.Toolkit.KryptonTextBox kryptonTextBox2;
        private Krypton.Toolkit.KryptonTextBox txtMaNhanVien;
        private Krypton.Toolkit.KryptonTextBox txtTrangThai;
        private Krypton.Toolkit.KryptonTextBox txtHoVaTen;
        private Krypton.Toolkit.KryptonDateTimePicker dtNgayKetThuc;
        private Krypton.Toolkit.KryptonDateTimePicker dtNgayBatDau;
        private Krypton.Toolkit.KryptonLabel lbl;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private Panel panel1;
        private GroupBox groupBox3;
    }
}