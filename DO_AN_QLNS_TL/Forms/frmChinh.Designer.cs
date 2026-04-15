namespace DO_AN_QLNS_TL.Forms
{
    partial class frmChinh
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmChinh));
            pnlMain = new Krypton.Toolkit.KryptonPanel();
            pnlContent = new Krypton.Toolkit.KryptonPanel();
            pnlTop = new Krypton.Toolkit.KryptonPanel();
            btnMenu = new Krypton.Toolkit.KryptonButton();
            pnlMenu = new Krypton.Toolkit.KryptonPanel();
            btnCaiDat = new Button();
            btnDangXuat = new Button();
            btnHuongDanSuDung = new Button();
            btnTaiKhoan = new Button();
            btnHeThong = new Button();
            btnThongKeBaoCao = new Button();
            btnTienLuongThue = new Button();
            btnChamCong = new Button();
            btnDanhMucToChuc = new Button();
            btnHoSoNhanSu = new Button();
            btnDashboard = new Button();
            pnXinChao = new Panel();
            lblXinChao = new Label();
            kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            picAvatar = new PictureBox();
            tmMenu = new System.Windows.Forms.Timer(components);
            CustomPaletteBase = new Krypton.Toolkit.KryptonCustomPaletteBase(components);
            Manager = new Krypton.Toolkit.KryptonManager(components);
            statusStrip = new StatusStrip();
            lblTrangThaiDangNhap = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            lblLienKe = new ToolStripStatusLabel();
            helpProvider = new HelpProvider();
            ((System.ComponentModel.ISupportInitialize)pnlMain).BeginInit();
            pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlContent).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlTop).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlMenu).BeginInit();
            pnlMenu.SuspendLayout();
            pnXinChao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMain
            // 
            pnlMain.Controls.Add(pnlContent);
            pnlMain.Controls.Add(pnlTop);
            pnlMain.Controls.Add(btnMenu);
            pnlMain.Controls.Add(pnlMenu);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(1902, 968);
            pnlMain.StateCommon.Color1 = Color.FromArgb(244, 246, 251);
            pnlMain.StateCommon.Color2 = Color.FromArgb(244, 246, 251);
            pnlMain.TabIndex = 0;
            // 
            // pnlContent
            // 
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(302, 100);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1600, 868);
            pnlContent.TabIndex = 3;
            pnlContent.Tag = "theme";
            // 
            // pnlTop
            // 
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(302, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1600, 100);
            pnlTop.StateCommon.Color1 = Color.White;
            pnlTop.StateCommon.Color2 = Color.White;
            pnlTop.TabIndex = 1;
            pnlTop.Tag = "theme";
            // 
            // btnMenu
            // 
            btnMenu.Dock = DockStyle.Left;
            btnMenu.Location = new Point(272, 0);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(30, 968);
            btnMenu.StateCommon.Back.Color1 = Color.White;
            btnMenu.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            btnMenu.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenu.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            btnMenu.StateCommon.Content.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Near;
            btnMenu.TabIndex = 2;
            btnMenu.Values.DropDownArrowColor = Color.Empty;
            btnMenu.Values.Text = "☰";
            btnMenu.Click += btnMenu_Click;
            // 
            // pnlMenu
            // 
            pnlMenu.Controls.Add(btnCaiDat);
            pnlMenu.Controls.Add(btnDangXuat);
            pnlMenu.Controls.Add(btnHuongDanSuDung);
            pnlMenu.Controls.Add(btnTaiKhoan);
            pnlMenu.Controls.Add(btnHeThong);
            pnlMenu.Controls.Add(btnThongKeBaoCao);
            pnlMenu.Controls.Add(btnTienLuongThue);
            pnlMenu.Controls.Add(btnChamCong);
            pnlMenu.Controls.Add(btnDanhMucToChuc);
            pnlMenu.Controls.Add(btnHoSoNhanSu);
            pnlMenu.Controls.Add(btnDashboard);
            pnlMenu.Controls.Add(pnXinChao);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.PaletteMode = Krypton.Toolkit.PaletteMode.Office2010BlueDarkMode;
            pnlMenu.Size = new Size(272, 968);
            pnlMenu.StateCommon.Color1 = Color.FromArgb(39, 39, 128);
            pnlMenu.StateCommon.Color2 = Color.FromArgb(39, 39, 128);
            pnlMenu.TabIndex = 0;
            // 
            // btnCaiDat
            // 
            btnCaiDat.BackColor = Color.FromArgb(39, 39, 128);
            btnCaiDat.BackgroundImageLayout = ImageLayout.Zoom;
            btnCaiDat.Dock = DockStyle.Bottom;
            btnCaiDat.FlatAppearance.BorderColor = Color.FromArgb(46, 46, 153);
            btnCaiDat.FlatAppearance.BorderSize = 0;
            btnCaiDat.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 46, 153);
            btnCaiDat.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 46, 153);
            btnCaiDat.FlatStyle = FlatStyle.Flat;
            btnCaiDat.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCaiDat.ForeColor = Color.White;
            btnCaiDat.Image = Properties.Resources.icon_Cài_đạt;
            btnCaiDat.ImageAlign = ContentAlignment.MiddleLeft;
            btnCaiDat.Location = new Point(0, 773);
            btnCaiDat.Name = "btnCaiDat";
            btnCaiDat.Size = new Size(272, 65);
            btnCaiDat.TabIndex = 20;
            btnCaiDat.Text = "Cà&i Đặt             ";
            btnCaiDat.UseVisualStyleBackColor = false;
            btnCaiDat.Click += btnCaiDat_Click;
            // 
            // btnDangXuat
            // 
            btnDangXuat.BackColor = Color.FromArgb(39, 39, 128);
            btnDangXuat.BackgroundImageLayout = ImageLayout.Zoom;
            btnDangXuat.Dock = DockStyle.Bottom;
            btnDangXuat.FlatAppearance.BorderColor = Color.FromArgb(46, 46, 153);
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 46, 153);
            btnDangXuat.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 46, 153);
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDangXuat.ForeColor = Color.White;
            btnDangXuat.Image = Properties.Resources.đăng_xuất_;
            btnDangXuat.ImageAlign = ContentAlignment.MiddleLeft;
            btnDangXuat.Location = new Point(0, 838);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(272, 65);
            btnDangXuat.TabIndex = 22;
            btnDangXuat.Text = "Đăng &Xuất        ";
            btnDangXuat.UseVisualStyleBackColor = false;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // btnHuongDanSuDung
            // 
            btnHuongDanSuDung.BackColor = Color.FromArgb(39, 39, 128);
            btnHuongDanSuDung.BackgroundImageLayout = ImageLayout.Zoom;
            btnHuongDanSuDung.Dock = DockStyle.Bottom;
            btnHuongDanSuDung.FlatAppearance.BorderColor = Color.FromArgb(46, 46, 153);
            btnHuongDanSuDung.FlatAppearance.BorderSize = 0;
            btnHuongDanSuDung.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 46, 153);
            btnHuongDanSuDung.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 46, 153);
            btnHuongDanSuDung.FlatStyle = FlatStyle.Flat;
            btnHuongDanSuDung.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHuongDanSuDung.ForeColor = Color.White;
            btnHuongDanSuDung.Image = Properties.Resources.huonwhs_dẫn;
            btnHuongDanSuDung.ImageAlign = ContentAlignment.MiddleLeft;
            btnHuongDanSuDung.Location = new Point(0, 903);
            btnHuongDanSuDung.Name = "btnHuongDanSuDung";
            btnHuongDanSuDung.Size = new Size(272, 65);
            btnHuongDanSuDung.TabIndex = 21;
            btnHuongDanSuDung.Text = "      Hướng Dẫn &Sử Dụng";
            btnHuongDanSuDung.UseVisualStyleBackColor = false;
            btnHuongDanSuDung.Click += btnHuongDanSuDung_Click;
            // 
            // btnTaiKhoan
            // 
            btnTaiKhoan.BackColor = Color.FromArgb(39, 39, 128);
            btnTaiKhoan.BackgroundImageLayout = ImageLayout.Zoom;
            btnTaiKhoan.Dock = DockStyle.Top;
            btnTaiKhoan.FlatAppearance.BorderColor = Color.FromArgb(46, 46, 153);
            btnTaiKhoan.FlatAppearance.BorderSize = 0;
            btnTaiKhoan.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 46, 153);
            btnTaiKhoan.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 46, 153);
            btnTaiKhoan.FlatStyle = FlatStyle.Flat;
            btnTaiKhoan.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTaiKhoan.ForeColor = Color.White;
            btnTaiKhoan.Image = Properties.Resources.tài_khaonr;
            btnTaiKhoan.ImageAlign = ContentAlignment.MiddleLeft;
            btnTaiKhoan.Location = new Point(0, 612);
            btnTaiKhoan.Name = "btnTaiKhoan";
            btnTaiKhoan.Size = new Size(272, 65);
            btnTaiKhoan.TabIndex = 19;
            btnTaiKhoan.Text = "Tài &Khoản         ";
            btnTaiKhoan.UseVisualStyleBackColor = false;
            btnTaiKhoan.Click += btnTaiKhoan_Click;
            // 
            // btnHeThong
            // 
            btnHeThong.BackColor = Color.FromArgb(39, 39, 128);
            btnHeThong.BackgroundImageLayout = ImageLayout.Zoom;
            btnHeThong.Dock = DockStyle.Top;
            btnHeThong.FlatAppearance.BorderColor = Color.FromArgb(46, 46, 153);
            btnHeThong.FlatAppearance.BorderSize = 0;
            btnHeThong.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 46, 153);
            btnHeThong.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 46, 153);
            btnHeThong.FlatStyle = FlatStyle.Flat;
            btnHeThong.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHeThong.ForeColor = Color.White;
            btnHeThong.Image = Properties.Resources.hệ_thống;
            btnHeThong.ImageAlign = ContentAlignment.MiddleLeft;
            btnHeThong.Location = new Point(0, 547);
            btnHeThong.Name = "btnHeThong";
            btnHeThong.Size = new Size(272, 65);
            btnHeThong.TabIndex = 18;
            btnHeThong.Text = "&Hệ Thống         ";
            btnHeThong.UseVisualStyleBackColor = false;
            btnHeThong.Click += btnHeThong_Click;
            // 
            // btnThongKeBaoCao
            // 
            btnThongKeBaoCao.BackColor = Color.FromArgb(39, 39, 128);
            btnThongKeBaoCao.BackgroundImageLayout = ImageLayout.Zoom;
            btnThongKeBaoCao.Dock = DockStyle.Top;
            btnThongKeBaoCao.FlatAppearance.BorderColor = Color.FromArgb(46, 46, 153);
            btnThongKeBaoCao.FlatAppearance.BorderSize = 0;
            btnThongKeBaoCao.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 46, 153);
            btnThongKeBaoCao.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 46, 153);
            btnThongKeBaoCao.FlatStyle = FlatStyle.Flat;
            btnThongKeBaoCao.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThongKeBaoCao.ForeColor = Color.White;
            btnThongKeBaoCao.Image = Properties.Resources.thjoongs_kê;
            btnThongKeBaoCao.ImageAlign = ContentAlignment.MiddleLeft;
            btnThongKeBaoCao.Location = new Point(0, 482);
            btnThongKeBaoCao.Name = "btnThongKeBaoCao";
            btnThongKeBaoCao.Size = new Size(272, 65);
            btnThongKeBaoCao.TabIndex = 17;
            btnThongKeBaoCao.Text = "     Thống Kê - &Báo Cáo";
            btnThongKeBaoCao.UseVisualStyleBackColor = false;
            btnThongKeBaoCao.Click += bntThongKeBaoCao_Click;
            // 
            // btnTienLuongThue
            // 
            btnTienLuongThue.BackColor = Color.FromArgb(39, 39, 128);
            btnTienLuongThue.BackgroundImageLayout = ImageLayout.Zoom;
            btnTienLuongThue.Dock = DockStyle.Top;
            btnTienLuongThue.FlatAppearance.BorderColor = Color.FromArgb(46, 46, 153);
            btnTienLuongThue.FlatAppearance.BorderSize = 0;
            btnTienLuongThue.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 46, 153);
            btnTienLuongThue.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 46, 153);
            btnTienLuongThue.FlatStyle = FlatStyle.Flat;
            btnTienLuongThue.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTienLuongThue.ForeColor = Color.White;
            btnTienLuongThue.Image = Properties.Resources.tiền_lương;
            btnTienLuongThue.ImageAlign = ContentAlignment.MiddleLeft;
            btnTienLuongThue.Location = new Point(0, 417);
            btnTienLuongThue.Name = "btnTienLuongThue";
            btnTienLuongThue.Size = new Size(272, 65);
            btnTienLuongThue.TabIndex = 15;
            btnTienLuongThue.Text = "  Tiền &Lương - Thuế";
            btnTienLuongThue.UseVisualStyleBackColor = false;
            btnTienLuongThue.Click += btnTienLuongThue_Click;
            // 
            // btnChamCong
            // 
            btnChamCong.BackColor = Color.FromArgb(39, 39, 128);
            btnChamCong.BackgroundImageLayout = ImageLayout.Zoom;
            btnChamCong.Dock = DockStyle.Top;
            btnChamCong.FlatAppearance.BorderColor = Color.FromArgb(46, 46, 153);
            btnChamCong.FlatAppearance.BorderSize = 0;
            btnChamCong.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 46, 153);
            btnChamCong.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 46, 153);
            btnChamCong.FlatStyle = FlatStyle.Flat;
            btnChamCong.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnChamCong.ForeColor = Color.White;
            btnChamCong.Image = Properties.Resources.chấm_côn;
            btnChamCong.ImageAlign = ContentAlignment.MiddleLeft;
            btnChamCong.Location = new Point(0, 352);
            btnChamCong.Name = "btnChamCong";
            btnChamCong.Size = new Size(272, 65);
            btnChamCong.TabIndex = 13;
            btnChamCong.Text = "&Chấm Công        ";
            btnChamCong.UseVisualStyleBackColor = false;
            btnChamCong.Click += btnChamCong_Click;
            // 
            // btnDanhMucToChuc
            // 
            btnDanhMucToChuc.BackColor = Color.FromArgb(39, 39, 128);
            btnDanhMucToChuc.BackgroundImageLayout = ImageLayout.Zoom;
            btnDanhMucToChuc.Dock = DockStyle.Top;
            btnDanhMucToChuc.FlatAppearance.BorderColor = Color.FromArgb(46, 46, 153);
            btnDanhMucToChuc.FlatAppearance.BorderSize = 0;
            btnDanhMucToChuc.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 46, 153);
            btnDanhMucToChuc.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 46, 153);
            btnDanhMucToChuc.FlatStyle = FlatStyle.Flat;
            btnDanhMucToChuc.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDanhMucToChuc.ForeColor = Color.White;
            btnDanhMucToChuc.Image = Properties.Resources.cơ_caais;
            btnDanhMucToChuc.ImageAlign = ContentAlignment.MiddleLeft;
            btnDanhMucToChuc.Location = new Point(0, 287);
            btnDanhMucToChuc.Name = "btnDanhMucToChuc";
            btnDanhMucToChuc.Size = new Size(272, 65);
            btnDanhMucToChuc.TabIndex = 10;
            btnDanhMucToChuc.Text = "  Danh &Mục Tổ Chức";
            btnDanhMucToChuc.UseVisualStyleBackColor = false;
            btnDanhMucToChuc.Click += btnDanhMucToChuc_Click;
            // 
            // btnHoSoNhanSu
            // 
            btnHoSoNhanSu.BackColor = Color.FromArgb(39, 39, 128);
            btnHoSoNhanSu.BackgroundImageLayout = ImageLayout.Zoom;
            btnHoSoNhanSu.Dock = DockStyle.Top;
            btnHoSoNhanSu.FlatAppearance.BorderColor = Color.FromArgb(46, 46, 153);
            btnHoSoNhanSu.FlatAppearance.BorderSize = 0;
            btnHoSoNhanSu.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 46, 153);
            btnHoSoNhanSu.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 46, 153);
            btnHoSoNhanSu.FlatStyle = FlatStyle.Flat;
            btnHoSoNhanSu.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHoSoNhanSu.ForeColor = Color.White;
            btnHoSoNhanSu.Image = Properties.Resources.nahan_viên;
            btnHoSoNhanSu.ImageAlign = ContentAlignment.MiddleLeft;
            btnHoSoNhanSu.Location = new Point(0, 222);
            btnHoSoNhanSu.Name = "btnHoSoNhanSu";
            btnHoSoNhanSu.Size = new Size(272, 65);
            btnHoSoNhanSu.TabIndex = 6;
            btnHoSoNhanSu.Text = "Hồ Sơ &Nhân Sự   ";
            btnHoSoNhanSu.UseVisualStyleBackColor = false;
            btnHoSoNhanSu.Click += btnHoSoNhanSu_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(39, 39, 128);
            btnDashboard.BackgroundImageLayout = ImageLayout.Zoom;
            btnDashboard.Dock = DockStyle.Top;
            btnDashboard.FlatAppearance.BorderColor = Color.FromArgb(46, 46, 153);
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 46, 153);
            btnDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 46, 153);
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Image = Properties.Resources.dash;
            btnDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btnDashboard.Location = new Point(0, 157);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(272, 65);
            btnDashboard.TabIndex = 30;
            btnDashboard.Text = "&Dashboard         ";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // pnXinChao
            // 
            pnXinChao.BackColor = Color.White;
            pnXinChao.Controls.Add(lblXinChao);
            pnXinChao.Controls.Add(kryptonLabel1);
            pnXinChao.Controls.Add(picAvatar);
            pnXinChao.Dock = DockStyle.Top;
            pnXinChao.Location = new Point(0, 0);
            pnXinChao.Name = "pnXinChao";
            pnXinChao.Size = new Size(272, 157);
            pnXinChao.TabIndex = 9;
            pnXinChao.Tag = "theme";
            // 
            // lblXinChao
            // 
            lblXinChao.AutoSize = true;
            lblXinChao.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblXinChao.ForeColor = Color.Navy;
            lblXinChao.Location = new Point(102, 128);
            lblXinChao.Name = "lblXinChao";
            lblXinChao.Size = new Size(69, 23);
            lblXinChao.TabIndex = 2;
            lblXinChao.Tag = "XinChao";
            lblXinChao.Text = "ADMIN";
            lblXinChao.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // kryptonLabel1
            // 
            kryptonLabel1.Location = new Point(97, 103);
            kryptonLabel1.Name = "kryptonLabel1";
            kryptonLabel1.Size = new Size(79, 31);
            kryptonLabel1.StateCommon.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            kryptonLabel1.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            kryptonLabel1.TabIndex = 1;
            kryptonLabel1.Values.Text = "Xin chào!";
            // 
            // picAvatar
            // 
            picAvatar.Image = Properties.Resources.Quản_lý_nhân_sự;
            picAvatar.Location = new Point(56, 5);
            picAvatar.Name = "picAvatar";
            picAvatar.Size = new Size(161, 95);
            picAvatar.SizeMode = PictureBoxSizeMode.Zoom;
            picAvatar.TabIndex = 0;
            picAvatar.TabStop = false;
            picAvatar.Click += picAvatar_Click;
            // 
            // tmMenu
            // 
            tmMenu.Interval = 10;
            tmMenu.Tick += tmMenu_Tick;
            // 
            // CustomPaletteBase
            // 
            CustomPaletteBase.ToolMenuStatus.ToolStrip.ToolStripGradientBegin = Color.FromArgb(39, 39, 128);
            CustomPaletteBase.ToolMenuStatus.ToolStrip.ToolStripGradientEnd = Color.FromArgb(45, 45, 166);
            CustomPaletteBase.ToolMenuStatus.ToolStrip.ToolStripGradientMiddle = Color.FromArgb(39, 39, 128);
            CustomPaletteBase.ToolMenuStatus.ToolStrip.ToolStripText = Color.White;
            CustomPaletteBase.UseThemeFormChromeBorderWidth = Krypton.Toolkit.InheritBool.True;
            // 
            // Manager
            // 
            Manager.GlobalCustomPalette = CustomPaletteBase;
            Manager.GlobalPaletteMode = Krypton.Toolkit.PaletteMode.Custom;
            Manager.ToolkitStrings.MessageBoxStrings.LessDetails = "L&ess Details...";
            Manager.ToolkitStrings.MessageBoxStrings.MoreDetails = "&More Details...";
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblTrangThaiDangNhap, toolStripStatusLabel2, lblLienKe });
            statusStrip.Location = new Point(0, 968);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1902, 26);
            statusStrip.TabIndex = 1;
            statusStrip.Text = "statusStrip1";
            // 
            // lblTrangThaiDangNhap
            // 
            lblTrangThaiDangNhap.Name = "lblTrangThaiDangNhap";
            lblTrangThaiDangNhap.Size = new Size(118, 20);
            lblTrangThaiDangNhap.Text = "Chưa đăng nhập";
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(1612, 20);
            toolStripStatusLabel2.Spring = true;
            // 
            // lblLienKe
            // 
            lblLienKe.Name = "lblLienKe";
            lblLienKe.Size = new Size(157, 20);
            lblLienKe.Text = "©PHAN THANH HOÀI";
            // 
            // helpProvider
            // 
            helpProvider.HelpNamespace = "D:\\QLNS_TL_GĐ3\\DO_AN_QLNS_TL\\DO_AN_QLNS_TL\\UserGuide\\huongdan.html";
            // 
            // frmChinh
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1902, 994);
            Controls.Add(pnlMain);
            Controls.Add(statusStrip);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.Black;
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            Name = "frmChinh";
            Text = "PHẦN MỀN QUẢN LÝ NHÂN SỰ - TIỀN LƯƠNG";
            WindowState = FormWindowState.Maximized;
            FormClosing += frmChinh_FormClosing;
            Load += frmChinh_Load;
            KeyDown += frmChinh_KeyDown;
            ((System.ComponentModel.ISupportInitialize)pnlMain).EndInit();
            pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pnlContent).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlTop).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlMenu).EndInit();
            pnlMenu.ResumeLayout(false);
            pnXinChao.ResumeLayout(false);
            pnXinChao.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Krypton.Toolkit.KryptonPanel pnlMain;
        private Krypton.Toolkit.KryptonPanel pnlTop;
        private Krypton.Toolkit.KryptonPanel pnlMenu;
        private Krypton.Toolkit.KryptonButton btnMenu;
        private System.Windows.Forms.Timer tmMenu;
        private Krypton.Toolkit.KryptonPanel pnlContent;
        private Button btnHoSoNhanSu;
        private Panel pnXinChao;
        private Button btnDanhMucToChuc;
        private PictureBox picAvatar;
        private Label lblXinChao;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonCustomPaletteBase CustomPaletteBase;
        private Krypton.Toolkit.KryptonManager Manager;
        private Button btnDangXuat;
        private Button btnHuongDanSuDung;
        private Button btnCaiDat;
        private Button btnTaiKhoan;
        private Button btnHeThong;
        private Button btnThongKeBaoCao;
        private Button btnTienLuongThue;
        private Button btnChamCong;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblTrangThaiDangNhap;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private ToolStripStatusLabel lblLienKe;
        private HelpProvider helpProvider;
        private Button btnDashboard;
    }
}