namespace DO_AN_QLNS_TL.Reports
{
    partial class frmBaoCaoNhanSu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBaoCaoNhanSu));
            groupBox1 = new GroupBox();
            reportViewer = new Microsoft.Reporting.WinForms.ReportViewer();
            grpTrangThaiNhanVien = new GroupBox();
            chkNghiViec = new Krypton.Toolkit.KryptonCheckBox();
            chkTamNghi = new Krypton.Toolkit.KryptonCheckBox();
            chkDangLam = new Krypton.Toolkit.KryptonCheckBox();
            chkChoKyHopDong = new Krypton.Toolkit.KryptonCheckBox();
            chkTatCaNhanVien = new Krypton.Toolkit.KryptonCheckBox();
            groupBox2 = new GroupBox();
            cboChucVu = new Krypton.Toolkit.KryptonComboBox();
            cboPhongBan = new Krypton.Toolkit.KryptonComboBox();
            lblThang = new Krypton.Toolkit.KryptonLabel();
            lblNam = new Krypton.Toolkit.KryptonLabel();
            kryptonToolStrip1 = new Krypton.Toolkit.KryptonToolStrip();
            btnLocKetQua = new ToolStripButton();
            lblTaoBangCongThang = new ToolStripLabel();
            btnHuyBo = new ToolStripButton();
            lblThoat = new ToolStripLabel();
            btnThoat = new ToolStripButton();
            toolStripLabel6 = new ToolStripLabel();
            splitContainer1 = new SplitContainer();
            groupBox1.SuspendLayout();
            grpTrangThaiNhanVien.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cboChucVu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cboPhongBan).BeginInit();
            kryptonToolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(reportViewer);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1582, 730);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Tag = "theme";
            groupBox1.Text = "Báo cáo nhân sự";
            // 
            // reportViewer
            // 
            reportViewer.Dock = DockStyle.Fill;
            reportViewer.Location = new Point(3, 23);
            reportViewer.Name = "reportViewer";
            reportViewer.ServerReport.BearerToken = null;
            reportViewer.Size = new Size(1576, 704);
            reportViewer.TabIndex = 0;
            // 
            // grpTrangThaiNhanVien
            // 
            grpTrangThaiNhanVien.Controls.Add(chkNghiViec);
            grpTrangThaiNhanVien.Controls.Add(chkTamNghi);
            grpTrangThaiNhanVien.Controls.Add(chkDangLam);
            grpTrangThaiNhanVien.Controls.Add(chkChoKyHopDong);
            grpTrangThaiNhanVien.Controls.Add(chkTatCaNhanVien);
            grpTrangThaiNhanVien.Location = new Point(774, 25);
            grpTrangThaiNhanVien.Name = "grpTrangThaiNhanVien";
            grpTrangThaiNhanVien.Size = new Size(685, 83);
            grpTrangThaiNhanVien.TabIndex = 10;
            grpTrangThaiNhanVien.TabStop = false;
            grpTrangThaiNhanVien.Tag = "theme";
            grpTrangThaiNhanVien.Text = "Trạng thái nhân viên";
            // 
            // chkNghiViec
            // 
            chkNghiViec.Location = new Point(581, 34);
            chkNghiViec.Name = "chkNghiViec";
            chkNghiViec.Size = new Size(143, 31);
            chkNghiViec.TabIndex = 0;
            chkNghiViec.Values.Text = "Nghỉ việc";
            // 
            // chkTamNghi
            // 
            chkTamNghi.Location = new Point(464, 34);
            chkTamNghi.Name = "chkTamNghi";
            chkTamNghi.Size = new Size(143, 31);
            chkTamNghi.TabIndex = 0;
            chkTamNghi.Values.Text = "Tạm nghỉ";
            // 
            // chkDangLam
            // 
            chkDangLam.Location = new Point(353, 34);
            chkDangLam.Name = "chkDangLam";
            chkDangLam.Size = new Size(143, 31);
            chkDangLam.TabIndex = 0;
            chkDangLam.Values.Text = "Đang làm";
            // 
            // chkChoKyHopDong
            // 
            chkChoKyHopDong.Location = new Point(187, 34);
            chkChoKyHopDong.Name = "chkChoKyHopDong";
            chkChoKyHopDong.Size = new Size(146, 31);
            chkChoKyHopDong.TabIndex = 0;
            chkChoKyHopDong.Values.Text = "Chờ ký hợp đồng";
            // 
            // chkTatCaNhanVien
            // 
            chkTatCaNhanVien.Location = new Point(30, 34);
            chkTatCaNhanVien.Name = "chkTatCaNhanVien";
            chkTatCaNhanVien.Size = new Size(143, 31);
            chkTatCaNhanVien.TabIndex = 0;
            chkTatCaNhanVien.Values.Text = "Tất cả nhân viên";
            chkTatCaNhanVien.CheckedChanged += chkTatCaNhanVien_CheckedChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cboChucVu);
            groupBox2.Controls.Add(cboPhongBan);
            groupBox2.Controls.Add(lblThang);
            groupBox2.Controls.Add(lblNam);
            groupBox2.Location = new Point(129, 25);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(534, 83);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Tag = "theme";
            groupBox2.Text = "Thông tin lọc báo cáo nhân sự";
            // 
            // cboChucVu
            // 
            cboChucVu.DropDownWidth = 122;
            cboChucVu.Location = new Point(363, 36);
            cboChucVu.Name = "cboChucVu";
            cboChucVu.Size = new Size(138, 26);
            cboChucVu.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboChucVu.TabIndex = 3;
            // 
            // cboPhongBan
            // 
            cboPhongBan.DropDownWidth = 122;
            cboPhongBan.Location = new Point(119, 36);
            cboPhongBan.Name = "cboPhongBan";
            cboPhongBan.Size = new Size(138, 26);
            cboPhongBan.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboPhongBan.TabIndex = 3;
            // 
            // lblThang
            // 
            lblThang.Location = new Point(282, 34);
            lblThang.Name = "lblThang";
            lblThang.Size = new Size(160, 31);
            lblThang.TabIndex = 0;
            lblThang.Values.Text = "Chức vụ:";
            // 
            // lblNam
            // 
            lblNam.Location = new Point(23, 34);
            lblNam.Name = "lblNam";
            lblNam.Size = new Size(160, 31);
            lblNam.TabIndex = 0;
            lblNam.Values.Text = "Phòng ban:";
            // 
            // kryptonToolStrip1
            // 
            kryptonToolStrip1.Font = new Font("Segoe UI", 9F);
            kryptonToolStrip1.ImageScalingSize = new Size(20, 20);
            kryptonToolStrip1.Items.AddRange(new ToolStripItem[] { btnLocKetQua, lblTaoBangCongThang, btnHuyBo, lblThoat, btnThoat, toolStripLabel6 });
            kryptonToolStrip1.Location = new Point(0, 0);
            kryptonToolStrip1.Name = "kryptonToolStrip1";
            kryptonToolStrip1.Size = new Size(1582, 27);
            kryptonToolStrip1.TabIndex = 22;
            kryptonToolStrip1.Text = "kryptonToolStrip1";
            // 
            // btnLocKetQua
            // 
            btnLocKetQua.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnLocKetQua.Image = Properties.Resources.icon_lọc;
            btnLocKetQua.ImageTransparentColor = Color.Magenta;
            btnLocKetQua.Name = "btnLocKetQua";
            btnLocKetQua.Size = new Size(29, 24);
            btnLocKetQua.Tag = "Them";
            btnLocKetQua.Text = "LocKetQua";
            btnLocKetQua.Click += btnLocKetQua_Click;
            // 
            // lblTaoBangCongThang
            // 
            lblTaoBangCongThang.Name = "lblTaoBangCongThang";
            lblTaoBangCongThang.Size = new Size(85, 24);
            lblTaoBangCongThang.Tag = "Them";
            lblTaoBangCongThang.Text = "Lọc kết quả";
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
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 27);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(grpTrangThaiNhanVien);
            splitContainer1.Panel1.Controls.Add(groupBox2);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(groupBox1);
            splitContainer1.Size = new Size(1582, 859);
            splitContainer1.SplitterDistance = 125;
            splitContainer1.TabIndex = 21;
            splitContainer1.Tag = "theme";
            // 
            // frmBaoCaoNhanSu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1582, 886);
            Controls.Add(splitContainer1);
            Controls.Add(kryptonToolStrip1);
            Font = new Font("Segoe UI", 9F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmBaoCaoNhanSu";
            Text = "frmBaoCaoNhanSu";
            Load += frmBaoCaoNhanSu_Load;
            groupBox1.ResumeLayout(false);
            grpTrangThaiNhanVien.ResumeLayout(false);
            grpTrangThaiNhanVien.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)cboChucVu).EndInit();
            ((System.ComponentModel.ISupportInitialize)cboPhongBan).EndInit();
            kryptonToolStrip1.ResumeLayout(false);
            kryptonToolStrip1.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Krypton.Toolkit.KryptonComboBox cboTrangThai;
        private Krypton.Toolkit.KryptonComboBox cboThang;
        private GroupBox groupBox1;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer;
        private GroupBox grpTrangThaiNhanVien;
        private Krypton.Toolkit.KryptonLabel kryptonLabel8;
        private SplitContainer splitContainer1;
        private GroupBox groupBox2;
        private Krypton.Toolkit.KryptonComboBox cboPhongBan;
        private Krypton.Toolkit.KryptonLabel lblThang;
        private Krypton.Toolkit.KryptonLabel lblNam;
        private Krypton.Toolkit.KryptonToolStrip kryptonToolStrip1;
        private ToolStripButton btnLocKetQua;
        private ToolStripLabel lblTaoBangCongThang;
        private ToolStripButton btnHuyBo;
        private ToolStripLabel lblThoat;
        private ToolStripButton btnThoat;
        private ToolStripLabel toolStripLabel6;
        private Krypton.Toolkit.KryptonCheckBox chkDangLam;
        private Krypton.Toolkit.KryptonCheckBox chkChoKyHopDong;
        private Krypton.Toolkit.KryptonCheckBox chkTatCaNhanVien;
        private Krypton.Toolkit.KryptonCheckBox chkNghiViec;
        private Krypton.Toolkit.KryptonCheckBox chkTamNghi;
        private Krypton.Toolkit.KryptonComboBox cboChucVu;
    }
}