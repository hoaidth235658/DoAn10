namespace DO_AN_QLNS_TL.Forms
{
    partial class frmPreviewImport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPreviewImport));
            dgvPreview = new Krypton.Toolkit.KryptonDataGridView();
            picHuy = new PictureBox();
            picLuu = new PictureBox();
            kryptonLabel7 = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel4 = new Krypton.Toolkit.KryptonLabel();
            lblTongHopLe = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel20 = new Krypton.Toolkit.KryptonLabel();
            lblTongLoi = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel2 = new Krypton.Toolkit.KryptonLabel();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvPreview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHuy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picLuu).BeginInit();
            SuspendLayout();
            // 
            // dgvPreview
            // 
            dgvPreview.AllowUserToAddRows = false;
            dgvPreview.AllowUserToDeleteRows = false;
            dgvPreview.AutoGenerateKryptonColumns = false;
            dgvPreview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvPreview.BorderStyle = BorderStyle.None;
            dgvPreview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPreview.Dock = DockStyle.Top;
            dgvPreview.Location = new Point(0, 0);
            dgvPreview.MultiSelect = false;
            dgvPreview.Name = "dgvPreview";
            dgvPreview.ReadOnly = true;
            dgvPreview.RowHeadersWidth = 51;
            dgvPreview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPreview.Size = new Size(1089, 387);
            dgvPreview.StateCommon.Background.Color1 = SystemColors.ButtonFace;
            dgvPreview.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList;
            dgvPreview.StateCommon.HeaderColumn.Back.Color1 = Color.FromArgb(45, 45, 166);
            dgvPreview.StateCommon.HeaderColumn.Back.Color2 = Color.FromArgb(39, 39, 128);
            dgvPreview.StateCommon.HeaderColumn.Content.Color1 = Color.White;
            dgvPreview.StateCommon.HeaderColumn.Content.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dgvPreview.StateCommon.HeaderColumn.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            dgvPreview.StateCommon.HeaderColumn.Content.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            dgvPreview.TabIndex = 2;
            dgvPreview.RowPrePaint += dgvPreview_RowPrePaint;
            // 
            // picHuy
            // 
            picHuy.Image = Properties.Resources.icon_hủy;
            picHuy.Location = new Point(1012, 396);
            picHuy.Name = "picHuy";
            picHuy.Size = new Size(25, 25);
            picHuy.SizeMode = PictureBoxSizeMode.Zoom;
            picHuy.TabIndex = 25;
            picHuy.TabStop = false;
            picHuy.Click += picHuy_Click;
            picHuy.MouseEnter += picHuy_MouseEnter;
            picHuy.MouseLeave += picHuy_MouseLeave;
            // 
            // picLuu
            // 
            picLuu.Image = Properties.Resources.duye;
            picLuu.Location = new Point(936, 396);
            picLuu.Name = "picLuu";
            picLuu.Size = new Size(25, 25);
            picLuu.SizeMode = PictureBoxSizeMode.Zoom;
            picLuu.TabIndex = 26;
            picLuu.TabStop = false;
            picLuu.Click += picLuu_Click;
            picLuu.MouseEnter += picLuu_MouseEnter;
            picLuu.MouseLeave += picLuu_MouseLeave;
            // 
            // kryptonLabel7
            // 
            kryptonLabel7.Location = new Point(1038, 393);
            kryptonLabel7.Name = "kryptonLabel7";
            kryptonLabel7.Size = new Size(39, 31);
            kryptonLabel7.TabIndex = 23;
            kryptonLabel7.Values.Text = "Hủy";
            // 
            // kryptonLabel4
            // 
            kryptonLabel4.Location = new Point(961, 393);
            kryptonLabel4.Name = "kryptonLabel4";
            kryptonLabel4.Size = new Size(74, 31);
            kryptonLabel4.TabIndex = 24;
            kryptonLabel4.Values.Text = "Lưu";
            // 
            // lblTongHopLe
            // 
            lblTongHopLe.Location = new Point(124, 396);
            lblTongHopLe.Name = "lblTongHopLe";
            lblTongHopLe.Size = new Size(133, 31);
            lblTongHopLe.StateCommon.ShortText.Color1 = Color.FromArgb(0, 192, 0);
            lblTongHopLe.StateCommon.ShortText.Color2 = Color.Lime;
            lblTongHopLe.StateCommon.ShortText.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongHopLe.StateCommon.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            lblTongHopLe.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            lblTongHopLe.TabIndex = 28;
            lblTongHopLe.Values.Text = "20";
            // 
            // kryptonLabel20
            // 
            kryptonLabel20.Location = new Point(12, 396);
            kryptonLabel20.Name = "kryptonLabel20";
            kryptonLabel20.Size = new Size(158, 31);
            kryptonLabel20.TabIndex = 27;
            kryptonLabel20.Values.Text = "Tổng số dòng hợp lệ:";
            // 
            // lblTongLoi
            // 
            lblTongLoi.Location = new Point(365, 396);
            lblTongLoi.Name = "lblTongLoi";
            lblTongLoi.Size = new Size(133, 31);
            lblTongLoi.StateCommon.ShortText.Color1 = Color.FromArgb(239, 107, 72);
            lblTongLoi.StateCommon.ShortText.Color2 = Color.FromArgb(239, 107, 72);
            lblTongLoi.StateCommon.ShortText.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongLoi.StateCommon.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            lblTongLoi.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            lblTongLoi.TabIndex = 28;
            lblTongLoi.Values.Text = "20";
            // 
            // kryptonLabel2
            // 
            kryptonLabel2.Location = new Point(275, 396);
            kryptonLabel2.Name = "kryptonLabel2";
            kryptonLabel2.Size = new Size(131, 31);
            kryptonLabel2.TabIndex = 27;
            kryptonLabel2.Values.Text = "Tổng số dòng lỗi:";
            // 
            // panel1
            // 
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1089, 433);
            panel1.TabIndex = 29;
            panel1.Tag = "theme";
            // 
            // frmPreviewImport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1089, 433);
            Controls.Add(kryptonLabel2);
            Controls.Add(kryptonLabel20);
            Controls.Add(picHuy);
            Controls.Add(picLuu);
            Controls.Add(kryptonLabel7);
            Controls.Add(kryptonLabel4);
            Controls.Add(dgvPreview);
            Controls.Add(lblTongHopLe);
            Controls.Add(lblTongLoi);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            Name = "frmPreviewImport";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Preview Import";
            Load += frmPreviewImport_Load;
            KeyDown += frmPreviewImport_KeyDown;
            ((System.ComponentModel.ISupportInitialize)dgvPreview).EndInit();
            ((System.ComponentModel.ISupportInitialize)picHuy).EndInit();
            ((System.ComponentModel.ISupportInitialize)picLuu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Krypton.Toolkit.KryptonDataGridView dgvPreview;
        private PictureBox picHuy;
        private PictureBox picLuu;
        private Krypton.Toolkit.KryptonLabel kryptonLabel7;
        private Krypton.Toolkit.KryptonLabel kryptonLabel4;
        private Krypton.Toolkit.KryptonLabel lblTongHopLe;
        private Krypton.Toolkit.KryptonLabel kryptonLabel20;
        private Krypton.Toolkit.KryptonLabel lblTongLoi;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private Panel panel1;
    }
}