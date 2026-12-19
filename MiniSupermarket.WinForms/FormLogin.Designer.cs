namespace MiniSupermarket.WinForms
{
    partial class FormLogin
    {
        private Label lblUser;
        private Label lblPass;
        private Label lblStatus;
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;

        private void InitializeComponent()
        {
            lblUser = new Label();
            lblPass = new Label();
            lblStatus = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            btnLogin = new Button();
            SuspendLayout();

            lblUser.AutoSize = true;
            lblUser.Location = new Point(24, 29);
            lblUser.Text = "Tài khoản";

            txtUser.Location = new Point(112, 26);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(256, 23);
            txtUser.TabIndex = 0;
            txtUser.AccessibleName = "Tài khoản";

            lblPass.AutoSize = true;
            lblPass.Location = new Point(24, 71);
            lblPass.Text = "Mật khẩu";

            txtPass.Location = new Point(112, 68);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(256, 23);
            txtPass.TabIndex = 1;
            txtPass.AccessibleName = "Mật khẩu";
            txtPass.UseSystemPasswordChar = true;

            btnLogin.Location = new Point(112, 111);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(256, 34);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Đăng nhập hệ thống";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;

            lblStatus.Location = new Point(24, 157);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(344, 50);

            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(392, 220);
            Controls.Add(lblUser);
            Controls.Add(txtUser);
            Controls.Add(lblPass);
            Controls.Add(txtPass);
            Controls.Add(btnLogin);
            Controls.Add(lblStatus);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Quản lý sân cầu lông";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
