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

            MailMessage message = new MailMessage();
            message.From = new MailAddress(fromEmail);
            message.To.Add(toEmail);
            message.Subject = "Khôi phục mật khẩu - Hệ thống quản lý nhân sự tiền lương";
            message.Body = $"Mật khẩu tạm của bạn là: {matKhauTam}\nHết hạn sau 15 phút.";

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
