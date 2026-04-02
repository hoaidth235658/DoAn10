namespace DO_AN_QLNS_TL.Forms
{
    partial class frmThongKeLuong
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
            plotLuongTheoThang = new OxyPlot.WindowsForms.PlotView();
            panel1 = new Panel();
            plotTopLuong = new OxyPlot.WindowsForms.PlotView();
            panel2 = new Panel();
            splitContainer3 = new SplitContainer();
            plotCoCauLuong = new OxyPlot.WindowsForms.PlotView();
            panel3 = new Panel();
            plotKhauTru = new OxyPlot.WindowsForms.PlotView();
            panel4 = new Panel();
            panel5 = new Panel();
            lblNam = new Label();
            btnSau = new Button();
            btnTruoc = new Button();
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
            panel5.SuspendLayout();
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
            splitContainer1.Size = new Size(1582, 846);
            splitContainer1.SplitterDistance = 397;
            splitContainer1.TabIndex = 1;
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
            splitContainer2.Panel1.Controls.Add(plotLuongTheoThang);
            splitContainer2.Panel1.Controls.Add(panel1);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(plotTopLuong);
            splitContainer2.Panel2.Controls.Add(panel2);
            splitContainer2.Size = new Size(1582, 397);
            splitContainer2.SplitterDistance = 796;
            splitContainer2.TabIndex = 0;
            splitContainer2.Tag = "theme";
            // 
            // plotLuongTheoThang
            // 
            plotLuongTheoThang.Dock = DockStyle.Fill;
            plotLuongTheoThang.Location = new Point(0, 0);
            plotLuongTheoThang.Name = "plotLuongTheoThang";
            plotLuongTheoThang.PanCursor = Cursors.Hand;
            plotLuongTheoThang.Size = new Size(792, 393);
            plotLuongTheoThang.TabIndex = 0;
            plotLuongTheoThang.Text = "plotView1";
            plotLuongTheoThang.ZoomHorizontalCursor = Cursors.SizeWE;
            plotLuongTheoThang.ZoomRectangleCursor = Cursors.SizeNWSE;
            plotLuongTheoThang.ZoomVerticalCursor = Cursors.SizeNS;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(792, 393);
            panel1.TabIndex = 1;
            panel1.Tag = "theme";
            // 
            // plotTopLuong
            // 
            plotTopLuong.Dock = DockStyle.Fill;
            plotTopLuong.Location = new Point(0, 0);
            plotTopLuong.Name = "plotTopLuong";
            plotTopLuong.PanCursor = Cursors.Hand;
            plotTopLuong.Size = new Size(778, 393);
            plotTopLuong.TabIndex = 0;
            plotTopLuong.Text = "plotView1";
            plotTopLuong.ZoomHorizontalCursor = Cursors.SizeWE;
            plotTopLuong.ZoomRectangleCursor = Cursors.SizeNWSE;
            plotTopLuong.ZoomVerticalCursor = Cursors.SizeNS;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(778, 393);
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
            splitContainer3.Panel1.Controls.Add(plotCoCauLuong);
            splitContainer3.Panel1.Controls.Add(panel3);
            // 
            // splitContainer3.Panel2
            // 
            splitContainer3.Panel2.Controls.Add(plotKhauTru);
            splitContainer3.Panel2.Controls.Add(panel4);
            splitContainer3.Size = new Size(1582, 445);
            splitContainer3.SplitterDistance = 797;
            splitContainer3.TabIndex = 0;
            splitContainer3.Tag = "theme";
            // 
            // plotCoCauLuong
            // 
            plotCoCauLuong.Dock = DockStyle.Fill;
            plotCoCauLuong.Location = new Point(0, 0);
            plotCoCauLuong.Name = "plotCoCauLuong";
            plotCoCauLuong.PanCursor = Cursors.Hand;
            plotCoCauLuong.Size = new Size(793, 441);
            plotCoCauLuong.TabIndex = 0;
            plotCoCauLuong.Text = "plotView1";
            plotCoCauLuong.ZoomHorizontalCursor = Cursors.SizeWE;
            plotCoCauLuong.ZoomRectangleCursor = Cursors.SizeNWSE;
            plotCoCauLuong.ZoomVerticalCursor = Cursors.SizeNS;
            // 
            // panel3
            // 
            panel3.BorderStyle = BorderStyle.Fixed3D;
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(793, 441);
            panel3.TabIndex = 2;
            panel3.Tag = "theme";
            // 
            // plotKhauTru
            // 
            plotKhauTru.Dock = DockStyle.Fill;
            plotKhauTru.Location = new Point(0, 0);
            plotKhauTru.Name = "plotKhauTru";
            plotKhauTru.PanCursor = Cursors.Hand;
            plotKhauTru.Size = new Size(777, 441);
            plotKhauTru.TabIndex = 0;
            plotKhauTru.Text = "plotView1";
            plotKhauTru.ZoomHorizontalCursor = Cursors.SizeWE;
            plotKhauTru.ZoomRectangleCursor = Cursors.SizeNWSE;
            plotKhauTru.ZoomVerticalCursor = Cursors.SizeNS;
            // 
            // panel4
            // 
            panel4.BorderStyle = BorderStyle.Fixed3D;
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(777, 441);
            panel4.TabIndex = 2;
            panel4.Tag = "theme";
            // 
            // panel5
            // 
            panel5.Controls.Add(lblNam);
            panel5.Controls.Add(btnSau);
            panel5.Controls.Add(btnTruoc);
            panel5.Dock = DockStyle.Bottom;
            panel5.Location = new Point(0, 846);
            panel5.Name = "panel5";
            panel5.Size = new Size(1582, 40);
            panel5.TabIndex = 2;
            panel5.Tag = "theme";
            // 
            // lblNam
            // 
            lblNam.AutoSize = true;
            lblNam.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNam.ForeColor = Color.Green;
            lblNam.Location = new Point(757, 11);
            lblNam.Name = "lblNam";
            lblNam.Size = new Size(93, 20);
            lblNam.TabIndex = 17;
            lblNam.Text = "Năm 2025";
            lblNam.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnSau
            // 
            btnSau.BackColor = Color.Transparent;
            btnSau.FlatAppearance.BorderSize = 0;
            btnSau.FlatStyle = FlatStyle.Flat;
            btnSau.Image = Properties.Resources.icon_lại;
            btnSau.Location = new Point(728, 10);
            btnSau.Name = "btnSau";
            btnSau.Size = new Size(21, 21);
            btnSau.TabIndex = 16;
            btnSau.UseVisualStyleBackColor = false;
            btnSau.Click += btnSau_Click;
            // 
            // btnTruoc
            // 
            btnTruoc.BackColor = Color.Transparent;
            btnTruoc.FlatAppearance.BorderSize = 0;
            btnTruoc.FlatStyle = FlatStyle.Flat;
            btnTruoc.Image = Properties.Resources.icon_qua;
            btnTruoc.Location = new Point(859, 10);
            btnTruoc.Name = "btnTruoc";
            btnTruoc.Size = new Size(21, 21);
            btnTruoc.TabIndex = 16;
            btnTruoc.UseVisualStyleBackColor = false;
            btnTruoc.Click += btnTruoc_Click;
            // 
            // frmThongKeLuong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1582, 886);
            Controls.Add(splitContainer1);
            Controls.Add(panel5);
            Font = new Font("Segoe UI", 9F);
            Name = "frmThongKeLuong";
            Text = "frmThongKeLuong";
            Load += frmThongKeLuong_Load;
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
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private SplitContainer splitContainer2;
        private OxyPlot.WindowsForms.PlotView plotLuongTheoThang;
        private Panel panel1;
        private OxyPlot.WindowsForms.PlotView plotTopLuong;
        private Panel panel2;
        private SplitContainer splitContainer3;
        private OxyPlot.WindowsForms.PlotView plotCoCauLuong;
        private Panel panel3;
        private OxyPlot.WindowsForms.PlotView plotKhauTru;
        private Panel panel4;
        private Panel panel5;
        private Button btnSau;
        private Button btnTruoc;
        private Label lblNam;
    }
}