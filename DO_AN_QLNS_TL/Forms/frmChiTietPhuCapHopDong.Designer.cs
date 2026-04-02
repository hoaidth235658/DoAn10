namespace DO_AN_QLNS_TL.Forms
{
    partial class frmChiTietPhuCapHopDong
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmChiTietPhuCapHopDong));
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
            cboPhuCap = new Krypton.Toolkit.KryptonComboBox();
            groupBox1 = new GroupBox();
            numSoTienPhuCap = new Krypton.Toolkit.KryptonNumericUpDown();
            kryptonLabel4 = new Krypton.Toolkit.KryptonLabel();
            txtMoTa = new Krypton.Toolkit.KryptonTextBox();
            lblMoTa = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel5 = new Krypton.Toolkit.KryptonLabel();
            groupBox3 = new GroupBox();
            dgvHienThi = new Krypton.Toolkit.KryptonDataGridView();
            ChiTietPhuCapHopDongID = new DataGridViewTextBoxColumn();
            TenPhuCap = new DataGridViewTextBoxColumn();
            SoTien = new DataGridViewTextBoxColumn();
            MoTa = new DataGridViewTextBoxColumn();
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
            btnHoanTat = new ToolStripButton();
            toolStripLabel1 = new ToolStripLabel();
            btnThoat = new ToolStripButton();
            toolStripLabel6 = new ToolStripLabel();
            errTenPhuCap = new ErrorProvider(components);
            errSoTien = new ErrorProvider(components);
            panel1 = new Panel();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cboPhuCap).BeginInit();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).BeginInit();
            kryptonToolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errTenPhuCap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errSoTien).BeginInit();
            SuspendLayout();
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
            groupBox2.Location = new Point(12, 45);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(701, 205);
            groupBox2.TabIndex = 3;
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
            kryptonLabel6.Values.Text = "Mã hợp đồng:";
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
            dtNgayKetThuc.Location = new Point(527, 120);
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
            kryptonLabel8.Location = new Point(364, 159);
            kryptonLabel8.Name = "kryptonLabel8";
            kryptonLabel8.Size = new Size(143, 31);
            kryptonLabel8.TabIndex = 0;
            kryptonLabel8.Values.Text = "Trạng thái:";
            // 
            // lbl
            // 
            lbl.Location = new Point(364, 117);
            lbl.Name = "lbl";
            lbl.Size = new Size(143, 31);
            lbl.TabIndex = 0;
            lbl.Values.Text = "Ngày kết thúc:";
            // 
            // kryptonLabel1
            // 
            kryptonLabel1.Location = new Point(364, 75);
            kryptonLabel1.Name = "kryptonLabel1";
            kryptonLabel1.Size = new Size(136, 31);
            kryptonLabel1.TabIndex = 0;
            kryptonLabel1.Values.Text = "Họ và tên:";
            // 
            // txtTrangThai
            // 
            txtTrangThai.Enabled = false;
            txtTrangThai.Location = new Point(527, 161);
            txtTrangThai.Name = "txtTrangThai";
            txtTrangThai.Size = new Size(145, 27);
            txtTrangThai.TabIndex = 8;
            // 
            // txtHoVaTen
            // 
            txtHoVaTen.Enabled = false;
            txtHoVaTen.Location = new Point(527, 77);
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
            txtMaHopDong.Size = new Size(485, 27);
            txtMaHopDong.TabIndex = 8;
            // 
            // kryptonLabel3
            // 
            kryptonLabel3.Location = new Point(17, 159);
            kryptonLabel3.Name = "kryptonLabel3";
            kryptonLabel3.Size = new Size(159, 31);
            kryptonLabel3.TabIndex = 0;
            kryptonLabel3.Values.Text = "Lương cơ bản:";
            // 
            // kryptonLabel2
            // 
            kryptonLabel2.Location = new Point(17, 117);
            kryptonLabel2.Name = "kryptonLabel2";
            kryptonLabel2.Size = new Size(136, 31);
            kryptonLabel2.TabIndex = 0;
            kryptonLabel2.Values.Text = "Ngày bắt đầu:";
            // 
            // lblTenTrinhDo
            // 
            lblTenTrinhDo.Location = new Point(17, 75);
            lblTenTrinhDo.Name = "lblTenTrinhDo";
            lblTenTrinhDo.Size = new Size(136, 31);
            lblTenTrinhDo.TabIndex = 0;
            lblTenTrinhDo.Values.Text = "Mã nhân viên:";
            // 
            // cboPhuCap
            // 
            cboPhuCap.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhuCap.DropDownWidth = 207;
            cboPhuCap.Location = new Point(187, 38);
            cboPhuCap.Name = "cboPhuCap";
            cboPhuCap.Size = new Size(145, 26);
            cboPhuCap.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboPhuCap.TabIndex = 1;
            cboPhuCap.SelectedValueChanged += cboPhuCap_SelectedValueChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(numSoTienPhuCap);
            groupBox1.Controls.Add(kryptonLabel4);
            groupBox1.Controls.Add(txtMoTa);
            groupBox1.Controls.Add(lblMoTa);
            groupBox1.Controls.Add(kryptonLabel5);
            groupBox1.Controls.Add(cboPhuCap);
            groupBox1.Location = new Point(12, 256);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(701, 121);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Tag = "theme";
            groupBox1.Text = "Thông tin phụ cấp hợp đồng";
            // 
            // numSoTienPhuCap
            // 
            numSoTienPhuCap.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numSoTienPhuCap.Location = new Point(527, 38);
            numSoTienPhuCap.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numSoTienPhuCap.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numSoTienPhuCap.Name = "numSoTienPhuCap";
            numSoTienPhuCap.Size = new Size(145, 26);
            numSoTienPhuCap.TabIndex = 11;
            numSoTienPhuCap.ThousandsSeparator = true;
            numSoTienPhuCap.Value = new decimal(new int[] { 0, 0, 0, 0 });
            // 
            // kryptonLabel4
            // 
            kryptonLabel4.Location = new Point(17, 36);
            kryptonLabel4.Name = "kryptonLabel4";
            kryptonLabel4.Size = new Size(136, 31);
            kryptonLabel4.TabIndex = 0;
            kryptonLabel4.Values.Text = "Tên phụ cấp:";
            // 
            // txtMoTa
            // 
            txtMoTa.Enabled = false;
            txtMoTa.Location = new Point(187, 78);
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(485, 27);
            txtMoTa.TabIndex = 1;
            // 
            // lblMoTa
            // 
            lblMoTa.Location = new Point(17, 78);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(136, 31);
            lblMoTa.TabIndex = 0;
            lblMoTa.Values.Text = "Mô tả:";
            // 
            // kryptonLabel5
            // 
            kryptonLabel5.Location = new Point(364, 36);
            kryptonLabel5.Name = "kryptonLabel5";
            kryptonLabel5.Size = new Size(143, 31);
            kryptonLabel5.TabIndex = 0;
            kryptonLabel5.Values.Text = "Số tiền phụ cấp (*):";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvHienThi);
            groupBox3.Dock = DockStyle.Bottom;
            groupBox3.Location = new Point(0, 398);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(725, 245);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Tag = "theme";
            groupBox3.Text = "Danh sách phụ cấp hợp đồng";
            // 
            // dgvHienThi
            // 
            dgvHienThi.AllowUserToAddRows = false;
            dgvHienThi.AllowUserToDeleteRows = false;
            dgvHienThi.AutoGenerateKryptonColumns = false;
            dgvHienThi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHienThi.BorderStyle = BorderStyle.None;
            dgvHienThi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHienThi.Columns.AddRange(new DataGridViewColumn[] { ChiTietPhuCapHopDongID, TenPhuCap, SoTien, MoTa });
            dgvHienThi.Dock = DockStyle.Fill;
            dgvHienThi.Location = new Point(3, 23);
            dgvHienThi.MultiSelect = false;
            dgvHienThi.Name = "dgvHienThi";
            dgvHienThi.ReadOnly = true;
            dgvHienThi.RowHeadersWidth = 51;
            dgvHienThi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHienThi.Size = new Size(719, 219);
            dgvHienThi.StateCommon.Background.Color1 = SystemColors.ButtonFace;
            dgvHienThi.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList;
            dgvHienThi.StateCommon.HeaderColumn.Back.Color1 = Color.FromArgb(255, 137, 103);
            dgvHienThi.StateCommon.HeaderColumn.Back.Color2 = Color.FromArgb(239, 107, 72);
            dgvHienThi.StateCommon.HeaderColumn.Content.Color1 = Color.White;
            dgvHienThi.StateCommon.HeaderColumn.Content.Color2 = Color.White;
            dgvHienThi.StateCommon.HeaderColumn.Content.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dgvHienThi.StateCommon.HeaderColumn.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            dgvHienThi.StateCommon.HeaderColumn.Content.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            dgvHienThi.TabIndex = 1;
            // 
            // ChiTietPhuCapHopDongID
            // 
            ChiTietPhuCapHopDongID.DataPropertyName = "ID";
            ChiTietPhuCapHopDongID.HeaderText = "ID";
            ChiTietPhuCapHopDongID.MinimumWidth = 6;
            ChiTietPhuCapHopDongID.Name = "ChiTietPhuCapHopDongID";
            ChiTietPhuCapHopDongID.ReadOnly = true;
            // 
            // TenPhuCap
            // 
            TenPhuCap.DataPropertyName = "TenPhuCap";
            TenPhuCap.HeaderText = "Tên phụ cấp hợp đồng";
            TenPhuCap.MinimumWidth = 6;
            TenPhuCap.Name = "TenPhuCap";
            TenPhuCap.ReadOnly = true;
            // 
            // SoTien
            // 
            SoTien.DataPropertyName = "SoTien";
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.Navy;
            dataGridViewCellStyle1.Format = "N0";
            SoTien.DefaultCellStyle = dataGridViewCellStyle1;
            SoTien.HeaderText = "Số tiền";
            SoTien.MinimumWidth = 6;
            SoTien.Name = "SoTien";
            SoTien.ReadOnly = true;
            // 
            // MoTa
            // 
            MoTa.DataPropertyName = "MoTa";
            MoTa.HeaderText = "Mô tả";
            MoTa.MinimumWidth = 6;
            MoTa.Name = "MoTa";
            MoTa.ReadOnly = true;
            // 
            // kryptonToolStrip1
            // 
            kryptonToolStrip1.Font = new Font("Segoe UI", 9F);
            kryptonToolStrip1.ImageScalingSize = new Size(20, 20);
            kryptonToolStrip1.Items.AddRange(new ToolStripItem[] { btnThem, lblThem, btnSua, lblSua, btnXoa, lblXoa, btnLuu, lblLuu, btnHuyBo, lblThoat, btnHoanTat, toolStripLabel1, btnThoat, toolStripLabel6 });
            kryptonToolStrip1.Location = new Point(0, 0);
            kryptonToolStrip1.Name = "kryptonToolStrip1";
            kryptonToolStrip1.Size = new Size(725, 27);
            kryptonToolStrip1.TabIndex = 13;
            kryptonToolStrip1.Text = "kryptonToolStrip1";
            // 
            // btnThem
            // 
            btnThem.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnThem.Image = Properties.Resources.icon_thêm;
            btnThem.ImageTransparentColor = Color.Magenta;
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(29, 24);
            btnThem.Text = "Thêm";
            btnThem.Click += btnThem_Click;
            // 
            // lblThem
            // 
            lblThem.Name = "lblThem";
            lblThem.Size = new Size(46, 24);
            lblThem.Text = "Thêm";
            // 
            // btnSua
            // 
            btnSua.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnSua.Image = Properties.Resources.sửa;
            btnSua.ImageTransparentColor = Color.Magenta;
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(29, 24);
            btnSua.Text = "Sửa";
            btnSua.Click += btnSua_Click;
            // 
            // lblSua
            // 
            lblSua.Name = "lblSua";
            lblSua.Size = new Size(34, 24);
            lblSua.Text = "Sửa";
            // 
            // btnXoa
            // 
            btnXoa.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnXoa.Image = Properties.Resources.xóa;
            btnXoa.ImageTransparentColor = Color.Magenta;
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(29, 24);
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;
            // 
            // lblXoa
            // 
            lblXoa.Name = "lblXoa";
            lblXoa.Size = new Size(35, 24);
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
            // btnHoanTat
            // 
            btnHoanTat.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnHoanTat.Image = Properties.Resources.duye;
            btnHoanTat.ImageTransparentColor = Color.Magenta;
            btnHoanTat.Name = "btnHoanTat";
            btnHoanTat.Size = new Size(29, 24);
            btnHoanTat.Text = "Hoàn tất";
            btnHoanTat.Click += btnHoanTat_Click;
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new Size(67, 24);
            toolStripLabel1.Text = "Hoàn tất";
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
            // errTenPhuCap
            // 
            errTenPhuCap.ContainerControl = this;
            // 
            // errSoTien
            // 
            errSoTien.ContainerControl = this;
            // 
            // panel1
            // 
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(725, 643);
            panel1.TabIndex = 14;
            panel1.Tag = "theme";
            // 
            // frmChiTietPhuCapHopDong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(725, 643);
            Controls.Add(kryptonToolStrip1);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmChiTietPhuCapHopDong";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cập Nhật Phụ Cấp";
            Load += frmChiTietPhuCapHopDong_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)cboPhuCap).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).EndInit();
            kryptonToolStrip1.ResumeLayout(false);
            kryptonToolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errTenPhuCap).EndInit();
            ((System.ComponentModel.ISupportInitialize)errSoTien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox2;
        private Krypton.Toolkit.KryptonLabel kryptonLabel6;
        private Krypton.Toolkit.KryptonNumericUpDown numLuongCoBan;
        private Krypton.Toolkit.KryptonDateTimePicker dtNgayKetThuc;
        private Krypton.Toolkit.KryptonDateTimePicker dtNgayBatDau;
        private Krypton.Toolkit.KryptonComboBox cboTrangThai;
        private Krypton.Toolkit.KryptonComboBox cboHoVaTen;
        private Krypton.Toolkit.KryptonLabel kryptonLabel8;
        private Krypton.Toolkit.KryptonLabel lbl;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonComboBox cboPhuCap;
        private Krypton.Toolkit.KryptonTextBox txtMaHopDong;
        private Krypton.Toolkit.KryptonLabel kryptonLabel3;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private Krypton.Toolkit.KryptonLabel lblTenTrinhDo;
        private GroupBox groupBox1;
        private Krypton.Toolkit.KryptonTextBox txtTenPhuCap;
        private Krypton.Toolkit.KryptonLabel kryptonLabel4;
        private Krypton.Toolkit.KryptonTextBox txtMoTa;
        private Krypton.Toolkit.KryptonLabel lblMoTa;
        private Krypton.Toolkit.KryptonNumericUpDown numSoTienPhuCap;
        private Krypton.Toolkit.KryptonLabel kryptonLabel5;
        private GroupBox groupBox3;
        private Krypton.Toolkit.KryptonDataGridView dgvHienThi;
        private Krypton.Toolkit.KryptonTextBox txtTrangThai;
        private Krypton.Toolkit.KryptonTextBox txtHoVaTen;
        private Krypton.Toolkit.KryptonTextBox txtMaNhanVien;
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
        private ErrorProvider errTenPhuCap;
        private ErrorProvider errSoTien;
        private ToolStripButton btnHoanTat;
        private ToolStripLabel toolStripLabel1;
        private DataGridViewTextBoxColumn ChiTietPhuCapHopDongID;
        private DataGridViewTextBoxColumn TenPhuCap;
        private DataGridViewTextBoxColumn SoTien;
        private DataGridViewTextBoxColumn MoTa;
        private Panel panel1;
    }
}