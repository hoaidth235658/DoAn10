namespace DO_AN_QLNS_TL.Reports
{
    partial class frmPhieuLuongCaNhan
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
            splitContainer1 = new SplitContainer();
            groupBox2 = new GroupBox();
            cboThang = new Krypton.Toolkit.KryptonComboBox();
            cboNam = new Krypton.Toolkit.KryptonComboBox();
            kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            cboHoVaTen = new Krypton.Toolkit.KryptonComboBox();
            cboPhongBan = new Krypton.Toolkit.KryptonComboBox();
            cboMaNhanVien = new Krypton.Toolkit.KryptonComboBox();
            kryptonLabel2 = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel3 = new Krypton.Toolkit.KryptonLabel();
            lblThang = new Krypton.Toolkit.KryptonLabel();
            lblNam = new Krypton.Toolkit.KryptonLabel();
            groupBox1 = new GroupBox();
            reportViewer = new Microsoft.Reporting.WinForms.ReportViewer();
            toolStripLabel6 = new ToolStripLabel();
            btnThoat = new ToolStripButton();
            lblThoat = new ToolStripLabel();
            btnHuyBo = new ToolStripButton();
            lblTaoBangCongThang = new ToolStripLabel();
            btnLocKetQua = new ToolStripButton();
            kryptonToolStrip1 = new Krypton.Toolkit.KryptonToolStrip();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cboThang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cboNam).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cboHoVaTen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cboPhongBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cboMaNhanVien).BeginInit();
            groupBox1.SuspendLayout();
            kryptonToolStrip1.SuspendLayout();
            SuspendLayout();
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
            splitContainer1.Panel1.Controls.Add(groupBox2);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(groupBox1);
            splitContainer1.Size = new Size(1582, 859);
            splitContainer1.SplitterDistance = 125;
            splitContainer1.TabIndex = 27;
            splitContainer1.Tag = "theme";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cboThang);
            groupBox2.Controls.Add(cboNam);
            groupBox2.Controls.Add(kryptonLabel1);
            groupBox2.Controls.Add(cboHoVaTen);
            groupBox2.Controls.Add(cboPhongBan);
            groupBox2.Controls.Add(cboMaNhanVien);
            groupBox2.Controls.Add(kryptonLabel2);
            groupBox2.Controls.Add(kryptonLabel3);
            groupBox2.Controls.Add(lblThang);
            groupBox2.Controls.Add(lblNam);
            groupBox2.Location = new Point(162, 22);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1212, 83);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Tag = "theme";
            groupBox2.Text = "Thông tin lọc báo cáo bảng lương";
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
            // cboHoVaTen
            // 
            cboHoVaTen.DropDownWidth = 122;
            cboHoVaTen.Location = new Point(1059, 36);
            cboHoVaTen.Name = "cboHoVaTen";
            cboHoVaTen.Size = new Size(138, 26);
            cboHoVaTen.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboHoVaTen.TabIndex = 3;
            cboHoVaTen.SelectedIndexChanged += cboHoVaTen_SelectedIndexChanged;
            // 
            // cboPhongBan
            // 
            cboPhongBan.DropDownWidth = 122;
            cboPhongBan.Location = new Point(554, 36);
            cboPhongBan.Name = "cboPhongBan";
            cboPhongBan.Size = new Size(138, 26);
            cboPhongBan.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboPhongBan.TabIndex = 3;
            cboPhongBan.SelectedIndexChanged += cboPhongBan_SelectedIndexChanged;
            // 
            // cboMaNhanVien
            // 
            cboMaNhanVien.DropDownWidth = 122;
            cboMaNhanVien.Location = new Point(819, 36);
            cboMaNhanVien.Name = "cboMaNhanVien";
            cboMaNhanVien.Size = new Size(138, 26);
            cboMaNhanVien.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            cboMaNhanVien.TabIndex = 3;
            cboMaNhanVien.SelectedIndexChanged += cboMaNhanVien_SelectedIndexChanged;
            // 
            // kryptonLabel2
            // 
            kryptonLabel2.Location = new Point(963, 34);
            kryptonLabel2.Name = "kryptonLabel2";
            kryptonLabel2.Size = new Size(160, 31);
            kryptonLabel2.TabIndex = 0;
            kryptonLabel2.Values.Text = "Họ và tên:";
            // 
            // kryptonLabel3
            // 
            kryptonLabel3.Location = new Point(456, 34);
            kryptonLabel3.Name = "kryptonLabel3";
            kryptonLabel3.Size = new Size(160, 31);
            kryptonLabel3.TabIndex = 0;
            kryptonLabel3.Values.Text = "Phòng ban:";
            // 
            // lblThang
            // 
            lblThang.Location = new Point(257, 34);
            lblThang.Name = "lblThang";
            lblThang.Size = new Size(160, 31);
            lblThang.TabIndex = 0;
            lblThang.Values.Text = "Năm:";
            // 
            // lblNam
            // 
            lblNam.Location = new Point(705, 34);
            lblNam.Name = "lblNam";
            lblNam.Size = new Size(160, 31);
            lblNam.TabIndex = 0;
            lblNam.Values.Text = "Mã nhân viên:";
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
            // reportViewer
            // 
            reportViewer.Dock = DockStyle.Fill;
            reportViewer.Location = new Point(3, 23);
            reportViewer.Name = "reportViewer";
            reportViewer.ServerReport.BearerToken = null;
            reportViewer.Size = new Size(1576, 704);
            reportViewer.TabIndex = 0;
            // 
            // toolStripLabel6
            // 
            toolStripLabel6.Name = "toolStripLabel6";
            toolStripLabel6.Size = new Size(47, 24);
            toolStripLabel6.Text = "Thoát";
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
            // lblThoat
            // 
            lblThoat.Name = "lblThoat";
            lblThoat.Size = new Size(57, 24);
            lblThoat.Text = "Hủy bỏ";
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
            // lblTaoBangCongThang
            // 
            lblTaoBangCongThang.Name = "lblTaoBangCongThang";
            lblTaoBangCongThang.Size = new Size(85, 24);
            lblTaoBangCongThang.Tag = "Them";
            lblTaoBangCongThang.Text = "Lọc kết quả";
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
            // kryptonToolStrip1
            // 
            kryptonToolStrip1.Font = new Font("Segoe UI", 9F);
            kryptonToolStrip1.ImageScalingSize = new Size(20, 20);
            kryptonToolStrip1.Items.AddRange(new ToolStripItem[] { btnLocKetQua, lblTaoBangCongThang, btnHuyBo, lblThoat, btnThoat, toolStripLabel6 });
            kryptonToolStrip1.Location = new Point(0, 0);
            kryptonToolStrip1.Name = "kryptonToolStrip1";
            kryptonToolStrip1.Size = new Size(1582, 27);
            kryptonToolStrip1.TabIndex = 28;
            kryptonToolStrip1.Text = "kryptonToolStrip1";
            // 
            // frmPhieuLuongCaNhan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1582, 886);
            Controls.Add(splitContainer1);
            Controls.Add(kryptonToolStrip1);
            Font = new Font("Segoe UI", 9F);
            Name = "frmPhieuLuongCaNhan";
            Text = "frmPhieuLuongCaNhan";
            Load += frmPhieuLuongCaNhan_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)cboThang).EndInit();
            ((System.ComponentModel.ISupportInitialize)cboNam).EndInit();
            ((System.ComponentModel.ISupportInitialize)cboHoVaTen).EndInit();
            ((System.ComponentModel.ISupportInitialize)cboPhongBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)cboMaNhanVien).EndInit();
            groupBox1.ResumeLayout(false);
            kryptonToolStrip1.ResumeLayout(false);
            kryptonToolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private SplitContainer splitContainer1;
        private GroupBox groupBox2;
        private Krypton.Toolkit.KryptonComboBox cboThang;
        private Krypton.Toolkit.KryptonComboBox cboNam;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonComboBox cboMaNhanVien;
        private Krypton.Toolkit.KryptonLabel lblThang;
        private Krypton.Toolkit.KryptonLabel lblNam;
        private GroupBox groupBox1;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer;
        private ToolStripLabel toolStripLabel6;
        private ToolStripButton btnThoat;
        private ToolStripLabel lblThoat;
        private ToolStripButton btnHuyBo;
        private ToolStripLabel lblTaoBangCongThang;
        private ToolStripButton btnLocKetQua;
        private Krypton.Toolkit.KryptonToolStrip kryptonToolStrip1;
        private Krypton.Toolkit.KryptonComboBox cboHoVaTen;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private Krypton.Toolkit.KryptonComboBox cboPhongBan;
        private Krypton.Toolkit.KryptonLabel kryptonLabel3;
    }
}