using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmQuenMatKhau : baseForm
    {
        QLNS_TLContext context = new QLNS_TLContext();

        public frmQuenMatKhau()
        {
            InitializeComponent();
        }
        public string TaoMatKhauTam(int length = 8)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();

            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
        public void GuiMail(string toEmail, string matKhauTam)
        {

            // Lấy từ App.config
            string fromEmail = ConfigurationManager.AppSettings["EmailFrom"];
            string appPassword = ConfigurationManager.AppSettings["AppPassword"];
            string smtpServer = ConfigurationManager.AppSettings["SmtpServer"];
            int smtpPort = int.Parse(ConfigurationManager.AppSettings["SmtpPort"]);

            // (Tuỳ chọn) Lấy tên nhân viên từ database theo email
            string tenNhanVien = txtMaNhanVien.Text;
            using (var context = new QLNS_TLContext())
            {
                var nv = context.NhanVien.FirstOrDefault(x => x.Email == toEmail);
                if (nv != null && !string.IsNullOrEmpty(nv.HoVaTen))
                    tenNhanVien = nv.HoVaTen;
            }

            string htmlBody = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <meta charset='UTF-8'>
                    <title>Khôi phục mật khẩu | QLNS - TL</title>
                    <style>
                        * {{
                            margin: 0;
                            padding: 0;
                            box-sizing: border-box;
                        }}
                        body {{
                            font-family: 'Segoe UI', Roboto, 'Helvetica Neue', sans-serif;
                            background: #eef2f7;
                            padding: 20px;
                        }}
                        .container {{
                            max-width: 560px;
                            margin: 0 auto;
                            background: #ffffff;
                            border-radius: 24px;
                            overflow: hidden;
                            box-shadow: 0 20px 35px -10px rgba(0,0,0,0.15);
                        }}
                        .header {{
                            background: linear-gradient(135deg, #005099 0%, #FF751F 100%);
                            padding: 32px 28px;
                            text-align: center;
                            color: white;
                        }}
                        .header h1 {{
                            font-size: 28px;
                            font-weight: 700;
                            margin: 0 0 8px 0;
                            letter-spacing: -0.5px;
                        }}
                        .header p {{
                            font-size: 15px;
                            opacity: 0.9;
                            margin: 0;
                        }}
                        .content {{
                            padding: 36px 32px 28px 32px;
                        }}
                        .greeting {{
                            font-size: 18px;
                            font-weight: 600;
                            color: #1e2a3e;
                            margin-bottom: 16px;
                        }}
                        .message {{
                            font-size: 15px;
                            line-height: 1.5;
                            color: #2c3e4e;
                            margin-bottom: 24px;
                        }}
                        .otp-box {{
                            background: #f8fafc;
                            border: 1px solid #e2e8f0;
                            border-radius: 20px;
                            padding: 20px;
                            text-align: center;
                            margin: 24px 0;
                        }}
                        .otp-label {{
                            font-size: 13px;
                            text-transform: uppercase;
                            letter-spacing: 1.5px;
                            font-weight: 600;
                            color: #64748b;
                            margin-bottom: 8px;
                        }}
                        .otp-code {{
                            font-size: 42px;
                            font-weight: 800;
                            font-family: 'Courier New', monospace;
                            letter-spacing: 8px;
                            color: #FF751F;
                            background: white;
                            display: inline-block;
                            padding: 12px 24px;
                            border-radius: 60px;
                            box-shadow: 0 2px 8px rgba(0,0,0,0.05);
                            margin-top: 8px;
                        }}
                        .note {{
                            font-size: 13px;
                            color: #475569;
                            border-left: 3px solid #FF751F;
                            padding-left: 14px;
                            margin: 20px 0 12px 0;
                            background: #fef9e8;
                            border-radius: 8px;
                            line-height: 1.4;
                        }}
                        .footer {{
                            background: #f1f5f9;
                            padding: 20px 32px;
                            text-align: center;
                            border-top: 1px solid #e2e8f0;
                            font-size: 12px;
                            color: #5b6e8c;
                        }}
                        .footer a {{
                            color: #FF751F;
                            text-decoration: none;
                        }}
                        @media (max-width: 500px) {{
                            .content {{ padding: 28px 20px; }}
                            .otp-code {{ font-size: 32px; letter-spacing: 4px; }}
                        }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>QLNS - TL</h1>
                            <p>Hệ thống quản lý nhân sự & tiền lương</p>
                        </div>
                        <div class='content'>
                            <div class='greeting'>Xin chào {tenNhanVien},</div>
                            <div class='message'>
                                Chúng tôi nhận được yêu cầu <strong>cấp mật khẩu tạm thời</strong> cho tài khoản của bạn.
                                Dưới đây là mật khẩu tạm để bạn đăng nhập hệ thống.
                            </div>
                            <div class='otp-box'>
                                <div class='otp-label'>MẬT KHẨU TẠM THỜI</div>
                                <div class='otp-code'>{matKhauTam}</div>
                            </div>
                            <div class='note'>
                                Mật khẩu có hiệu lực trong <strong>15 phút</strong>. Vui lòng đăng nhập và đổi mật khẩu ngay sau đó.
                            </div>
                            <div class='message' style='margin-top: 8px;'>
                                Nếu bạn không yêu cầu cấp lại mật khẩu, vui lòng bỏ qua email này. Tài khoản của bạn vẫn an toàn.
                            </div>
                        </div>
                        <div class='footer'>
                            © {DateTime.Now.Year} QLNS - TL.<br>
                            Đây là email tự động, vui lòng không phản hồi.
                        </div>
                    </div>
                </body>
                </html>";

            MailMessage message = new MailMessage();
            message.From = new MailAddress(fromEmail);
            message.To.Add(toEmail);
            message.Subject = "Khôi phục mật khẩu - Hệ thống quản lý nhân sự tiền lương";
            message.Body = htmlBody;
            message.IsBodyHtml = true;  // Quan trọng: báo là nội dung HTML

            SmtpClient smtp = new SmtpClient(smtpServer, smtpPort);
            smtp.Credentials = new NetworkCredential(fromEmail, appPassword);
            smtp.EnableSsl = true;

            smtp.Send(message);
        }
        private void frmQuenMatKhau_Load(object sender, EventArgs e)
        {
            txtMaNhanVien.Focus();
            this.AcceptButton = btnXacNhan;
            this.CancelButton = btnThoat;
            errMaNhanVien.Clear();
            errEmail.Clear();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            bool kiemTra = true;
            if (string.IsNullOrWhiteSpace(txtMaNhanVien.Text))
            {
                errMaNhanVien.SetError(txtMaNhanVien, "Mã nhân viên không được để trống");
                kiemTra = false;
            }
            else
            {
                errMaNhanVien.Clear();
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                errEmail.SetError(txtEmail, "Email không được để trống");
                kiemTra = false;
            }
            else
            {
                errEmail.Clear();
            }
            if (!kiemTra)
            {
                return;
            }

            NhanVien nhanVien = context.NhanVien.Where(x => x.MaNhanVien == txtMaNhanVien.Text.Trim()).FirstOrDefault();
            if(nhanVien == null)
            {
                errMaNhanVien.SetError(txtMaNhanVien, "Mã nhân viên không chính xác");
                kiemTra = false;
                return;
            }
            else
            {
                if(nhanVien.Email != txtEmail.Text.Trim())
                {
                    errEmail.SetError(txtEmail, "Eamil không chính xác");
                    return;
                }
                else
                {
                    try
                    {
                        string maKhauTam = TaoMatKhauTam(8);
                        TaiKhoan tk = context.TaiKhoan.Where(x => x.NhanVienID == nhanVien.ID).FirstOrDefault();

                        if (tk == null)
                        {
                            MessageBox.Show("Nhân viên chưa có tài khoản!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        string oldInfo = $"Nhân viên: {nhanVien.MaNhanVien} - {nhanVien.HoVaTen}, Email: {nhanVien.Email}";

                        tk.MatKhauTam = passwordHelper.HashPassword(maKhauTam);
                        tk.HanSuDung = DateTime.Now.AddMinutes(15);

                        context.TaiKhoan.Update(tk);
                        context.SaveChanges();

                        LogActionThongTin("Khôi phục mật khẩu", $"{oldInfo}, tạo mật khẩu tạm: {maKhauTam} (hết hạn 15 phút)");
                        GuiMail(txtEmail.Text.Trim(), maKhauTam);

                        MessageBox.Show("Đã gửi mật khẩu tạm qua email! Hãy check Email của bạn!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex) 
                    {
                        MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        LogActionCanhBao("Khôi phục mật khẩu", $"Lỗi khi gửi mật khẩu tạm cho NV {txtMaNhanVien.Text.Trim()}: {ex.Message}");
                    }
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Hide();

            frmDangNhap _frmDangNhap = new frmDangNhap();
            _frmDangNhap.OpenChildForm(new frmDangNhap());

            this.Close();
        }
    }
}
