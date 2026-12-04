namespace Lab05_25521049
{
    partial class Bai3
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lbl_email = new System.Windows.Forms.Label();
            this.tb_email = new System.Windows.Forms.TextBox();
            this.lbl_password = new System.Windows.Forms.Label();
            this.tb_password = new System.Windows.Forms.TextBox();
            this.btn_login = new System.Windows.Forms.Button();
            this.btn_logout = new System.Windows.Forms.Button();
            this.tabs = new System.Windows.Forms.TabControl();
            this.tab_read = new System.Windows.Forms.TabPage();
            this.lbl_total = new System.Windows.Forms.Label();
            this.lv_mail = new System.Windows.Forms.ListView();
            this.col_subject = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_from = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_date = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lbl_preview = new System.Windows.Forms.Label();
            this.rtb_preview = new System.Windows.Forms.RichTextBox();
            this.tab_compose = new System.Windows.Forms.TabPage();
            this.lbl_to = new System.Windows.Forms.Label();
            this.tb_to = new System.Windows.Forms.TextBox();
            this.lbl_subject = new System.Windows.Forms.Label();
            this.tb_subject = new System.Windows.Forms.TextBox();
            this.lbl_body = new System.Windows.Forms.Label();
            this.rtb_compose = new System.Windows.Forms.RichTextBox();
            this.btn_send = new System.Windows.Forms.Button();
            this.tabs.SuspendLayout();
            this.tab_read.SuspendLayout();
            this.tab_compose.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_email
            // 
            this.lbl_email.Location = new System.Drawing.Point(20, 23);
            this.lbl_email.Name = "lbl_email";
            this.lbl_email.Size = new System.Drawing.Size(65, 23);
            this.lbl_email.TabIndex = 0;
            this.lbl_email.Text = "Email";
            // 
            // tb_email
            // 
            this.tb_email.Location = new System.Drawing.Point(95, 20);
            this.tb_email.Name = "tb_email";
            this.tb_email.Size = new System.Drawing.Size(420, 23);
            this.tb_email.TabIndex = 1;
            // 
            // lbl_password
            // 
            this.lbl_password.Location = new System.Drawing.Point(20, 63);
            this.lbl_password.Name = "lbl_password";
            this.lbl_password.Size = new System.Drawing.Size(70, 23);
            this.lbl_password.TabIndex = 2;
            this.lbl_password.Text = "Mật khẩu";
            // 
            // tb_password
            // 
            this.tb_password.Location = new System.Drawing.Point(95, 60);
            this.tb_password.Name = "tb_password";
            this.tb_password.Size = new System.Drawing.Size(420, 23);
            this.tb_password.TabIndex = 3;
            this.tb_password.UseSystemPasswordChar = true;
            // 
            // btn_login
            // 
            this.btn_login.Location = new System.Drawing.Point(540, 20);
            this.btn_login.Name = "btn_login";
            this.btn_login.Size = new System.Drawing.Size(125, 30);
            this.btn_login.TabIndex = 4;
            this.btn_login.Text = "Đăng nhập";
            this.btn_login.Click += new System.EventHandler(this.btn_login_Click);
            // 
            // btn_logout
            // 
            this.btn_logout.Location = new System.Drawing.Point(680, 20);
            this.btn_logout.Name = "btn_logout";
            this.btn_logout.Size = new System.Drawing.Size(125, 30);
            this.btn_logout.TabIndex = 5;
            this.btn_logout.Text = "Đăng xuất";
            this.btn_logout.Click += new System.EventHandler(this.btn_logout_Click);
            // 
            // tabs
            // 
            this.tabs.Controls.Add(this.tab_read);
            this.tabs.Controls.Add(this.tab_compose);
            this.tabs.Location = new System.Drawing.Point(20, 105);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(810, 495);
            this.tabs.TabIndex = 6;
            // 
            // tab_read
            // 
            this.tab_read.Controls.Add(this.lbl_total);
            this.tab_read.Controls.Add(this.lv_mail);
            this.tab_read.Controls.Add(this.lbl_preview);
            this.tab_read.Controls.Add(this.rtb_preview);
            this.tab_read.Location = new System.Drawing.Point(4, 24);
            this.tab_read.Name = "tab_read";
            this.tab_read.Size = new System.Drawing.Size(802, 467);
            this.tab_read.TabIndex = 7;
            this.tab_read.Text = "Hộp thư đến";
            // 
            // lbl_total
            // 
            this.lbl_total.Location = new System.Drawing.Point(12, 12);
            this.lbl_total.Name = "lbl_total";
            this.lbl_total.Size = new System.Drawing.Size(400, 23);
            this.lbl_total.TabIndex = 9;
            this.lbl_total.Text = "Tổng số thư: 0";
            // 
            // lv_mail
            // 
            this.lv_mail.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_subject,
            this.col_from,
            this.col_date});
            this.lv_mail.FullRowSelect = true;
            this.lv_mail.GridLines = true;
            this.lv_mail.HideSelection = false;
            this.lv_mail.Location = new System.Drawing.Point(12, 42);
            this.lv_mail.MultiSelect = false;
            this.lv_mail.Name = "lv_mail";
            this.lv_mail.Size = new System.Drawing.Size(770, 210);
            this.lv_mail.TabIndex = 10;
            this.lv_mail.UseCompatibleStateImageBehavior = false;
            this.lv_mail.View = System.Windows.Forms.View.Details;
            this.lv_mail.SelectedIndexChanged += new System.EventHandler(this.lv_mail_SelectedIndexChanged);
            // 
            // col_subject
            // 
            this.col_subject.Text = "Tiêu đề";
            this.col_subject.Width = 300;
            // 
            // col_from
            // 
            this.col_from.Text = "Người gửi";
            this.col_from.Width = 280;
            // 
            // col_date
            // 
            this.col_date.Text = "Thời gian";
            this.col_date.Width = 160;
            // 
            // lbl_preview
            // 
            this.lbl_preview.Location = new System.Drawing.Point(12, 264);
            this.lbl_preview.Name = "lbl_preview";
            this.lbl_preview.Size = new System.Drawing.Size(140, 23);
            this.lbl_preview.TabIndex = 11;
            this.lbl_preview.Text = "Nội dung thư";
            // 
            // rtb_preview
            // 
            this.rtb_preview.Location = new System.Drawing.Point(12, 294);
            this.rtb_preview.Name = "rtb_preview";
            this.rtb_preview.ReadOnly = true;
            this.rtb_preview.Size = new System.Drawing.Size(770, 155);
            this.rtb_preview.TabIndex = 12;
            this.rtb_preview.Text = "";
            // 
            // tab_compose
            // 
            this.tab_compose.Controls.Add(this.lbl_to);
            this.tab_compose.Controls.Add(this.tb_to);
            this.tab_compose.Controls.Add(this.lbl_subject);
            this.tab_compose.Controls.Add(this.tb_subject);
            this.tab_compose.Controls.Add(this.lbl_body);
            this.tab_compose.Controls.Add(this.rtb_compose);
            this.tab_compose.Controls.Add(this.btn_send);
            this.tab_compose.Location = new System.Drawing.Point(4, 24);
            this.tab_compose.Name = "tab_compose";
            this.tab_compose.Size = new System.Drawing.Size(802, 467);
            this.tab_compose.TabIndex = 8;
            this.tab_compose.Text = "Gửi thư";
            // 
            // lbl_to
            // 
            this.lbl_to.Location = new System.Drawing.Point(12, 20);
            this.lbl_to.Name = "lbl_to";
            this.lbl_to.Size = new System.Drawing.Size(80, 23);
            this.lbl_to.TabIndex = 13;
            this.lbl_to.Text = "Đến";
            // 
            // tb_to
            // 
            this.tb_to.Location = new System.Drawing.Point(100, 17);
            this.tb_to.Name = "tb_to";
            this.tb_to.Size = new System.Drawing.Size(680, 23);
            this.tb_to.TabIndex = 14;
            // 
            // lbl_subject
            // 
            this.lbl_subject.Location = new System.Drawing.Point(12, 62);
            this.lbl_subject.Name = "lbl_subject";
            this.lbl_subject.Size = new System.Drawing.Size(80, 23);
            this.lbl_subject.TabIndex = 15;
            this.lbl_subject.Text = "Tiêu đề";
            // 
            // tb_subject
            // 
            this.tb_subject.Location = new System.Drawing.Point(100, 59);
            this.tb_subject.Name = "tb_subject";
            this.tb_subject.Size = new System.Drawing.Size(680, 23);
            this.tb_subject.TabIndex = 16;
            // 
            // lbl_body
            // 
            this.lbl_body.Location = new System.Drawing.Point(12, 104);
            this.lbl_body.Name = "lbl_body";
            this.lbl_body.Size = new System.Drawing.Size(80, 23);
            this.lbl_body.TabIndex = 17;
            this.lbl_body.Text = "Nội dung";
            // 
            // rtb_compose
            // 
            this.rtb_compose.Location = new System.Drawing.Point(100, 101);
            this.rtb_compose.Name = "rtb_compose";
            this.rtb_compose.Size = new System.Drawing.Size(680, 290);
            this.rtb_compose.TabIndex = 18;
            this.rtb_compose.Text = "";
            // 
            // btn_send
            // 
            this.btn_send.Location = new System.Drawing.Point(100, 410);
            this.btn_send.Name = "btn_send";
            this.btn_send.Size = new System.Drawing.Size(125, 32);
            this.btn_send.TabIndex = 19;
            this.btn_send.Text = "Gửi thư";
            this.btn_send.Click += new System.EventHandler(this.btn_send_Click);
            // 
            // Bai3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 620);
            this.Controls.Add(this.lbl_email);
            this.Controls.Add(this.tb_email);
            this.Controls.Add(this.lbl_password);
            this.Controls.Add(this.tb_password);
            this.Controls.Add(this.btn_login);
            this.Controls.Add(this.btn_logout);
            this.Controls.Add(this.tabs);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Bai3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bài 3 - Email Client";
            this.tabs.ResumeLayout(false);
            this.tab_read.ResumeLayout(false);
            this.tab_compose.ResumeLayout(false);
            this.tab_compose.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lbl_email;
        private System.Windows.Forms.TextBox tb_email;
        private System.Windows.Forms.Label lbl_password;
        private System.Windows.Forms.TextBox tb_password;
        private System.Windows.Forms.Button btn_login;
        private System.Windows.Forms.Button btn_logout;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tab_read;
        private System.Windows.Forms.TabPage tab_compose;
        private System.Windows.Forms.Label lbl_total;
        private System.Windows.Forms.ListView lv_mail;
        private System.Windows.Forms.Label lbl_preview;
        private System.Windows.Forms.RichTextBox rtb_preview;
        private System.Windows.Forms.Label lbl_to;
        private System.Windows.Forms.TextBox tb_to;
        private System.Windows.Forms.Label lbl_subject;
        private System.Windows.Forms.TextBox tb_subject;
        private System.Windows.Forms.Label lbl_body;
        private System.Windows.Forms.RichTextBox rtb_compose;
        private System.Windows.Forms.Button btn_send;
        private System.Windows.Forms.ColumnHeader col_subject, col_from, col_date;
    }
}
