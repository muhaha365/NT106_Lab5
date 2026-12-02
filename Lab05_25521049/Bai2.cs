using System;
using System.Windows.Forms;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Security;

namespace Lab05_25521049
{
    public partial class Bai2 : Form
    {
        public Bai2()
        {
            InitializeComponent();
            lv_mail.View = View.Details;
            lv_mail.FullRowSelect = true;
            lv_mail.GridLines = true;
            lv_mail.Columns.Add("Email", 300);
            lv_mail.Columns.Add("From", 240);
            lv_mail.Columns.Add("Th?i gian", 150);
            tb_password.UseSystemPasswordChar = true;
            btn_load.Click += btn_load_Click;
        }

        private async void btn_load_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_email.Text) || tb_password.Text == "")
            {
                MessageBox.Show("Vui l?ng nh?p email v? m?t kh?u.");
                return;
            }

            Enabled = false; // Kh?ng b?m t?i nhi?u l?n trong l?c ?ang k?t n?i.
            lv_mail.Items.Clear();
            lbl_total.Text = "Total: 0";
            lbl_recent.Text = "Recent: 0";
            try
            {
                using (var client = new ImapClient())
                {
                    // 1. K?t n?i v? ??ng nh?p MDaemon.
                    client.Timeout = 15000;
                    await client.ConnectAsync("127.0.0.1", 143, SecureSocketOptions.None);
                    await client.AuthenticateAsync(tb_email.Text.Trim(), tb_password.Text);

                    // 2. M? h?p th? ??n ? ch? ?? ch? ??c.
                    var inbox = client.Inbox;
                    await inbox.OpenAsync(FolderAccess.ReadOnly);
                    if (IsDisposed) return;
                    lbl_total.Text = "Total: " + inbox.Count;
                    lbl_recent.Text = "Recent: " + inbox.Recent;

                    // 3. M?i th? l? m?t d?ng g?m ti?u ??, ng??i g?i, th?i gian.
                    for (int i = 0; i < inbox.Count; i++)
                    {
                        using (var message = await inbox.GetMessageAsync(i))
                        {
                            if (IsDisposed) return;
                            var item = new ListViewItem(message.Subject ?? "(Kh?ng c? ti?u ??)");
                            item.SubItems.Add(message.From.ToString());
                            item.SubItems.Add(message.Date.ToLocalTime().ToString("dd/MM/yyyy HH:mm"));
                            lv_mail.Items.Add(item);
                        }
                    }
                    await client.DisconnectAsync(true);
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    lv_mail.Items.Clear();
                    lbl_total.Text = "Total: 0";
                    lbl_recent.Text = "Recent: 0";
                    MessageBox.Show("Kh?ng t?i ???c th?: " + ex.Message);
                }
            }
            finally
            {
                if (!IsDisposed) Enabled = true;
            }
        }
    }
}
