namespace DO_AN_QLNS_TL.Forms
{
    partial class frmChucNang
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmChucNang));
            splitContainer1 = new SplitContainer();
            groupBox4 = new GroupBox();
            picTimKiem = new PictureBox();
            radTenLoaiChungChi = new Krypton.Toolkit.KryptonRadioButton();
            picHuyTimKiem = new PictureBox();
            radMaChucNang = new Krypton.Toolkit.KryptonRadioButton();
            txtTimKiem = new Krypton.Toolkit.KryptonTextBox();
            groupBox1 = new GroupBox();
            dgvHienThi = new Krypton.Toolkit.KryptonDataGridView();
            ChucVuID = new DataGridViewTextBoxColumn();
            MaChucNang = new DataGridViewTextBoxColumn();
            TenChucNang = new DataGridViewTextBoxColumn();
            errTimKiem = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picTimKiem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHuyTimKiem).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errTimKiem).BeginInit();
            SuspendLayout();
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
            splitContainer1.Panel1.Controls.Add(groupBox4);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(groupBox1);
            splitContainer1.Size = new Size(1582, 847);
            splitContainer1.SplitterDistance = 98;
            splitContainer1.TabIndex = 4;
            splitContainer1.Tag = "theme";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(picTimKiem);
            groupBox4.Controls.Add(radTenLoaiChungChi);
            groupBox4.Controls.Add(picHuyTimKiem);
            groupBox4.Controls.Add(radMaChucNang);
            groupBox4.Controls.Add(txtTimKiem);
            groupBox4.Location = new Point(394, 12);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(815, 83);
            groupBox4.TabIndex = 11;
            groupBox4.TabStop = false;
            groupBox4.Tag = "theme";
            groupBox4.Text = "Tìm kiếm";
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
            // radTenLoaiChungChi
            // 
            radTenLoaiChungChi.Location = new Point(612, 34);
            radTenLoaiChungChi.Name = "radTenLoaiChungChi";
            radTenLoaiChungChi.Size = new Size(215, 31);
            radTenLoaiChungChi.TabIndex = 9;
            radTenLoaiChungChi.Values.Text = "Theo tên chức năng";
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
            // radMaChucNang
            // 
            radMaChucNang.Location = new Point(427, 34);
            radMaChucNang.Name = "radMaChucNang";
            radMaChucNang.Size = new Size(215, 31);
            radMaChucNang.TabIndex = 9;
            radMaChucNang.Values.Text = "Theo mã chức năng";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(39, 36);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(252, 27);
            txtTimKiem.TabIndex = 8;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvHienThi);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1582, 745);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Tag = "theme";
            groupBox1.Text = "Danh sách chức năng";
            // 
            // dgvHienThi
            // 
            dgvHienThi.AllowUserToAddRows = false;
            dgvHienThi.AllowUserToDeleteRows = false;
            dgvHienThi.AutoGenerateKryptonColumns = false;
            dgvHienThi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHienThi.BorderStyle = BorderStyle.None;
            dgvHienThi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHienThi.Columns.AddRange(new DataGridViewColumn[] { ChucVuID, MaChucNang, TenChucNang });
            dgvHienThi.Dock = DockStyle.Fill;
            dgvHienThi.Location = new Point(3, 23);
            dgvHienThi.MultiSelect = false;
            dgvHienThi.Name = "dgvHienThi";
            dgvHienThi.ReadOnly = true;
            dgvHienThi.RowHeadersWidth = 51;
            dgvHienThi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHienThi.Size = new Size(1576, 719);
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
            // 
            // ChucVuID
            // 
            ChucVuID.DataPropertyName = "ID";
            ChucVuID.HeaderText = "ID";
            ChucVuID.MinimumWidth = 6;
            ChucVuID.Name = "ChucVuID";
            ChucVuID.ReadOnly = true;
            // 
            // MaChucNang
            // 
            MaChucNang.DataPropertyName = "MaChucNang";
            MaChucNang.HeaderText = "Mã chức năng";
            MaChucNang.MinimumWidth = 6;
            MaChucNang.Name = "MaChucNang";
            MaChucNang.ReadOnly = true;
            // 
            // TenChucNang
            // 
            TenChucNang.DataPropertyName = "TenChucNang";
            TenChucNang.HeaderText = "Tên chức năng";
            TenChucNang.MinimumWidth = 6;
            TenChucNang.Name = "TenChucNang";
            TenChucNang.ReadOnly = true;
            // 
            // errTimKiem
            // 
            errTimKiem.ContainerControl = this;
            // 
            // frmChucNang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1582, 847);
            Controls.Add(splitContainer1);
            Font = new Font("Segoe UI", 9F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmChucNang";
            Text = "frmChucNang";
            Load += frmChucNang_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picTimKiem).EndInit();
            ((System.ComponentModel.ISupportInitialize)picHuyTimKiem).EndInit();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).EndInit();
            ((System.ComponentModel.ISupportInitialize)errTimKiem).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private GroupBox groupBox1;
        private Krypton.Toolkit.KryptonDataGridView dgvHienThi;
        private DataGridViewTextBoxColumn ChucVuID;
        private DataGridViewTextBoxColumn MaChucNang;
        private DataGridViewTextBoxColumn TenChucNang;
        private GroupBox groupBox4;
        private PictureBox picTimKiem;
        private Krypton.Toolkit.KryptonRadioButton radTenLoaiChungChi;
        private PictureBox picHuyTimKiem;
        private Krypton.Toolkit.KryptonRadioButton radMaChucNang;
        private Krypton.Toolkit.KryptonTextBox txtTimKiem;
        private ErrorProvider errTimKiem;
    }
}