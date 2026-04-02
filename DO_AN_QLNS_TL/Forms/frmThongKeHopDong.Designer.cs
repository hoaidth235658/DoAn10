namespace DO_AN_QLNS_TL.Forms
{
    partial class frmThongKeHopDong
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
            plotTrangThaiHopDong = new OxyPlot.WindowsForms.PlotView();
            plotHopDongSapHetHan = new OxyPlot.WindowsForms.PlotView();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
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
            splitContainer1.Panel1.Controls.Add(plotTrangThaiHopDong);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(plotHopDongSapHetHan);
            splitContainer1.Size = new Size(1582, 886);
            splitContainer1.SplitterDistance = 436;
            splitContainer1.TabIndex = 1;
            splitContainer1.Tag = "theme";
            // 
            // plotTrangThaiHopDong
            // 
            plotTrangThaiHopDong.Dock = DockStyle.Fill;
            plotTrangThaiHopDong.Location = new Point(0, 0);
            plotTrangThaiHopDong.Name = "plotTrangThaiHopDong";
            plotTrangThaiHopDong.PanCursor = Cursors.Hand;
            plotTrangThaiHopDong.Size = new Size(1578, 432);
            plotTrangThaiHopDong.TabIndex = 1;
            plotTrangThaiHopDong.Text = "plotView1";
            plotTrangThaiHopDong.ZoomHorizontalCursor = Cursors.SizeWE;
            plotTrangThaiHopDong.ZoomRectangleCursor = Cursors.SizeNWSE;
            plotTrangThaiHopDong.ZoomVerticalCursor = Cursors.SizeNS;
            // 
            // plotHopDongSapHetHan
            // 
            plotHopDongSapHetHan.Dock = DockStyle.Fill;
            plotHopDongSapHetHan.Location = new Point(0, 0);
            plotHopDongSapHetHan.Name = "plotHopDongSapHetHan";
            plotHopDongSapHetHan.PanCursor = Cursors.Hand;
            plotHopDongSapHetHan.Size = new Size(1578, 442);
            plotHopDongSapHetHan.TabIndex = 1;
            plotHopDongSapHetHan.Text = "plotView1";
            plotHopDongSapHetHan.ZoomHorizontalCursor = Cursors.SizeWE;
            plotHopDongSapHetHan.ZoomRectangleCursor = Cursors.SizeNWSE;
            plotHopDongSapHetHan.ZoomVerticalCursor = Cursors.SizeNS;
            // 
            // frmThongKeHopDong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1582, 886);
            Controls.Add(splitContainer1);
            Font = new Font("Segoe UI", 9F);
            Name = "frmThongKeHopDong";
            Text = "frmThongKeHopDong";
            Load += frmThongKeHopDong_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private OxyPlot.WindowsForms.PlotView plotTrangThaiHopDong;
        private OxyPlot.WindowsForms.PlotView plotHopDongSapHetHan;
    }
}