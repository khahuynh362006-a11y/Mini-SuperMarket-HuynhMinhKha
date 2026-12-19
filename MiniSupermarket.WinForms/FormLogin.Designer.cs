namespace MiniSupermarket.WinForms;

partial class FormLogin
{
    private TextBox txtUser = null!;
    private TextBox txtPass = null!;
    private Button btnLogin = null!;
    private Label lblStatus = null!;

    private void InitializeComponent()
    {
        SuspendLayout();
        Text = "Đăng nhập · Đặt sân cầu lông";
        ClientSize = new Size(458, 475);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        AutoScaleMode = AutoScaleMode.Dpi;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 8, Padding = new Padding(31, 24, 31, 20)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (int height in new[] { 76, 35, 58, 58, 38, 47, 46 })
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var brand = BookingUi.Heading("ĐẶT SÂN CẦU LÔNG", 18, Color.White);
        brand.Dock = DockStyle.Fill;
        brand.BackColor = BookingUi.Navy;
        brand.TextAlign = ContentAlignment.MiddleCenter;
        brand.Margin = new Padding(0, 0, 0, 13);
        layout.Controls.Add(brand, 0, 0);

        var heading = BookingUi.Heading("Đăng nhập nhân viên", 13);
        heading.Dock = DockStyle.Fill;
        layout.Controls.Add(heading, 0, 1);

        txtUser = new TextBox { Name = "txtUser", PlaceholderText = "Nhập tên tài khoản", MaxLength = 32 };
        txtPass = new TextBox
        {
            Name = "txtPass", PlaceholderText = "Nhập mật khẩu", MaxLength = 128, UseSystemPasswordChar = true
        };
        AddField(layout, 2, "Tài khoản", txtUser);
        AddField(layout, 3, "Mật khẩu", txtPass);
        var showPassword = new CheckBox { Text = "Hiển thị mật khẩu", Dock = DockStyle.Fill };
        showPassword.CheckedChanged += (_, _) => txtPass.UseSystemPasswordChar = !showPassword.Checked;
        layout.Controls.Add(showPassword, 0, 4);

        btnLogin = BookingUi.Button("Đăng nhập", primary: true);
        btnLogin.Dock = DockStyle.Fill;
        btnLogin.Click += btnLogin_Click;
        layout.Controls.Add(btnLogin, 0, 5);
        lblStatus = BookingUi.Heading("", 9, BookingUi.Red);
        lblStatus.Dock = DockStyle.Fill;
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        layout.Controls.Add(lblStatus, 0, 6);
        var sample = BookingUi.Heading("Tài khoản mẫu   admin01  ·  cashier01  ·  court01\nMật khẩu mẫu   123456", 9, BookingUi.Green);
        sample.BackColor = BookingUi.PaleGreen;
        sample.Padding = new Padding(10, 1, 5, 1);
        sample.TextAlign = ContentAlignment.MiddleLeft;
        sample.Dock = DockStyle.Fill;
        layout.Controls.Add(sample, 0, 7);

        Controls.Add(layout);
        AcceptButton = btnLogin;
        ActiveControl = txtUser;
        ResumeLayout(false);
    }

    private static void AddField(TableLayoutPanel layout, int row, string text, TextBox input)
    {
        var panel = new Panel { Dock = DockStyle.Fill };
        var label = BookingUi.Heading(text, 9, BookingUi.Muted);
        label.Height = 22;
        label.Dock = DockStyle.Top;
        input.AccessibleName = text;
        input.Dock = DockStyle.Top;
        panel.Controls.Add(input);
        panel.Controls.Add(label);
        layout.Controls.Add(panel, 0, row);
    }
}
