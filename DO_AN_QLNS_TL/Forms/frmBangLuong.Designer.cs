namespace DO_AN_QLNS_TL.Forms.Tabs
{
    partial class frmBangLuong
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
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBangLuong));
            cboNam = new Krypton.Toolkit.KryptonComboBox();
            lblNam = new Krypton.Toolkit.KryptonLabel();
            mnCapNhat = new ContextMenuStrip(components);
            btnMoTinhBangLuong = new ToolStripMenuItem();
            btnXacNhanDaTinh = new ToolStripMenuItem();
            btnXacNhanDaThanhToan = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            btnXemChiTiet = new ToolStripMenuItem();
            errTimKiem = new ErrorProvider(components);
            kryptonToolStrip1 = new Krypton.Toolkit.KryptonToolStrip();
            btnTaoBangLuong = new ToolStripButton();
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
            lblThang = new Krypton.Toolkit.KryptonLabel();
            errThang = new ErrorProvider(components);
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
            groupBox1 = new GroupBox();
            dgvHienThi = new Krypton.Toolkit.KryptonDataGridView();
            BangLuongID = new DataGridViewTextBoxColumn();
            Nam = new DataGridViewTextBoxColumn();
            Thang = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            TrangThaiText = new DataGridViewTextBoxColumn();
            TongTien = new DataGridViewTextBoxColumn();
            groupBox7 = new GroupBox();
            lblTongBangLuong = new Krypton.Toolkit.KryptonLabel();
            progressDaThanhToan = new Krypton.Toolkit.KryptonProgressBar();
            progressDaTinhLuong = new Krypton.Toolkit.KryptonProgressBar();
            progressDangTinh = new Krypton.Toolkit.KryptonProgressBar();
            progressChoMoBangLuong = new Krypton.Toolkit.KryptonProgressBar();
            kryptonLabel19 = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel20 = new Krypton.Toolkit.KryptonLabel();
            lblChoMoBangLuong = new Krypton.Toolkit.KryptonLabel();
            lblPhanTramDaThanhToan = new Krypton.Toolkit.KryptonLabel();
            lblPhanTramDaTinhLuong = new Krypton.Toolkit.KryptonLabel();
            lblPhanTramDangTinh = new Krypton.Toolkit.KryptonLabel();
            lblPhanTramChoMoBangLuong = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel14 = new Krypton.Toolkit.KryptonLabel();
            lblDangTinh = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel7 = new Krypton.Toolkit.KryptonLabel();
            lblDaTinhLuong = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel18 = new Krypton.Toolkit.KryptonLabel();
            lblDaThanhToan = new Krypton.Toolkit.KryptonLabel();
            errNam = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)cboNam).BeginInit();
            mnCapNhat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errTimKiem).BeginInit();
            kryptonToolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errThang).BeginInit();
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
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).BeginInit();
            groupBox7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errNam).BeginInit();
            SuspendLayout();
            // 
            // cboNam
            // 
            cboNam.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNam.DropDownWidth = 122;
            cboNam.Location = new Point(107, 36);
            cboNam.Name = "cboNam";
            cboNam.Size = new Size(122, 26);
            cboNam.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboNam.TabIndex = 3;
            // 
            // lblNam
            // 
            lblNam.Location = new Point(29, 34);
            lblNam.Name = "lblNam";
            lblNam.Size = new Size(160, 31);
            lblNam.TabIndex = 0;
            lblNam.Values.Text = "Năm (*):";
            // 
            // mnCapNhat
            // 
            mnCapNhat.Font = new Font("Segoe UI", 9F);
            mnCapNhat.ImageScalingSize = new Size(20, 20);
            mnCapNhat.Items.AddRange(new ToolStripItem[] { btnMoTinhBangLuong, btnXacNhanDaTinh, btnXacNhanDaThanhToan, toolStripMenuItem1, btnXemChiTiet });
            mnCapNhat.Name = "mnCapNhat";
            mnCapNhat.Size = new Size(288, 114);
            mnCapNhat.Tag = "Khac";
            // 
            // btnMoTinhBangLuong
            // 
            btnMoTinhBangLuong.Image = Properties.Resources.cìa_khóa1;
            btnMoTinhBangLuong.Name = "btnMoTinhBangLuong";
            btnMoTinhBangLuong.ShortcutKeys = Keys.Alt | Keys.M;
            btnMoTinhBangLuong.Size = new Size(287, 26);
            btnMoTinhBangLuong.Text = "Mở tính bảng lương";
            btnMoTinhBangLuong.Click += btnMoTinhBangLuong_Click;
            // 
            // btnXacNhanDaTinh
            // 
            btnXacNhanDaTinh.Image = Properties.Resources.icon_tính_lương;
            btnXacNhanDaTinh.Name = "btnXacNhanDaTinh";
            btnXacNhanDaTinh.ShortcutKeys = Keys.Alt | Keys.T;
            btnXacNhanDaTinh.Size = new Size(287, 26);
            btnXacNhanDaTinh.Text = "Xác nhân đã tính";
            btnXacNhanDaTinh.Click += btnXacNhanDaTinh_Click;
            // 
            // btnXacNhanDaThanhToan
            // 
            btnXacNhanDaThanhToan.Image = Properties.Resources.iconkhoa1;
            btnXacNhanDaThanhToan.Name = "btnXacNhanDaThanhToan";
            btnXacNhanDaThanhToan.ShortcutKeys = Keys.Alt | Keys.D;
            btnXacNhanDaThanhToan.Size = new Size(287, 26);
            btnXacNhanDaThanhToan.Text = "Xác nhận đã thanh toán";
            btnXacNhanDaThanhToan.Click += btnXacNhanDaThanhToan_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(284, 6);
            // 
            // btnXemChiTiet
            // 
            btnXemChiTiet.Image = Properties.Resources.xem1;
            btnXemChiTiet.Name = "btnXemChiTiet";
            btnXemChiTiet.ShortcutKeys = Keys.Alt | Keys.L;
            btnXemChiTiet.Size = new Size(287, 26);
            btnXemChiTiet.Tag = "";
            btnXemChiTiet.Text = "Xem chi tiết";
            btnXemChiTiet.Click += btnXemChiTiet_Click;
            // 
            // errTimKiem
            // 
            errTimKiem.ContainerControl = this;
            // 
            // kryptonToolStrip1
            // 
            kryptonToolStrip1.Font = new Font("Segoe UI", 9F);
            kryptonToolStrip1.ImageScalingSize = new Size(20, 20);
            kryptonToolStrip1.Items.AddRange(new ToolStripItem[] { btnTaoBangLuong, lblTaoBangCongThang, btnSua, lblSua, btnXoa, lblXoa, btnLuu, lblLuu, btnHuyBo, lblThoat, btnThoat, toolStripLabel6 });
            kryptonToolStrip1.Location = new Point(0, 0);
            kryptonToolStrip1.Name = "kryptonToolStrip1";
            kryptonToolStrip1.Size = new Size(1582, 27);
            kryptonToolStrip1.TabIndex = 20;
            kryptonToolStrip1.Text = "kryptonToolStrip1";
            // 
            // btnTaoBangLuong
            // 
            btnTaoBangLuong.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnTaoBangLuong.Image = Properties.Resources.icon_thêm;
            btnTaoBangLuong.ImageTransparentColor = Color.Magenta;
            btnTaoBangLuong.Name = "btnTaoBangLuong";
            btnTaoBangLuong.Size = new Size(29, 24);
            btnTaoBangLuong.Tag = "Them";
            btnTaoBangLuong.Text = "Tạo bảng lương tháng";
            btnTaoBangLuong.Click += btnTaoBangLuong_Click;
            // 
            // lblTaoBangCongThang
            // 
            lblTaoBangCongThang.Name = "lblTaoBangCongThang";
            lblTaoBangCongThang.Size = new Size(157, 24);
            lblTaoBangCongThang.Tag = "Them";
            lblTaoBangCongThang.Text = "Tạo bảng lương tháng";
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
            // lblThang
            // 
            lblThang.Location = new Point(256, 34);
            lblThang.Name = "lblThang";
            lblThang.Size = new Size(160, 31);
            lblThang.TabIndex = 0;
            lblThang.Values.Text = "Tháng (*):";
            // 
            // errThang
            // 
            errThang.ContainerControl = this;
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
            splitContainer1.Panel2.Controls.Add(groupBox7);
            splitContainer1.Size = new Size(1582, 859);
            splitContainer1.SplitterDistance = 136;
            splitContainer1.TabIndex = 19;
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
            groupBox2.Text = "Thông tin bảng lương";
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.DropDownWidth = 207;
            cboTrangThai.Enabled = false;
            cboTrangThai.Location = new Point(610, 36);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(122, 26);
            cboTrangThai.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboTrangThai.TabIndex = 5;
            // 
            // kryptonLabel8
            // 
            kryptonLabel8.Location = new Point(502, 34);
            kryptonLabel8.Name = "kryptonLabel8";
            kryptonLabel8.Size = new Size(143, 31);
            kryptonLabel8.TabIndex = 4;
            kryptonLabel8.Values.Text = "Trạng thái (*):";
            // 
            // cboThang
            // 
            cboThang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboThang.DropDownWidth = 122;
            cboThang.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" });
            cboThang.Location = new Point(339, 36);
            cboThang.Name = "cboThang";
            cboThang.Size = new Size(122, 26);
            cboThang.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboThang.TabIndex = 3;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvHienThi);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1582, 640);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Tag = "theme";
            groupBox1.Text = "Danh sách bảng lương";
            // 
            // dgvHienThi
            // 
            dgvHienThi.AllowUserToAddRows = false;
            dgvHienThi.AllowUserToDeleteRows = false;
            dgvHienThi.AutoGenerateKryptonColumns = false;
            dgvHienThi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHienThi.BorderStyle = BorderStyle.None;
            dgvHienThi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHienThi.Columns.AddRange(new DataGridViewColumn[] { BangLuongID, Nam, Thang, TrangThai, TrangThaiText, TongTien });
            dgvHienThi.ContextMenuStrip = mnCapNhat;
            dgvHienThi.Dock = DockStyle.Fill;
            dgvHienThi.Location = new Point(3, 23);
            dgvHienThi.MultiSelect = false;
            dgvHienThi.Name = "dgvHienThi";
            dgvHienThi.ReadOnly = true;
            dgvHienThi.RowHeadersWidth = 51;
            dgvHienThi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHienThi.Size = new Size(1576, 614);
            dgvHienThi.StateCommon.Background.Color1 = SystemColors.ButtonFace;
            dgvHienThi.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList;
            dgvHienThi.StateCommon.HeaderColumn.Back.Color1 = Color.FromArgb(45, 45, 166);
            dgvHienThi.StateCommon.HeaderColumn.Back.Color2 = Color.FromArgb(39, 39, 128);
            dgvHienThi.StateCommon.HeaderColumn.Content.Color1 = Color.White;
            dgvHienThi.StateCommon.HeaderColumn.Content.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dgvHienThi.StateCommon.HeaderColumn.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            dgvHienThi.StateCommon.HeaderColumn.Content.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            dgvHienThi.TabIndex = 2;
            dgvHienThi.CellDoubleClick += dgvHienThi_CellDoubleClick;
            // 
            // BangLuongID
            // 
            BangLuongID.DataPropertyName = "ID";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            BangLuongID.DefaultCellStyle = dataGridViewCellStyle1;
            BangLuongID.HeaderText = "ID";
            BangLuongID.MinimumWidth = 6;
            BangLuongID.Name = "BangLuongID";
            BangLuongID.ReadOnly = true;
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
            // TongTien
            // 
            TongTien.DataPropertyName = "TongTien";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.OrangeRed;
            dataGridViewCellStyle5.Format = "N2";
            TongTien.DefaultCellStyle = dataGridViewCellStyle5;
            TongTien.HeaderText = "Tổng tiền";
            TongTien.MinimumWidth = 6;
            TongTien.Name = "TongTien";
            TongTien.ReadOnly = true;
            // 
            // groupBox7
            // 
            groupBox7.BackColor = Color.White;
            groupBox7.Controls.Add(lblTongBangLuong);
            groupBox7.Controls.Add(progressDaThanhToan);
            groupBox7.Controls.Add(progressDaTinhLuong);
            groupBox7.Controls.Add(progressDangTinh);
            groupBox7.Controls.Add(progressChoMoBangLuong);
            groupBox7.Controls.Add(kryptonLabel19);
            groupBox7.Controls.Add(kryptonLabel20);
            groupBox7.Controls.Add(lblChoMoBangLuong);
            groupBox7.Controls.Add(lblPhanTramDaThanhToan);
            groupBox7.Controls.Add(lblPhanTramDaTinhLuong);
            groupBox7.Controls.Add(lblPhanTramDangTinh);
            groupBox7.Controls.Add(lblPhanTramChoMoBangLuong);
            groupBox7.Controls.Add(kryptonLabel14);
            groupBox7.Controls.Add(lblDangTinh);
            groupBox7.Controls.Add(kryptonLabel7);
            groupBox7.Controls.Add(lblDaTinhLuong);
            groupBox7.Controls.Add(kryptonLabel18);
            groupBox7.Controls.Add(lblDaThanhToan);
            groupBox7.Dock = DockStyle.Bottom;
            groupBox7.Location = new Point(0, 640);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(1582, 79);
            groupBox7.TabIndex = 9;
            groupBox7.TabStop = false;
            groupBox7.Tag = "theme";
            groupBox7.Text = "Tình trạng bảng lương";
            // 
            // lblTongBangLuong
            // 
            lblTongBangLuong.Location = new Point(18, 47);
            lblTongBangLuong.Name = "lblTongBangLuong";
            lblTongBangLuong.Size = new Size(133, 31);
            lblTongBangLuong.StateCommon.ShortText.Color1 = Color.FromArgb(239, 107, 72);
            lblTongBangLuong.StateCommon.ShortText.Color2 = Color.FromArgb(239, 107, 72);
            lblTongBangLuong.StateCommon.ShortText.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongBangLuong.StateCommon.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            lblTongBangLuong.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            lblTongBangLuong.TabIndex = 17;
            lblTongBangLuong.Values.Text = "20";
            // 
            // progressDaThanhToan
            // 
            progressDaThanhToan.Location = new Point(1052, 51);
            progressDaThanhToan.Name = "progressDaThanhToan";
            progressDaThanhToan.Size = new Size(174, 19);
            progressDaThanhToan.StateCommon.Back.Color1 = Color.Red;
            progressDaThanhToan.StateDisabled.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.OneNote;
            progressDaThanhToan.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.OneNote;
            progressDaThanhToan.TabIndex = 0;
            progressDaThanhToan.TextBackdropColor = Color.Empty;
            progressDaThanhToan.TextShadowColor = Color.Empty;
            progressDaThanhToan.Values.Text = "";
            // 
            // progressDaTinhLuong
            // 
            progressDaTinhLuong.Location = new Point(774, 51);
            progressDaTinhLuong.Name = "progressDaTinhLuong";
            progressDaTinhLuong.Size = new Size(174, 19);
            progressDaTinhLuong.StateCommon.Back.Color1 = Color.Navy;
            progressDaTinhLuong.StateDisabled.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.OneNote;
            progressDaTinhLuong.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.OneNote;
            progressDaTinhLuong.TabIndex = 0;
            progressDaTinhLuong.TextBackdropColor = Color.Empty;
            progressDaTinhLuong.TextShadowColor = Color.Empty;
            progressDaTinhLuong.Values.Text = "";
            // 
            // progressDangTinh
            // 
            progressDangTinh.Location = new Point(493, 51);
            progressDangTinh.Name = "progressDangTinh";
            progressDangTinh.Size = new Size(174, 19);
            progressDangTinh.StateCommon.Back.Color1 = Color.Green;
            progressDangTinh.StateDisabled.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.OneNote;
            progressDangTinh.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.OneNote;
            progressDangTinh.TabIndex = 0;
            progressDangTinh.TextBackdropColor = Color.Empty;
            progressDangTinh.TextShadowColor = Color.Empty;
            progressDangTinh.Values.Text = "";
            // 
            // progressChoMoBangLuong
            // 
            progressChoMoBangLuong.Location = new Point(212, 51);
            progressChoMoBangLuong.Name = "progressChoMoBangLuong";
            progressChoMoBangLuong.Size = new Size(174, 19);
            progressChoMoBangLuong.StateCommon.Back.Color1 = Color.Gold;
            progressChoMoBangLuong.StateDisabled.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.OneNote;
            progressChoMoBangLuong.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.OneNote;
            progressChoMoBangLuong.TabIndex = 0;
            progressChoMoBangLuong.TextBackdropColor = Color.Empty;
            progressChoMoBangLuong.TextShadowColor = Color.Empty;
            progressChoMoBangLuong.Values.Text = "";
            // 
            // kryptonLabel19
            // 
            kryptonLabel19.Location = new Point(1064, 23);
            kryptonLabel19.Name = "kryptonLabel19";
            kryptonLabel19.Size = new Size(112, 31);
            kryptonLabel19.TabIndex = 16;
            kryptonLabel19.Values.Text = "Đã thanh toán:";
            // 
            // kryptonLabel20
            // 
            kryptonLabel20.Location = new Point(18, 23);
            kryptonLabel20.Name = "kryptonLabel20";
            kryptonLabel20.Size = new Size(149, 31);
            kryptonLabel20.TabIndex = 16;
            kryptonLabel20.Values.Text = "Tổng số bảng lương";
            // 
            // lblChoMoBangLuong
            // 
            lblChoMoBangLuong.Location = new Point(350, 23);
            lblChoMoBangLuong.Name = "lblChoMoBangLuong";
            lblChoMoBangLuong.Size = new Size(113, 31);
            lblChoMoBangLuong.StateCommon.ShortText.Color1 = Color.Gold;
            lblChoMoBangLuong.StateCommon.ShortText.Color2 = Color.FromArgb(239, 107, 72);
            lblChoMoBangLuong.StateCommon.ShortText.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChoMoBangLuong.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            lblChoMoBangLuong.TabIndex = 17;
            lblChoMoBangLuong.Values.Text = "20";
            // 
            // lblPhanTramDaThanhToan
            // 
            lblPhanTramDaThanhToan.Location = new Point(1234, 46);
            lblPhanTramDaThanhToan.Name = "lblPhanTramDaThanhToan";
            lblPhanTramDaThanhToan.Size = new Size(133, 31);
            lblPhanTramDaThanhToan.TabIndex = 16;
            lblPhanTramDaThanhToan.Values.Text = "0%";
            // 
            // lblPhanTramDaTinhLuong
            // 
            lblPhanTramDaTinhLuong.Location = new Point(951, 46);
            lblPhanTramDaTinhLuong.Name = "lblPhanTramDaTinhLuong";
            lblPhanTramDaTinhLuong.Size = new Size(133, 31);
            lblPhanTramDaTinhLuong.TabIndex = 16;
            lblPhanTramDaTinhLuong.Values.Text = "0%";
            // 
            // lblPhanTramDangTinh
            // 
            lblPhanTramDangTinh.Location = new Point(673, 46);
            lblPhanTramDangTinh.Name = "lblPhanTramDangTinh";
            lblPhanTramDangTinh.Size = new Size(133, 31);
            lblPhanTramDangTinh.TabIndex = 16;
            lblPhanTramDangTinh.Values.Text = "0%";
            // 
            // lblPhanTramChoMoBangLuong
            // 
            lblPhanTramChoMoBangLuong.Location = new Point(385, 46);
            lblPhanTramChoMoBangLuong.Name = "lblPhanTramChoMoBangLuong";
            lblPhanTramChoMoBangLuong.Size = new Size(133, 31);
            lblPhanTramChoMoBangLuong.TabIndex = 16;
            lblPhanTramChoMoBangLuong.Values.Text = "0%";
            // 
            // kryptonLabel14
            // 
            kryptonLabel14.Location = new Point(205, 23);
            kryptonLabel14.Name = "kryptonLabel14";
            kryptonLabel14.Size = new Size(152, 31);
            kryptonLabel14.TabIndex = 16;
            kryptonLabel14.Values.Text = "Chờ mở bảng lương:";
            // 
            // lblDangTinh
            // 
            lblDangTinh.Location = new Point(602, 23);
            lblDangTinh.Name = "lblDangTinh";
            lblDangTinh.Size = new Size(113, 31);
            lblDangTinh.StateCommon.ShortText.Color1 = Color.Green;
            lblDangTinh.StateCommon.ShortText.Color2 = Color.FromArgb(239, 107, 72);
            lblDangTinh.StateCommon.ShortText.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDangTinh.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            lblDangTinh.TabIndex = 17;
            lblDangTinh.Values.Text = "20";
            // 
            // kryptonLabel7
            // 
            kryptonLabel7.Location = new Point(518, 23);
            kryptonLabel7.Name = "kryptonLabel7";
            kryptonLabel7.Size = new Size(111, 31);
            kryptonLabel7.TabIndex = 16;
            kryptonLabel7.Values.Text = "Đang tính:";
            // 
            // lblDaTinhLuong
            // 
            lblDaTinhLuong.Location = new Point(896, 23);
            lblDaTinhLuong.Name = "lblDaTinhLuong";
            lblDaTinhLuong.Size = new Size(113, 31);
            lblDaTinhLuong.StateCommon.ShortText.Color1 = Color.Navy;
            lblDaTinhLuong.StateCommon.ShortText.Color2 = Color.FromArgb(239, 107, 72);
            lblDaTinhLuong.StateCommon.ShortText.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDaTinhLuong.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            lblDaTinhLuong.TabIndex = 17;
            lblDaTinhLuong.Values.Text = "20";
            // 
            // kryptonLabel18
            // 
            kryptonLabel18.Location = new Point(789, 23);
            kryptonLabel18.Name = "kryptonLabel18";
            kryptonLabel18.Size = new Size(111, 31);
            kryptonLabel18.TabIndex = 16;
            kryptonLabel18.Values.Text = "Đã tính lương:";
            // 
            // lblDaThanhToan
            // 
            lblDaThanhToan.Location = new Point(1176, 23);
            lblDaThanhToan.Name = "lblDaThanhToan";
            lblDaThanhToan.Size = new Size(113, 31);
            lblDaThanhToan.StateCommon.ShortText.Color1 = Color.Red;
            lblDaThanhToan.StateCommon.ShortText.Color2 = Color.FromArgb(239, 107, 72);
            lblDaThanhToan.StateCommon.ShortText.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDaThanhToan.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            lblDaThanhToan.TabIndex = 17;
            lblDaThanhToan.Values.Text = "20";
            // 
            // errNam
            // 
            errNam.ContainerControl = this;
            // 
            // frmBangLuong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1582, 886);
            Controls.Add(splitContainer1);
            Controls.Add(kryptonToolStrip1);
            Font = new Font("Segoe UI", 9F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmBangLuong";
            Text = "frmBangLuong";
            Load += frmBangLuong_Load;
            ((System.ComponentModel.ISupportInitialize)cboNam).EndInit();
            mnCapNhat.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)errTimKiem).EndInit();
            kryptonToolStrip1.ResumeLayout(false);
            kryptonToolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errThang).EndInit();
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
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).EndInit();
            groupBox7.ResumeLayout(false);
            groupBox7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errNam).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Krypton.Toolkit.KryptonComboBox cboNam;
        private Krypton.Toolkit.KryptonLabel lblNam;
        private ContextMenuStrip mnCapNhat;
        private ToolStripMenuItem btnMoTinhBangLuong;
        private ToolStripMenuItem btnXacNhanDaTinh;
        private ToolStripMenuItem btnXacNhanDaThanhToan;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem btnXemChiTiet;
        private ErrorProvider errTimKiem;
        private Krypton.Toolkit.KryptonToolStrip kryptonToolStrip1;
        private ToolStripButton btnTaoBangLuong;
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
        private SplitContainer splitContainer1;
        private GroupBox grpTimKiem;
        private PictureBox picTimKiem;
        private Krypton.Toolkit.KryptonRadioButton radThang;
        private PictureBox picHuyTimKiem;
        private Krypton.Toolkit.KryptonRadioButton radNam;
        private Krypton.Toolkit.KryptonTextBox txtTimKiem;
        private GroupBox groupBox2;
        private Krypton.Toolkit.KryptonComboBox cboTrangThai;
        private Krypton.Toolkit.KryptonLabel kryptonLabel8;
        private Krypton.Toolkit.KryptonComboBox cboThang;
        private Krypton.Toolkit.KryptonLabel lblThang;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private ErrorProvider errThang;
        private ErrorProvider errNam;
        private GroupBox groupBox1;
        private Krypton.Toolkit.KryptonDataGridView dgvHienThi;
        private GroupBox groupBox7;
        private Krypton.Toolkit.KryptonLabel lblDangTinh;
        private Krypton.Toolkit.KryptonLabel lblDaTinhLuong;
        private Krypton.Toolkit.KryptonLabel lblTongBangLuong;
        private Krypton.Toolkit.KryptonProgressBar progressDaTinhLuong;
        private Krypton.Toolkit.KryptonProgressBar progressDangTinh;
        private Krypton.Toolkit.KryptonProgressBar progressChoMoBangLuong;
        private Krypton.Toolkit.KryptonLabel kryptonLabel18;
        private Krypton.Toolkit.KryptonLabel kryptonLabel7;
        private Krypton.Toolkit.KryptonLabel kryptonLabel20;
        private Krypton.Toolkit.KryptonLabel lblChoMoBangLuong;
        private Krypton.Toolkit.KryptonLabel lblPhanTramDaTinhLuong;
        private Krypton.Toolkit.KryptonLabel lblPhanTramDangTinh;
        private Krypton.Toolkit.KryptonLabel lblPhanTramChoMoBangLuong;
        private Krypton.Toolkit.KryptonLabel kryptonLabel14;
        private Krypton.Toolkit.KryptonLabel lblDaThanhToan;
        private Krypton.Toolkit.KryptonProgressBar progressDaThanhToan;
        private Krypton.Toolkit.KryptonLabel kryptonLabel19;
        private Krypton.Toolkit.KryptonLabel lblPhanTramDaThanhToan;
        private DataGridViewTextBoxColumn BangLuongID;
        private DataGridViewTextBoxColumn Nam;
        private DataGridViewTextBoxColumn Thang;
        private DataGridViewTextBoxColumn TrangThai;
        private DataGridViewTextBoxColumn TrangThaiText;
        private DataGridViewTextBoxColumn TongTien;
    }
}