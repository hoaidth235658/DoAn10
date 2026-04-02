namespace DO_AN_QLNS_TL.Forms
{
    partial class frmBangCong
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBangCong));
            errNam = new ErrorProvider(components);
            dgvHienThi = new Krypton.Toolkit.KryptonDataGridView();
            BangCongID = new DataGridViewTextBoxColumn();
            Nam = new DataGridViewTextBoxColumn();
            Thang = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            TrangThaiText = new DataGridViewTextBoxColumn();
            mnCapNhat = new ContextMenuStrip(components);
            btnMoChamCong = new ToolStripMenuItem();
            btnKhoaChamCong = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            btnXemChiTiet = new ToolStripMenuItem();
            splitContainer1 = new SplitContainer();
            grpTimKiem = new GroupBox();
            picTimKiem = new PictureBox();
            radThang = new Krypton.Toolkit.KryptonRadioButton();
            picHuyTimKiem = new PictureBox();
            radNam = new Krypton.Toolkit.KryptonRadioButton();
            txtTimKiem = new Krypton.Toolkit.KryptonTextBox();
            groupBox2 = new GroupBox();
            cboTrangThai = new Krypton.Toolkit.KryptonComboBox();
            kryptonLabel8 = new Krypton.Toolkit.KryptonLabel();
            cboThang = new Krypton.Toolkit.KryptonComboBox();
            cboNam = new Krypton.Toolkit.KryptonComboBox();
            lblThang = new Krypton.Toolkit.KryptonLabel();
            lblNam = new Krypton.Toolkit.KryptonLabel();
            groupBox1 = new GroupBox();
            groupBox7 = new GroupBox();
            lblTongBangCong = new Krypton.Toolkit.KryptonLabel();
            progressDaThanhToan = new Krypton.Toolkit.KryptonProgressBar();
            progressDaTinhLuong = new Krypton.Toolkit.KryptonProgressBar();
            progressDaKhoa = new Krypton.Toolkit.KryptonProgressBar();
            progressDaMo = new Krypton.Toolkit.KryptonProgressBar();
            kryptonLabel2 = new Krypton.Toolkit.KryptonLabel();
            progressChoMoChamCong = new Krypton.Toolkit.KryptonProgressBar();
            kryptonLabel19 = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel20 = new Krypton.Toolkit.KryptonLabel();
            lblPhanTramDaThanhToan = new Krypton.Toolkit.KryptonLabel();
            lblChoMoChamCong = new Krypton.Toolkit.KryptonLabel();
            lblPhanTramDaTinhLuong = new Krypton.Toolkit.KryptonLabel();
            lblPhanTramDaKhoa = new Krypton.Toolkit.KryptonLabel();
            lblPhanTramDaMo = new Krypton.Toolkit.KryptonLabel();
            lblPhanTramChoMoChamCong = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel14 = new Krypton.Toolkit.KryptonLabel();
            lblDaMo = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel7 = new Krypton.Toolkit.KryptonLabel();
            lblDaKhoa = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel18 = new Krypton.Toolkit.KryptonLabel();
            lblDaTinhLuong = new Krypton.Toolkit.KryptonLabel();
            lblDaThanhToan = new Krypton.Toolkit.KryptonLabel();
            kryptonToolStrip1 = new Krypton.Toolkit.KryptonToolStrip();
            btnThem = new ToolStripButton();
            lblTaoBangCongThang = new ToolStripLabel();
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
            errTimKiem = new ErrorProvider(components);
            errThang = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errNam).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).BeginInit();
            mnCapNhat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            grpTimKiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picTimKiem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHuyTimKiem).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cboTrangThai).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cboThang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cboNam).BeginInit();
            groupBox1.SuspendLayout();
            groupBox7.SuspendLayout();
            kryptonToolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errTimKiem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errThang).BeginInit();
            SuspendLayout();
            // 
            // errNam
            // 
            errNam.ContainerControl = this;
            // 
            // dgvHienThi
            // 
            dgvHienThi.AllowUserToAddRows = false;
            dgvHienThi.AllowUserToDeleteRows = false;
            dgvHienThi.AutoGenerateKryptonColumns = false;
            dgvHienThi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHienThi.BorderStyle = BorderStyle.None;
            dgvHienThi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHienThi.Columns.AddRange(new DataGridViewColumn[] { BangCongID, Nam, Thang, TrangThai, TrangThaiText });
            dgvHienThi.ContextMenuStrip = mnCapNhat;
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
            dgvHienThi.CellDoubleClick += dgvHienThi_CellDoubleClick;
            // 
            // BangCongID
            // 
            BangCongID.DataPropertyName = "ID";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            BangCongID.DefaultCellStyle = dataGridViewCellStyle1;
            BangCongID.HeaderText = "ID";
            BangCongID.MinimumWidth = 6;
            BangCongID.Name = "BangCongID";
            BangCongID.ReadOnly = true;
            // 
            // Nam
            // 
            Nam.DataPropertyName = "Nam";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Nam.DefaultCellStyle = dataGridViewCellStyle2;
            Nam.HeaderText = "Năm";
            Nam.MinimumWidth = 6;
            Nam.Name = "Nam";
            Nam.ReadOnly = true;
            // 
            // Thang
            // 
            Thang.DataPropertyName = "Thang";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Thang.DefaultCellStyle = dataGridViewCellStyle3;
            Thang.HeaderText = "Tháng";
            Thang.MinimumWidth = 6;
            Thang.Name = "Thang";
            Thang.ReadOnly = true;
            // 
            // TrangThai
            // 
            TrangThai.DataPropertyName = "TrangThai";
            TrangThai.HeaderText = "Trạng thái";
            TrangThai.MinimumWidth = 6;
            TrangThai.Name = "TrangThai";
            TrangThai.ReadOnly = true;
            TrangThai.Visible = false;
            // 
            // TrangThaiText
            // 
            TrangThaiText.DataPropertyName = "TrangThaiText";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TrangThaiText.DefaultCellStyle = dataGridViewCellStyle4;
            TrangThaiText.HeaderText = "Trạng thái";
            TrangThaiText.MinimumWidth = 6;
            TrangThaiText.Name = "TrangThaiText";
            TrangThaiText.ReadOnly = true;
            // 
            // mnCapNhat
            // 
            mnCapNhat.Font = new Font("Segoe UI", 9F);
            mnCapNhat.ImageScalingSize = new Size(20, 20);
            mnCapNhat.Items.AddRange(new ToolStripItem[] { btnMoChamCong, btnKhoaChamCong, toolStripMenuItem1, btnXemChiTiet });
            mnCapNhat.Name = "mnCapNhat";
            mnCapNhat.Size = new Size(241, 88);
            mnCapNhat.Tag = "Khac";
            // 
            // btnMoChamCong
            // 
            btnMoChamCong.Image = Properties.Resources.cìa_khóa;
            btnMoChamCong.Name = "btnMoChamCong";
            btnMoChamCong.ShortcutKeys = Keys.Alt | Keys.M;
            btnMoChamCong.Size = new Size(240, 26);
            btnMoChamCong.Text = "Mở chấm công";
            btnMoChamCong.Click += btnMoChamCong_Click;
            // 
            // btnKhoaChamCong
            // 
            btnKhoaChamCong.Image = Properties.Resources.iconkhoa;
            btnKhoaChamCong.Name = "btnKhoaChamCong";
            btnKhoaChamCong.ShortcutKeys = Keys.Alt | Keys.K;
            btnKhoaChamCong.Size = new Size(240, 26);
            btnKhoaChamCong.Text = "Khóa chấm công";
            btnKhoaChamCong.Click += btnKhoaChamCong_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(237, 6);
            // 
            // btnXemChiTiet
            // 
            btnXemChiTiet.Image = Properties.Resources.xem;
            btnXemChiTiet.Name = "btnXemChiTiet";
            btnXemChiTiet.ShortcutKeys = Keys.Alt | Keys.L;
            btnXemChiTiet.Size = new Size(240, 26);
            btnXemChiTiet.Tag = "";
            btnXemChiTiet.Text = "Xem chi tiết";
            btnXemChiTiet.Click += btnXemChiTiet_Click;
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
            splitContainer1.TabIndex = 17;
            splitContainer1.Tag = "theme";
            // 
            // grpTimKiem
            // 
            grpTimKiem.Controls.Add(picTimKiem);
            grpTimKiem.Controls.Add(radThang);
            grpTimKiem.Controls.Add(picHuyTimKiem);
            grpTimKiem.Controls.Add(radNam);
            grpTimKiem.Controls.Add(txtTimKiem);
            grpTimKiem.Location = new Point(857, 25);
            grpTimKiem.Name = "grpTimKiem";
            grpTimKiem.Size = new Size(650, 83);
            grpTimKiem.TabIndex = 10;
            grpTimKiem.TabStop = false;
            grpTimKiem.Tag = "theme";
            grpTimKiem.Text = "Tìm kiếm";
            // 
            // picTimKiem
            // 
            picTimKiem.Image = Properties.Resources.icon_tìm_kiếm;
            picTimKiem.Location = new Point(317, 36);
            picTimKiem.Name = "picTimKiem";
            picTimKiem.Size = new Size(26, 26);
            picTimKiem.SizeMode = PictureBoxSizeMode.Zoom;
            picTimKiem.TabIndex = 10;
            picTimKiem.TabStop = false;
            picTimKiem.Click += picTimKiem_Click;
            picTimKiem.MouseEnter += picTimKiem_MouseEnter;
            picTimKiem.MouseLeave += picTimKiem_MouseLeave;
            // 
            // radThang
            // 
            radThang.Location = new Point(529, 34);
            radThang.Name = "radThang";
            radThang.Size = new Size(113, 31);
            radThang.TabIndex = 9;
            radThang.Values.Text = "Theo tháng";
            // 
            // picHuyTimKiem
            // 
            picHuyTimKiem.Image = Properties.Resources.xóa_tìm_kiếm;
            picHuyTimKiem.Location = new Point(353, 36);
            picHuyTimKiem.Name = "picHuyTimKiem";
            picHuyTimKiem.Size = new Size(26, 26);
            picHuyTimKiem.SizeMode = PictureBoxSizeMode.Zoom;
            picHuyTimKiem.TabIndex = 11;
            picHuyTimKiem.TabStop = false;
            picHuyTimKiem.Click += picHuyTimKiem_Click;
            picHuyTimKiem.MouseEnter += picHuyTimKiem_MouseEnter;
            picHuyTimKiem.MouseLeave += picHuyTimKiem_MouseLeave;
            // 
            // radNam
            // 
            radNam.Location = new Point(408, 34);
            radNam.Name = "radNam";
            radNam.Size = new Size(156, 31);
            radNam.TabIndex = 9;
            radNam.Values.Text = "Theo năm";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(26, 36);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(258, 27);
            txtTimKiem.TabIndex = 8;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cboTrangThai);
            groupBox2.Controls.Add(kryptonLabel8);
            groupBox2.Controls.Add(cboThang);
            groupBox2.Controls.Add(cboNam);
            groupBox2.Controls.Add(lblThang);
            groupBox2.Controls.Add(lblNam);
            groupBox2.Location = new Point(28, 25);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(777, 83);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Tag = "theme";
            groupBox2.Text = "Thông tin bảng công";
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.DropDownWidth = 207;
            cboTrangThai.Enabled = false;
            cboTrangThai.Location = new Point(587, 34);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(156, 26);
            cboTrangThai.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboTrangThai.TabIndex = 5;
            // 
            // kryptonLabel8
            // 
            kryptonLabel8.Location = new Point(479, 32);
            kryptonLabel8.Name = "kryptonLabel8";
            kryptonLabel8.Size = new Size(143, 31);
            kryptonLabel8.TabIndex = 4;
            kryptonLabel8.Values.Text = "Trạng thái (*):";
            // 
            // cboThang
            // 
            cboThang.DropDownWidth = 122;
            cboThang.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" });
            cboThang.Location = new Point(339, 36);
            cboThang.Name = "cboThang";
            cboThang.Size = new Size(122, 26);
            cboThang.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboThang.TabIndex = 3;
            // 
            // cboNam
            // 
            cboNam.DropDownWidth = 122;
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
            // groupBox1
            // 
            groupBox1.Controls.Add(groupBox7);
            groupBox1.Controls.Add(dgvHienThi);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1582, 719);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Tag = "theme";
            groupBox1.Text = "Danh sách bảng công";
            // 
            // groupBox7
            // 
            groupBox7.BackColor = Color.White;
            groupBox7.Controls.Add(lblTongBangCong);
            groupBox7.Controls.Add(progressDaThanhToan);
            groupBox7.Controls.Add(progressDaTinhLuong);
            groupBox7.Controls.Add(progressDaKhoa);
            groupBox7.Controls.Add(progressDaMo);
            groupBox7.Controls.Add(kryptonLabel2);
            groupBox7.Controls.Add(progressChoMoChamCong);
            groupBox7.Controls.Add(kryptonLabel19);
            groupBox7.Controls.Add(kryptonLabel20);
            groupBox7.Controls.Add(lblPhanTramDaThanhToan);
            groupBox7.Controls.Add(lblChoMoChamCong);
            groupBox7.Controls.Add(lblPhanTramDaTinhLuong);
            groupBox7.Controls.Add(lblPhanTramDaKhoa);
            groupBox7.Controls.Add(lblPhanTramDaMo);
            groupBox7.Controls.Add(lblPhanTramChoMoChamCong);
            groupBox7.Controls.Add(kryptonLabel14);
            groupBox7.Controls.Add(lblDaMo);
            groupBox7.Controls.Add(kryptonLabel7);
            groupBox7.Controls.Add(lblDaKhoa);
            groupBox7.Controls.Add(kryptonLabel18);
            groupBox7.Controls.Add(lblDaTinhLuong);
            groupBox7.Controls.Add(lblDaThanhToan);
            groupBox7.Dock = DockStyle.Bottom;
            groupBox7.Location = new Point(3, 637);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(1576, 79);
            groupBox7.TabIndex = 8;
            groupBox7.TabStop = false;
            groupBox7.Tag = "theme";
            groupBox7.Text = "Tình trạng bảng công";
            // 
            // lblTongBangCong
            // 
            lblTongBangCong.Location = new Point(18, 47);
            lblTongBangCong.Name = "lblTongBangCong";
            lblTongBangCong.Size = new Size(133, 31);
            lblTongBangCong.StateCommon.ShortText.Color1 = Color.FromArgb(239, 107, 72);
            lblTongBangCong.StateCommon.ShortText.Color2 = Color.FromArgb(239, 107, 72);
            lblTongBangCong.StateCommon.ShortText.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongBangCong.StateCommon.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            lblTongBangCong.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            lblTongBangCong.TabIndex = 17;
            lblTongBangCong.Values.Text = "20";
            // 
            // progressDaThanhToan
            // 
            progressDaThanhToan.Location = new Point(1336, 51);
            progressDaThanhToan.Name = "progressDaThanhToan";
            progressDaThanhToan.Size = new Size(174, 19);
            progressDaThanhToan.StateCommon.Back.Color1 = Color.FromArgb(239, 107, 72);
            progressDaThanhToan.StateDisabled.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.OneNote;
            progressDaThanhToan.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.OneNote;
            progressDaThanhToan.TabIndex = 0;
            progressDaThanhToan.TextBackdropColor = Color.Empty;
            progressDaThanhToan.TextShadowColor = Color.Empty;
            progressDaThanhToan.Values.Text = "";
            // 
            // progressDaTinhLuong
            // 
            progressDaTinhLuong.Location = new Point(1055, 51);
            progressDaTinhLuong.Name = "progressDaTinhLuong";
            progressDaTinhLuong.Size = new Size(174, 19);
            progressDaTinhLuong.StateCommon.Back.Color1 = Color.Red;
            progressDaTinhLuong.StateDisabled.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.OneNote;
            progressDaTinhLuong.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.OneNote;
            progressDaTinhLuong.TabIndex = 0;
            progressDaTinhLuong.TextBackdropColor = Color.Empty;
            progressDaTinhLuong.TextShadowColor = Color.Empty;
            progressDaTinhLuong.Values.Text = "";
            // 
            // progressDaKhoa
            // 
            progressDaKhoa.Location = new Point(774, 51);
            progressDaKhoa.Name = "progressDaKhoa";
            progressDaKhoa.Size = new Size(174, 19);
            progressDaKhoa.StateCommon.Back.Color1 = Color.Navy;
            progressDaKhoa.StateDisabled.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.OneNote;
            progressDaKhoa.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.OneNote;
            progressDaKhoa.TabIndex = 0;
            progressDaKhoa.TextBackdropColor = Color.Empty;
            progressDaKhoa.TextShadowColor = Color.Empty;
            progressDaKhoa.Values.Text = "";
            // 
            // progressDaMo
            // 
            progressDaMo.Location = new Point(493, 51);
            progressDaMo.Name = "progressDaMo";
            progressDaMo.Size = new Size(174, 19);
            progressDaMo.StateCommon.Back.Color1 = Color.Green;
            progressDaMo.StateDisabled.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.OneNote;
            progressDaMo.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.OneNote;
            progressDaMo.TabIndex = 0;
            progressDaMo.TextBackdropColor = Color.Empty;
            progressDaMo.TextShadowColor = Color.Empty;
            progressDaMo.Values.Text = "";
            // 
            // kryptonLabel2
            // 
            kryptonLabel2.Location = new Point(1346, 23);
            kryptonLabel2.Name = "kryptonLabel2";
            kryptonLabel2.Size = new Size(112, 31);
            kryptonLabel2.TabIndex = 16;
            kryptonLabel2.Values.Text = "Đã thanh toán:";
            // 
            // progressChoMoChamCong
            // 
            progressChoMoChamCong.Location = new Point(212, 51);
            progressChoMoChamCong.Name = "progressChoMoChamCong";
            progressChoMoChamCong.Size = new Size(174, 19);
            progressChoMoChamCong.StateCommon.Back.Color1 = Color.Gold;
            progressChoMoChamCong.StateDisabled.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.OneNote;
            progressChoMoChamCong.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.OneNote;
            progressChoMoChamCong.TabIndex = 0;
            progressChoMoChamCong.TextBackdropColor = Color.Empty;
            progressChoMoChamCong.TextShadowColor = Color.Empty;
            progressChoMoChamCong.Values.Text = "";
            // 
            // kryptonLabel19
            // 
            kryptonLabel19.Location = new Point(1067, 23);
            kryptonLabel19.Name = "kryptonLabel19";
            kryptonLabel19.Size = new Size(111, 31);
            kryptonLabel19.TabIndex = 16;
            kryptonLabel19.Values.Text = "Đã tính lương:";
            // 
            // kryptonLabel20
            // 
            kryptonLabel20.Location = new Point(18, 23);
            kryptonLabel20.Name = "kryptonLabel20";
            kryptonLabel20.Size = new Size(144, 31);
            kryptonLabel20.TabIndex = 16;
            kryptonLabel20.Values.Text = "Tổng số bảng công";
            // 
            // lblPhanTramDaThanhToan
            // 
            lblPhanTramDaThanhToan.Location = new Point(1510, 46);
            lblPhanTramDaThanhToan.Name = "lblPhanTramDaThanhToan";
            lblPhanTramDaThanhToan.Size = new Size(133, 31);
            lblPhanTramDaThanhToan.TabIndex = 16;
            lblPhanTramDaThanhToan.Values.Text = "0%";
            // 
            // lblChoMoChamCong
            // 
            lblChoMoChamCong.Location = new Point(350, 23);
            lblChoMoChamCong.Name = "lblChoMoChamCong";
            lblChoMoChamCong.Size = new Size(113, 31);
            lblChoMoChamCong.StateCommon.ShortText.Color1 = Color.Gold;
            lblChoMoChamCong.StateCommon.ShortText.Color2 = Color.FromArgb(239, 107, 72);
            lblChoMoChamCong.StateCommon.ShortText.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChoMoChamCong.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            lblChoMoChamCong.TabIndex = 17;
            lblChoMoChamCong.Values.Text = "20";
            // 
            // lblPhanTramDaTinhLuong
            // 
            lblPhanTramDaTinhLuong.Location = new Point(1237, 46);
            lblPhanTramDaTinhLuong.Name = "lblPhanTramDaTinhLuong";
            lblPhanTramDaTinhLuong.Size = new Size(133, 31);
            lblPhanTramDaTinhLuong.TabIndex = 16;
            lblPhanTramDaTinhLuong.Values.Text = "0%";
            // 
            // lblPhanTramDaKhoa
            // 
            lblPhanTramDaKhoa.Location = new Point(951, 46);
            lblPhanTramDaKhoa.Name = "lblPhanTramDaKhoa";
            lblPhanTramDaKhoa.Size = new Size(133, 31);
            lblPhanTramDaKhoa.TabIndex = 16;
            lblPhanTramDaKhoa.Values.Text = "0%";
            // 
            // lblPhanTramDaMo
            // 
            lblPhanTramDaMo.Location = new Point(673, 46);
            lblPhanTramDaMo.Name = "lblPhanTramDaMo";
            lblPhanTramDaMo.Size = new Size(133, 31);
            lblPhanTramDaMo.TabIndex = 16;
            lblPhanTramDaMo.Values.Text = "0%";
            // 
            // lblPhanTramChoMoChamCong
            // 
            lblPhanTramChoMoChamCong.Location = new Point(385, 46);
            lblPhanTramChoMoChamCong.Name = "lblPhanTramChoMoChamCong";
            lblPhanTramChoMoChamCong.Size = new Size(133, 31);
            lblPhanTramChoMoChamCong.TabIndex = 16;
            lblPhanTramChoMoChamCong.Values.Text = "0%";
            // 
            // kryptonLabel14
            // 
            kryptonLabel14.Location = new Point(205, 23);
            kryptonLabel14.Name = "kryptonLabel14";
            kryptonLabel14.Size = new Size(149, 31);
            kryptonLabel14.TabIndex = 16;
            kryptonLabel14.Values.Text = "Chờ mở chấm công:";
            // 
            // lblDaMo
            // 
            lblDaMo.Location = new Point(591, 23);
            lblDaMo.Name = "lblDaMo";
            lblDaMo.Size = new Size(113, 31);
            lblDaMo.StateCommon.ShortText.Color1 = Color.Green;
            lblDaMo.StateCommon.ShortText.Color2 = Color.FromArgb(239, 107, 72);
            lblDaMo.StateCommon.ShortText.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDaMo.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            lblDaMo.TabIndex = 17;
            lblDaMo.Values.Text = "20";
            // 
            // kryptonLabel7
            // 
            kryptonLabel7.Location = new Point(531, 23);
            kryptonLabel7.Name = "kryptonLabel7";
            kryptonLabel7.Size = new Size(111, 31);
            kryptonLabel7.TabIndex = 16;
            kryptonLabel7.Values.Text = "Đã mở:";
            // 
            // lblDaKhoa
            // 
            lblDaKhoa.Location = new Point(883, 23);
            lblDaKhoa.Name = "lblDaKhoa";
            lblDaKhoa.Size = new Size(113, 31);
            lblDaKhoa.StateCommon.ShortText.Color1 = Color.Navy;
            lblDaKhoa.StateCommon.ShortText.Color2 = Color.FromArgb(239, 107, 72);
            lblDaKhoa.StateCommon.ShortText.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDaKhoa.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            lblDaKhoa.TabIndex = 17;
            lblDaKhoa.Values.Text = "20";
            // 
            // kryptonLabel18
            // 
            kryptonLabel18.Location = new Point(814, 23);
            kryptonLabel18.Name = "kryptonLabel18";
            kryptonLabel18.Size = new Size(111, 31);
            kryptonLabel18.TabIndex = 16;
            kryptonLabel18.Values.Text = "Đã khóa:";
            // 
            // lblDaTinhLuong
            // 
            lblDaTinhLuong.Location = new Point(1179, 23);
            lblDaTinhLuong.Name = "lblDaTinhLuong";
            lblDaTinhLuong.Size = new Size(113, 31);
            lblDaTinhLuong.StateCommon.ShortText.Color1 = Color.Red;
            lblDaTinhLuong.StateCommon.ShortText.Color2 = Color.FromArgb(239, 107, 72);
            lblDaTinhLuong.StateCommon.ShortText.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDaTinhLuong.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            lblDaTinhLuong.TabIndex = 17;
            lblDaTinhLuong.Values.Text = "20";
            // 
            // lblDaThanhToan
            // 
            lblDaThanhToan.Location = new Point(1455, 23);
            lblDaThanhToan.Name = "lblDaThanhToan";
            lblDaThanhToan.Size = new Size(113, 31);
            lblDaThanhToan.StateCommon.ShortText.Color1 = Color.FromArgb(239, 107, 72);
            lblDaThanhToan.StateCommon.ShortText.Color2 = Color.FromArgb(239, 107, 72);
            lblDaThanhToan.StateCommon.ShortText.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDaThanhToan.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            lblDaThanhToan.TabIndex = 17;
            lblDaThanhToan.Values.Text = "20";
            // 
            // kryptonToolStrip1
            // 
            kryptonToolStrip1.Font = new Font("Segoe UI", 9F);
            kryptonToolStrip1.ImageScalingSize = new Size(20, 20);
            kryptonToolStrip1.Items.AddRange(new ToolStripItem[] { btnThem, lblTaoBangCongThang, btnSua, lblSua, btnXoa, lblXoa, btnLuu, lblLuu, btnHuyBo, lblThoat, btnThoat, toolStripLabel6 });
            kryptonToolStrip1.Location = new Point(0, 0);
            kryptonToolStrip1.Name = "kryptonToolStrip1";
            kryptonToolStrip1.Size = new Size(1582, 27);
            kryptonToolStrip1.TabIndex = 18;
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
            btnThem.Text = "Tạo bảng công tháng";
            btnThem.Click += btnThem_Click;
            // 
            // lblTaoBangCongThang
            // 
            lblTaoBangCongThang.Name = "lblTaoBangCongThang";
            lblTaoBangCongThang.Size = new Size(151, 24);
            lblTaoBangCongThang.Tag = "Them";
            lblTaoBangCongThang.Text = "Tạo bảng công tháng";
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
            // errTimKiem
            // 
            errTimKiem.ContainerControl = this;
            // 
            // errThang
            // 
            errThang.ContainerControl = this;
            // 
            // frmBangCong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1582, 886);
            Controls.Add(splitContainer1);
            Controls.Add(kryptonToolStrip1);
            Font = new Font("Segoe UI", 9F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmBangCong";
            Text = "frmBangCong";
            Load += frmBangCong_Load;
            ((System.ComponentModel.ISupportInitialize)errNam).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).EndInit();
            mnCapNhat.ResumeLayout(false);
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
            ((System.ComponentModel.ISupportInitialize)cboTrangThai).EndInit();
            ((System.ComponentModel.ISupportInitialize)cboThang).EndInit();
            ((System.ComponentModel.ISupportInitialize)cboNam).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox7.ResumeLayout(false);
            groupBox7.PerformLayout();
            kryptonToolStrip1.ResumeLayout(false);
            kryptonToolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errTimKiem).EndInit();
            ((System.ComponentModel.ISupportInitialize)errThang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ErrorProvider errNam;
        private SplitContainer splitContainer1;
        private GroupBox grpTimKiem;
        private PictureBox picTimKiem;
        private Krypton.Toolkit.KryptonRadioButton radThang;
        private PictureBox picHuyTimKiem;
        private Krypton.Toolkit.KryptonRadioButton radNam;
        private Krypton.Toolkit.KryptonTextBox txtTimKiem;
        private GroupBox groupBox2;
        private Krypton.Toolkit.KryptonComboBox cboThang;
        private Krypton.Toolkit.KryptonComboBox cboNam;
        private Krypton.Toolkit.KryptonLabel lblThang;
        private Krypton.Toolkit.KryptonLabel lblNam;
        private GroupBox groupBox1;
        private Krypton.Toolkit.KryptonDataGridView dgvHienThi;
        private Krypton.Toolkit.KryptonToolStrip kryptonToolStrip1;
        private ToolStripButton btnThem;
        private ToolStripLabel lblTaoBangCongThang;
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
        private ErrorProvider errTimKiem;
        private ErrorProvider errThang;
        private DataGridViewTextBoxColumn BangCongID;
        private DataGridViewTextBoxColumn Nam;
        private DataGridViewTextBoxColumn Thang;
        private DataGridViewTextBoxColumn TrangThai;
        private DataGridViewTextBoxColumn TrangThaiText;
        private Krypton.Toolkit.KryptonComboBox cboTrangThai;
        private Krypton.Toolkit.KryptonLabel kryptonLabel8;
        private GroupBox groupBox7;
        private Krypton.Toolkit.KryptonLabel lblDaMo;
        private Krypton.Toolkit.KryptonLabel lblDaTinhLuong;
        private Krypton.Toolkit.KryptonLabel lblDaKhoa;
        private Krypton.Toolkit.KryptonLabel lblTongBangCong;
        private Krypton.Toolkit.KryptonProgressBar progressDaTinhLuong;
        private Krypton.Toolkit.KryptonProgressBar progressDaKhoa;
        private Krypton.Toolkit.KryptonProgressBar progressDaMo;
        private Krypton.Toolkit.KryptonProgressBar progressChoMoChamCong;
        private Krypton.Toolkit.KryptonLabel kryptonLabel19;
        private Krypton.Toolkit.KryptonLabel kryptonLabel18;
        private Krypton.Toolkit.KryptonLabel kryptonLabel7;
        private Krypton.Toolkit.KryptonLabel kryptonLabel20;
        private Krypton.Toolkit.KryptonLabel lblChoMoChamCong;
        private Krypton.Toolkit.KryptonLabel lblPhanTramDaTinhLuong;
        private Krypton.Toolkit.KryptonLabel lblPhanTramDaKhoa;
        private Krypton.Toolkit.KryptonLabel lblPhanTramDaMo;
        private Krypton.Toolkit.KryptonLabel lblPhanTramChoMoChamCong;
        private Krypton.Toolkit.KryptonLabel kryptonLabel14;
        private Krypton.Toolkit.KryptonLabel lblDaThanhToan;
        private Krypton.Toolkit.KryptonProgressBar progressDaThanhToan;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private Krypton.Toolkit.KryptonLabel lblPhanTramDaThanhToan;
        private ContextMenuStrip mnCapNhat;
        private ToolStripMenuItem btnMoChamCong;
        private ToolStripMenuItem btnKhoaChamCong;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem btnXemChiTiet;
    }
}