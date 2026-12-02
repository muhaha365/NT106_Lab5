using System;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Security;
using MimeKit.Text;

namespace Lab05_25521049
{
    public partial class Bai3 : Form
    {
        public Bai3()
        {
            InitializeComponent();
            SetLoggedIn(false);
        }

        private void SetLoggedIn(bool loggedIn)
        {
            tb_email.Enabled = !loggedIn;
            tb_password.Enabled = !loggedIn;
            btn_logout.Enabled = loggedIn;
            btn_login.Text = loggedIn ? "Tải lại" : "Đăng nhập";
            tabs.Enabled = loggedIn;
        }

        // Nhận thư giống Bài 2; nút này cũng dùng để tải lại hộp thư.
        private async void btn_login_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_email.Text) || tb_password.Text == "")
            {
                MessageBox.Show("Vui lòng nhập email và mật khẩu.");
                return;
            }

            Enabled = false;
            lv_mail.Items.Clear();
            rtb_preview.Clear();
            lbl_total.Text = "Tổng số thư: 0";
            try
            {
                using (var client = new ImapClient())
                {
                    client.Timeout = 15000;
                    await client.ConnectAsync("127.0.0.1", 143, SecureSocketOptions.None);
                    await client.AuthenticateAsync(tb_email.Text.Trim(), tb_password.Text);
                    var inbox = client.Inbox;
                    await inbox.OpenAsync(FolderAccess.ReadOnly);

                    for (int i = 0; i < inbox.Count; i++)
                    {
                        using (var message = await inbox.GetMessageAsync(i))
                        {
                            if (IsDisposed) return;
                            var item = new ListViewItem(message.Subject ?? "(Không có tiêu đề)");
                            item.SubItems.Add(message.From.ToString());
                            item.SubItems.Add(message.Date.ToLocalTime().ToString("dd/MM/yyyy HH:mm"));

                            // Tag giữ nội dung để hiển thị khi chọn dòng.
                            string body = message.TextBody;
                            if (body == null && message.HtmlBody != null)
                                body = new HtmlToText().Convert(message.HtmlBody);
                            item.Tag = body ?? "(Thư không có nội dung văn bản)";
                            lv_mail.Items.Add(item);
                        }
                    }
                    await client.DisconnectAsync(true);
                }
                if (IsDisposed) return;
                lbl_total.Text = "Tổng số thư: " + lv_mail.Items.Count;
                SetLoggedIn(true);
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    lv_mail.Items.Clear();
                    rtb_preview.Clear();
                    MessageBox.Show("Không tải được thư: " + ex.Message);
                }
            }
            finally
            {
                if (!IsDisposed) Enabled = true;
            }
        }

        private void lv_mail_SelectedIndexChanged(object sender, EventArgs e)
        {
            rtb_preview.Clear();
            if (lv_mail.SelectedItems.Count > 0)
                rtb_preview.Text = (string)lv_mail.SelectedItems[0].Tag;
        }

        // Gửi thư bằng System.Net.Mail giống Bài 1.
        private async void btn_send_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_to.Text) ||
                string.IsNullOrWhiteSpace(tb_subject.Text) ||
                string.IsNullOrWhiteSpace(rtb_compose.Text))
            {
                MessageBox.Show("Vui lòng nhập người nhận, tiêu đề và nội dung.");
                return;
            }

            Enabled = false;
            try
            {
                using (var message = new MailMessage())
                using (var client = new SmtpClient("127.0.0.1", 25))
                {
                    message.From = new MailAddress(tb_email.Text.Trim());
                    message.To.Add(new MailAddress(tb_to.Text.Trim()));
                    message.Subject = tb_subject.Text.Trim();
                    message.Body = rtb_compose.Text;
                    message.IsBodyHtml = false;
                    message.SubjectEncoding = Encoding.UTF8;
                    message.BodyEncoding = Encoding.UTF8;

                    client.EnableSsl = false;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(tb_email.Text.Trim(), tb_password.Text);
                    await client.SendMailAsync(message);
                }
                if (IsDisposed) return;
                MessageBox.Show("Gửi thư thành công.");
            }
            catch (Exception ex)
            {
                if (!IsDisposed) MessageBox.Show("Không gửi được thư: " + ex.Message);
            }
            finally
            {
                if (!IsDisposed) Enabled = true;
            }
        }

        private void btn_logout_Click(object sender, EventArgs e)
        {
            tb_password.Clear();
            lv_mail.Items.Clear();
            rtb_preview.Clear();
            tb_to.Clear();
            tb_subject.Clear();
            rtb_compose.Clear();
            lbl_total.Text = "Tổng số thư: 0";
            tabs.SelectedTab = tab_read;
            SetLoggedIn(false);
        }
    }
}
