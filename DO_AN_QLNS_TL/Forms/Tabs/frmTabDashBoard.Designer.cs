namespace DO_AN_QLNS_TL.Forms.Tabs
{
    partial class frmTabDashBoard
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
            pnChaoMung = new Panel();
            lblChaoMung = new Label();
            pnChaoMung.SuspendLayout();
            SuspendLayout();
            // 
            // pnChaoMung
            // 
            pnChaoMung.Controls.Add(lblChaoMung);
            pnChaoMung.Dock = DockStyle.Fill;
            pnChaoMung.Location = new Point(0, 0);
            pnChaoMung.Name = "pnChaoMung";
            pnChaoMung.Size = new Size(1600, 100);
            pnChaoMung.TabIndex = 5;
            pnChaoMung.Tag = "theme";
            // 
            // lblChaoMung
            // 
            lblChaoMung.AutoSize = true;
            lblChaoMung.BackColor = Color.Transparent;
            lblChaoMung.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChaoMung.ForeColor = Color.Navy;
            lblChaoMung.Location = new Point(332, 31);
            lblChaoMung.Name = "lblChaoMung";
            lblChaoMung.Size = new Size(936, 38);
            lblChaoMung.TabIndex = 5;
            lblChaoMung.Text = "CHÀO MỪNG ĐẾN VỚI HỆ THỐNG QUẢN LÝ NHÂN SỰ - TIỀN LƯƠNG";
            lblChaoMung.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frmTabDashBoard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1600, 100);
            Controls.Add(pnChaoMung);
            Font = new Font("Segoe UI", 9F);
            Name = "frmTabDashBoard";
            Text = "frmTabDashBoard";
            Load += frmTabDashBoard_Load;
            pnChaoMung.ResumeLayout(false);
            pnChaoMung.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnChaoMung;
        private Label lblChaoMung;
    }
}