namespace DO_AN_QLNS_TL.Reports
{
    partial class frmBaoCaoBangLuong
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
            kryptonToolStrip1 = new Krypton.Toolkit.KryptonToolStrip();
            btnLocKetQua = new ToolStripButton();
            lblTaoBangCongThang = new ToolStripLabel();
            btnHuyBo = new ToolStripButton();
            lblThoat = new ToolStripLabel();
            btnThoat = new ToolStripButton();
            toolStripLabel6 = new ToolStripLabel();
            reportViewer = new Microsoft.Reporting.WinForms.ReportViewer();
            cboThang = new Krypton.Toolkit.KryptonComboBox();
            cboNam = new Krypton.Toolkit.KryptonComboBox();
            kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            groupBox1 = new GroupBox();
            cboPhongBan = new Krypton.Toolkit.KryptonComboBox();
            lblNam = new Krypton.Toolkit.KryptonLabel();
            groupBox2 = new GroupBox();
            lblThang = new Krypton.Toolkit.KryptonLabel();
            chkDaThanhToan = new Krypton.Toolkit.KryptonCheckBox();
            chkDaTinhLuong = new Krypton.Toolkit.KryptonCheckBox();
            chkDangTinh = new Krypton.Toolkit.KryptonCheckBox();
            chkTatCaBangLuong = new Krypton.Toolkit.KryptonCheckBox();
            grpTrangThaiNhanVien = new GroupBox();
            splitContainer1 = new SplitContainer();
            kryptonToolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cboThang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cboNam).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cboPhongBan).BeginInit();
            groupBox2.SuspendLayout();
            grpTrangThaiNhanVien.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // kryptonToolStrip1
            // 
            kryptonToolStrip1.Font = new Font("Segoe UI", 9F);
            kryptonToolStrip1.ImageScalingSize = new Size(20, 20);
            kryptonToolStrip1.Items.AddRange(new ToolStripItem[] { btnLocKetQua, lblTaoBangCongThang, btnHuyBo, lblThoat, btnThoat, toolStripLabel6 });
            kryptonToolStrip1.Location = new Point(0, 0);
            kryptonToolStrip1.Name = "kryptonToolStrip1";
            kryptonToolStrip1.Size = new Size(1582, 27);
            kryptonToolStrip1.TabIndex = 26;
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
            // reportViewer
            // 
            reportViewer.Dock = DockStyle.Fill;
            reportViewer.Location = new Point(3, 23);
            reportViewer.Name = "reportViewer";
            reportViewer.ServerReport.BearerToken = null;
            reportViewer.Size = new Size(1576, 704);
            reportViewer.TabIndex = 0;
            // 
            // cboThang
            // 
            cboThang.DropDownWidth = 122;
            cboThang.Location = new Point(86, 36);
            cboThang.Name = "cboThang";
            cboThang.Size = new Size(138, 26);
            cboThang.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboThang.TabIndex = 3;
            // 
            // cboNam
            // 
            cboNam.DropDownWidth = 122;
            cboNam.Location = new Point(305, 36);
            cboNam.Name = "cboNam";
            cboNam.Size = new Size(138, 26);
            cboNam.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboNam.TabIndex = 3;
            // 
            // kryptonLabel1
            // 
            kryptonLabel1.Location = new Point(16, 34);
            kryptonLabel1.Name = "kryptonLabel1";
            kryptonLabel1.Size = new Size(160, 31);
            kryptonLabel1.TabIndex = 0;
            kryptonLabel1.Values.Text = "Tháng:";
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
            groupBox1.Text = "Báo cáo bảng lương";
            // 
            // cboPhongBan
            // 
            cboPhongBan.DropDownWidth = 122;
            cboPhongBan.Location = new Point(557, 36);
            cboPhongBan.Name = "cboPhongBan";
            cboPhongBan.Size = new Size(138, 26);
            cboPhongBan.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboPhongBan.TabIndex = 3;
            // 
            // lblNam
            // 
            lblNam.Location = new Point(461, 34);
            lblNam.Name = "lblNam";
            lblNam.Size = new Size(160, 31);
            lblNam.TabIndex = 0;
            lblNam.Values.Text = "Phòng ban:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cboThang);
            groupBox2.Controls.Add(cboNam);
            groupBox2.Controls.Add(kryptonLabel1);
            groupBox2.Controls.Add(cboPhongBan);
            groupBox2.Controls.Add(lblThang);
            groupBox2.Controls.Add(lblNam);
            groupBox2.Location = new Point(129, 25);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(721, 83);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Tag = "theme";
            groupBox2.Text = "Thông tin lọc báo cáo bảng lương";
            // 
            // lblThang
            // 
            lblThang.Location = new Point(257, 34);
            lblThang.Name = "lblThang";
            lblThang.Size = new Size(160, 31);
            lblThang.TabIndex = 0;
            lblThang.Values.Text = "Năm:";
            // 
            // chkDaThanhToan
            // 
            chkDaThanhToan.Location = new Point(429, 34);
            chkDaThanhToan.Name = "chkDaThanhToan";
            chkDaThanhToan.Size = new Size(143, 31);
            chkDaThanhToan.TabIndex = 0;
            chkDaThanhToan.Values.Text = "Đã thanh toán";
            // 
            // chkDaTinhLuong
            // 
            chkDaTinhLuong.Location = new Point(298, 34);
            chkDaTinhLuong.Name = "chkDaTinhLuong";
            chkDaTinhLuong.Size = new Size(143, 31);
            chkDaTinhLuong.TabIndex = 0;
            chkDaTinhLuong.Values.Text = "Đã tính lương";
            // 
            // chkDangTinh
            // 
            chkDangTinh.Location = new Point(191, 34);
            chkDangTinh.Name = "chkDangTinh";
            chkDangTinh.Size = new Size(146, 31);
            chkDangTinh.TabIndex = 0;
            chkDangTinh.Values.Text = "Đang tính";
            // 
            // chkTatCaBangLuong
            // 
            chkTatCaBangLuong.Location = new Point(30, 34);
            chkTatCaBangLuong.Name = "chkTatCaBangLuong";
            chkTatCaBangLuong.Size = new Size(151, 31);
            chkTatCaBangLuong.TabIndex = 0;
            chkTatCaBangLuong.Values.Text = "Tất cả bảng lương";
            chkTatCaBangLuong.CheckedChanged += chkTatCaBangLuong_CheckedChanged;
            // 
            // grpTrangThaiNhanVien
            // 
            grpTrangThaiNhanVien.Controls.Add(chkDaThanhToan);
            grpTrangThaiNhanVien.Controls.Add(chkDaTinhLuong);
            grpTrangThaiNhanVien.Controls.Add(chkDangTinh);
            grpTrangThaiNhanVien.Controls.Add(chkTatCaBangLuong);
            grpTrangThaiNhanVien.Location = new Point(911, 25);
            grpTrangThaiNhanVien.Name = "grpTrangThaiNhanVien";
            grpTrangThaiNhanVien.Size = new Size(574, 83);
            grpTrangThaiNhanVien.TabIndex = 10;
            grpTrangThaiNhanVien.TabStop = false;
            grpTrangThaiNhanVien.Tag = "theme";
            grpTrangThaiNhanVien.Text = "Thông tin trạng thái bảng lương";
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
            splitContainer1.TabIndex = 25;
            splitContainer1.Tag = "theme";
            // 
            // frmBaoCaoBangLuong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1582, 886);
            Controls.Add(splitContainer1);
            Controls.Add(kryptonToolStrip1);
            Font = new Font("Segoe UI", 9F);
            Name = "frmBaoCaoBangLuong";
            Text = "frmBaoCaoBangLuong";
            Load += frmBaoCaoBangLuong_Load;
            kryptonToolStrip1.ResumeLayout(false);
            kryptonToolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)cboThang).EndInit();
            ((System.ComponentModel.ISupportInitialize)cboNam).EndInit();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)cboPhongBan).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            grpTrangThaiNhanVien.ResumeLayout(false);
            grpTrangThaiNhanVien.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Krypton.Toolkit.KryptonToolStrip kryptonToolStrip1;
        private ToolStripButton btnLocKetQua;
        private ToolStripLabel lblTaoBangCongThang;
        private ToolStripButton btnHuyBo;
        private ToolStripLabel lblThoat;
        private ToolStripButton btnThoat;
        private ToolStripLabel toolStripLabel6;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer;
        private Krypton.Toolkit.KryptonComboBox cboThang;
        private Krypton.Toolkit.KryptonComboBox cboNam;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private GroupBox groupBox1;
        private Krypton.Toolkit.KryptonComboBox cboPhongBan;
        private Krypton.Toolkit.KryptonLabel lblNam;
        private GroupBox groupBox2;
        private Krypton.Toolkit.KryptonLabel lblThang;
        private Krypton.Toolkit.KryptonCheckBox chkDaThanhToan;
        private Krypton.Toolkit.KryptonCheckBox chkDaTinhLuong;
        private Krypton.Toolkit.KryptonCheckBox chkDangTinh;
        private Krypton.Toolkit.KryptonCheckBox chkTatCaBangLuong;
        private GroupBox grpTrangThaiNhanVien;
        private SplitContainer splitContainer1;
    }
}