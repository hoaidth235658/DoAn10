namespace DO_AN_QLNS_TL.Forms
{
    partial class frmDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDashboard));
            flowLayoutPanelTop = new FlowLayoutPanel();
            plotNhanSu = new OxyPlot.WindowsForms.PlotView();
            SuspendLayout();
            // 
            // flowLayoutPanelTop
            // 
            flowLayoutPanelTop.Dock = DockStyle.Top;
            flowLayoutPanelTop.Location = new Point(0, 0);
            flowLayoutPanelTop.Name = "flowLayoutPanelTop";
            flowLayoutPanelTop.Size = new Size(1582, 247);
            flowLayoutPanelTop.TabIndex = 0;
            flowLayoutPanelTop.Tag = "theme";
            flowLayoutPanelTop.WrapContents = false;
            flowLayoutPanelTop.Resize += flowLayoutPanelTop_Resize;
            // 
            // plotNhanSu
            // 
            plotNhanSu.Dock = DockStyle.Fill;
            plotNhanSu.Location = new Point(0, 247);
            plotNhanSu.Name = "plotNhanSu";
            plotNhanSu.PanCursor = Cursors.Hand;
            plotNhanSu.Size = new Size(1582, 639);
            plotNhanSu.TabIndex = 1;
            plotNhanSu.Tag = "theme";
            plotNhanSu.Text = "plotView1";
            plotNhanSu.ZoomHorizontalCursor = Cursors.SizeWE;
            plotNhanSu.ZoomRectangleCursor = Cursors.SizeNWSE;
            plotNhanSu.ZoomVerticalCursor = Cursors.SizeNS;
            // 
            // frmDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1582, 886);
            Controls.Add(plotNhanSu);
            Controls.Add(flowLayoutPanelTop);
            Font = new Font("Segoe UI", 9F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmDashboard";
            Text = "frmDashboard";
            Load += frmDashboard_Load;
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanelTop;
        private OxyPlot.WindowsForms.PlotView plotHopDongSapHetHan;
        private OxyPlot.WindowsForms.PlotView plotNhanSu;
        private OxyPlot.WindowsForms.PlotView plotTrangThaiHopDong;
    }
}