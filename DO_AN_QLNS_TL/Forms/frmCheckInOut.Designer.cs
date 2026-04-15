namespace DO_AN_QLNS_TL.Forms
{
    partial class frmCheckInOut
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCheckInOut));
            kryptonToolStrip1 = new Krypton.Toolkit.KryptonToolStrip();
            btnHuyBo = new ToolStripButton();
            lblThoat = new ToolStripLabel();
            btnThoat = new ToolStripButton();
            toolStripLabel6 = new ToolStripLabel();
            lblNam = new Krypton.Toolkit.KryptonLabel();
            dgvHienThi = new Krypton.Toolkit.KryptonDataGridView();
            Ngay = new DataGridViewTextBoxColumn();
            Ca = new DataGridViewTextBoxColumn();
            CheckIn = new DataGridViewTextBoxColumn();
            CheckOut = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            dtGioHienTai = new Krypton.Toolkit.KryptonDateTimePicker();
            kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            dtNgayHienTai = new Krypton.Toolkit.KryptonDateTimePicker();
            splitContainer1 = new SplitContainer();
            groupBox3 = new GroupBox();
            radCaToi = new Krypton.Toolkit.KryptonRadioButton();
            radCaChieu = new Krypton.Toolkit.KryptonRadioButton();
            radCaSang = new Krypton.Toolkit.KryptonRadioButton();
            groupBox4 = new GroupBox();
            txtTongGioCong = new Krypton.Toolkit.KryptonTextBox();
            txtOT = new Krypton.Toolkit.KryptonTextBox();
            kryptonLabel5 = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel4 = new Krypton.Toolkit.KryptonLabel();
            groupBox5 = new GroupBox();
            btnCheckIn = new Button();
            btnCheckOut = new Button();
            kryptonLabel2 = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel3 = new Krypton.Toolkit.KryptonLabel();
            timer1 = new System.Windows.Forms.Timer(components);
            kryptonToolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            SuspendLayout();
            // 
            // kryptonToolStrip1
            // 
            kryptonToolStrip1.Font = new Font("Segoe UI", 9F);
            kryptonToolStrip1.ImageScalingSize = new Size(20, 20);
            kryptonToolStrip1.Items.AddRange(new ToolStripItem[] { btnHuyBo, lblThoat, btnThoat, toolStripLabel6 });
            kryptonToolStrip1.Location = new Point(0, 0);
            kryptonToolStrip1.Name = "kryptonToolStrip1";
            kryptonToolStrip1.Size = new Size(1582, 27);
            kryptonToolStrip1.TabIndex = 18;
            kryptonToolStrip1.Text = "kryptonToolStrip1";
            // 
            // btnHuyBo
            // 
            btnHuyBo.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnHuyBo.Image = Properties.Resources.icon_hủy;
            btnHuyBo.ImageTransparentColor = Color.Magenta;
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(29, 24);
            btnHuyBo.Text = "Hủy bỏ";
            // 
            // lblThoat
            // 
            lblThoat.Name = "lblThoat";
            lblThoat.Size = new Size(57, 24);
            lblThoat.Text = "Hủy bỏ";
            // 
            // btnThoat
            // 
            btnThoat.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnThoat.Image = Properties.Resources.icon_thoát;
            btnThoat.ImageTransparentColor = Color.Magenta;
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(29, 24);
            btnThoat.Text = "Thoát";
            // 
            // toolStripLabel6
            // 
            toolStripLabel6.Name = "toolStripLabel6";
            toolStripLabel6.Size = new Size(47, 24);
            toolStripLabel6.Text = "Thoát";
            // 
            // lblNam
            // 
            lblNam.Location = new Point(20, 34);
            lblNam.Name = "lblNam";
            lblNam.Size = new Size(160, 31);
            lblNam.TabIndex = 0;
            lblNam.Values.Text = "Ngày hiện tại:";
            // 
            // dgvHienThi
            // 
            dgvHienThi.AllowUserToAddRows = false;
            dgvHienThi.AllowUserToDeleteRows = false;
            dgvHienThi.AutoGenerateKryptonColumns = false;
            dgvHienThi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHienThi.BorderStyle = BorderStyle.None;
            dgvHienThi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHienThi.Columns.AddRange(new DataGridViewColumn[] { Ngay, Ca, CheckIn, CheckOut, TrangThai });
            dgvHienThi.Dock = DockStyle.Fill;
            dgvHienThi.Location = new Point(3, 23);
            dgvHienThi.MultiSelect = false;
            dgvHienThi.Name = "dgvHienThi";
            dgvHienThi.ReadOnly = true;
            dgvHienThi.RowHeadersWidth = 51;
            dgvHienThi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHienThi.Size = new Size(1576, 703);
            dgvHienThi.StateCommon.Background.Color1 = SystemColors.ButtonFace;
            dgvHienThi.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList;
            dgvHienThi.StateCommon.HeaderColumn.Back.Color1 = Color.FromArgb(45, 45, 166);
            dgvHienThi.StateCommon.HeaderColumn.Back.Color2 = Color.FromArgb(39, 39, 128);
            dgvHienThi.StateCommon.HeaderColumn.Content.Color1 = Color.White;
            dgvHienThi.StateCommon.HeaderColumn.Content.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dgvHienThi.StateCommon.HeaderColumn.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            dgvHienThi.StateCommon.HeaderColumn.Content.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            dgvHienThi.TabIndex = 1;
            // 
            // Ngay
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Ngay.DefaultCellStyle = dataGridViewCellStyle1;
            Ngay.HeaderText = "Ngày";
            Ngay.MinimumWidth = 6;
            Ngay.Name = "Ngay";
            Ngay.ReadOnly = true;
            // 
            // Ca
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Ca.DefaultCellStyle = dataGridViewCellStyle2;
            Ca.HeaderText = "Ca";
            Ca.MinimumWidth = 6;
            Ca.Name = "Ca";
            Ca.ReadOnly = true;
            // 
            // CheckIn
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CheckIn.DefaultCellStyle = dataGridViewCellStyle3;
            CheckIn.HeaderText = "Check in";
            CheckIn.MinimumWidth = 6;
            CheckIn.Name = "CheckIn";
            CheckIn.ReadOnly = true;
            // 
            // CheckOut
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CheckOut.DefaultCellStyle = dataGridViewCellStyle4;
            CheckOut.HeaderText = "Check out";
            CheckOut.MinimumWidth = 6;
            CheckOut.Name = "CheckOut";
            CheckOut.ReadOnly = true;
            // 
            // TrangThai
            // 
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            TrangThai.DefaultCellStyle = dataGridViewCellStyle5;
            TrangThai.HeaderText = "Trạng thái";
            TrangThai.MinimumWidth = 6;
            TrangThai.Name = "TrangThai";
            TrangThai.ReadOnly = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvHienThi);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1582, 729);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Tag = "theme";
            groupBox1.Text = "Chấm công nhân viên";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dtGioHienTai);
            groupBox2.Controls.Add(kryptonLabel1);
            groupBox2.Controls.Add(dtNgayHienTai);
            groupBox2.Controls.Add(lblNam);
            groupBox2.Location = new Point(19, 25);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(521, 83);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Tag = "theme";
            groupBox2.Text = "Thông tin chấm công của nhân viên";
            // 
            // dtGioHienTai
            // 
            dtGioHienTai.CalendarTodayDate = new DateTime(2026, 2, 8, 0, 0, 0, 0);
            dtGioHienTai.CustomFormat = "HH:mm";
            dtGioHienTai.Enabled = false;
            dtGioHienTai.Format = DateTimePickerFormat.Custom;
            dtGioHienTai.Location = new Point(393, 37);
            dtGioHienTai.Name = "dtGioHienTai";
            dtGioHienTai.ShowUpDown = true;
            dtGioHienTai.Size = new Size(107, 25);
            dtGioHienTai.TabIndex = 11;
            // 
            // kryptonLabel1
            // 
            kryptonLabel1.Location = new Point(287, 34);
            kryptonLabel1.Name = "kryptonLabel1";
            kryptonLabel1.Size = new Size(160, 31);
            kryptonLabel1.TabIndex = 0;
            kryptonLabel1.Values.Text = "Giờ hiện tại:";
            // 
            // dtNgayHienTai
            // 
            dtNgayHienTai.CalendarTodayDate = new DateTime(2026, 2, 8, 0, 0, 0, 0);
            dtNgayHienTai.CustomFormat = "dd/MM/yyyy";
            dtNgayHienTai.Enabled = false;
            dtNgayHienTai.Format = DateTimePickerFormat.Custom;
            dtNgayHienTai.Location = new Point(141, 37);
            dtNgayHienTai.Name = "dtNgayHienTai";
            dtNgayHienTai.ShowUpDown = true;
            dtNgayHienTai.Size = new Size(107, 25);
            dtNgayHienTai.TabIndex = 10;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 27);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(groupBox3);
            splitContainer1.Panel1.Controls.Add(groupBox2);
            splitContainer1.Panel1.Controls.Add(groupBox4);
            splitContainer1.Panel1.Controls.Add(groupBox5);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(groupBox1);
            splitContainer1.Size = new Size(1582, 859);
            splitContainer1.SplitterDistance = 126;
            splitContainer1.TabIndex = 17;
            splitContainer1.Tag = "theme";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(radCaToi);
            groupBox3.Controls.Add(radCaChieu);
            groupBox3.Controls.Add(radCaSang);
            groupBox3.Location = new Point(566, 25);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(308, 83);
            groupBox3.TabIndex = 12;
            groupBox3.TabStop = false;
            groupBox3.Tag = "theme";
            groupBox3.Text = "Thông tin ca làm";
            // 
            // radCaToi
            // 
            radCaToi.Enabled = false;
            radCaToi.Location = new Point(221, 34);
            radCaToi.Name = "radCaToi";
            radCaToi.Size = new Size(117, 31);
            radCaToi.TabIndex = 0;
            radCaToi.Values.Text = "Ca tối";
            // 
            // radCaChieu
            // 
            radCaChieu.Enabled = false;
            radCaChieu.Location = new Point(119, 34);
            radCaChieu.Name = "radCaChieu";
            radCaChieu.Size = new Size(117, 31);
            radCaChieu.TabIndex = 0;
            radCaChieu.Values.Text = "Ca chiều";
            // 
            // radCaSang
            // 
            radCaSang.Enabled = false;
            radCaSang.Location = new Point(16, 34);
            radCaSang.Name = "radCaSang";
            radCaSang.Size = new Size(117, 31);
            radCaSang.TabIndex = 0;
            radCaSang.Values.Text = "Ca sáng";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(txtTongGioCong);
            groupBox4.Controls.Add(txtOT);
            groupBox4.Controls.Add(kryptonLabel5);
            groupBox4.Controls.Add(kryptonLabel4);
            groupBox4.Location = new Point(902, 25);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(341, 83);
            groupBox4.TabIndex = 12;
            groupBox4.TabStop = false;
            groupBox4.Tag = "theme";
            groupBox4.Text = "Thông tin tổng giờ của tháng";
            // 
            // txtTongGioCong
            // 
            txtTongGioCong.Enabled = false;
            txtTongGioCong.Location = new Point(114, 36);
            txtTongGioCong.Name = "txtTongGioCong";
            txtTongGioCong.Size = new Size(75, 27);
            txtTongGioCong.TabIndex = 15;
            // 
            // txtOT
            // 
            txtOT.Enabled = false;
            txtOT.Location = new Point(250, 36);
            txtOT.Name = "txtOT";
            txtOT.Size = new Size(75, 27);
            txtOT.TabIndex = 15;
            // 
            // kryptonLabel5
            // 
            kryptonLabel5.Location = new Point(15, 34);
            kryptonLabel5.Name = "kryptonLabel5";
            kryptonLabel5.Size = new Size(160, 31);
            kryptonLabel5.TabIndex = 0;
            kryptonLabel5.Values.Text = "Tổng số giờ:";
            // 
            // kryptonLabel4
            // 
            kryptonLabel4.Location = new Point(206, 34);
            kryptonLabel4.Name = "kryptonLabel4";
            kryptonLabel4.Size = new Size(160, 31);
            kryptonLabel4.TabIndex = 0;
            kryptonLabel4.Values.Text = "OT:";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(btnCheckIn);
            groupBox5.Controls.Add(btnCheckOut);
            groupBox5.Controls.Add(kryptonLabel2);
            groupBox5.Controls.Add(kryptonLabel3);
            groupBox5.Location = new Point(1268, 25);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(294, 83);
            groupBox5.TabIndex = 12;
            groupBox5.TabStop = false;
            groupBox5.Tag = "theme";
            groupBox5.Text = "Check in / Check out";
            // 
            // btnCheckIn
            // 
            btnCheckIn.BackColor = Color.Transparent;
            btnCheckIn.FlatAppearance.BorderSize = 0;
            btnCheckIn.FlatStyle = FlatStyle.Flat;
            btnCheckIn.Image = Properties.Resources.checkin_icon_mini;
            btnCheckIn.Location = new Point(27, 32);
            btnCheckIn.Name = "btnCheckIn";
            btnCheckIn.Size = new Size(35, 35);
            btnCheckIn.TabIndex = 15;
            btnCheckIn.Tag = "them";
            btnCheckIn.UseVisualStyleBackColor = false;
            btnCheckIn.Click += btnCheckIn_Click;
            // 
            // btnCheckOut
            // 
            btnCheckOut.BackColor = Color.Transparent;
            btnCheckOut.FlatAppearance.BorderSize = 0;
            btnCheckOut.FlatStyle = FlatStyle.Flat;
            btnCheckOut.Image = Properties.Resources.check_out_mini_size;
            btnCheckOut.Location = new Point(165, 32);
            btnCheckOut.Name = "btnCheckOut";
            btnCheckOut.Size = new Size(35, 35);
            btnCheckOut.TabIndex = 14;
            btnCheckOut.Tag = "them";
            btnCheckOut.UseVisualStyleBackColor = false;
            btnCheckOut.Click += btnCheckOut_Click;
            // 
            // kryptonLabel2
            // 
            kryptonLabel2.Location = new Point(62, 34);
            kryptonLabel2.Name = "kryptonLabel2";
            kryptonLabel2.Size = new Size(95, 31);
            kryptonLabel2.TabIndex = 12;
            kryptonLabel2.Values.Text = "Check in";
            // 
            // kryptonLabel3
            // 
            kryptonLabel3.Location = new Point(199, 34);
            kryptonLabel3.Name = "kryptonLabel3";
            kryptonLabel3.Size = new Size(160, 31);
            kryptonLabel3.TabIndex = 12;
            kryptonLabel3.Values.Text = "Check out";
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // frmCheckInOut
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1582, 886);
            Controls.Add(splitContainer1);
            Controls.Add(kryptonToolStrip1);
            Font = new Font("Segoe UI", 9F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmCheckInOut";
            Text = "frmCheckInOut";
            Load += frmCheckInOut_Load;
            kryptonToolStrip1.ResumeLayout(false);
            kryptonToolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private SplitContainer splitContainer1;
        private GroupBox groupBox2;
        private Krypton.Toolkit.KryptonLabel lblNam;
        private GroupBox groupBox1;
        private Krypton.Toolkit.KryptonDataGridView dgvHienThi;
        private Krypton.Toolkit.KryptonToolStrip kryptonToolStrip1;
        private ToolStripButton btnHuyBo;
        private ToolStripLabel lblThoat;
        private ToolStripButton btnThoat;
        private ToolStripLabel toolStripLabel6;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonDateTimePicker dtNgayHienTai;
        private Krypton.Toolkit.KryptonDateTimePicker dtGioHienTai;
        private GroupBox groupBox3;
        private Krypton.Toolkit.KryptonRadioButton radCaToi;
        private Krypton.Toolkit.KryptonRadioButton radCaChieu;
        private Krypton.Toolkit.KryptonRadioButton radCaSang;
        private Krypton.Toolkit.KryptonLabel kryptonLabel3;
        private System.Windows.Forms.Timer timer1;
        private DataGridViewTextBoxColumn Ngay;
        private DataGridViewTextBoxColumn Ca;
        private DataGridViewTextBoxColumn CheckIn;
        private DataGridViewTextBoxColumn CheckOut;
        private DataGridViewTextBoxColumn TrangThai;
        private Krypton.Toolkit.KryptonTextBox txtOT;
        private Krypton.Toolkit.KryptonTextBox txtTongGioCong;
        private GroupBox groupBox4;
        private Krypton.Toolkit.KryptonLabel kryptonLabel5;
        private Krypton.Toolkit.KryptonLabel kryptonLabel4;
        private GroupBox groupBox5;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private Button btnCheckOut;
        private Button btnCheckIn;
    }
}