namespace DO_AN_QLNS_TL.Forms
{
    partial class frmQuanHe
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmQuanHe));
            errTimKiem = new ErrorProvider(components);
            grpTimKiem = new GroupBox();
            picTimKiem = new PictureBox();
            radTenQuanHe = new Krypton.Toolkit.KryptonRadioButton();
            picHuyTimKiem = new PictureBox();
            radQuanHeID = new Krypton.Toolkit.KryptonRadioButton();
            txtTimKiem = new Krypton.Toolkit.KryptonTextBox();
            groupBox2 = new GroupBox();
            txtTenQuanHe = new Krypton.Toolkit.KryptonTextBox();
            lblTenQuanHe = new Krypton.Toolkit.KryptonLabel();
            groupBox1 = new GroupBox();
            dgvHienThi = new Krypton.Toolkit.KryptonDataGridView();
            QuanHeID = new DataGridViewTextBoxColumn();
            TenQuanHe = new DataGridViewTextBoxColumn();
            splitContainer1 = new SplitContainer();
            errTenQuanHe = new ErrorProvider(components);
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
            ((System.ComponentModel.ISupportInitialize)errTimKiem).BeginInit();
            grpTimKiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picTimKiem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHuyTimKiem).BeginInit();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errTenQuanHe).BeginInit();
            kryptonToolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // errTimKiem
            // 
            errTimKiem.ContainerControl = this;
            // 
            // grpTimKiem
            // 
            grpTimKiem.Controls.Add(picTimKiem);
            grpTimKiem.Controls.Add(radTenQuanHe);
            grpTimKiem.Controls.Add(picHuyTimKiem);
            grpTimKiem.Controls.Add(radQuanHeID);
            grpTimKiem.Controls.Add(txtTimKiem);
            grpTimKiem.Location = new Point(680, 25);
            grpTimKiem.Name = "grpTimKiem";
            grpTimKiem.Size = new Size(815, 83);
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
            // radTenQuanHe
            // 
            radTenQuanHe.Location = new Point(615, 34);
            radTenQuanHe.Name = "radTenQuanHe";
            radTenQuanHe.Size = new Size(215, 31);
            radTenQuanHe.TabIndex = 9;
            radTenQuanHe.Values.Text = "Theo tên quan hệ";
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
            // radQuanHeID
            // 
            radQuanHeID.Location = new Point(424, 34);
            radQuanHeID.Name = "radQuanHeID";
            radQuanHeID.Size = new Size(215, 31);
            radQuanHeID.TabIndex = 9;
            radQuanHeID.Values.Text = "Theo ID quan hệ";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(34, 36);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(265, 27);
            txtTimKiem.TabIndex = 8;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtTenQuanHe);
            groupBox2.Controls.Add(lblTenQuanHe);
            groupBox2.Location = new Point(103, 25);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(488, 83);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Tag = "theme";
            groupBox2.Text = "Thông tin quan hệ";
            // 
            // txtTenQuanHe
            // 
            txtTenQuanHe.Location = new Point(140, 36);
            txtTenQuanHe.Name = "txtTenQuanHe";
            txtTenQuanHe.Size = new Size(317, 27);
            txtTenQuanHe.TabIndex = 1;
            // 
            // lblTenQuanHe
            // 
            lblTenQuanHe.Location = new Point(20, 34);
            lblTenQuanHe.Name = "lblTenQuanHe";
            lblTenQuanHe.Size = new Size(156, 31);
            lblTenQuanHe.TabIndex = 0;
            lblTenQuanHe.Values.Text = "Tên quan hê (*):";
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
            groupBox1.Text = "Danh sách quan hệ";
            // 
            // dgvHienThi
            // 
            dgvHienThi.AllowUserToAddRows = false;
            dgvHienThi.AllowUserToDeleteRows = false;
            dgvHienThi.AutoGenerateKryptonColumns = false;
            dgvHienThi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHienThi.BorderStyle = BorderStyle.None;
            dgvHienThi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHienThi.Columns.AddRange(new DataGridViewColumn[] { QuanHeID, TenQuanHe });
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
            // QuanHeID
            // 
            QuanHeID.DataPropertyName = "ID";
            QuanHeID.HeaderText = "ID";
            QuanHeID.MinimumWidth = 6;
            QuanHeID.Name = "QuanHeID";
            QuanHeID.ReadOnly = true;
            // 
            // TenQuanHe
            // 
            TenQuanHe.DataPropertyName = "TenQuanHe";
            TenQuanHe.HeaderText = "Tên quan hệ";
            TenQuanHe.MinimumWidth = 6;
            TenQuanHe.Name = "TenQuanHe";
            TenQuanHe.ReadOnly = true;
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
            splitContainer1.TabIndex = 14;
            splitContainer1.Tag = "theme";
            // 
            // errTenQuanHe
            // 
            errTenQuanHe.ContainerControl = this;
            // 
            // kryptonToolStrip1
            // 
            kryptonToolStrip1.Font = new Font("Segoe UI", 9F);
            kryptonToolStrip1.ImageScalingSize = new Size(20, 20);
            kryptonToolStrip1.Items.AddRange(new ToolStripItem[] { btnThem, lblThem, btnSua, lblSua, btnXoa, lblXoa, btnLuu, lblLuu, btnHuyBo, lblThoat, btnThoat, toolStripLabel6, btnNhap, toolStripLabel1, btnXuatExcel, toolStripLabel2 });
            kryptonToolStrip1.Location = new Point(0, 0);
            kryptonToolStrip1.Name = "kryptonToolStrip1";
            kryptonToolStrip1.Size = new Size(1582, 27);
            kryptonToolStrip1.TabIndex = 15;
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
            // frmQuanHe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1582, 886);
            Controls.Add(splitContainer1);
            Controls.Add(kryptonToolStrip1);
            Font = new Font("Segoe UI", 9F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmQuanHe";
            Text = "frmQuanHe";
            Load += frmQuanHe_Load;
            ((System.ComponentModel.ISupportInitialize)errTimKiem).EndInit();
            grpTimKiem.ResumeLayout(false);
            grpTimKiem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picTimKiem).EndInit();
            ((System.ComponentModel.ISupportInitialize)picHuyTimKiem).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).EndInit();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)errTenQuanHe).EndInit();
            kryptonToolStrip1.ResumeLayout(false);
            kryptonToolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ErrorProvider errTimKiem;
        private SplitContainer splitContainer1;
        private GroupBox grpTimKiem;
        private PictureBox picTimKiem;
        private Krypton.Toolkit.KryptonRadioButton radTenQuanHe;
        private PictureBox picHuyTimKiem;
        private Krypton.Toolkit.KryptonRadioButton radQuanHeID;
        private Krypton.Toolkit.KryptonTextBox txtTimKiem;
        private GroupBox groupBox2;
        private Krypton.Toolkit.KryptonTextBox txtTenQuanHe;
        private Krypton.Toolkit.KryptonLabel lblTenQuanHe;
        private GroupBox groupBox1;
        private Krypton.Toolkit.KryptonDataGridView dgvHienThi;
        private DataGridViewTextBoxColumn QuanHeID;
        private DataGridViewTextBoxColumn TenQuanHe;
        private ErrorProvider errTenQuanHe;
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