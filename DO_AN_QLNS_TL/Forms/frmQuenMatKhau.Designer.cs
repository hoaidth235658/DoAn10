namespace DO_AN_QLNS_TL.Forms
{
    partial class frmQuenMatKhau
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmQuenMatKhau));
            txtMaNhanVien = new TextBox();
            txtEmail = new TextBox();
            btnThoat = new Button();
            btnXacNhan = new Button();
            picNen = new Krypton.Toolkit.KryptonPictureBox();
            errMaNhanVien = new ErrorProvider(components);
            errEmail = new ErrorProvider(components);
            pnBody = new Panel();
            ((System.ComponentModel.ISupportInitialize)picNen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errMaNhanVien).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errEmail).BeginInit();
            pnBody.SuspendLayout();
            SuspendLayout();
            // 
            // txtMaNhanVien
            // 
            txtMaNhanVien.BackColor = Color.White;
            txtMaNhanVien.Font = new Font("Segoe UI", 9F);
            txtMaNhanVien.ForeColor = Color.Black;
            txtMaNhanVien.Location = new Point(139, 340);
            txtMaNhanVien.Name = "txtMaNhanVien";
            txtMaNhanVien.PlaceholderText = "Nhập mã nhân viên...";
            txtMaNhanVien.Size = new Size(283, 27);
            txtMaNhanVien.TabIndex = 0;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.White;
            txtEmail.Font = new Font("Segoe UI", 9F);
            txtEmail.Location = new Point(139, 417);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Nhập Email...";
            txtEmail.Size = new Size(283, 27);
            txtEmail.TabIndex = 1;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.FromArgb(239, 107, 72);
            btnThoat.FlatAppearance.BorderSize = 0;
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnThoat.ForeColor = Color.White;
            btnThoat.Location = new Point(295, 477);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(127, 37);
            btnThoat.TabIndex = 3;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnXacNhan
            // 
            btnXacNhan.BackColor = Color.FromArgb(239, 107, 72);
            btnXacNhan.FlatAppearance.BorderSize = 0;
            btnXacNhan.FlatStyle = FlatStyle.Flat;
            btnXacNhan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnXacNhan.ForeColor = Color.White;
            btnXacNhan.Location = new Point(139, 477);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(127, 37);
            btnXacNhan.TabIndex = 2;
            btnXacNhan.Text = "Xác nhận";
            btnXacNhan.UseVisualStyleBackColor = false;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // picNen
            // 
            picNen.Image = Properties.Resources.quên_mật_khẩu;
            picNen.Location = new Point(0, 0);
            picNen.Name = "picNen";
            picNen.Size = new Size(1024, 770);
            picNen.SizeMode = PictureBoxSizeMode.Zoom;
            picNen.TabIndex = 0;
            picNen.TabStop = false;
            // 
            // errMaNhanVien
            // 
            errMaNhanVien.ContainerControl = this;
            // 
            // errEmail
            // 
            errEmail.ContainerControl = this;
            // 
            // pnBody
            // 
            pnBody.Controls.Add(txtMaNhanVien);
            pnBody.Controls.Add(txtEmail);
            pnBody.Controls.Add(btnThoat);
            pnBody.Controls.Add(btnXacNhan);
            pnBody.Controls.Add(picNen);
            pnBody.Dock = DockStyle.Fill;
            pnBody.Location = new Point(0, 0);
            pnBody.Name = "pnBody";
            pnBody.Size = new Size(1006, 674);
            pnBody.TabIndex = 9;
            // 
            // frmQuenMatKhau
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1006, 674);
            Controls.Add(pnBody);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmQuenMatKhau";
            Text = "frmQuenMatKhau";
            Load += frmQuenMatKhau_Load;
            ((System.ComponentModel.ISupportInitialize)picNen).EndInit();
            ((System.ComponentModel.ISupportInitialize)errMaNhanVien).EndInit();
            ((System.ComponentModel.ISupportInitialize)errEmail).EndInit();
            pnBody.ResumeLayout(false);
            pnBody.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtMaNhanVien;
        private TextBox txtEmail;
        private Button btnThoat;
        private Button btnXacNhan;
        private Krypton.Toolkit.KryptonPictureBox picNen;
        private ErrorProvider errMaNhanVien;
        private Panel pnBody;
        private ErrorProvider errEmail;
    }
}