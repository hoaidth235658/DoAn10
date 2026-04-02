namespace DO_AN_QLNS_TL.Forms
{
    partial class frmPhanQuyen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPhanQuyen));
            errTimKiem = new ErrorProvider(components);
            grpTimKiem = new GroupBox();
            radTenChucNang = new Krypton.Toolkit.KryptonRadioButton();
            picTimKiem = new PictureBox();
            radTenNhomQuyen = new Krypton.Toolkit.KryptonRadioButton();
            picHuyTimKiem = new PictureBox();
            txtTimKiem = new Krypton.Toolkit.KryptonTextBox();
            groupBox2 = new GroupBox();
            cboNhomQuyen = new Krypton.Toolkit.KryptonComboBox();
            lblTenLoaiChungChi = new Krypton.Toolkit.KryptonLabel();
            groupBox1 = new GroupBox();
            dgvHienThi = new Krypton.Toolkit.KryptonDataGridView();
            ChucNangID = new DataGridViewTextBoxColumn();
            TenChucNang = new DataGridViewTextBoxColumn();
            Xem = new DataGridViewCheckBoxColumn();
            Them = new DataGridViewCheckBoxColumn();
            Sua = new DataGridViewCheckBoxColumn();
            Xoa = new DataGridViewCheckBoxColumn();
            Khac = new DataGridViewCheckBoxColumn();
            splitContainer1 = new SplitContainer();
            groupBox3 = new GroupBox();
            dgvHienThiPhamVi = new Krypton.Toolkit.KryptonDataGridView();
            PVID = new DataGridViewTextBoxColumn();
            TenChucNangID = new DataGridViewTextBoxColumn();
            ApDung = new DataGridViewCheckBoxColumn();
            errTenNhomQuyen = new ErrorProvider(components);
            kryptonToolStrip1 = new Krypton.Toolkit.KryptonToolStrip();
            btnThem = new ToolStripButton();
            lblThem = new ToolStripLabel();
            btnXoa = new ToolStripButton();
            lblXoa = new ToolStripLabel();
            btnLuu = new ToolStripButton();
            lblLuu = new ToolStripLabel();
            btnHuyBo = new ToolStripButton();
            lblThoat = new ToolStripLabel();
            btnThoat = new ToolStripButton();
            toolStripLabel6 = new ToolStripLabel();
            ((System.ComponentModel.ISupportInitialize)errTimKiem).BeginInit();
            grpTimKiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picTimKiem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHuyTimKiem).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cboNhomQuyen).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHienThiPhamVi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errTenNhomQuyen).BeginInit();
            kryptonToolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // errTimKiem
            // 
            errTimKiem.ContainerControl = this;
            // 
            // grpTimKiem
            // 
            grpTimKiem.Controls.Add(radTenChucNang);
            grpTimKiem.Controls.Add(picTimKiem);
            grpTimKiem.Controls.Add(radTenNhomQuyen);
            grpTimKiem.Controls.Add(picHuyTimKiem);
            grpTimKiem.Controls.Add(txtTimKiem);
            grpTimKiem.Location = new Point(666, 25);
            grpTimKiem.Name = "grpTimKiem";
            grpTimKiem.Size = new Size(815, 83);
            grpTimKiem.TabIndex = 10;
            grpTimKiem.TabStop = false;
            grpTimKiem.Tag = "theme";
            grpTimKiem.Text = "Tìm kiếm";
            // 
            // radTenChucNang
            // 
            radTenChucNang.Location = new Point(615, 34);
            radTenChucNang.Name = "radTenChucNang";
            radTenChucNang.Size = new Size(215, 31);
            radTenChucNang.TabIndex = 9;
            radTenChucNang.Values.Text = "Theo tên chức năng";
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
            // radTenNhomQuyen
            // 
            radTenNhomQuyen.Location = new Point(425, 34);
            radTenNhomQuyen.Name = "radTenNhomQuyen";
            radTenNhomQuyen.Size = new Size(215, 31);
            radTenNhomQuyen.TabIndex = 9;
            radTenNhomQuyen.Values.Text = "Theo tên nhóm quyền";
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
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(39, 36);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(252, 27);
            txtTimKiem.TabIndex = 8;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cboNhomQuyen);
            groupBox2.Controls.Add(lblTenLoaiChungChi);
            groupBox2.Location = new Point(107, 25);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(464, 83);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Tag = "theme";
            groupBox2.Text = "Thông tin phân quyền";
            // 
            // cboNhomQuyen
            // 
            cboNhomQuyen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhomQuyen.DropDownWidth = 207;
            cboNhomQuyen.Location = new Point(196, 36);
            cboNhomQuyen.Name = "cboNhomQuyen";
            cboNhomQuyen.Size = new Size(220, 26);
            cboNhomQuyen.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboNhomQuyen.TabIndex = 7;
            cboNhomQuyen.SelectionChangeCommitted += cboNhomQuyen_SelectionChangeCommitted;
            cboNhomQuyen.SelectedValueChanged += cboNhomQuyen_SelectedValueChanged;
            // 
            // lblTenLoaiChungChi
            // 
            lblTenLoaiChungChi.Location = new Point(22, 34);
            lblTenLoaiChungChi.Name = "lblTenLoaiChungChi";
            lblTenLoaiChungChi.Size = new Size(159, 31);
            lblTenLoaiChungChi.TabIndex = 0;
            lblTenLoaiChungChi.Values.Text = "Tên nhóm quyền (*):";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvHienThi);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1582, 371);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Tag = "theme";
            groupBox1.Text = "Danh sách phân quyền";
            // 
            // dgvHienThi
            // 
            dgvHienThi.AllowUserToAddRows = false;
            dgvHienThi.AllowUserToDeleteRows = false;
            dgvHienThi.AutoGenerateKryptonColumns = false;
            dgvHienThi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHienThi.BorderStyle = BorderStyle.None;
            dgvHienThi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHienThi.Columns.AddRange(new DataGridViewColumn[] { ChucNangID, TenChucNang, Xem, Them, Sua, Xoa, Khac });
            dgvHienThi.Dock = DockStyle.Fill;
            dgvHienThi.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvHienThi.Location = new Point(3, 23);
            dgvHienThi.MultiSelect = false;
            dgvHienThi.Name = "dgvHienThi";
            dgvHienThi.RowHeadersWidth = 51;
            dgvHienThi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHienThi.Size = new Size(1576, 345);
            dgvHienThi.StateCommon.Background.Color1 = SystemColors.ButtonFace;
            dgvHienThi.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList;
            dgvHienThi.StateCommon.HeaderColumn.Back.Color1 = Color.FromArgb(45, 45, 166);
            dgvHienThi.StateCommon.HeaderColumn.Back.Color2 = Color.FromArgb(39, 39, 128);
            dgvHienThi.StateCommon.HeaderColumn.Content.Color1 = Color.White;
            dgvHienThi.StateCommon.HeaderColumn.Content.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dgvHienThi.StateCommon.HeaderColumn.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            dgvHienThi.StateCommon.HeaderColumn.Content.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            dgvHienThi.TabIndex = 3;
            dgvHienThi.CurrentCellDirtyStateChanged += dgvHienThi_CurrentCellDirtyStateChanged;
            // 
            // ChucNangID
            // 
            ChucNangID.DataPropertyName = "ID";
            ChucNangID.HeaderText = "ID";
            ChucNangID.MinimumWidth = 6;
            ChucNangID.Name = "ChucNangID";
            ChucNangID.Visible = false;
            // 
            // TenChucNang
            // 
            TenChucNang.DataPropertyName = "TenChucNang";
            TenChucNang.HeaderText = "Tên chức năng";
            TenChucNang.MinimumWidth = 6;
            TenChucNang.Name = "TenChucNang";
            TenChucNang.ReadOnly = true;
            // 
            // Xem
            // 
            Xem.DataPropertyName = "Xem";
            Xem.HeaderText = "Xem";
            Xem.MinimumWidth = 6;
            Xem.Name = "Xem";
            Xem.Resizable = DataGridViewTriState.True;
            Xem.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // Them
            // 
            Them.DataPropertyName = "Them";
            Them.HeaderText = "Thêm";
            Them.MinimumWidth = 6;
            Them.Name = "Them";
            // 
            // Sua
            // 
            Sua.DataPropertyName = "Sua";
            Sua.HeaderText = "Sửa";
            Sua.MinimumWidth = 6;
            Sua.Name = "Sua";
            // 
            // Xoa
            // 
            Xoa.DataPropertyName = "Xoa";
            Xoa.HeaderText = "Xóa";
            Xoa.MinimumWidth = 6;
            Xoa.Name = "Xoa";
            // 
            // Khac
            // 
            Khac.DataPropertyName = "Khac";
            Khac.HeaderText = "Khác";
            Khac.MinimumWidth = 6;
            Khac.Name = "Khac";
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
            splitContainer1.Panel2.Controls.Add(groupBox3);
            splitContainer1.Panel2.Controls.Add(groupBox1);
            splitContainer1.Size = new Size(1582, 820);
            splitContainer1.SplitterDistance = 129;
            splitContainer1.TabIndex = 18;
            splitContainer1.Tag = "theme";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvHienThiPhamVi);
            groupBox3.Dock = DockStyle.Fill;
            groupBox3.Location = new Point(0, 371);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1582, 316);
            groupBox3.TabIndex = 1;
            groupBox3.TabStop = false;
            groupBox3.Tag = "theme";
            groupBox3.Text = "Danh sách phạm vi";
            // 
            // dgvHienThiPhamVi
            // 
            dgvHienThiPhamVi.AllowUserToAddRows = false;
            dgvHienThiPhamVi.AllowUserToDeleteRows = false;
            dgvHienThiPhamVi.AutoGenerateKryptonColumns = false;
            dgvHienThiPhamVi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHienThiPhamVi.BorderStyle = BorderStyle.None;
            dgvHienThiPhamVi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHienThiPhamVi.Columns.AddRange(new DataGridViewColumn[] { PVID, TenChucNangID, ApDung });
            dgvHienThiPhamVi.Dock = DockStyle.Fill;
            dgvHienThiPhamVi.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvHienThiPhamVi.Location = new Point(3, 23);
            dgvHienThiPhamVi.MultiSelect = false;
            dgvHienThiPhamVi.Name = "dgvHienThiPhamVi";
            dgvHienThiPhamVi.RowHeadersWidth = 51;
            dgvHienThiPhamVi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHienThiPhamVi.Size = new Size(1576, 290);
            dgvHienThiPhamVi.StateCommon.Background.Color1 = SystemColors.ButtonFace;
            dgvHienThiPhamVi.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList;
            dgvHienThiPhamVi.StateCommon.HeaderColumn.Back.Color1 = Color.FromArgb(45, 45, 166);
            dgvHienThiPhamVi.StateCommon.HeaderColumn.Back.Color2 = Color.FromArgb(39, 39, 128);
            dgvHienThiPhamVi.StateCommon.HeaderColumn.Content.Color1 = Color.White;
            dgvHienThiPhamVi.StateCommon.HeaderColumn.Content.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dgvHienThiPhamVi.StateCommon.HeaderColumn.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            dgvHienThiPhamVi.StateCommon.HeaderColumn.Content.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            dgvHienThiPhamVi.TabIndex = 3;
            dgvHienThiPhamVi.CurrentCellDirtyStateChanged += dgvHienThiPhamVi_CurrentCellDirtyStateChanged;
            // 
            // PVID
            // 
            PVID.DataPropertyName = "ID";
            PVID.HeaderText = "ID";
            PVID.MinimumWidth = 6;
            PVID.Name = "PVID";
            PVID.Visible = false;
            // 
            // TenChucNangID
            // 
            TenChucNangID.DataPropertyName = "TenChucNang";
            TenChucNangID.HeaderText = "Tên chức năng";
            TenChucNangID.MinimumWidth = 6;
            TenChucNangID.Name = "TenChucNangID";
            TenChucNangID.ReadOnly = true;
            // 
            // ApDung
            // 
            ApDung.DataPropertyName = "Khac";
            ApDung.HeaderText = "Áp dụng";
            ApDung.MinimumWidth = 6;
            ApDung.Name = "ApDung";
            ApDung.Resizable = DataGridViewTriState.True;
            ApDung.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // errTenNhomQuyen
            // 
            errTenNhomQuyen.ContainerControl = this;
            // 
            // kryptonToolStrip1
            // 
            kryptonToolStrip1.Font = new Font("Segoe UI", 9F);
            kryptonToolStrip1.ImageScalingSize = new Size(20, 20);
            kryptonToolStrip1.Items.AddRange(new ToolStripItem[] { btnThem, lblThem, btnXoa, lblXoa, btnLuu, lblLuu, btnHuyBo, lblThoat, btnThoat, toolStripLabel6 });
            kryptonToolStrip1.Location = new Point(0, 0);
            kryptonToolStrip1.Name = "kryptonToolStrip1";
            kryptonToolStrip1.Size = new Size(1582, 27);
            kryptonToolStrip1.TabIndex = 19;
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
            lblThem.Size = new Size(124, 24);
            lblThem.Tag = "Them";
            lblThem.Text = "Thêm toàn quyền";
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
            lblXoa.Size = new Size(113, 24);
            lblXoa.Tag = "Xoa";
            lblXoa.Text = "Xóa toàn quyền";
            // 
            // btnLuu
            // 
            btnLuu.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnLuu.Image = Properties.Resources.icon_lưu;
            btnLuu.ImageTransparentColor = Color.Magenta;
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(29, 24);
            btnLuu.Tag = "Sua";
            btnLuu.Text = "Lưu";
            btnLuu.Click += btnLuu_Click;
            // 
            // lblLuu
            // 
            lblLuu.Name = "lblLuu";
            lblLuu.Size = new Size(33, 24);
            lblLuu.Tag = "Sua";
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
            // frmPhanQuyen
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1582, 847);
            Controls.Add(splitContainer1);
            Controls.Add(kryptonToolStrip1);
            Font = new Font("Segoe UI", 9F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmPhanQuyen";
            Text = "frmPhanQuyen";
            Load += frmPhanQuyen_Load;
            ((System.ComponentModel.ISupportInitialize)errTimKiem).EndInit();
            grpTimKiem.ResumeLayout(false);
            grpTimKiem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picTimKiem).EndInit();
            ((System.ComponentModel.ISupportInitialize)picHuyTimKiem).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)cboNhomQuyen).EndInit();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).EndInit();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHienThiPhamVi).EndInit();
            ((System.ComponentModel.ISupportInitialize)errTenNhomQuyen).EndInit();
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
        private Krypton.Toolkit.KryptonRadioButton radTenNhomQuyen;
        private PictureBox picHuyTimKiem;
        private Krypton.Toolkit.KryptonRadioButton radTenChucNang;
        private Krypton.Toolkit.KryptonTextBox txtTimKiem;
        private GroupBox groupBox2;
        private Krypton.Toolkit.KryptonLabel lblTenLoaiChungChi;
        private GroupBox groupBox1;
        private Krypton.Toolkit.KryptonDataGridView dgvHienThi;
        private Krypton.Toolkit.KryptonToolStrip kryptonToolStrip1;
        private ToolStripButton btnThem;
        private ToolStripLabel lblThem;
        private ToolStripButton btnXoa;
        private ToolStripLabel lblXoa;
        private ToolStripButton btnLuu;
        private ToolStripLabel lblLuu;
        private ToolStripButton btnHuyBo;
        private ToolStripLabel lblThoat;
        private ToolStripButton btnThoat;
        private ToolStripLabel toolStripLabel6;
        private ErrorProvider errTenNhomQuyen;
        private Krypton.Toolkit.KryptonComboBox cboNhomQuyen;
        private DataGridViewTextBoxColumn ChucNangID;
        private DataGridViewTextBoxColumn TenChucNang;
        private DataGridViewCheckBoxColumn Xem;
        private DataGridViewCheckBoxColumn Them;
        private DataGridViewCheckBoxColumn Sua;
        private DataGridViewCheckBoxColumn Xoa;
        private DataGridViewCheckBoxColumn Khac;
        private GroupBox groupBox3;
        private Krypton.Toolkit.KryptonDataGridView dgvHienThiPhamVi;
        private DataGridViewTextBoxColumn PVID;
        private DataGridViewTextBoxColumn TenChucNangID;
        private DataGridViewCheckBoxColumn ApDung;
    }
}