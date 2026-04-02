namespace DO_AN_QLNS_TL.Forms
{
    partial class frmLoaiBangCap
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLoaiBangCap));
            errTenLoaiBangCap = new ErrorProvider(components);
            dgvHienThi = new Krypton.Toolkit.KryptonDataGridView();
            LoaiBangCapID = new DataGridViewTextBoxColumn();
            TenLoaiBangCap = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            txtTenLoaiBangCap = new Krypton.Toolkit.KryptonTextBox();
            lblTenLoaiBangCap = new Krypton.Toolkit.KryptonLabel();
            groupBox2 = new GroupBox();
            picTimKiem = new PictureBox();
            radTenLoaiBangCap = new Krypton.Toolkit.KryptonRadioButton();
            picHuyTimKiem = new PictureBox();
            radLoaiBangCapID = new Krypton.Toolkit.KryptonRadioButton();
            txtTimKiem = new Krypton.Toolkit.KryptonTextBox();
            grpTimKiem = new GroupBox();
            splitContainer1 = new SplitContainer();
            errTimKiem = new ErrorProvider(components);
            kryptonToolStrip1 = new Krypton.Toolkit.KryptonToolStrip();
            btnThem = new ToolStripButton();
            lblThem = new ToolStripLabel();
            btnSua = new ToolStripButton();
            lblSua = new ToolStripLabel();
            btnXoa = new ToolStripButton();
            lblXoa = new ToolStripLabel();
            btnLuu = new ToolStripButton();
            lblLuu = new ToolStripLabel();
            btnHuyBo = new ToolStripButton();
            lblThoat = new ToolStripLabel();
            btnThoat = new ToolStripButton();
            toolStripLabel6 = new ToolStripLabel();
            btnNhap = new ToolStripSplitButton();
            btnNhapExcel = new ToolStripMenuItem();
            btnTaiTemplate = new ToolStripMenuItem();
            toolStripLabel1 = new ToolStripLabel();
            btnXuatExcel = new ToolStripButton();
            toolStripLabel2 = new ToolStripLabel();
            ((System.ComponentModel.ISupportInitialize)errTenLoaiBangCap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picTimKiem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHuyTimKiem).BeginInit();
            grpTimKiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errTimKiem).BeginInit();
            kryptonToolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // errTenLoaiBangCap
            // 
            errTenLoaiBangCap.ContainerControl = this;
            // 
            // dgvHienThi
            // 
            dgvHienThi.AllowUserToAddRows = false;
            dgvHienThi.AllowUserToDeleteRows = false;
            dgvHienThi.AutoGenerateKryptonColumns = false;
            dgvHienThi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHienThi.BorderStyle = BorderStyle.None;
            dgvHienThi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHienThi.Columns.AddRange(new DataGridViewColumn[] { LoaiBangCapID, TenLoaiBangCap });
            dgvHienThi.Dock = DockStyle.Fill;
            dgvHienThi.Location = new Point(3, 23);
            dgvHienThi.MultiSelect = false;
            dgvHienThi.Name = "dgvHienThi";
            dgvHienThi.ReadOnly = true;
            dgvHienThi.RowHeadersWidth = 51;
            dgvHienThi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHienThi.Size = new Size(1576, 693);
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
            // LoaiBangCapID
            // 
            LoaiBangCapID.DataPropertyName = "ID";
            LoaiBangCapID.HeaderText = "ID";
            LoaiBangCapID.MinimumWidth = 6;
            LoaiBangCapID.Name = "LoaiBangCapID";
            LoaiBangCapID.ReadOnly = true;
            // 
            // TenLoaiBangCap
            // 
            TenLoaiBangCap.DataPropertyName = "TenLoaiBangCap";
            TenLoaiBangCap.HeaderText = "Tên loại bằng cấp";
            TenLoaiBangCap.MinimumWidth = 6;
            TenLoaiBangCap.Name = "TenLoaiBangCap";
            TenLoaiBangCap.ReadOnly = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvHienThi);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1582, 719);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Tag = "theme";
            groupBox1.Text = "Danh sách loại bằng cấp";
            // 
            // txtTenLoaiBangCap
            // 
            txtTenLoaiBangCap.Location = new Point(179, 36);
            txtTenLoaiBangCap.Name = "txtTenLoaiBangCap";
            txtTenLoaiBangCap.Size = new Size(278, 27);
            txtTenLoaiBangCap.TabIndex = 1;
            // 
            // lblTenLoaiBangCap
            // 
            lblTenLoaiBangCap.Location = new Point(20, 34);
            lblTenLoaiBangCap.Name = "lblTenLoaiBangCap";
            lblTenLoaiBangCap.Size = new Size(156, 31);
            lblTenLoaiBangCap.TabIndex = 0;
            lblTenLoaiBangCap.Values.Text = "Tên loại bằng cấp (*):";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtTenLoaiBangCap);
            groupBox2.Controls.Add(lblTenLoaiBangCap);
            groupBox2.Location = new Point(103, 25);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(488, 83);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Tag = "theme";
            groupBox2.Text = "Thông tin loại bằng cấp";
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
            // radTenLoaiBangCap
            // 
            radTenLoaiBangCap.Location = new Point(615, 34);
            radTenLoaiBangCap.Name = "radTenLoaiBangCap";
            radTenLoaiBangCap.Size = new Size(215, 31);
            radTenLoaiBangCap.TabIndex = 9;
            radTenLoaiBangCap.Values.Text = "Theo tên loại bằng cấp";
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
            // radLoaiBangCapID
            // 
            radLoaiBangCapID.Location = new Point(424, 34);
            radLoaiBangCapID.Name = "radLoaiBangCapID";
            radLoaiBangCapID.Size = new Size(215, 31);
            radLoaiBangCapID.TabIndex = 9;
            radLoaiBangCapID.Values.Text = "Theo ID loại bằng cấp";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(34, 36);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(265, 27);
            txtTimKiem.TabIndex = 8;
            // 
            // grpTimKiem
            // 
            grpTimKiem.Controls.Add(picTimKiem);
            grpTimKiem.Controls.Add(radTenLoaiBangCap);
            grpTimKiem.Controls.Add(picHuyTimKiem);
            grpTimKiem.Controls.Add(radLoaiBangCapID);
            grpTimKiem.Controls.Add(txtTimKiem);
            grpTimKiem.Location = new Point(680, 25);
            grpTimKiem.Name = "grpTimKiem";
            grpTimKiem.Size = new Size(815, 83);
            grpTimKiem.TabIndex = 10;
            grpTimKiem.TabStop = false;
            grpTimKiem.Tag = "theme";
            grpTimKiem.Text = "Tìm kiếm";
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
            splitContainer1.SplitterDistance = 136;
            splitContainer1.TabIndex = 12;
            splitContainer1.Tag = "theme";
            // 
            // errTimKiem
            // 
            errTimKiem.ContainerControl = this;
            // 
            // kryptonToolStrip1
            // 
            kryptonToolStrip1.Font = new Font("Segoe UI", 9F);
            kryptonToolStrip1.ImageScalingSize = new Size(20, 20);
            kryptonToolStrip1.Items.AddRange(new ToolStripItem[] { btnThem, lblThem, btnSua, lblSua, btnXoa, lblXoa, btnLuu, lblLuu, btnHuyBo, lblThoat, btnThoat, toolStripLabel6, btnNhap, toolStripLabel1, btnXuatExcel, toolStripLabel2 });
            kryptonToolStrip1.Location = new Point(0, 0);
            kryptonToolStrip1.Name = "kryptonToolStrip1";
            kryptonToolStrip1.Size = new Size(1582, 27);
            kryptonToolStrip1.TabIndex = 14;
            kryptonToolStrip1.Text = "kryptonToolStrip1";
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
            btnNhap.Click += btnNhapExcel_Click;
            // 
            // btnNhapExcel
            // 
            btnNhapExcel.Name = "btnNhapExcel";
            btnNhapExcel.Size = new Size(176, 26);
            btnNhapExcel.Text = "Nhập file";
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
            // toolStripLabel2
            // 
            toolStripLabel2.Name = "toolStripLabel2";
            toolStripLabel2.Size = new Size(77, 24);
            toolStripLabel2.Tag = "Khac";
            toolStripLabel2.Text = "Xuất Excel";
            // 
            // frmLoaiBangCap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1582, 886);
            Controls.Add(splitContainer1);
            Controls.Add(kryptonToolStrip1);
            Font = new Font("Segoe UI", 9F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmLoaiBangCap";
            Text = "frmLoaiBangCap";
            Load += frmLoaiBangCap_Load;
            ((System.ComponentModel.ISupportInitialize)errTenLoaiBangCap).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picTimKiem).EndInit();
            ((System.ComponentModel.ISupportInitialize)picHuyTimKiem).EndInit();
            grpTimKiem.ResumeLayout(false);
            grpTimKiem.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)errTimKiem).EndInit();
            kryptonToolStrip1.ResumeLayout(false);
            kryptonToolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ErrorProvider errTenLoaiBangCap;
        private SplitContainer splitContainer1;
        private GroupBox grpTimKiem;
        private PictureBox picTimKiem;
        private Krypton.Toolkit.KryptonRadioButton radTenLoaiBangCap;
        private PictureBox picHuyTimKiem;
        private Krypton.Toolkit.KryptonRadioButton radLoaiBangCapID;
        private Krypton.Toolkit.KryptonTextBox txtTimKiem;
        private GroupBox groupBox2;
        private Krypton.Toolkit.KryptonTextBox txtTenLoaiBangCap;
        private Krypton.Toolkit.KryptonLabel lblTenLoaiBangCap;
        private GroupBox groupBox1;
        private Krypton.Toolkit.KryptonDataGridView dgvHienThi;
        private ErrorProvider errTimKiem;
        private DataGridViewTextBoxColumn LoaiBangCapID;
        private DataGridViewTextBoxColumn TenLoaiBangCap;
        private Krypton.Toolkit.KryptonToolStrip kryptonToolStrip1;
        private ToolStripButton btnThem;
        private ToolStripLabel lblThem;
        private ToolStripButton btnSua;
        private ToolStripLabel lblSua;
        private ToolStripButton btnXoa;
        private ToolStripLabel lblXoa;
        private ToolStripButton btnLuu;
        private ToolStripLabel lblLuu;
        private ToolStripButton btnHuyBo;
        private ToolStripLabel lblThoat;
        private ToolStripButton btnThoat;
        private ToolStripLabel toolStripLabel6;
        private ToolStripSplitButton btnNhap;
        private ToolStripMenuItem btnNhapExcel;
        private ToolStripMenuItem btnTaiTemplate;
        private ToolStripLabel toolStripLabel1;
        private ToolStripButton btnXuatExcel;
        private ToolStripLabel toolStripLabel2;
    }
}