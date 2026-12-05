namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text;
            if (username.Length == 0 || string.IsNullOrWhiteSpace(password))
            {
                lblStatus.Text = "Vui lòng nhập tài khoản và mật khẩu.";
                return;
            }

            btnLogin.Enabled = false;
            lblStatus.Text = "Đang đăng nhập…";
            bool loggedIn;
            try
            {
                loggedIn = await ApiClientService.LoginAsync(username, password);
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    lblStatus.Text = ApiClientService.GetErrorMessage(ex);
                }
                return;
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnLogin.Enabled = true;
                }
            }

            if (IsDisposed)
            {
                SessionManager.Clear();
                return;
            }

            if (!loggedIn)
            {
                lblStatus.Text = "Sai tài khoản hoặc mật khẩu.";
                txtPass.SelectAll();
                txtPass.Focus();
                return;
            }

            txtPass.Clear();
            lblStatus.Text = string.Empty;
            Hide();

            using var mainForm = new FormCategoryManagement();
            var result = mainForm.ShowDialog();
            SessionManager.Clear();

            if (result == DialogResult.Retry)
            {
                Show();
                txtUser.SelectAll();
                txtUser.Focus();
            }
            else
            {
                Close();
            }
        }
    }
}
