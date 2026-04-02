namespace DO_AN_QLNS_TL.Forms
{
    partial class frmCaLam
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCaLam));
            btnXuatExcel = new ToolStripButton();
            btnSua = new ToolStripButton();
            lblSua = new ToolStripLabel();
            btnLuu = new ToolStripButton();
            lblLuu = new ToolStripLabel();
            btnHuyBo = new ToolStripButton();
            btnThoat = new ToolStripButton();
            toolStripLabel6 = new ToolStripLabel();
            lblThoat = new ToolStripLabel();
            toolStripLabel2 = new ToolStripLabel();
            splitContainer1 = new SplitContainer();
            grpTimKiem = new GroupBox();
            picTimKiem = new PictureBox();
            picHuyTimKiem = new PictureBox();
            radTenCaLam = new Krypton.Toolkit.KryptonRadioButton();
            radCaLamID = new Krypton.Toolkit.KryptonRadioButton();
            txtTimKiem = new Krypton.Toolkit.KryptonTextBox();
            groupBox2 = new GroupBox();
            dtGioKetThuc = new Krypton.Toolkit.KryptonDateTimePicker();
            dtGioBatDau = new Krypton.Toolkit.KryptonDateTimePicker();
            kryptonLabel3 = new Krypton.Toolkit.KryptonLabel();
            txtTenCaLam = new Krypton.Toolkit.KryptonTextBox();
            kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            lblTenChuyenNganh = new Krypton.Toolkit.KryptonLabel();
            groupBox1 = new GroupBox();
            dgvHienThi = new Krypton.Toolkit.KryptonDataGridView();
            CaLamID = new DataGridViewTextBoxColumn();
            TenCaLam = new DataGridViewTextBoxColumn();
            GioBatDau = new DataGridViewTextBoxColumn();
            GioKetThuc = new DataGridViewTextBoxColumn();
            kryptonDataGridView1 = new Krypton.Toolkit.KryptonDataGridView();
            kryptonToolStrip1 = new Krypton.Toolkit.KryptonToolStrip();
            errTimKiem = new ErrorProvider(components);
            errGioBatDau = new ErrorProvider(components);
            errGioKetThuc = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            grpTimKiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picTimKiem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHuyTimKiem).BeginInit();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kryptonDataGridView1).BeginInit();
            kryptonToolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errTimKiem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errGioBatDau).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errGioKetThuc).BeginInit();
            SuspendLayout();
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnXuatExcel.Image = Properties.Resources.xuatico;
            btnXuatExcel.ImageTransparentColor = Color.Magenta;
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(29, 24);
            btnXuatExcel.Tag = "Khac";
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.Click += btnXuatExcel_Click;
            // 
            // btnSua
            // 
            btnSua.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnSua.Image = Properties.Resources.sửa;
            btnSua.ImageTransparentColor = Color.Magenta;
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(29, 24);
            btnSua.Tag = "Sua";
            btnSua.Text = "Sửa";
            btnSua.Click += btnSua_Click;
            // 
            // lblSua
            // 
            lblSua.Name = "lblSua";
            lblSua.Size = new Size(34, 24);
            lblSua.Tag = "Sua";
            lblSua.Text = "Sửa";
            // 
            // btnLuu
            // 
            btnLuu.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnLuu.Image = Properties.Resources.icon_lưu;
            btnLuu.ImageTransparentColor = Color.Magenta;
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(29, 24);
            btnLuu.Text = "Lưu";
            btnLuu.Click += btnLuu_Click;
            // 
            // lblLuu
            // 
            lblLuu.Name = "lblLuu";
            lblLuu.Size = new Size(33, 24);
            lblLuu.Text = "Lưu";
            // 
            // btnHuyBo
            // 
            btnHuyBo.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnHuyBo.Image = Properties.Resources.icon_hủy;
            btnHuyBo.ImageTransparentColor = Color.Magenta;
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(29, 24);
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnThoat
            // 
            btnThoat.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnThoat.Image = Properties.Resources.icon_thoát;
            btnThoat.ImageTransparentColor = Color.Magenta;
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(29, 24);
            btnThoat.Text = "Thoát";
            btnThoat.Click += btnThoat_Click;
            // 
            // toolStripLabel6
            // 
            toolStripLabel6.Name = "toolStripLabel6";
            toolStripLabel6.Size = new Size(47, 24);
            toolStripLabel6.Text = "Thoát";
            // 
            // lblThoat
            // 
            lblThoat.Name = "lblThoat";
            lblThoat.Size = new Size(57, 24);
            lblThoat.Text = "Hủy bỏ";
            // 
            // toolStripLabel2
            // 
            toolStripLabel2.Name = "toolStripLabel2";
            toolStripLabel2.Size = new Size(77, 24);
            toolStripLabel2.Tag = "Khac";
            toolStripLabel2.Text = "Xuất Excel";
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
            splitContainer1.Panel1.Controls.Add(grpTimKiem);
            splitContainer1.Panel1.Controls.Add(groupBox2);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(groupBox1);
            splitContainer1.Size = new Size(1582, 859);
            splitContainer1.SplitterDistance = 155;
            splitContainer1.TabIndex = 15;
            splitContainer1.Tag = "theme";
            // 
            // grpTimKiem
            // 
            grpTimKiem.Controls.Add(picTimKiem);
            grpTimKiem.Controls.Add(picHuyTimKiem);
            grpTimKiem.Controls.Add(radTenCaLam);
            grpTimKiem.Controls.Add(radCaLamID);
            grpTimKiem.Controls.Add(txtTimKiem);
            grpTimKiem.Location = new Point(741, 18);
            grpTimKiem.Name = "grpTimKiem";
            grpTimKiem.Size = new Size(815, 121);
            grpTimKiem.TabIndex = 10;
            grpTimKiem.TabStop = false;
            grpTimKiem.Tag = "theme";
            grpTimKiem.Text = "Tìm kiếm";
            // 
            // picTimKiem
            // 
            picTimKiem.Image = Properties.Resources.icon_tìm_kiếm;
            picTimKiem.Location = new Point(330, 36);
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
            picHuyTimKiem.Location = new Point(366, 36);
            picHuyTimKiem.Name = "picHuyTimKiem";
            picHuyTimKiem.Size = new Size(26, 26);
            picHuyTimKiem.SizeMode = PictureBoxSizeMode.Zoom;
            picHuyTimKiem.TabIndex = 11;
            picHuyTimKiem.TabStop = false;
            picHuyTimKiem.Click += picHuyTimKiem_Click;
            picHuyTimKiem.MouseEnter += picHuyTimKiem_MouseEnter;
            picHuyTimKiem.MouseLeave += picHuyTimKiem_MouseLeave;
            // 
            // radTenCaLam
            // 
            radTenCaLam.Location = new Point(594, 32);
            radTenCaLam.Name = "radTenCaLam";
            radTenCaLam.Size = new Size(215, 31);
            radTenCaLam.TabIndex = 9;
            radTenCaLam.Values.Text = "Theo tên ca làm";
            // 
            // radCaLamID
            // 
            radCaLamID.Location = new Point(442, 34);
            radCaLamID.Name = "radCaLamID";
            radCaLamID.Size = new Size(215, 31);
            radCaLamID.TabIndex = 9;
            radCaLamID.Values.Text = "Theo ID ca làm";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(39, 36);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(258, 27);
            txtTimKiem.TabIndex = 8;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dtGioKetThuc);
            groupBox2.Controls.Add(dtGioBatDau);
            groupBox2.Controls.Add(kryptonLabel3);
            groupBox2.Controls.Add(txtTenCaLam);
            groupBox2.Controls.Add(kryptonLabel1);
            groupBox2.Controls.Add(lblTenChuyenNganh);
            groupBox2.Location = new Point(54, 18);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(654, 121);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Tag = "theme";
            groupBox2.Text = "Thông tin ca làm";
            // 
            // dtGioKetThuc
            // 
            dtGioKetThuc.CalendarTodayDate = new DateTime(2026, 2, 8, 0, 0, 0, 0);
            dtGioKetThuc.CustomFormat = "HH:mm";
            dtGioKetThuc.Format = DateTimePickerFormat.Custom;
            dtGioKetThuc.Location = new Point(467, 80);
            dtGioKetThuc.Name = "dtGioKetThuc";
            dtGioKetThuc.ShowUpDown = true;
            dtGioKetThuc.Size = new Size(153, 25);
            dtGioKetThuc.TabIndex = 10;
            // 
            // dtGioBatDau
            // 
            dtGioBatDau.CalendarTodayDate = new DateTime(2026, 2, 8, 0, 0, 0, 0);
            dtGioBatDau.CustomFormat = "HH:mm";
            dtGioBatDau.Format = DateTimePickerFormat.Custom;
            dtGioBatDau.Location = new Point(156, 80);
            dtGioBatDau.Name = "dtGioBatDau";
            dtGioBatDau.ShowUpDown = true;
            dtGioBatDau.Size = new Size(153, 25);
            dtGioBatDau.TabIndex = 10;
            // 
            // kryptonLabel3
            // 
            kryptonLabel3.Location = new Point(341, 77);
            kryptonLabel3.Name = "kryptonLabel3";
            kryptonLabel3.Size = new Size(160, 31);
            kryptonLabel3.TabIndex = 0;
            kryptonLabel3.Values.Text = "Giờ kết thúc (*):";
            // 
            // txtTenCaLam
            // 
            txtTenCaLam.Enabled = false;
            txtTenCaLam.Location = new Point(156, 36);
            txtTenCaLam.Name = "txtTenCaLam";
            txtTenCaLam.Size = new Size(464, 27);
            txtTenCaLam.TabIndex = 1;
            // 
            // kryptonLabel1
            // 
            kryptonLabel1.Location = new Point(25, 77);
            kryptonLabel1.Name = "kryptonLabel1";
            kryptonLabel1.Size = new Size(160, 31);
            kryptonLabel1.TabIndex = 0;
            kryptonLabel1.Values.Text = "Giờ bắt đầu (*):";
            // 
            // lblTenChuyenNganh
            // 
            lblTenChuyenNganh.Location = new Point(25, 34);
            lblTenChuyenNganh.Name = "lblTenChuyenNganh";
            lblTenChuyenNganh.Size = new Size(160, 31);
            lblTenChuyenNganh.TabIndex = 0;
            lblTenChuyenNganh.Values.Text = "Tên ca làm (*):";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvHienThi);
            groupBox1.Controls.Add(kryptonDataGridView1);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1582, 700);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Tag = "theme";
            groupBox1.Text = "Danh sách ca làm";
            // 
            // dgvHienThi
            // 
            dgvHienThi.AllowUserToAddRows = false;
            dgvHienThi.AllowUserToDeleteRows = false;
            dgvHienThi.AutoGenerateKryptonColumns = false;
            dgvHienThi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHienThi.BorderStyle = BorderStyle.None;
            dgvHienThi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHienThi.Columns.AddRange(new DataGridViewColumn[] { CaLamID, TenCaLam, GioBatDau, GioKetThuc });
            dgvHienThi.Dock = DockStyle.Fill;
            dgvHienThi.Location = new Point(3, 23);
            dgvHienThi.MultiSelect = false;
            dgvHienThi.Name = "dgvHienThi";
            dgvHienThi.ReadOnly = true;
            dgvHienThi.RowHeadersWidth = 51;
            dgvHienThi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHienThi.Size = new Size(1576, 674);
            dgvHienThi.StateCommon.Background.Color1 = SystemColors.ButtonFace;
            dgvHienThi.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList;
            dgvHienThi.StateCommon.HeaderColumn.Back.Color1 = Color.FromArgb(45, 45, 166);
            dgvHienThi.StateCommon.HeaderColumn.Back.Color2 = Color.FromArgb(39, 39, 128);
            dgvHienThi.StateCommon.HeaderColumn.Content.Color1 = Color.White;
            dgvHienThi.StateCommon.HeaderColumn.Content.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dgvHienThi.StateCommon.HeaderColumn.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            dgvHienThi.StateCommon.HeaderColumn.Content.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            dgvHienThi.TabIndex = 3;
            // 
            // CaLamID
            // 
            CaLamID.DataPropertyName = "ID";
            CaLamID.HeaderText = "ID";
            CaLamID.MinimumWidth = 6;
            CaLamID.Name = "CaLamID";
            CaLamID.ReadOnly = true;
            // 
            // TenCaLam
            // 
            TenCaLam.DataPropertyName = "TenCaLam";
            TenCaLam.HeaderText = "Tên ca làm";
            TenCaLam.MinimumWidth = 6;
            TenCaLam.Name = "TenCaLam";
            TenCaLam.ReadOnly = true;
            // 
            // GioBatDau
            // 
            GioBatDau.DataPropertyName = "GioBatDau";
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            GioBatDau.DefaultCellStyle = dataGridViewCellStyle1;
            GioBatDau.HeaderText = "Giờ bắt đầu";
            GioBatDau.MinimumWidth = 6;
            GioBatDau.Name = "GioBatDau";
            GioBatDau.ReadOnly = true;
            // 
            // GioKetThuc
            // 
            GioKetThuc.DataPropertyName = "GioKetThuc";
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            GioKetThuc.DefaultCellStyle = dataGridViewCellStyle2;
            GioKetThuc.HeaderText = "Giờ kết thúc";
            GioKetThuc.MinimumWidth = 6;
            GioKetThuc.Name = "GioKetThuc";
            GioKetThuc.ReadOnly = true;
            // 
            // kryptonDataGridView1
            // 
            kryptonDataGridView1.AllowUserToAddRows = false;
            kryptonDataGridView1.AllowUserToDeleteRows = false;
            kryptonDataGridView1.AutoGenerateKryptonColumns = false;
            kryptonDataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            kryptonDataGridView1.BorderStyle = BorderStyle.None;
            kryptonDataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            kryptonDataGridView1.Dock = DockStyle.Fill;
            kryptonDataGridView1.Location = new Point(3, 23);
            kryptonDataGridView1.MultiSelect = false;
            kryptonDataGridView1.Name = "kryptonDataGridView1";
            kryptonDataGridView1.ReadOnly = true;
            kryptonDataGridView1.RowHeadersWidth = 51;
            kryptonDataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            kryptonDataGridView1.Size = new Size(1576, 674);
            kryptonDataGridView1.StateCommon.Background.Color1 = SystemColors.ButtonFace;
            kryptonDataGridView1.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList;
            kryptonDataGridView1.StateCommon.HeaderColumn.Back.Color1 = Color.FromArgb(45, 45, 166);
            kryptonDataGridView1.StateCommon.HeaderColumn.Back.Color2 = Color.FromArgb(39, 39, 128);
            kryptonDataGridView1.StateCommon.HeaderColumn.Content.Color1 = Color.White;
            kryptonDataGridView1.StateCommon.HeaderColumn.Content.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            kryptonDataGridView1.StateCommon.HeaderColumn.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            kryptonDataGridView1.StateCommon.HeaderColumn.Content.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            kryptonDataGridView1.TabIndex = 2;
            // 
            // kryptonToolStrip1
            // 
            kryptonToolStrip1.Font = new Font("Segoe UI", 9F);
            kryptonToolStrip1.ImageScalingSize = new Size(20, 20);
            kryptonToolStrip1.Items.AddRange(new ToolStripItem[] { btnSua, lblSua, btnLuu, lblLuu, btnHuyBo, lblThoat, btnThoat, toolStripLabel6, btnXuatExcel, toolStripLabel2 });
            kryptonToolStrip1.Location = new Point(0, 0);
            kryptonToolStrip1.Name = "kryptonToolStrip1";
            kryptonToolStrip1.Size = new Size(1582, 27);
            kryptonToolStrip1.TabIndex = 16;
            kryptonToolStrip1.Text = "kryptonToolStrip1";
            // 
            // errTimKiem
            // 
            errTimKiem.ContainerControl = this;
            // 
            // errGioBatDau
            // 
            errGioBatDau.ContainerControl = this;
            // 
            // errGioKetThuc
            // 
            errGioKetThuc.ContainerControl = this;
            // 
            // frmCaLam
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1582, 886);
            Controls.Add(splitContainer1);
            Controls.Add(kryptonToolStrip1);
            Font = new Font("Segoe UI", 9F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmCaLam";
            Text = "frmCaLam";
            Load += frmCaLam_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            grpTimKiem.ResumeLayout(false);
            grpTimKiem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picTimKiem).EndInit();
            ((System.ComponentModel.ISupportInitialize)picHuyTimKiem).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).EndInit();
            ((System.ComponentModel.ISupportInitialize)kryptonDataGridView1).EndInit();
            kryptonToolStrip1.ResumeLayout(false);
            kryptonToolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errTimKiem).EndInit();
            ((System.ComponentModel.ISupportInitialize)errGioBatDau).EndInit();
            ((System.ComponentModel.ISupportInitialize)errGioKetThuc).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStripButton btnXuatExcel;
        private ToolStripButton btnSua;
        private ToolStripLabel lblSua;
        private ToolStripButton btnXoa;
        private ToolStripLabel lblXoa;
        private ToolStripButton btnLuu;
        private ToolStripLabel lblLuu;
        private ToolStripLabel lblThem;
        private ToolStripButton btnHuyBo;
        private ToolStripButton btnThoat;
        private ToolStripLabel toolStripLabel6;
        private ToolStripLabel lblThoat;
        private ToolStripLabel toolStripLabel2;
        private ToolStripButton btnThem;
        private SplitContainer splitContainer1;
        private GroupBox grpTimKiem;
        private PictureBox picTimKiem;
        private Krypton.Toolkit.KryptonRadioButton radTenChuyenNganh;
        private PictureBox picHuyTimKiem;
        private Krypton.Toolkit.KryptonRadioButton radCaLamID;
        private Krypton.Toolkit.KryptonTextBox txtTimKiem;
        private GroupBox groupBox2;
        private Krypton.Toolkit.KryptonTextBox txtTenCaLam;
        private Krypton.Toolkit.KryptonLabel lblTenChuyenNganh;
        private GroupBox groupBox1;
        private Krypton.Toolkit.KryptonToolStrip kryptonToolStrip1;
        private ErrorProvider errTimKiem;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private Krypton.Toolkit.KryptonDateTimePicker kryton;
        private Krypton.Toolkit.KryptonDateTimePicker dtGioBatDau;
        private Krypton.Toolkit.KryptonDateTimePicker dtGioKetThuc;
        private Krypton.Toolkit.KryptonLabel kryptonLabel3;
        private Krypton.Toolkit.KryptonDataGridView kryptonDataGridView1;
        private Krypton.Toolkit.KryptonDataGridView dgvHienThi;
        private ErrorProvider errGioBatDau;
        private ErrorProvider errGioKetThuc;
        private Krypton.Toolkit.KryptonRadioButton radTenCaLam;
        private DataGridViewTextBoxColumn CaLamID;
        private DataGridViewTextBoxColumn TenCaLam;
        private DataGridViewTextBoxColumn GioBatDau;
        private DataGridViewTextBoxColumn GioKetThuc;
    }
}