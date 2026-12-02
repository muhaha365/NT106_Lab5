using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab05_25521049
{
    public partial class Bai3 : Form
    {
        private readonly Bai3MailService mailService = new Bai3MailService();
        private string sessionEmail;
        private string sessionPassword;
        private string replyMessageId;
        private bool busy;
        private bool closing;
        private CancellationTokenSource operationCancellation;

        public Bai3()
        {
            InitializeComponent();
            tabs.SelectedIndexChanged += (sender, e) => UpdateControls();
            UpdateControls();
        }

        private void UpdateControls()
        {
            bool loggedIn = sessionEmail != null;
            tb_email.Enabled = !loggedIn && !busy;
            tb_password.Enabled = !loggedIn && !busy;
            btn_login.Enabled = !loggedIn && !busy;
            btn_logout.Enabled = loggedIn && !busy;
            btn_refresh.Enabled = loggedIn && !busy;
            btn_reply.Enabled = loggedIn && !busy && lv_mail.SelectedItems.Count == 1;
            composeLayout.Enabled = loggedIn && !busy;
            tb_to.Enabled = loggedIn && !busy;
            tb_subject.Enabled = loggedIn && !busy;
            rtb_compose.Enabled = loggedIn && !busy;
            btn_send.Enabled = loggedIn && !busy;
            btn_new.Enabled = loggedIn && !busy;
            lv_mail.Enabled = loggedIn && !busy;
            AcceptButton = loggedIn ? null : btn_login;
            UseWaitCursor = busy;
        }

        // Mot thao tac mang tai mot thoi diem; huy khi dong form/qua thoi gian.
        private async Task RunOperationAsync(string status, Func<CancellationToken, Task> action,
            bool sending = false)
        {
            if (busy || closing) return;
            busy = true;
            operationCancellation = new CancellationTokenSource(TimeSpan.FromSeconds(60));
            lbl_status.Text = status;
            UpdateControls();
            try
            {
                await action(operationCancellation.Token);
            }
            catch (OperationCanceledException)
            {
                if (!closing)
                    ShowError(sending
                        ? "Gửi thư quá thời gian chờ. Hãy kiểm tra hộp thư người nhận trước khi gửi lại. Bản nháp được giữ nguyên."
                        : "Thao tác quá thời gian chờ. Hãy kiểm tra MDaemon rồi thử lại.");
            }
            catch (MailKit.Security.AuthenticationException)
            {
                if (!closing)
                    ShowError("Đăng nhập không thành công. Kiểm tra email đầy đủ, mật khẩu và trạng thái tài khoản MDaemon.");
            }
            catch (Exception ex)
            {
                if (!closing)
                    ShowError((sending ? "Không xác nhận được việc gửi thư. Bản nháp được giữ nguyên. "
                        + "Nếu kết nối bị ngắt, hãy kiểm tra người nhận trước khi gửi lại.\n" : "Không tải được hộp thư.\n")
                        + ex.Message);
            }
            finally
            {
                operationCancellation.Dispose();
                operationCancellation = null;
                busy = false;
                if (!closing && !IsDisposed) UpdateControls();
            }
        }

        private void ShowError(string message)
        {
            lbl_status.Text = message.Replace('\n', ' ');
            MessageBox.Show(this, message, "Bài 3 - Email Client",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private async void btn_login_Click(object sender, EventArgs e)
        {
            string email = tb_email.Text.Trim();
            string password = tb_password.Text;
            if (!Bai3MailService.IsValidEmail(email) || string.IsNullOrEmpty(password))
            {
                ShowError("Nhập email đầy đủ (ví dụ longnguyen@25521049.nt106) và mật khẩu.");
                return;
            }
            await RunOperationAsync("Đang đăng nhập và tải hộp thư...", async token =>
            {
                var messages = await mailService.ReadInboxAsync(email, password, token);
                if (closing) return;
                sessionEmail = email;
                sessionPassword = password;
                tb_password.Clear();
                lbl_account.Text = "Đang đăng nhập: " + email;
                DisplayInbox(messages);
            });
        }

        private async void btn_refresh_Click(object sender, EventArgs e)
        {
            if (sessionEmail == null) return;
            await RunOperationAsync("Đang cập nhật hộp thư...", async token =>
            {
                var messages = await mailService.ReadInboxAsync(sessionEmail, sessionPassword, token);
                if (!closing) DisplayInbox(messages);
            });
        }

        private void DisplayInbox(List<Bai3Email> messages)
        {
            lv_mail.BeginUpdate();
            try
            {
                lv_mail.Items.Clear();
                rtb_preview.Clear();
                foreach (var message in messages)
                {
                    var item = new ListViewItem(message.Subject) { Tag = message };
                    item.SubItems.Add(message.From);
                    item.SubItems.Add(message.DisplayDate);
                    lv_mail.Items.Add(item);
                }
            }
            finally { lv_mail.EndUpdate(); }
            lbl_total.Text = "Hộp thư đến · " + messages.Count + " thư";
            lbl_status.Text = messages.Count == 0 ? "Hộp thư đến đang trống."
                : "Đã tải " + messages.Count + " thư. Chọn một thư để đọc.";
        }

        private void lv_mail_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lv_mail.SelectedItems.Count == 0)
                rtb_preview.Clear();
            else
            {
                var message = (Bai3Email)lv_mail.SelectedItems[0].Tag;
                rtb_preview.Text = "Tiêu đề: " + message.Subject
                    + "\nTừ: " + message.From + "\nĐến: " + message.To
                    + "\nThời gian: " + message.DisplayDate + "\n\n" + message.Body;
            }
            UpdateControls();
        }

        private async void btn_send_Click(object sender, EventArgs e)
        {
            if (sessionEmail == null || busy) return;
            string recipient = tb_to.Text.Trim();
            string subject = tb_subject.Text.Trim();
            string body = rtb_compose.Text;
            if (!Bai3MailService.IsValidEmail(recipient))
            {
                ShowError("Nhập một địa chỉ email người nhận hợp lệ.");
                tb_to.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(body))
            {
                ShowError("Vui lòng nhập tiêu đề và nội dung thư.");
                return;
            }
            await RunOperationAsync("Đang gửi thư...", async token =>
            {
                await mailService.SendAsync(sessionEmail, sessionPassword, recipient,
                    subject, body, replyMessageId, token);
                if (closing) return;
                ClearDraft();
                lbl_status.Text = "MDaemon đã chấp nhận thư gửi đến " + recipient + ".";
                MessageBox.Show(this, "MDaemon đã chấp nhận thư. Hãy kiểm tra hộp thư người nhận.",
                    "Gửi thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }, true);
        }

        private bool CanDiscardDraft()
        {
            return (string.IsNullOrWhiteSpace(tb_to.Text)
                && string.IsNullOrWhiteSpace(tb_subject.Text)
                && string.IsNullOrWhiteSpace(rtb_compose.Text))
                || MessageBox.Show(this, "Bỏ nội dung thư đang soạn?", "Bản nháp chưa gửi",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private void ClearDraft()
        {
            tb_to.Clear();
            tb_subject.Clear();
            rtb_compose.Clear();
            replyMessageId = null;
        }

        private void btn_new_Click(object sender, EventArgs e)
        {
            if (!CanDiscardDraft()) return;
            ClearDraft();
            tb_to.Focus();
        }

        private void btn_reply_Click(object sender, EventArgs e)
        {
            if (lv_mail.SelectedItems.Count == 0) return;
            var message = (Bai3Email)lv_mail.SelectedItems[0].Tag;
            if (!Bai3MailService.IsValidEmail(message.ReplyTo))
            {
                ShowError("Thư này không có địa chỉ trả lời hợp lệ.");
                return;
            }
            if (!CanDiscardDraft()) return;
            ClearDraft();
            tb_to.Text = message.ReplyTo;
            tb_subject.Text = message.Subject.StartsWith("Re:", StringComparison.OrdinalIgnoreCase)
                ? message.Subject : "Re: " + message.Subject;
            replyMessageId = message.MessageId;
            tabs.SelectedTab = tab_compose;
            rtb_compose.Focus();
        }

        private void btn_logout_Click(object sender, EventArgs e)
        {
            if (busy || !CanDiscardDraft()) return;
            sessionEmail = null;
            sessionPassword = null;
            tb_password.Clear();
            lv_mail.Items.Clear();
            rtb_preview.Clear();
            ClearDraft();
            lbl_account.Text = "Chưa đăng nhập";
            lbl_total.Text = "Hộp thư đến · 0 thư";
            lbl_status.Text = "Đã đăng xuất. Bạn có thể đăng nhập bằng tài khoản khác.";
            tabs.SelectedTab = tab_read;
            UpdateControls();
            tb_password.Focus();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!busy && !CanDiscardDraft()) e.Cancel = true;
            base.OnFormClosing(e);
            if (e.Cancel) return;
            closing = true;
            if (operationCancellation != null) operationCancellation.Cancel();
            sessionEmail = null;
            sessionPassword = null;
        }
    }
}
