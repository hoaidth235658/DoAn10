namespace DO_AN_QLNS_TL.Forms
{
    partial class frmCaiDat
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
            groupBox1 = new GroupBox();
            radTahoma = new Krypton.Toolkit.KryptonRadioButton();
            radArial = new Krypton.Toolkit.KryptonRadioButton();
            radSegoeUI = new Krypton.Toolkit.KryptonRadioButton();
            groupBox2 = new GroupBox();
            radToi = new Krypton.Toolkit.KryptonRadioButton();
            radSang = new Krypton.Toolkit.KryptonRadioButton();
            radMacDinh = new Krypton.Toolkit.KryptonRadioButton();
            panel1 = new Panel();
            kryptonLabel2 = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(radTahoma);
            groupBox1.Controls.Add(radArial);
            groupBox1.Controls.Add(radSegoeUI);
            groupBox1.Location = new Point(31, 76);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1519, 161);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Tag = "theme";
            groupBox1.Text = "Font chữ hệ thống";
            // 
            // radTahoma
            // 
            radTahoma.Location = new Point(23, 113);
            radTahoma.Name = "radTahoma";
            radTahoma.Size = new Size(215, 31);
            radTahoma.TabIndex = 0;
            radTahoma.Values.Text = "Tahoma";
            radTahoma.CheckedChanged += radTahoma_CheckedChanged;
            // 
            // radArial
            // 
            radArial.Location = new Point(23, 74);
            radArial.Name = "radArial";
            radArial.Size = new Size(215, 31);
            radArial.TabIndex = 0;
            radArial.Values.Text = "Arial";
            radArial.CheckedChanged += radArial_CheckedChanged;
            // 
            // radSegoeUI
            // 
            radSegoeUI.Location = new Point(23, 35);
            radSegoeUI.Name = "radSegoeUI";
            radSegoeUI.Size = new Size(215, 31);
            radSegoeUI.TabIndex = 0;
            radSegoeUI.Tag = "theme";
            radSegoeUI.Values.Text = "Segoe UI";
            radSegoeUI.CheckedChanged += radSegoeUI_CheckedChanged;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.White;
            groupBox2.Controls.Add(radToi);
            groupBox2.Controls.Add(radSang);
            groupBox2.Controls.Add(radMacDinh);
            groupBox2.Location = new Point(31, 311);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1519, 161);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Tag = "theme";
            groupBox2.Text = "Theme hệ thống";
            // 
            // radToi
            // 
            radToi.Location = new Point(23, 113);
            radToi.Name = "radToi";
            radToi.Size = new Size(215, 31);
            radToi.TabIndex = 0;
            radToi.Values.Text = "Tối";
            radToi.CheckedChanged += radToi_CheckedChanged;
            // 
            // radSang
            // 
            radSang.Location = new Point(23, 74);
            radSang.Name = "radSang";
            radSang.Size = new Size(215, 31);
            radSang.TabIndex = 0;
            radSang.Values.Text = "Sáng ";
            radSang.CheckedChanged += radSang_CheckedChanged;
            // 
            // radMacDinh
            // 
            radMacDinh.Location = new Point(23, 35);
            radMacDinh.Name = "radMacDinh";
            radMacDinh.Size = new Size(215, 31);
            radMacDinh.TabIndex = 0;
            radMacDinh.Tag = "theme";
            radMacDinh.Values.Text = "Mặc định";
            radMacDinh.CheckedChanged += radMacDinh_CheckedChanged;
            // 
            // panel1
            // 
            panel1.Controls.Add(kryptonLabel2);
            panel1.Controls.Add(kryptonLabel1);
            panel1.Controls.Add(groupBox2);
            panel1.Controls.Add(groupBox1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1582, 886);
            panel1.TabIndex = 1;
            panel1.Tag = "theme";
            // 
            // kryptonLabel2
            // 
            kryptonLabel2.Location = new Point(31, 276);
            kryptonLabel2.Name = "kryptonLabel2";
            kryptonLabel2.Size = new Size(529, 31);
            kryptonLabel2.StateCommon.ShortText.Color1 = Color.OrangeRed;
            kryptonLabel2.StateCommon.ShortText.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            kryptonLabel2.TabIndex = 1;
            kryptonLabel2.Values.Text = "Đổi toàn bộ theme trên giao diện phần mềm của bạn";
            // 
            // kryptonLabel1
            // 
            kryptonLabel1.Location = new Point(31, 41);
            kryptonLabel1.Name = "kryptonLabel1";
            kryptonLabel1.Size = new Size(529, 31);
            kryptonLabel1.StateCommon.ShortText.Color1 = Color.OrangeRed;
            kryptonLabel1.StateCommon.ShortText.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            kryptonLabel1.TabIndex = 1;
            kryptonLabel1.Values.Text = "Đổi toàn bộ font chữ trên giao diện phần mềm của bạn";
            // 
            // frmCaiDat
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1582, 886);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 9F);
            Name = "frmCaiDat";
            Text = "frmCaiDat";
            Load += frmCaiDat_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Krypton.Toolkit.KryptonRadioButton radSegoeUI;
        private Krypton.Toolkit.KryptonRadioButton radTahoma;
        private Krypton.Toolkit.KryptonRadioButton radArial;
        private GroupBox groupBox2;
        private Krypton.Toolkit.KryptonRadioButton radToi;
        private Krypton.Toolkit.KryptonRadioButton radSang;
        private Krypton.Toolkit.KryptonRadioButton radMacDinh;
        private Panel panel1;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
    }
}