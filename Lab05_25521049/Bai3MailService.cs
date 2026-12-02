using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Smtp;
using MailKit.Search;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;

namespace Lab05_25521049
{
    // Chi luu du lieu can hien thi, khong giu ket noi hoac MimeMessage.
    internal sealed class Bai3Email
    {
        public string Subject { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public string ReplyTo { get; set; }
        public string MessageId { get; set; }
        public string Body { get; set; }
        public DateTimeOffset Date { get; set; }

        public string DisplayDate
        {
            get
            {
                return Date == DateTimeOffset.MinValue ? "(Không có ngày)"
                    : Date.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss");
            }
        }
    }

    internal sealed class Bai3MailService
    {
        private readonly string host;
        private readonly int imapPort;
        private readonly int smtpPort;

        public Bai3MailService(string host = "127.0.0.1", int imapPort = 143, int smtpPort = 25)
        {
            this.host = host;
            this.imapPort = imapPort;
            this.smtpPort = smtpPort;
        }

        // Bai nay nhan mot dia chi day du, khong nhan danh sach hay display name.
        public static bool IsValidEmail(string value)
        {
            MailboxAddress address;
            return !string.IsNullOrWhiteSpace(value)
                && value.IndexOfAny(new[] { '\r', '\n' }) < 0
                && MailboxAddress.TryParse(value, out address)
                && address.Address.IndexOf('@') > 0
                && string.Equals(address.Address, value.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        public async Task<List<Bai3Email>> ReadInboxAsync(
            string email, string password, CancellationToken cancellationToken)
        {
            var result = new List<Bai3Email>();
            using (var client = new ImapClient())
            {
                client.Timeout = 15000;
                // Khong TLS chi ap dung cho bai lab MDaemon tren cung may.
                await client.ConnectAsync(host, imapPort, SecureSocketOptions.None, cancellationToken)
                    .ConfigureAwait(false);
                await client.AuthenticateAsync(email, password, cancellationToken).ConfigureAwait(false);
                var inbox = client.Inbox;
                await inbox.OpenAsync(FolderAccess.ReadOnly, cancellationToken).ConfigureAwait(false);
                var uids = await inbox.SearchAsync(SearchQuery.All, cancellationToken).ConfigureAwait(false);

                // UID giup tranh nham thu khi so thu tu thay doi do client khac xoa thu.
                for (int i = uids.Count - 1; i >= 0; i--)
                {
                    using (var message = await inbox.GetMessageAsync(uids[i], cancellationToken)
                        .ConfigureAwait(false))
                    {
                        string body = message.TextBody;
                        if (body == null && message.HtmlBody != null)
                            body = new HtmlToText().Convert(message.HtmlBody);

                        string replyTo = null;
                        foreach (var address in message.ReplyTo.Mailboxes)
                        {
                            replyTo = address.Address;
                            break;
                        }
                        if (replyTo == null)
                        {
                            foreach (var address in message.From.Mailboxes)
                            {
                                replyTo = address.Address;
                                break;
                            }
                        }

                        result.Add(new Bai3Email
                        {
                            Subject = string.IsNullOrWhiteSpace(message.Subject)
                                ? "(Không có tiêu đề)" : message.Subject,
                            From = message.From.ToString(),
                            To = message.To.ToString(),
                            ReplyTo = replyTo,
                            MessageId = message.MessageId,
                            Date = message.Date,
                            Body = body ?? "(Thư không có nội dung văn bản)"
                        });
                    }
                }
                // using dong ket noi ke ca khi dang nhap/tai thu bi loi.
            }
            return result;
        }

        public async Task SendAsync(string email, string password, string recipient,
            string subject, string body, string replyMessageId, CancellationToken cancellationToken)
        {
            if (!IsValidEmail(email) || !IsValidEmail(recipient))
                throw new ArgumentException("Hãy nhập một địa chỉ email đầy đủ và hợp lệ.");
            if (string.IsNullOrWhiteSpace(subject) || subject.IndexOfAny(new[] { '\r', '\n' }) >= 0)
                throw new ArgumentException("Tiêu đề không được trống hoặc chứa ký tự xuống dòng.");
            if (string.IsNullOrWhiteSpace(body))
                throw new ArgumentException("Vui lòng nhập nội dung thư.");

            using (var message = new MimeMessage())
            using (var client = new SmtpClient())
            {
                message.From.Add(MailboxAddress.Parse(email));
                message.To.Add(MailboxAddress.Parse(recipient));
                message.Subject = subject;
                message.Date = DateTimeOffset.Now;
                message.MessageId = MimeKit.Utils.MimeUtils.GenerateMessageId();
                message.Body = new TextPart("plain") { Text = body };
                if (!string.IsNullOrEmpty(replyMessageId))
                {
                    message.InReplyTo = replyMessageId;
                    message.References.Add(replyMessageId);
                }

                client.Timeout = 15000;
                await client.ConnectAsync(host, smtpPort, SecureSocketOptions.None, cancellationToken)
                    .ConfigureAwait(false);
                await client.AuthenticateAsync(email, password, cancellationToken).ConfigureAwait(false);
                // MailKit 5 dung SendRequest thay cho truyen MimeMessage truc tiep.
                var result = await client.SendAsync(new SendRequest(message), cancellationToken)
                    .ConfigureAwait(false);
                if (result.AcceptedRecipients.Count == 0 || result.RejectedRecipients.Count > 0)
                    throw new InvalidOperationException("Máy chủ không chấp nhận người nhận.");
                // Da nhan phan hoi chap nhan DATA: Dispose dong ket noi. Khong de loi
                // QUIT sau do bi hieu nham la gui that bai va dan den gui trung thu.
            }
        }
    }
}
