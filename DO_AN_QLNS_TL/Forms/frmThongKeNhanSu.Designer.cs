namespace DO_AN_QLNS_TL.Forms
{
    partial class frmThongKeNhanSu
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
            splitContainer2 = new SplitContainer();
            plotTrangThaiNhanVien = new OxyPlot.WindowsForms.PlotView();
            panel1 = new Panel();
            plotPhongBan = new OxyPlot.WindowsForms.PlotView();
            panel2 = new Panel();
            splitContainer3 = new SplitContainer();
            plotTrinhDoHocVan = new OxyPlot.WindowsForms.PlotView();
            panel3 = new Panel();
            plotChungChi = new OxyPlot.WindowsForms.PlotView();
            panel4 = new Panel();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer3).BeginInit();
            splitContainer3.Panel1.SuspendLayout();
            splitContainer3.Panel2.SuspendLayout();
            splitContainer3.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.BorderStyle = BorderStyle.Fixed3D;
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(splitContainer2);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(splitContainer3);
            splitContainer1.Size = new Size(1582, 886);
            splitContainer1.SplitterDistance = 436;
            splitContainer1.TabIndex = 0;
            splitContainer1.Tag = "theme";
            // 
            // splitContainer2
            // 
            splitContainer2.BorderStyle = BorderStyle.Fixed3D;
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.Location = new Point(0, 0);
            splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(plotTrangThaiNhanVien);
            splitContainer2.Panel1.Controls.Add(panel1);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(plotPhongBan);
            splitContainer2.Panel2.Controls.Add(panel2);
            splitContainer2.Size = new Size(1582, 436);
            splitContainer2.SplitterDistance = 796;
            splitContainer2.TabIndex = 0;
            splitContainer2.Tag = "theme";
            // 
            // plotTrangThaiNhanVien
            // 
            plotTrangThaiNhanVien.Dock = DockStyle.Fill;
            plotTrangThaiNhanVien.Location = new Point(0, 0);
            plotTrangThaiNhanVien.Name = "plotTrangThaiNhanVien";
            plotTrangThaiNhanVien.PanCursor = Cursors.Hand;
            plotTrangThaiNhanVien.Size = new Size(792, 432);
            plotTrangThaiNhanVien.TabIndex = 0;
            plotTrangThaiNhanVien.Text = "plotView1";
            plotTrangThaiNhanVien.ZoomHorizontalCursor = Cursors.SizeWE;
            plotTrangThaiNhanVien.ZoomRectangleCursor = Cursors.SizeNWSE;
            plotTrangThaiNhanVien.ZoomVerticalCursor = Cursors.SizeNS;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(792, 432);
            panel1.TabIndex = 1;
            panel1.Tag = "theme";
            // 
            // plotPhongBan
            // 
            plotPhongBan.Dock = DockStyle.Fill;
            plotPhongBan.Location = new Point(0, 0);
            plotPhongBan.Name = "plotPhongBan";
            plotPhongBan.PanCursor = Cursors.Hand;
            plotPhongBan.Size = new Size(778, 432);
            plotPhongBan.TabIndex = 0;
            plotPhongBan.Text = "plotView1";
            plotPhongBan.ZoomHorizontalCursor = Cursors.SizeWE;
            plotPhongBan.ZoomRectangleCursor = Cursors.SizeNWSE;
            plotPhongBan.ZoomVerticalCursor = Cursors.SizeNS;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(778, 432);
            panel2.TabIndex = 2;
            panel2.Tag = "theme";
            // 
            // splitContainer3
            // 
            splitContainer3.BorderStyle = BorderStyle.Fixed3D;
            splitContainer3.Dock = DockStyle.Fill;
            splitContainer3.Location = new Point(0, 0);
            splitContainer3.Name = "splitContainer3";
            // 
            // splitContainer3.Panel1
            // 
            splitContainer3.Panel1.Controls.Add(plotTrinhDoHocVan);
            splitContainer3.Panel1.Controls.Add(panel3);
            // 
            // splitContainer3.Panel2
            // 
            splitContainer3.Panel2.Controls.Add(plotChungChi);
            splitContainer3.Panel2.Controls.Add(panel4);
            splitContainer3.Size = new Size(1582, 446);
            splitContainer3.SplitterDistance = 797;
            splitContainer3.TabIndex = 0;
            splitContainer3.Tag = "theme";
            // 
            // plotTrinhDoHocVan
            // 
            plotTrinhDoHocVan.Dock = DockStyle.Fill;
            plotTrinhDoHocVan.Location = new Point(0, 0);
            plotTrinhDoHocVan.Name = "plotTrinhDoHocVan";
            plotTrinhDoHocVan.PanCursor = Cursors.Hand;
            plotTrinhDoHocVan.Size = new Size(793, 442);
            plotTrinhDoHocVan.TabIndex = 0;
            plotTrinhDoHocVan.Text = "plotView1";
            plotTrinhDoHocVan.ZoomHorizontalCursor = Cursors.SizeWE;
            plotTrinhDoHocVan.ZoomRectangleCursor = Cursors.SizeNWSE;
            plotTrinhDoHocVan.ZoomVerticalCursor = Cursors.SizeNS;
            // 
            // panel3
            // 
            panel3.BorderStyle = BorderStyle.Fixed3D;
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(793, 442);
            panel3.TabIndex = 2;
            panel3.Tag = "theme";
            // 
            // plotChungChi
            // 
            plotChungChi.Dock = DockStyle.Fill;
            plotChungChi.Location = new Point(0, 0);
            plotChungChi.Name = "plotChungChi";
            plotChungChi.PanCursor = Cursors.Hand;
            plotChungChi.Size = new Size(777, 442);
            plotChungChi.TabIndex = 0;
            plotChungChi.Text = "plotView1";
            plotChungChi.ZoomHorizontalCursor = Cursors.SizeWE;
            plotChungChi.ZoomRectangleCursor = Cursors.SizeNWSE;
            plotChungChi.ZoomVerticalCursor = Cursors.SizeNS;
            // 
            // panel4
            // 
            panel4.BorderStyle = BorderStyle.Fixed3D;
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(777, 442);
            panel4.TabIndex = 2;
            panel4.Tag = "theme";
            // 
            // frmThongKeNhanSu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1582, 886);
            Controls.Add(splitContainer1);
            Font = new Font("Segoe UI", 9F);
            Name = "frmThongKeNhanSu";
            Text = "frmThongKeNhanSu";
            Load += frmThongKeNhanSu_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            splitContainer3.Panel1.ResumeLayout(false);
            splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer3).EndInit();
            splitContainer3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private SplitContainer splitContainer2;
        private SplitContainer splitContainer3;
        private OxyPlot.WindowsForms.PlotView plotTrangThaiNhanVien;
        private OxyPlot.WindowsForms.PlotView plotPhongBan;
        private OxyPlot.WindowsForms.PlotView plotTrinhDoHocVan;
        private OxyPlot.WindowsForms.PlotView plotChungChi;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
    }
}