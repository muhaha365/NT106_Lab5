using System;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

namespace Lab05_25521049
{
    public partial class Bai1 : Form
    {
        public Bai1()
        {
            InitializeComponent();
        }

        private async void btn_send_Click(object sender, EventArgs e)
        {
            string fromEmail = tb_from.Text.Trim();
            string toEmail = tb_to.Text.Trim();
            string password = tb_password.Text;
            string subject = tb_subject.Text.Trim();
            string body = rtb_body.Text;
            if (string.IsNullOrWhiteSpace(fromEmail) ||
                string.IsNullOrWhiteSpace(toEmail) ||
                string.IsNullOrEmpty(password) ||
                string.IsNullOrWhiteSpace(subject) ||
                string.IsNullOrWhiteSpace(body))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }

            MailAddress fromAddress;
            MailAddress toAddress;

            try
            {
                fromAddress = new MailAddress(fromEmail);
                toAddress = new MailAddress(toEmail);
            }
            catch (FormatException)
            {
                MessageBox.Show("Địa chỉ email người gửi hoặc người nhận không hợp lệ.");
                return;
            }

            btn_send.Enabled = false;

            try
            {
                using (MailMessage message = new MailMessage())
                using (SmtpClient smtpClient = new SmtpClient("127.0.0.1", 25))
                {
                    // Nội dung email.
                    message.From = fromAddress;
                    message.To.Add(toAddress);
                    message.Subject = subject;
                    message.Body = body;

                    // Gửi văn bản thường; UTF-8 hỗ trợ tiếng Việt.
                    message.IsBodyHtml = false;
                    message.SubjectEncoding = Encoding.UTF8;
                    message.BodyEncoding = Encoding.UTF8;

                    // Cấu hình MDaemon cho bài lab trên cùng máy.
                    smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                    smtpClient.EnableSsl = false;
                    smtpClient.UseDefaultCredentials = false;
                    smtpClient.Credentials = new NetworkCredential(
                        fromAddress.Address,
                        password
                    );

                    // Chờ gửi hoàn tất mà không làm đứng giao diện.
                    await smtpClient.SendMailAsync(message);
                }

                MessageBox.Show(
                    "MDaemon đã chấp nhận thư. Hãy kiểm tra hộp thư người nhận.",
                    "Gửi thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (SmtpException ex)
            {
                MessageBox.Show(
                    "Không gửi được email.\n" +
                    "Mã trạng thái: " + ex.StatusCode + "\n" +
                    "Chi tiết: " + ex.Message,
                    "Lỗi SMTP",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message);
            }
            finally
            {
                btn_send.Enabled = true;
            }
        }
    }
}
