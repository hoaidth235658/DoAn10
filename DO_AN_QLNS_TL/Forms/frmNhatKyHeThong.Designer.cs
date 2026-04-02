namespace DO_AN_QLNS_TL.Forms
{
    partial class frmNhatKyHeThong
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNhatKyHeThong));
            splitContainer1 = new SplitContainer();
            groupBox4 = new GroupBox();
            dtThoiGian = new Krypton.Toolkit.KryptonDateTimePicker();
            cboLoai = new Krypton.Toolkit.KryptonComboBox();
            picTimKiem = new PictureBox();
            picHuyTimKiem = new PictureBox();
            txtMoTa = new Krypton.Toolkit.KryptonTextBox();
            txtHanhDong = new Krypton.Toolkit.KryptonTextBox();
            txtTenTaiKhoan = new Krypton.Toolkit.KryptonTextBox();
            kryptonLabel5 = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel3 = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel4 = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel2 = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            groupBox1 = new GroupBox();
            dgvHienThi = new Krypton.Toolkit.KryptonDataGridView();
            NhatKyHeThongID = new DataGridViewTextBoxColumn();
            TaiKhoanID = new DataGridViewTextBoxColumn();
            TenTaiKhoan = new DataGridViewTextBoxColumn();
            HanhDong = new DataGridViewTextBoxColumn();
            Loai = new DataGridViewTextBoxColumn();
            LoaiText = new DataGridViewTextBoxColumn();
            ThoiGian = new DataGridViewTextBoxColumn();
            MoTa = new DataGridViewTextBoxColumn();
            errTenTaiKhoan = new ErrorProvider(components);
            errHanhDong = new ErrorProvider(components);
            errLoai = new ErrorProvider(components);
            errThoiGian = new ErrorProvider(components);
            errMoTa = new ErrorProvider(components);
            kryptonToolStrip1 = new Krypton.Toolkit.KryptonToolStrip();
            btnBackup = new ToolStripButton();
            toolStripLabel1 = new ToolStripLabel();
            btnRestore = new ToolStripButton();
            toolStripLabel2 = new ToolStripLabel();
            btnInTXT = new ToolStripButton();
            lblTaoBangCongThang = new ToolStripLabel();
            btnThoat = new ToolStripButton();
            toolStripLabel6 = new ToolStripLabel();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cboLoai).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picTimKiem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHuyTimKiem).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errTenTaiKhoan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errHanhDong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errLoai).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errThoiGian).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errMoTa).BeginInit();
            kryptonToolStrip1.SuspendLayout();
            SuspendLayout();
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
            splitContainer1.Panel1.Controls.Add(groupBox4);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(groupBox1);
            splitContainer1.Size = new Size(1582, 859);
            splitContainer1.SplitterDistance = 98;
            splitContainer1.TabIndex = 5;
            splitContainer1.Tag = "theme";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(dtThoiGian);
            groupBox4.Controls.Add(cboLoai);
            groupBox4.Controls.Add(picTimKiem);
            groupBox4.Controls.Add(picHuyTimKiem);
            groupBox4.Controls.Add(txtMoTa);
            groupBox4.Controls.Add(txtHanhDong);
            groupBox4.Controls.Add(txtTenTaiKhoan);
            groupBox4.Controls.Add(kryptonLabel5);
            groupBox4.Controls.Add(kryptonLabel3);
            groupBox4.Controls.Add(kryptonLabel4);
            groupBox4.Controls.Add(kryptonLabel2);
            groupBox4.Controls.Add(kryptonLabel1);
            groupBox4.Location = new Point(26, 12);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(1531, 83);
            groupBox4.TabIndex = 11;
            groupBox4.TabStop = false;
            groupBox4.Tag = "theme";
            groupBox4.Text = "Tìm kiếm";
            // 
            // dtThoiGian
            // 
            dtThoiGian.CalendarTodayDate = new DateTime(2026, 2, 8, 0, 0, 0, 0);
            dtThoiGian.Checked = false;
            dtThoiGian.CustomFormat = "dd/MM/yyyy";
            dtThoiGian.Format = DateTimePickerFormat.Custom;
            dtThoiGian.Location = new Point(975, 37);
            dtThoiGian.Name = "dtThoiGian";
            dtThoiGian.ShowCheckBox = true;
            dtThoiGian.ShowUpDown = true;
            dtThoiGian.Size = new Size(166, 25);
            dtThoiGian.TabIndex = 14;
            // 
            // cboLoai
            // 
            cboLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoai.DropDownWidth = 166;
            cboLoai.Location = new Point(686, 36);
            cboLoai.Name = "cboLoai";
            cboLoai.Size = new Size(166, 26);
            cboLoai.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboLoai.TabIndex = 13;
            // 
            // picTimKiem
            // 
            picTimKiem.Image = Properties.Resources.icon_tìm_kiếm;
            picTimKiem.Location = new Point(1448, 36);
            picTimKiem.Name = "picTimKiem";
            picTimKiem.Size = new Size(26, 26);
            picTimKiem.SizeMode = PictureBoxSizeMode.Zoom;
            picTimKiem.TabIndex = 10;
            picTimKiem.TabStop = false;
            picTimKiem.Click += picTimKiem_Click;
            picTimKiem.MouseEnter += picTimKiem_MouseEnter;
            picTimKiem.MouseLeave += picTimKiem_MouseLeave;
            // 
            // picHuyTimKiem
            // 
            picHuyTimKiem.Image = Properties.Resources.xóa_tìm_kiếm;
            picHuyTimKiem.Location = new Point(1484, 36);
            picHuyTimKiem.Name = "picHuyTimKiem";
            picHuyTimKiem.Size = new Size(26, 26);
            picHuyTimKiem.SizeMode = PictureBoxSizeMode.Zoom;
            picHuyTimKiem.TabIndex = 11;
            picHuyTimKiem.TabStop = false;
            picHuyTimKiem.Click += picHuyTimKiem_Click;
            picHuyTimKiem.MouseEnter += picHuyTimKiem_MouseEnter;
            picHuyTimKiem.MouseLeave += picHuyTimKiem_MouseLeave;
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(1250, 36);
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(166, 27);
            txtMoTa.TabIndex = 8;
            // 
            // txtHanhDong
            // 
            txtHanhDong.Location = new Point(430, 36);
            txtHanhDong.Name = "txtHanhDong";
            txtHanhDong.Size = new Size(166, 27);
            txtHanhDong.TabIndex = 8;
            // 
            // txtTenTaiKhoan
            // 
            txtTenTaiKhoan.Location = new Point(135, 36);
            txtTenTaiKhoan.Name = "txtTenTaiKhoan";
            txtTenTaiKhoan.Size = new Size(166, 27);
            txtTenTaiKhoan.TabIndex = 8;
            // 
            // kryptonLabel5
            // 
            kryptonLabel5.Location = new Point(1173, 34);
            kryptonLabel5.Name = "kryptonLabel5";
            kryptonLabel5.Size = new Size(110, 31);
            kryptonLabel5.TabIndex = 12;
            kryptonLabel5.Values.Text = "Mô tả:";
            // 
            // kryptonLabel3
            // 
            kryptonLabel3.Location = new Point(631, 34);
            kryptonLabel3.Name = "kryptonLabel3";
            kryptonLabel3.Size = new Size(110, 31);
            kryptonLabel3.TabIndex = 12;
            kryptonLabel3.Values.Text = "Loại:";
            // 
            // kryptonLabel4
            // 
            kryptonLabel4.Location = new Point(892, 34);
            kryptonLabel4.Name = "kryptonLabel4";
            kryptonLabel4.Size = new Size(110, 31);
            kryptonLabel4.TabIndex = 12;
            kryptonLabel4.Values.Text = "Thời gian:";
            // 
            // kryptonLabel2
            // 
            kryptonLabel2.Location = new Point(335, 34);
            kryptonLabel2.Name = "kryptonLabel2";
            kryptonLabel2.Size = new Size(110, 31);
            kryptonLabel2.TabIndex = 12;
            kryptonLabel2.Values.Text = "Hành đông:";
            // 
            // kryptonLabel1
            // 
            kryptonLabel1.Location = new Point(19, 34);
            kryptonLabel1.Name = "kryptonLabel1";
            kryptonLabel1.Size = new Size(110, 31);
            kryptonLabel1.TabIndex = 12;
            kryptonLabel1.Values.Text = "Tên tài khoản:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvHienThi);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1582, 757);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Tag = "theme";
            groupBox1.Text = "Danh sách nhật ký trong 30 ngày gần nhất";
            // 
            // dgvHienThi
            // 
            dgvHienThi.AllowUserToAddRows = false;
            dgvHienThi.AllowUserToDeleteRows = false;
            dgvHienThi.AutoGenerateKryptonColumns = false;
            dgvHienThi.BorderStyle = BorderStyle.None;
            dgvHienThi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHienThi.Columns.AddRange(new DataGridViewColumn[] { NhatKyHeThongID, TaiKhoanID, TenTaiKhoan, HanhDong, Loai, LoaiText, ThoiGian, MoTa });
            dgvHienThi.Dock = DockStyle.Fill;
            dgvHienThi.Location = new Point(3, 23);
            dgvHienThi.MultiSelect = false;
            dgvHienThi.Name = "dgvHienThi";
            dgvHienThi.ReadOnly = true;
            dgvHienThi.RowHeadersWidth = 51;
            dgvHienThi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHienThi.Size = new Size(1576, 731);
            dgvHienThi.StateCommon.Background.Color1 = SystemColors.ButtonFace;
            dgvHienThi.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList;
            dgvHienThi.StateCommon.HeaderColumn.Back.Color1 = Color.FromArgb(45, 45, 166);
            dgvHienThi.StateCommon.HeaderColumn.Back.Color2 = Color.FromArgb(39, 39, 128);
            dgvHienThi.StateCommon.HeaderColumn.Content.Color1 = Color.White;
            dgvHienThi.StateCommon.HeaderColumn.Content.Color2 = Color.White;
            dgvHienThi.StateCommon.HeaderColumn.Content.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dgvHienThi.StateCommon.HeaderColumn.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            dgvHienThi.StateCommon.HeaderColumn.Content.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            dgvHienThi.TabIndex = 4;
            dgvHienThi.CellFormatting += dgvHienThi_CellFormatting;
            // 
            // NhatKyHeThongID
            // 
            NhatKyHeThongID.DataPropertyName = "ID";
            NhatKyHeThongID.HeaderText = "ID";
            NhatKyHeThongID.MinimumWidth = 6;
            NhatKyHeThongID.Name = "NhatKyHeThongID";
            NhatKyHeThongID.ReadOnly = true;
            NhatKyHeThongID.Visible = false;
            NhatKyHeThongID.Width = 55;
            // 
            // TaiKhoanID
            // 
            TaiKhoanID.DataPropertyName = "TaiKhoanID";
            TaiKhoanID.HeaderText = "Tài khoản ID";
            TaiKhoanID.MinimumWidth = 6;
            TaiKhoanID.Name = "TaiKhoanID";
            TaiKhoanID.ReadOnly = true;
            TaiKhoanID.Visible = false;
            TaiKhoanID.Width = 128;
            // 
            // TenTaiKhoan
            // 
            TenTaiKhoan.DataPropertyName = "TenTaiKhoan";
            TenTaiKhoan.HeaderText = "Tên tài khoản";
            TenTaiKhoan.MinimumWidth = 6;
            TenTaiKhoan.Name = "TenTaiKhoan";
            TenTaiKhoan.ReadOnly = true;
            TenTaiKhoan.Width = 130;
            // 
            // HanhDong
            // 
            HanhDong.DataPropertyName = "HanhDong";
            HanhDong.HeaderText = "Hành động";
            HanhDong.MinimumWidth = 6;
            HanhDong.Name = "HanhDong";
            HanhDong.ReadOnly = true;
            HanhDong.Width = 250;
            // 
            // Loai
            // 
            Loai.DataPropertyName = "Loai";
            Loai.HeaderText = "Loại";
            Loai.MinimumWidth = 6;
            Loai.Name = "Loai";
            Loai.ReadOnly = true;
            Loai.Visible = false;
            Loai.Width = 70;
            // 
            // LoaiText
            // 
            LoaiText.DataPropertyName = "LoaiText";
            LoaiText.HeaderText = "Loại";
            LoaiText.MinimumWidth = 6;
            LoaiText.Name = "LoaiText";
            LoaiText.ReadOnly = true;
            LoaiText.Width = 120;
            // 
            // ThoiGian
            // 
            ThoiGian.DataPropertyName = "ThoiGian";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ThoiGian.DefaultCellStyle = dataGridViewCellStyle1;
            ThoiGian.HeaderText = "Thời gian";
            ThoiGian.MinimumWidth = 6;
            ThoiGian.Name = "ThoiGian";
            ThoiGian.ReadOnly = true;
            ThoiGian.Width = 200;
            // 
            // MoTa
            // 
            MoTa.DataPropertyName = "MoTa";
            MoTa.HeaderText = "Mô tả";
            MoTa.MinimumWidth = 6;
            MoTa.Name = "MoTa";
            MoTa.ReadOnly = true;
            MoTa.Width = 1200;
            // 
            // errTenTaiKhoan
            // 
            errTenTaiKhoan.ContainerControl = this;
            // 
            // errHanhDong
            // 
            errHanhDong.ContainerControl = this;
            // 
            // errLoai
            // 
            errLoai.ContainerControl = this;
            // 
            // errThoiGian
            // 
            errThoiGian.ContainerControl = this;
            // 
            // errMoTa
            // 
            errMoTa.ContainerControl = this;
            // 
            // kryptonToolStrip1
            // 
            kryptonToolStrip1.Font = new Font("Segoe UI", 9F);
            kryptonToolStrip1.ImageScalingSize = new Size(20, 20);
            kryptonToolStrip1.Items.AddRange(new ToolStripItem[] { btnBackup, toolStripLabel1, btnRestore, toolStripLabel2, btnInTXT, lblTaoBangCongThang, btnThoat, toolStripLabel6 });
            kryptonToolStrip1.Location = new Point(0, 0);
            kryptonToolStrip1.Name = "kryptonToolStrip1";
            kryptonToolStrip1.Size = new Size(1582, 27);
            kryptonToolStrip1.TabIndex = 19;
            kryptonToolStrip1.Text = "kryptonToolStrip1";
            // 
            // btnBackup
            // 
            btnBackup.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnBackup.Image = Properties.Resources.icon_back_up;
            btnBackup.ImageTransparentColor = Color.Magenta;
            btnBackup.Name = "btnBackup";
            btnBackup.Size = new Size(29, 24);
            btnBackup.Tag = "Them";
            btnBackup.Text = "Backup dữ liệu";
            btnBackup.Click += btnBackup_Click;
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new Size(107, 24);
            toolStripLabel1.Text = "Backup dữ liệu";
            // 
            // btnRestore
            // 
            btnRestore.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnRestore.Image = Properties.Resources.sao_lưu;
            btnRestore.ImageTransparentColor = Color.Magenta;
            btnRestore.Name = "btnRestore";
            btnRestore.Size = new Size(29, 24);
            btnRestore.Tag = "Sua";
            btnRestore.Text = "Restore dữ liệu";
            btnRestore.Click += btnRestore_Click;
            // 
            // toolStripLabel2
            // 
            toolStripLabel2.Name = "toolStripLabel2";
            toolStripLabel2.Size = new Size(109, 24);
            toolStripLabel2.Text = "Restore dữ liệu";
            // 
            // btnInTXT
            // 
            btnInTXT.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnInTXT.Image = Properties.Resources._in;
            btnInTXT.ImageTransparentColor = Color.Magenta;
            btnInTXT.Name = "btnInTXT";
            btnInTXT.Size = new Size(29, 24);
            btnInTXT.Tag = "Them";
            btnInTXT.Text = "In file TXT hiện có trong danh sách";
            btnInTXT.Click += btnInTXT_Click;
            // 
            // lblTaoBangCongThang
            // 
            lblTaoBangCongThang.Name = "lblTaoBangCongThang";
            lblTaoBangCongThang.Size = new Size(75, 24);
            lblTaoBangCongThang.Tag = "Them";
            lblTaoBangCongThang.Text = "In file TXT";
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
            // frmNhatKyHeThong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1582, 886);
            Controls.Add(splitContainer1);
            Controls.Add(kryptonToolStrip1);
            Font = new Font("Segoe UI", 9F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmNhatKyHeThong";
            Text = "frmNhatKyHeThong";
            Load += frmNhatKyHeThong_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)cboLoai).EndInit();
            ((System.ComponentModel.ISupportInitialize)picTimKiem).EndInit();
            ((System.ComponentModel.ISupportInitialize)picHuyTimKiem).EndInit();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).EndInit();
            ((System.ComponentModel.ISupportInitialize)errTenTaiKhoan).EndInit();
            ((System.ComponentModel.ISupportInitialize)errHanhDong).EndInit();
            ((System.ComponentModel.ISupportInitialize)errLoai).EndInit();
            ((System.ComponentModel.ISupportInitialize)errThoiGian).EndInit();
            ((System.ComponentModel.ISupportInitialize)errMoTa).EndInit();
            kryptonToolStrip1.ResumeLayout(false);
            kryptonToolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private SplitContainer splitContainer1;
        private GroupBox groupBox4;
        private PictureBox picTimKiem;
        private PictureBox picHuyTimKiem;
        private Krypton.Toolkit.KryptonTextBox txtTenTaiKhoan;
        private GroupBox groupBox1;
        private Krypton.Toolkit.KryptonDataGridView dgvHienThi;
        private ErrorProvider errTenTaiKhoan;
        private Krypton.Toolkit.KryptonComboBox cboLoai;
        private Krypton.Toolkit.KryptonTextBox txtMoTa;
        private Krypton.Toolkit.KryptonLabel kryptonLabel3;
        private Krypton.Toolkit.KryptonLabel kryptonLabel4;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonDateTimePicker dtThoiGian;
        private Krypton.Toolkit.KryptonTextBox txtHanhDong;
        private Krypton.Toolkit.KryptonLabel kryptonLabel5;
        private ErrorProvider errHanhDong;
        private ErrorProvider errLoai;
        private ErrorProvider errThoiGian;
        private ErrorProvider errMoTa;
        private DataGridViewTextBoxColumn NhatKyHeThongID;
        private DataGridViewTextBoxColumn TaiKhoanID;
        private DataGridViewTextBoxColumn TenTaiKhoan;
        private DataGridViewTextBoxColumn HanhDong;
        private DataGridViewTextBoxColumn Loai;
        private DataGridViewTextBoxColumn LoaiText;
        private DataGridViewTextBoxColumn ThoiGian;
        private DataGridViewTextBoxColumn MoTa;
        private Krypton.Toolkit.KryptonToolStrip kryptonToolStrip1;
        private ToolStripButton btnInTXT;
        private ToolStripLabel lblTaoBangCongThang;
        private ToolStripButton btnThoat;
        private ToolStripLabel toolStripLabel6;
        private ToolStripButton btnBackup;
        private ToolStripLabel toolStripLabel1;
        private ToolStripButton btnRestore;
        private ToolStripLabel toolStripLabel2;
    }
}