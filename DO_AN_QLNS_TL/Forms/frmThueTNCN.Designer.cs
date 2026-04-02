namespace DO_AN_QLNS_TL.Forms
{
    partial class frmThueTNCN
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmThueTNCN));
            btnXuatExcel = new ToolStripButton();
            btnThem = new ToolStripButton();
            lblThem = new ToolStripLabel();
            btnSua = new ToolStripButton();
            lblSua = new ToolStripLabel();
            btnXoa = new ToolStripButton();
            lblXoa = new ToolStripLabel();
            btnLuu = new ToolStripButton();
            kryptonToolStrip1 = new Krypton.Toolkit.KryptonToolStrip();
            lblLuu = new ToolStripLabel();
            btnHuyBo = new ToolStripButton();
            lblThoat = new ToolStripLabel();
            btnThoat = new ToolStripButton();
            toolStripLabel6 = new ToolStripLabel();
            btnNhap = new ToolStripSplitButton();
            btnNhapExcel = new ToolStripMenuItem();
            btnTaiTemplate = new ToolStripMenuItem();
            toolStripLabel1 = new ToolStripLabel();
            toolStripLabel2 = new ToolStripLabel();
            errTimKiem = new ErrorProvider(components);
            splitContainer1 = new SplitContainer();
            grpTimKiem = new GroupBox();
            numTimKiem = new Krypton.Toolkit.KryptonNumericUpDown();
            radThueSuat = new Krypton.Toolkit.KryptonRadioButton();
            radThuNhapDen = new Krypton.Toolkit.KryptonRadioButton();
            picTimKiem = new PictureBox();
            radThuNhapTu = new Krypton.Toolkit.KryptonRadioButton();
            picHuyTimKiem = new PictureBox();
            groupBox2 = new GroupBox();
            numThueSuat = new Krypton.Toolkit.KryptonNumericUpDown();
            numThuNhapDen = new Krypton.Toolkit.KryptonNumericUpDown();
            numThuNhapTu = new Krypton.Toolkit.KryptonNumericUpDown();
            kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            lblDiaChi = new Krypton.Toolkit.KryptonLabel();
            lblTenPhongBan = new Krypton.Toolkit.KryptonLabel();
            groupBox1 = new GroupBox();
            dgvHienThi = new Krypton.Toolkit.KryptonDataGridView();
            ThueTNCNID = new DataGridViewTextBoxColumn();
            ThuNhapTu = new DataGridViewTextBoxColumn();
            ThuNhapDen = new DataGridViewTextBoxColumn();
            ThueSuat = new DataGridViewTextBoxColumn();
            errThuNhapTu = new ErrorProvider(components);
            errThueSuat = new ErrorProvider(components);
            errThuNhapDen = new ErrorProvider(components);
            kryptonToolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errTimKiem).BeginInit();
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
            ((System.ComponentModel.ISupportInitialize)errThuNhapTu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errThueSuat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errThuNhapDen).BeginInit();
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
            // btnThem
            // 
            btnThem.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnThem.Image = Properties.Resources.icon_thêm;
            btnThem.ImageTransparentColor = Color.Magenta;
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(29, 24);
            btnThem.Tag = "Them";
            btnThem.Text = "Thêm";
            btnThem.Click += btnThem_Click;
            // 
            // lblThem
            // 
            lblThem.Name = "lblThem";
            lblThem.Size = new Size(46, 24);
            lblThem.Tag = "Them";
            lblThem.Text = "Thêm";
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
            // btnXoa
            // 
            btnXoa.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnXoa.Image = Properties.Resources.xóa;
            btnXoa.ImageTransparentColor = Color.Magenta;
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(29, 24);
            btnXoa.Tag = "Xoa";
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;
            // 
            // lblXoa
            // 
            lblXoa.Name = "lblXoa";
            lblXoa.Size = new Size(35, 24);
            lblXoa.Tag = "Xoa";
            lblXoa.Text = "Xóa";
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
            // kryptonToolStrip1
            // 
            kryptonToolStrip1.Font = new Font("Segoe UI", 9F);
            kryptonToolStrip1.ImageScalingSize = new Size(20, 20);
            kryptonToolStrip1.Items.AddRange(new ToolStripItem[] { btnThem, lblThem, btnSua, lblSua, btnXoa, lblXoa, btnLuu, lblLuu, btnHuyBo, lblThoat, btnThoat, toolStripLabel6, btnNhap, toolStripLabel1, btnXuatExcel, toolStripLabel2 });
            kryptonToolStrip1.Location = new Point(0, 0);
            kryptonToolStrip1.Name = "kryptonToolStrip1";
            kryptonToolStrip1.Size = new Size(1582, 27);
            kryptonToolStrip1.TabIndex = 16;
            kryptonToolStrip1.Text = "kryptonToolStrip1";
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
            btnThoat.Click += btnThoat_Click;
            // 
            // toolStripLabel6
            // 
            toolStripLabel6.Name = "toolStripLabel6";
            toolStripLabel6.Size = new Size(47, 24);
            toolStripLabel6.Text = "Thoát";
            // 
            // btnNhap
            // 
            btnNhap.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnNhap.DropDownItems.AddRange(new ToolStripItem[] { btnNhapExcel, btnTaiTemplate });
            btnNhap.Image = Properties.Resources.nhập_icon;
            btnNhap.ImageTransparentColor = Color.Magenta;
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(39, 24);
            btnNhap.Tag = "Khac";
            btnNhap.Text = "Nhập Excel";
            // 
            // btnNhapExcel
            // 
            btnNhapExcel.Name = "btnNhapExcel";
            btnNhapExcel.Size = new Size(176, 26);
            btnNhapExcel.Text = "Nhập file";
            btnNhapExcel.Click += btnNhapExcel_Click;
            // 
            // btnTaiTemplate
            // 
            btnTaiTemplate.Name = "btnTaiTemplate";
            btnTaiTemplate.Size = new Size(176, 26);
            btnTaiTemplate.Text = "Tải template";
            btnTaiTemplate.Click += btnTaiTemplate_Click;
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new Size(83, 24);
            toolStripLabel1.Tag = "Khac";
            toolStripLabel1.Text = "Nhập Excel";
            // 
            // toolStripLabel2
            // 
            toolStripLabel2.Name = "toolStripLabel2";
            toolStripLabel2.Size = new Size(77, 24);
            toolStripLabel2.Tag = "Khac";
            toolStripLabel2.Text = "Xuất Excel";
            // 
            // errTimKiem
            // 
            errTimKiem.ContainerControl = this;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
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
            splitContainer1.Size = new Size(1582, 886);
            splitContainer1.SplitterDistance = 140;
            splitContainer1.TabIndex = 15;
            splitContainer1.Tag = "theme";
            // 
            // grpTimKiem
            // 
            grpTimKiem.Controls.Add(numTimKiem);
            grpTimKiem.Controls.Add(radThueSuat);
            grpTimKiem.Controls.Add(radThuNhapDen);
            grpTimKiem.Controls.Add(picTimKiem);
            grpTimKiem.Controls.Add(radThuNhapTu);
            grpTimKiem.Controls.Add(picHuyTimKiem);
            grpTimKiem.Location = new Point(869, 44);
            grpTimKiem.Name = "grpTimKiem";
            grpTimKiem.Size = new Size(695, 83);
            grpTimKiem.TabIndex = 10;
            grpTimKiem.TabStop = false;
            grpTimKiem.Tag = "theme";
            grpTimKiem.Text = "Tìm kiếm";
            // 
            // numTimKiem
            // 
            numTimKiem.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numTimKiem.Location = new Point(15, 36);
            numTimKiem.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numTimKiem.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numTimKiem.Name = "numTimKiem";
            numTimKiem.Size = new Size(120, 26);
            numTimKiem.TabIndex = 12;
            numTimKiem.ThousandsSeparator = true;
            numTimKiem.Value = new decimal(new int[] { 0, 0, 0, 0 });
            // 
            // radThueSuat
            // 
            radThueSuat.Location = new Point(563, 34);
            radThueSuat.Name = "radThueSuat";
            radThueSuat.Size = new Size(215, 31);
            radThueSuat.TabIndex = 9;
            radThueSuat.Values.Text = "Theo thuế suất";
            // 
            // radThuNhapDen
            // 
            radThuNhapDen.Location = new Point(404, 34);
            radThuNhapDen.Name = "radThuNhapDen";
            radThuNhapDen.Size = new Size(215, 31);
            radThuNhapDen.TabIndex = 9;
            radThuNhapDen.Values.Text = "Theo thu nhập đến";
            // 
            // picTimKiem
            // 
            picTimKiem.Image = Properties.Resources.icon_tìm_kiếm;
            picTimKiem.Location = new Point(172, 36);
            picTimKiem.Name = "picTimKiem";
            picTimKiem.Size = new Size(26, 26);
            picTimKiem.SizeMode = PictureBoxSizeMode.Zoom;
            picTimKiem.TabIndex = 10;
            picTimKiem.TabStop = false;
            picTimKiem.Click += picTimKiem_Click;
            picTimKiem.MouseEnter += picTimKiem_MouseEnter;
            picTimKiem.MouseLeave += picTimKiem_MouseLeave;
            // 
            // radThuNhapTu
            // 
            radThuNhapTu.Location = new Point(254, 34);
            radThuNhapTu.Name = "radThuNhapTu";
            radThuNhapTu.Size = new Size(215, 31);
            radThuNhapTu.TabIndex = 9;
            radThuNhapTu.Values.Text = "Theo thu nhập từ";
            // 
            // picHuyTimKiem
            // 
            picHuyTimKiem.Image = Properties.Resources.xóa_tìm_kiếm;
            picHuyTimKiem.Location = new Point(208, 36);
            picHuyTimKiem.Name = "picHuyTimKiem";
            picHuyTimKiem.Size = new Size(26, 26);
            picHuyTimKiem.SizeMode = PictureBoxSizeMode.Zoom;
            picHuyTimKiem.TabIndex = 11;
            picHuyTimKiem.TabStop = false;
            picHuyTimKiem.Click += picHuyTimKiem_Click;
            picHuyTimKiem.MouseEnter += picHuyTimKiem_MouseEnter;
            picHuyTimKiem.MouseLeave += picHuyTimKiem_MouseLeave;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(numThueSuat);
            groupBox2.Controls.Add(numThuNhapDen);
            groupBox2.Controls.Add(numThuNhapTu);
            groupBox2.Controls.Add(kryptonLabel1);
            groupBox2.Controls.Add(lblDiaChi);
            groupBox2.Controls.Add(lblTenPhongBan);
            groupBox2.Location = new Point(12, 44);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(805, 83);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Tag = "theme";
            groupBox2.Text = "Thông tin thuế thu nhập cá nhân";
            // 
            // numThueSuat
            // 
            numThueSuat.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numThueSuat.Location = new Point(655, 36);
            numThueSuat.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numThueSuat.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numThueSuat.Name = "numThueSuat";
            numThueSuat.Size = new Size(120, 26);
            numThueSuat.TabIndex = 12;
            numThueSuat.ThousandsSeparator = true;
            numThueSuat.Value = new decimal(new int[] { 0, 0, 0, 0 });
            // 
            // numThuNhapDen
            // 
            numThuNhapDen.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numThuNhapDen.Location = new Point(410, 36);
            numThuNhapDen.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numThuNhapDen.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numThuNhapDen.Name = "numThuNhapDen";
            numThuNhapDen.Size = new Size(120, 26);
            numThuNhapDen.TabIndex = 12;
            numThuNhapDen.ThousandsSeparator = true;
            numThuNhapDen.Value = new decimal(new int[] { 0, 0, 0, 0 });
            // 
            // numThuNhapTu
            // 
            numThuNhapTu.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numThuNhapTu.Location = new Point(136, 36);
            numThuNhapTu.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numThuNhapTu.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numThuNhapTu.Name = "numThuNhapTu";
            numThuNhapTu.Size = new Size(120, 26);
            numThuNhapTu.TabIndex = 12;
            numThuNhapTu.ThousandsSeparator = true;
            numThuNhapTu.Value = new decimal(new int[] { 0, 0, 0, 0 });
            // 
            // kryptonLabel1
            // 
            kryptonLabel1.Location = new Point(553, 34);
            kryptonLabel1.Name = "kryptonLabel1";
            kryptonLabel1.Size = new Size(136, 31);
            kryptonLabel1.TabIndex = 0;
            kryptonLabel1.Values.Text = "Thuế suất (*):";
            // 
            // lblDiaChi
            // 
            lblDiaChi.Location = new Point(276, 34);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Size = new Size(136, 31);
            lblDiaChi.TabIndex = 0;
            lblDiaChi.Values.Text = "Thu nhập đến (*):";
            // 
            // lblTenPhongBan
            // 
            lblTenPhongBan.Location = new Point(17, 34);
            lblTenPhongBan.Name = "lblTenPhongBan";
            lblTenPhongBan.Size = new Size(139, 31);
            lblTenPhongBan.TabIndex = 0;
            lblTenPhongBan.Values.Text = "Thu nhập từ (*):";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvHienThi);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1582, 742);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Tag = "theme";
            groupBox1.Text = "Danh sách thuế thu nhập cá nhân";
            // 
            // dgvHienThi
            // 
            dgvHienThi.AllowUserToAddRows = false;
            dgvHienThi.AllowUserToDeleteRows = false;
            dgvHienThi.AutoGenerateKryptonColumns = false;
            dgvHienThi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHienThi.BorderStyle = BorderStyle.None;
            dgvHienThi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHienThi.Columns.AddRange(new DataGridViewColumn[] { ThueTNCNID, ThuNhapTu, ThuNhapDen, ThueSuat });
            dgvHienThi.Dock = DockStyle.Fill;
            dgvHienThi.Location = new Point(3, 23);
            dgvHienThi.MultiSelect = false;
            dgvHienThi.Name = "dgvHienThi";
            dgvHienThi.ReadOnly = true;
            dgvHienThi.RowHeadersWidth = 51;
            dgvHienThi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHienThi.Size = new Size(1576, 716);
            dgvHienThi.StateCommon.Background.Color1 = SystemColors.ButtonFace;
            dgvHienThi.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList;
            dgvHienThi.StateCommon.HeaderColumn.Back.Color1 = Color.FromArgb(45, 45, 166);
            dgvHienThi.StateCommon.HeaderColumn.Back.Color2 = Color.FromArgb(39, 39, 128);
            dgvHienThi.StateCommon.HeaderColumn.Content.Color1 = Color.White;
            dgvHienThi.StateCommon.HeaderColumn.Content.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dgvHienThi.StateCommon.HeaderColumn.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            dgvHienThi.StateCommon.HeaderColumn.Content.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            dgvHienThi.TabIndex = 2;
            // 
            // ThueTNCNID
            // 
            ThueTNCNID.DataPropertyName = "ID";
            ThueTNCNID.HeaderText = "ID";
            ThueTNCNID.MinimumWidth = 6;
            ThueTNCNID.Name = "ThueTNCNID";
            ThueTNCNID.ReadOnly = true;
            // 
            // ThuNhapTu
            // 
            ThuNhapTu.DataPropertyName = "ThuNhapTu";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.Format = "N0";
            ThuNhapTu.DefaultCellStyle = dataGridViewCellStyle1;
            ThuNhapTu.HeaderText = "Thu nhập từ";
            ThuNhapTu.MinimumWidth = 6;
            ThuNhapTu.Name = "ThuNhapTu";
            ThuNhapTu.ReadOnly = true;
            // 
            // ThuNhapDen
            // 
            ThuNhapDen.DataPropertyName = "ThuNhapDen";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Format = "N0";
            ThuNhapDen.DefaultCellStyle = dataGridViewCellStyle2;
            ThuNhapDen.HeaderText = "Thu nhập đến";
            ThuNhapDen.MinimumWidth = 6;
            ThuNhapDen.Name = "ThuNhapDen";
            ThuNhapDen.ReadOnly = true;
            // 
            // ThueSuat
            // 
            ThueSuat.DataPropertyName = "ThueSuat";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Format = "P2";
            ThueSuat.DefaultCellStyle = dataGridViewCellStyle3;
            ThueSuat.HeaderText = "Thuế suất";
            ThueSuat.MinimumWidth = 6;
            ThueSuat.Name = "ThueSuat";
            ThueSuat.ReadOnly = true;
            // 
            // errThuNhapTu
            // 
            errThuNhapTu.ContainerControl = this;
            // 
            // errThueSuat
            // 
            errThueSuat.ContainerControl = this;
            // 
            // errThuNhapDen
            // 
            errThuNhapDen.ContainerControl = this;
            // 
            // frmThueTNCN
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1582, 886);
            Controls.Add(kryptonToolStrip1);
            Controls.Add(splitContainer1);
            Font = new Font("Segoe UI", 9F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmThueTNCN";
            Text = "frmThueTNCN";
            Load += frmThueTNCN_Load;
            kryptonToolStrip1.ResumeLayout(false);
            kryptonToolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errTimKiem).EndInit();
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
            ((System.ComponentModel.ISupportInitialize)errThuNhapTu).EndInit();
            ((System.ComponentModel.ISupportInitialize)errThueSuat).EndInit();
            ((System.ComponentModel.ISupportInitialize)errThuNhapDen).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStripButton btnXuatExcel;
        private ToolStripButton btnThem;
        private ToolStripLabel lblThem;
        private ToolStripButton btnSua;
        private ToolStripLabel lblSua;
        private ToolStripButton btnXoa;
        private ToolStripLabel lblXoa;
        private ToolStripButton btnLuu;
        private Krypton.Toolkit.KryptonToolStrip kryptonToolStrip1;
        private ToolStripLabel lblLuu;
        private ToolStripButton btnHuyBo;
        private ToolStripLabel lblThoat;
        private ToolStripButton btnThoat;
        private ToolStripLabel toolStripLabel6;
        private ToolStripSplitButton btnNhap;
        private ToolStripMenuItem btnNhapExcel;
        private ToolStripMenuItem btnTaiTemplate;
        private ToolStripLabel toolStripLabel1;
        private ToolStripLabel toolStripLabel2;
        private ErrorProvider errTimKiem;
        private SplitContainer splitContainer1;
        private GroupBox grpTimKiem;
        private Krypton.Toolkit.KryptonRadioButton radThuNhapDen;
        private PictureBox picTimKiem;
        private Krypton.Toolkit.KryptonRadioButton radThuNhapTu;
        private PictureBox picHuyTimKiem;
        private GroupBox groupBox2;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonLabel lblDiaChi;
        private Krypton.Toolkit.KryptonLabel lblTenPhongBan;
        private GroupBox groupBox1;
        private DataGridViewTextBoxColumn PhongBanID;
        private DataGridViewTextBoxColumn TenPhongBan;
        private DataGridViewTextBoxColumn DiaChi;
        private ErrorProvider errDiaChi;
        private ErrorProvider errThuNhapTu;
        private Krypton.Toolkit.KryptonNumericUpDown numTimKiem;
        private Krypton.Toolkit.KryptonNumericUpDown numThueSuat;
        private Krypton.Toolkit.KryptonNumericUpDown numThuNhapDen;
        private Krypton.Toolkit.KryptonNumericUpDown numThuNhapTu;
        private Krypton.Toolkit.KryptonRadioButton radThueSuat;
        private ErrorProvider errThueSuat;
        private ErrorProvider errThuNhapDen;
        private Krypton.Toolkit.KryptonDataGridView dgvHienThi;
        private DataGridViewTextBoxColumn ThueTNCNID;
        private DataGridViewTextBoxColumn ThuNhapTu;
        private DataGridViewTextBoxColumn ThuNhapDen;
        private DataGridViewTextBoxColumn ThueSuat;
    }
}