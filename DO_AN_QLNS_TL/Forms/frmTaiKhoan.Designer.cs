namespace DO_AN_QLNS_TL.Forms
{
    partial class frmTaiKhoan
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTaiKhoan));
            errTimKiem = new ErrorProvider(components);
            grpTimKiem = new GroupBox();
            chkNgungHoatDong = new Krypton.Toolkit.KryptonCheckBox();
            chkDangHoatDong = new Krypton.Toolkit.KryptonCheckBox();
            kryptonLabel6 = new Krypton.Toolkit.KryptonLabel();
            picTimKiem = new PictureBox();
            cboLocNhomQuyen = new Krypton.Toolkit.KryptonComboBox();
            kryptonLabel4 = new Krypton.Toolkit.KryptonLabel();
            picHuyTimKiem = new PictureBox();
            radMaNhanVien = new Krypton.Toolkit.KryptonRadioButton();
            txtTimKiem = new Krypton.Toolkit.KryptonTextBox();
            radTenNhanVien = new Krypton.Toolkit.KryptonRadioButton();
            radTenDangNhap = new Krypton.Toolkit.KryptonRadioButton();
            groupBox2 = new GroupBox();
            chkTrangThai = new Krypton.Toolkit.KryptonCheckBox();
            cboHoVaTen = new Krypton.Toolkit.KryptonComboBox();
            kryptonLabel2 = new Krypton.Toolkit.KryptonLabel();
            cboNhomQuyen = new Krypton.Toolkit.KryptonComboBox();
            kryptonLabel3 = new Krypton.Toolkit.KryptonLabel();
            cboMaNhanVien = new Krypton.Toolkit.KryptonComboBox();
            lblTenTrinhDo = new Krypton.Toolkit.KryptonLabel();
            txtMatKhau = new Krypton.Toolkit.KryptonTextBox();
            kryptonLabel5 = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            txtTenDangNhap = new Krypton.Toolkit.KryptonTextBox();
            lblTenLoaiChungChi = new Krypton.Toolkit.KryptonLabel();
            groupBox1 = new GroupBox();
            dgvHienThi = new Krypton.Toolkit.KryptonDataGridView();
            TaiKhoanID = new DataGridViewTextBoxColumn();
            MaNhanVien = new DataGridViewTextBoxColumn();
            HoVaTen = new DataGridViewTextBoxColumn();
            TenDangNhap = new DataGridViewTextBoxColumn();
            MatKhau = new DataGridViewTextBoxColumn();
            TenNhomQuyen = new DataGridViewTextBoxColumn();
            TrangThaiTaiKhoan = new Krypton.Toolkit.KryptonDataGridViewCheckBoxColumn();
            splitContainer1 = new SplitContainer();
            toolStripLabel2 = new ToolStripLabel();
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
            errTenDangNhap = new ErrorProvider(components);
            errMatKhau = new ErrorProvider(components);
            errNhomQuyen = new ErrorProvider(components);
            errLocNhomQuyen = new ErrorProvider(components);
            errDangHoatDong = new ErrorProvider(components);
            errNgungHoatDong = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errTimKiem).BeginInit();
            grpTimKiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picTimKiem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cboLocNhomQuyen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHuyTimKiem).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cboHoVaTen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cboNhomQuyen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cboMaNhanVien).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            kryptonToolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errTenDangNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errMatKhau).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errNhomQuyen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errLocNhomQuyen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errDangHoatDong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errNgungHoatDong).BeginInit();
            SuspendLayout();
            // 
            // errTimKiem
            // 
            errTimKiem.ContainerControl = this;
            // 
            // grpTimKiem
            // 
            grpTimKiem.Controls.Add(chkNgungHoatDong);
            grpTimKiem.Controls.Add(chkDangHoatDong);
            grpTimKiem.Controls.Add(kryptonLabel6);
            grpTimKiem.Controls.Add(picTimKiem);
            grpTimKiem.Controls.Add(cboLocNhomQuyen);
            grpTimKiem.Controls.Add(kryptonLabel4);
            grpTimKiem.Controls.Add(picHuyTimKiem);
            grpTimKiem.Controls.Add(radMaNhanVien);
            grpTimKiem.Controls.Add(txtTimKiem);
            grpTimKiem.Controls.Add(radTenNhanVien);
            grpTimKiem.Controls.Add(radTenDangNhap);
            grpTimKiem.Location = new Point(744, 25);
            grpTimKiem.Name = "grpTimKiem";
            grpTimKiem.Size = new Size(815, 167);
            grpTimKiem.TabIndex = 10;
            grpTimKiem.TabStop = false;
            grpTimKiem.Tag = "theme";
            grpTimKiem.Text = "Tìm kiếm";
            // 
            // chkNgungHoatDong
            // 
            chkNgungHoatDong.Location = new Point(377, 121);
            chkNgungHoatDong.Name = "chkNgungHoatDong";
            chkNgungHoatDong.Size = new Size(194, 31);
            chkNgungHoatDong.TabIndex = 9;
            chkNgungHoatDong.Values.Text = "Ngừng hoạt động";
            // 
            // chkDangHoatDong
            // 
            chkDangHoatDong.Location = new Point(214, 121);
            chkDangHoatDong.Name = "chkDangHoatDong";
            chkDangHoatDong.Size = new Size(194, 31);
            chkDangHoatDong.TabIndex = 9;
            chkDangHoatDong.Values.Text = "Đang hoạt động";
            // 
            // kryptonLabel6
            // 
            kryptonLabel6.Location = new Point(30, 121);
            kryptonLabel6.Name = "kryptonLabel6";
            kryptonLabel6.Size = new Size(159, 31);
            kryptonLabel6.TabIndex = 10;
            kryptonLabel6.Values.Text = "Trạng thái hoạt động:";
            // 
            // picTimKiem
            // 
            picTimKiem.Image = Properties.Resources.icon_tìm_kiếm;
            picTimKiem.Location = new Point(727, 33);
            picTimKiem.Name = "picTimKiem";
            picTimKiem.Size = new Size(26, 26);
            picTimKiem.SizeMode = PictureBoxSizeMode.Zoom;
            picTimKiem.TabIndex = 10;
            picTimKiem.TabStop = false;
            picTimKiem.Click += picTimKiem_Click;
            picTimKiem.MouseEnter += picTimKiem_MouseEnter;
            picTimKiem.MouseLeave += picTimKiem_MouseLeave;
            // 
            // cboLocNhomQuyen
            // 
            cboLocNhomQuyen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocNhomQuyen.DropDownWidth = 207;
            cboLocNhomQuyen.Location = new Point(214, 33);
            cboLocNhomQuyen.Name = "cboLocNhomQuyen";
            cboLocNhomQuyen.Size = new Size(462, 26);
            cboLocNhomQuyen.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboLocNhomQuyen.TabIndex = 6;
            // 
            // kryptonLabel4
            // 
            kryptonLabel4.Location = new Point(30, 31);
            kryptonLabel4.Name = "kryptonLabel4";
            kryptonLabel4.Size = new Size(159, 31);
            kryptonLabel4.TabIndex = 3;
            kryptonLabel4.Values.Text = "Nhóm quyền:";
            // 
            // picHuyTimKiem
            // 
            picHuyTimKiem.Image = Properties.Resources.xóa_tìm_kiếm;
            picHuyTimKiem.Location = new Point(763, 33);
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
            radMaNhanVien.Location = new Point(649, 75);
            radMaNhanVien.Name = "radMaNhanVien";
            radMaNhanVien.Size = new Size(215, 31);
            radMaNhanVien.TabIndex = 9;
            radMaNhanVien.Values.Text = "Theo mã nhân viên";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(32, 77);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(252, 27);
            txtTimKiem.TabIndex = 8;
            // 
            // radTenNhanVien
            // 
            radTenNhanVien.Location = new Point(487, 75);
            radTenNhanVien.Name = "radTenNhanVien";
            radTenNhanVien.Size = new Size(215, 31);
            radTenNhanVien.TabIndex = 9;
            radTenNhanVien.Values.Text = "Theo tên nhân viên";
            // 
            // radTenDangNhap
            // 
            radTenDangNhap.Location = new Point(308, 75);
            radTenDangNhap.Name = "radTenDangNhap";
            radTenDangNhap.Size = new Size(215, 31);
            radTenDangNhap.TabIndex = 9;
            radTenDangNhap.Values.Text = "Theo tên đăng nhập";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(chkTrangThai);
            groupBox2.Controls.Add(cboHoVaTen);
            groupBox2.Controls.Add(kryptonLabel2);
            groupBox2.Controls.Add(cboNhomQuyen);
            groupBox2.Controls.Add(kryptonLabel3);
            groupBox2.Controls.Add(cboMaNhanVien);
            groupBox2.Controls.Add(lblTenTrinhDo);
            groupBox2.Controls.Add(txtMatKhau);
            groupBox2.Controls.Add(kryptonLabel5);
            groupBox2.Controls.Add(kryptonLabel1);
            groupBox2.Controls.Add(txtTenDangNhap);
            groupBox2.Controls.Add(lblTenLoaiChungChi);
            groupBox2.Location = new Point(29, 25);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(682, 167);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Tag = "theme";
            groupBox2.Text = "Thông tin tài khoản";
            // 
            // chkTrangThai
            // 
            chkTrangThai.Location = new Point(491, 121);
            chkTrangThai.Name = "chkTrangThai";
            chkTrangThai.Size = new Size(194, 31);
            chkTrangThai.TabIndex = 9;
            chkTrangThai.Values.Text = "Hoạt động";
            // 
            // cboHoVaTen
            // 
            cboHoVaTen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHoVaTen.DropDownWidth = 207;
            cboHoVaTen.Location = new Point(491, 33);
            cboHoVaTen.Name = "cboHoVaTen";
            cboHoVaTen.Size = new Size(158, 26);
            cboHoVaTen.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboHoVaTen.TabIndex = 5;
            cboHoVaTen.SelectedValueChanged += cboHoVaTen_SelectedValueChanged;
            // 
            // kryptonLabel2
            // 
            kryptonLabel2.Location = new Point(362, 31);
            kryptonLabel2.Name = "kryptonLabel2";
            kryptonLabel2.Size = new Size(136, 31);
            kryptonLabel2.TabIndex = 2;
            kryptonLabel2.Values.Text = "Họ và tên:";
            // 
            // cboNhomQuyen
            // 
            cboNhomQuyen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhomQuyen.DropDownWidth = 207;
            cboNhomQuyen.Location = new Point(170, 121);
            cboNhomQuyen.Name = "cboNhomQuyen";
            cboNhomQuyen.Size = new Size(158, 26);
            cboNhomQuyen.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboNhomQuyen.TabIndex = 6;
            // 
            // kryptonLabel3
            // 
            kryptonLabel3.Location = new Point(9, 119);
            kryptonLabel3.Name = "kryptonLabel3";
            kryptonLabel3.Size = new Size(159, 31);
            kryptonLabel3.TabIndex = 3;
            kryptonLabel3.Values.Text = "Nhóm quyền (*):";
            // 
            // cboMaNhanVien
            // 
            cboMaNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMaNhanVien.DropDownWidth = 207;
            cboMaNhanVien.Location = new Point(170, 34);
            cboMaNhanVien.Name = "cboMaNhanVien";
            cboMaNhanVien.Size = new Size(158, 26);
            cboMaNhanVien.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboMaNhanVien.TabIndex = 7;
            cboMaNhanVien.SelectedValueChanged += cboMaNhanVien_SelectedValueChanged;
            // 
            // lblTenTrinhDo
            // 
            lblTenTrinhDo.Location = new Point(9, 32);
            lblTenTrinhDo.Name = "lblTenTrinhDo";
            lblTenTrinhDo.Size = new Size(136, 31);
            lblTenTrinhDo.TabIndex = 4;
            lblTenTrinhDo.Values.Text = "Mã nhân viên:";
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(491, 77);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PasswordChar = '●';
            txtMatKhau.Size = new Size(158, 27);
            txtMatKhau.TabIndex = 1;
            // 
            // kryptonLabel5
            // 
            kryptonLabel5.Location = new Point(362, 119);
            kryptonLabel5.Name = "kryptonLabel5";
            kryptonLabel5.Size = new Size(104, 31);
            kryptonLabel5.TabIndex = 0;
            kryptonLabel5.Values.Text = "Trạng thái (*):";
            // 
            // kryptonLabel1
            // 
            kryptonLabel1.Location = new Point(362, 75);
            kryptonLabel1.Name = "kryptonLabel1";
            kryptonLabel1.Size = new Size(99, 31);
            kryptonLabel1.TabIndex = 0;
            kryptonLabel1.Values.Text = "Mật khẩu (*):";
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Location = new Point(170, 77);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(158, 27);
            txtTenDangNhap.TabIndex = 1;
            // 
            // lblTenLoaiChungChi
            // 
            lblTenLoaiChungChi.Location = new Point(9, 75);
            lblTenLoaiChungChi.Name = "lblTenLoaiChungChi";
            lblTenLoaiChungChi.Size = new Size(159, 31);
            lblTenLoaiChungChi.TabIndex = 0;
            lblTenLoaiChungChi.Values.Text = "Tên đăng nhập (*):";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvHienThi);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1582, 615);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Tag = "theme";
            groupBox1.Text = "Danh sách tài khoản";
            // 
            // dgvHienThi
            // 
            dgvHienThi.AllowUserToAddRows = false;
            dgvHienThi.AllowUserToDeleteRows = false;
            dgvHienThi.AutoGenerateKryptonColumns = false;
            dgvHienThi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHienThi.BorderStyle = BorderStyle.None;
            dgvHienThi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHienThi.Columns.AddRange(new DataGridViewColumn[] { TaiKhoanID, MaNhanVien, HoVaTen, TenDangNhap, MatKhau, TenNhomQuyen, TrangThaiTaiKhoan });
            dgvHienThi.Dock = DockStyle.Fill;
            dgvHienThi.Location = new Point(3, 23);
            dgvHienThi.MultiSelect = false;
            dgvHienThi.Name = "dgvHienThi";
            dgvHienThi.ReadOnly = true;
            dgvHienThi.RowHeadersWidth = 51;
            dgvHienThi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHienThi.Size = new Size(1576, 589);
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
            // TaiKhoanID
            // 
            TaiKhoanID.DataPropertyName = "ID";
            TaiKhoanID.HeaderText = "ID";
            TaiKhoanID.MinimumWidth = 6;
            TaiKhoanID.Name = "TaiKhoanID";
            TaiKhoanID.ReadOnly = true;
            // 
            // MaNhanVien
            // 
            MaNhanVien.DataPropertyName = "MaNhanVien";
            MaNhanVien.HeaderText = "Mã nhân viên";
            MaNhanVien.MinimumWidth = 6;
            MaNhanVien.Name = "MaNhanVien";
            MaNhanVien.ReadOnly = true;
            // 
            // HoVaTen
            // 
            HoVaTen.DataPropertyName = "HoVaTen";
            HoVaTen.HeaderText = "Họ và tên";
            HoVaTen.MinimumWidth = 6;
            HoVaTen.Name = "HoVaTen";
            HoVaTen.ReadOnly = true;
            // 
            // TenDangNhap
            // 
            TenDangNhap.DataPropertyName = "TenDangNhap";
            TenDangNhap.HeaderText = "Tên đăng nhập";
            TenDangNhap.MinimumWidth = 6;
            TenDangNhap.Name = "TenDangNhap";
            TenDangNhap.ReadOnly = true;
            // 
            // MatKhau
            // 
            MatKhau.DataPropertyName = "MatKhau";
            MatKhau.HeaderText = "Mật khẩu";
            MatKhau.MinimumWidth = 6;
            MatKhau.Name = "MatKhau";
            MatKhau.ReadOnly = true;
            MatKhau.Visible = false;
            // 
            // TenNhomQuyen
            // 
            TenNhomQuyen.DataPropertyName = "TenNhomQuyen";
            TenNhomQuyen.HeaderText = "Nhóm quyền";
            TenNhomQuyen.MinimumWidth = 6;
            TenNhomQuyen.Name = "TenNhomQuyen";
            TenNhomQuyen.ReadOnly = true;
            // 
            // TrangThaiTaiKhoan
            // 
            TrangThaiTaiKhoan.DataPropertyName = "TrangThaiTaiKhoan";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.NullValue = false;
            TrangThaiTaiKhoan.DefaultCellStyle = dataGridViewCellStyle1;
            TrangThaiTaiKhoan.FalseValue = null;
            TrangThaiTaiKhoan.HeaderText = "Trạng thái";
            TrangThaiTaiKhoan.IndeterminateValue = null;
            TrangThaiTaiKhoan.MinimumWidth = 6;
            TrangThaiTaiKhoan.Name = "TrangThaiTaiKhoan";
            TrangThaiTaiKhoan.ReadOnly = true;
            TrangThaiTaiKhoan.Resizable = DataGridViewTriState.True;
            TrangThaiTaiKhoan.SortMode = DataGridViewColumnSortMode.Automatic;
            TrangThaiTaiKhoan.TrueValue = null;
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
            splitContainer1.Size = new Size(1582, 820);
            splitContainer1.SplitterDistance = 201;
            splitContainer1.TabIndex = 18;
            splitContainer1.Tag = "theme";
            // 
            // toolStripLabel2
            // 
            toolStripLabel2.Name = "toolStripLabel2";
            toolStripLabel2.Size = new Size(77, 24);
            toolStripLabel2.Tag = "Khac";
            toolStripLabel2.Text = "Xuất Excel";
            // 
            // kryptonToolStrip1
            // 
            kryptonToolStrip1.Font = new Font("Segoe UI", 9F);
            kryptonToolStrip1.ImageScalingSize = new Size(20, 20);
            kryptonToolStrip1.Items.AddRange(new ToolStripItem[] { btnThem, lblThem, btnSua, lblSua, btnXoa, lblXoa, btnLuu, lblLuu, btnHuyBo, lblThoat, btnThoat, toolStripLabel6, btnNhap, toolStripLabel1, btnXuatExcel, toolStripLabel2 });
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
            // errTenDangNhap
            // 
            errTenDangNhap.ContainerControl = this;
            // 
            // errMatKhau
            // 
            errMatKhau.ContainerControl = this;
            // 
            // errNhomQuyen
            // 
            errNhomQuyen.ContainerControl = this;
            // 
            // errLocNhomQuyen
            // 
            errLocNhomQuyen.ContainerControl = this;
            // 
            // errDangHoatDong
            // 
            errDangHoatDong.ContainerControl = this;
            // 
            // errNgungHoatDong
            // 
            errNgungHoatDong.ContainerControl = this;
            // 
            // frmTaiKhoan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1582, 847);
            Controls.Add(splitContainer1);
            Controls.Add(kryptonToolStrip1);
            Font = new Font("Segoe UI", 9F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmTaiKhoan";
            Text = "frmTaiKhoan";
            Load += frmTaiKhoan_Load;
            ((System.ComponentModel.ISupportInitialize)errTimKiem).EndInit();
            grpTimKiem.ResumeLayout(false);
            grpTimKiem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picTimKiem).EndInit();
            ((System.ComponentModel.ISupportInitialize)cboLocNhomQuyen).EndInit();
            ((System.ComponentModel.ISupportInitialize)picHuyTimKiem).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)cboHoVaTen).EndInit();
            ((System.ComponentModel.ISupportInitialize)cboNhomQuyen).EndInit();
            ((System.ComponentModel.ISupportInitialize)cboMaNhanVien).EndInit();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHienThi).EndInit();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            kryptonToolStrip1.ResumeLayout(false);
            kryptonToolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errTenDangNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)errMatKhau).EndInit();
            ((System.ComponentModel.ISupportInitialize)errNhomQuyen).EndInit();
            ((System.ComponentModel.ISupportInitialize)errLocNhomQuyen).EndInit();
            ((System.ComponentModel.ISupportInitialize)errDangHoatDong).EndInit();
            ((System.ComponentModel.ISupportInitialize)errNgungHoatDong).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ErrorProvider errTimKiem;
        private SplitContainer splitContainer1;
        private GroupBox grpTimKiem;
        private PictureBox picTimKiem;
        private Krypton.Toolkit.KryptonRadioButton radTenNhanVien;
        private PictureBox picHuyTimKiem;
        private Krypton.Toolkit.KryptonRadioButton radMaNhanVien;
        private Krypton.Toolkit.KryptonTextBox txtTimKiem;
        private GroupBox groupBox2;
        private Krypton.Toolkit.KryptonTextBox txtMatKhau;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonTextBox txtTenDangNhap;
        private Krypton.Toolkit.KryptonLabel lblTenLoaiChungChi;
        private GroupBox groupBox1;
        private Krypton.Toolkit.KryptonDataGridView dgvHienThi;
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
        private Krypton.Toolkit.KryptonComboBox cboHoVaTen;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private Krypton.Toolkit.KryptonComboBox cboNhomQuyen;
        private Krypton.Toolkit.KryptonLabel kryptonLabel3;
        private Krypton.Toolkit.KryptonComboBox cboMaNhanVien;
        private Krypton.Toolkit.KryptonLabel lblTenTrinhDo;
        private Krypton.Toolkit.KryptonRadioButton radTenDangNhap;
        private Krypton.Toolkit.KryptonComboBox cboLocNhomQuyen;
        private Krypton.Toolkit.KryptonLabel kryptonLabel4;
        private ErrorProvider errTenDangNhap;
        private ErrorProvider errMatKhau;
        private ErrorProvider errNhomQuyen;
        private ErrorProvider errLocNhomQuyen;
        private Krypton.Toolkit.KryptonLabel kryptonLabel5;
        private Krypton.Toolkit.KryptonCheckBox chkNgungHoatDong;
        private Krypton.Toolkit.KryptonCheckBox chkDangHoatDong;
        private Krypton.Toolkit.KryptonLabel kryptonLabel6;
        private Krypton.Toolkit.KryptonCheckBox chkTrangThai;
        private ErrorProvider errDangHoatDong;
        private ErrorProvider errNgungHoatDong;
        private DataGridViewTextBoxColumn TaiKhoanID;
        private DataGridViewTextBoxColumn MaNhanVien;
        private DataGridViewTextBoxColumn HoVaTen;
        private DataGridViewTextBoxColumn TenDangNhap;
        private DataGridViewTextBoxColumn MatKhau;
        private DataGridViewTextBoxColumn TenNhomQuyen;
        private Krypton.Toolkit.KryptonDataGridViewCheckBoxColumn TrangThaiTaiKhoan;
    }
}