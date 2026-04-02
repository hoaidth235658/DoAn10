namespace DO_AN_QLNS_TL.Forms
{
    partial class frmChamCong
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmChamCong));
            btnXuatExcel = new ToolStripButton();
            btnXoa = new ToolStripButton();
            lblXoa = new ToolStripLabel();
            btnHuyBo = new ToolStripButton();
            btnThoat = new ToolStripButton();
            toolStripLabel6 = new ToolStripLabel();
            lblThoat = new ToolStripLabel();
            toolStripLabel2 = new ToolStripLabel();
            groupBox1 = new GroupBox();
            dgvHienThi = new Krypton.Toolkit.KryptonDataGridView();
            splitContainer1 = new SplitContainer();
            grpTimKiem = new GroupBox();
            picTimKiem = new PictureBox();
            radTenNhanVien = new Krypton.Toolkit.KryptonRadioButton();
            picHuyTimKiem = new PictureBox();
            radMaNhanVien = new Krypton.Toolkit.KryptonRadioButton();
            txtTimKiem = new Krypton.Toolkit.KryptonTextBox();
            groupBox2 = new GroupBox();
            cboThang = new Krypton.Toolkit.KryptonComboBox();
            cboNam = new Krypton.Toolkit.KryptonComboBox();
            lblThang = new Krypton.Toolkit.KryptonLabel();
            lblNam = new Krypton.Toolkit.KryptonLabel();
            kryptonToolStrip1 = new Krypton.Toolkit.KryptonToolStrip();
            errTenChuyenNganh = new ErrorProvider(components);
            errTimKiem = new ErrorProvider(components);
            toolTip = new ToolTip(components);
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            grpTimKiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picTimKiem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHuyTimKiem).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cboThang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cboNam).BeginInit();
            kryptonToolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errTenChuyenNganh).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errTimKiem).BeginInit();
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
            groupBox1.Text = "Danh sách chấm công";
            // 
            // dgvHienThi
            // 
            dgvHienThi.AllowUserToAddRows = false;
            dgvHienThi.AllowUserToDeleteRows = false;
            dgvHienThi.AutoGenerateKryptonColumns = false;
            dgvHienThi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvHienThi.BorderStyle = BorderStyle.None;
            dgvHienThi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHienThi.Dock = DockStyle.Fill;
            dgvHienThi.Location = new Point(3, 23);
            dgvHienThi.MultiSelect = false;
            dgvHienThi.Name = "dgvHienThi";
            dgvHienThi.ReadOnly = true;
            dgvHienThi.RowHeadersWidth = 51;
            dgvHienThi.SelectionMode = DataGridViewSelectionMode.CellSelect;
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
            dgvHienThi.CellClick += dgvHienThi_CellClick;
            dgvHienThi.CellDoubleClick += dgvHienThi_CellDoubleClick;
            dgvHienThi.Paint += dgvHienThi_Paint;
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
            splitContainer1.SplitterDistance = 126;
            splitContainer1.TabIndex = 15;
            splitContainer1.Tag = "theme";
            // 
            // grpTimKiem
            // 
            grpTimKiem.Controls.Add(picTimKiem);
            grpTimKiem.Controls.Add(radTenNhanVien);
            grpTimKiem.Controls.Add(picHuyTimKiem);
            grpTimKiem.Controls.Add(radMaNhanVien);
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
            // radTenNhanVien
            // 
            radTenNhanVien.Location = new Point(615, 34);
            radTenNhanVien.Name = "radTenNhanVien";
            radTenNhanVien.Size = new Size(215, 31);
            radTenNhanVien.TabIndex = 9;
            radTenNhanVien.Values.Text = "Theo tên nhân viên";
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
            // radMaNhanVien
            // 
            radMaNhanVien.Location = new Point(424, 34);
            radMaNhanVien.Name = "radMaNhanVien";
            radMaNhanVien.Size = new Size(215, 31);
            radMaNhanVien.TabIndex = 9;
            radMaNhanVien.Values.Text = "Theo mã nhân viên";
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
            groupBox2.Controls.Add(cboThang);
            groupBox2.Controls.Add(cboNam);
            groupBox2.Controls.Add(lblThang);
            groupBox2.Controls.Add(lblNam);
            groupBox2.Location = new Point(103, 25);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(488, 83);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Tag = "theme";
            groupBox2.Text = "Thông tin chấm công";
            // 
            // cboThang
            // 
            cboThang.DropDownWidth = 122;
            cboThang.Enabled = false;
            cboThang.Location = new Point(339, 36);
            cboThang.Name = "cboThang";
            cboThang.Size = new Size(122, 26);
            cboThang.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboThang.TabIndex = 3;
            // 
            // cboNam
            // 
            cboNam.DropDownWidth = 122;
            cboNam.Enabled = false;
            cboNam.Location = new Point(107, 36);
            cboNam.Name = "cboNam";
            cboNam.Size = new Size(122, 26);
            cboNam.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboNam.TabIndex = 3;
            // 
            // lblThang
            // 
            lblThang.Location = new Point(256, 34);
            lblThang.Name = "lblThang";
            lblThang.Size = new Size(160, 31);
            lblThang.TabIndex = 0;
            lblThang.Values.Text = "Tháng (*):";
            // 
            // lblNam
            // 
            lblNam.Location = new Point(29, 34);
            lblNam.Name = "lblNam";
            lblNam.Size = new Size(160, 31);
            lblNam.TabIndex = 0;
            lblNam.Values.Text = "Năm (*):";
            // 
            // kryptonToolStrip1
            // 
            kryptonToolStrip1.Font = new Font("Segoe UI", 9F);
            kryptonToolStrip1.ImageScalingSize = new Size(20, 20);
            kryptonToolStrip1.Items.AddRange(new ToolStripItem[] { btnXoa, lblXoa, btnHuyBo, lblThoat, btnThoat, toolStripLabel6, btnXuatExcel, toolStripLabel2 });
            kryptonToolStrip1.Location = new Point(0, 0);
            kryptonToolStrip1.Name = "kryptonToolStrip1";
            kryptonToolStrip1.Size = new Size(1582, 27);
            kryptonToolStrip1.TabIndex = 16;
            kryptonToolStrip1.Text = "kryptonToolStrip1";
            // 
            // errTenChuyenNganh
            // 
            errTenChuyenNganh.ContainerControl = this;
            // 
            // errTimKiem
            // 
            errTimKiem.ContainerControl = this;
            // 
            // toolTip
            // 
            toolTip.AutoPopDelay = 5000;
            toolTip.InitialDelay = 200;
            toolTip.IsBalloon = true;
            toolTip.ReshowDelay = 200;
            toolTip.ToolTipIcon = ToolTipIcon.Info;
            toolTip.ToolTipTitle = "Chi tiết ngày công";
            // 
            // frmChamCong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1582, 886);
            Controls.Add(splitContainer1);
            Controls.Add(kryptonToolStrip1);
            Font = new Font("Segoe UI", 9F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmChamCong";
            Text = "frmChamCong";
            Load += frmChamCong_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).EndInit();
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
            ((System.ComponentModel.ISupportInitialize)cboThang).EndInit();
            ((System.ComponentModel.ISupportInitialize)cboNam).EndInit();
            kryptonToolStrip1.ResumeLayout(false);
            kryptonToolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errTenChuyenNganh).EndInit();
            ((System.ComponentModel.ISupportInitialize)errTimKiem).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStripButton btnXuatExcel;
        private ToolStripButton btnXoa;
        private ToolStripLabel lblXoa;
        private ToolStripButton btnHuyBo;
        private ToolStripButton btnThoat;
        private ToolStripLabel toolStripLabel6;
        private ToolStripLabel lblThoat;
        private ToolStripLabel toolStripLabel2;
        private GroupBox groupBox1;
        private Krypton.Toolkit.KryptonDataGridView dgvHienThi;
        private SplitContainer splitContainer1;
        private GroupBox grpTimKiem;
        private PictureBox picTimKiem;
        private Krypton.Toolkit.KryptonRadioButton radTenNhanVien;
        private PictureBox picHuyTimKiem;
        private Krypton.Toolkit.KryptonRadioButton radMaNhanVien;
        private Krypton.Toolkit.KryptonTextBox txtTimKiem;
        private GroupBox groupBox2;
        private Krypton.Toolkit.KryptonLabel lblNam;
        private Krypton.Toolkit.KryptonToolStrip kryptonToolStrip1;
        private ErrorProvider errTenChuyenNganh;
        private ErrorProvider errTimKiem;
        private Krypton.Toolkit.KryptonComboBox cboThang;
        private Krypton.Toolkit.KryptonComboBox cboNam;
        private Krypton.Toolkit.KryptonLabel lblThang;
        private ToolTip toolTip;
    }
}