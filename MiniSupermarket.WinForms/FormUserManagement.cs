using System.Net.Http.Json;
using Badminton.Contracts;

namespace MiniSupermarket.WinForms
{
    public partial class FormUserManagement : Form
    {
        private bool _busy;

        internal event EventHandler? SignOutRequested;

        public FormUserManagement()
        {
            InitializeComponent();
            BookingUi.StyleGrid(dgvUsers);
            BackColor = BookingUi.Surface;
            cboRole.DisplayMember = nameof(RoleOption.Name);
            cboRole.ValueMember = nameof(RoleOption.Code);
            cboRole.DataSource = new[] { BookingRoles.Admin, BookingRoles.Cashier, BookingRoles.Operations }
                .Select(code => new RoleOption(code, BookingUi.RoleName(code))).ToArray();
            FillEditor(null);
        }

        private async void FormUserManagement_Load(object? sender, EventArgs e)
        {
            await RunAsync(LoadUsersAsync);
        }

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            await RunAsync(LoadUsersAsync);
        }

        private void btnNew_Click(object? sender, EventArgs e)
        {
            ResetEditor();
            lblStatus.Text = string.Empty;
            txtUsername.Focus();
        }

        private void dgvUsers_SelectionChanged(object? sender, EventArgs e)
        {
            FillEditor(GetSelectedUser());
        }

        private async void btnSave_Click(object? sender, EventArgs e)
        {
            var selected = GetSelectedUser();
            string username = txtUsername.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string role = (string)cboRole.SelectedValue!;
            string? password = txtPassword.Text.Length == 0 ? null : txtPassword.Text;
            bool isActive = chkActive.Checked;

            if (selected is null && (username.Length == 0 || password is null))
            {
                lblStatus.Text = "Nhập tên tài khoản và mật khẩu để thêm mới.";
                return;
            }

            await RunAsync(async () =>
            {
                using var response = selected is null
                    ? await ApiClientService.PostAsJsonAsync("users", new { username, fullName, role, password })
                    : await ApiClientService.PutAsJsonAsync($"users/{selected.Id}", new { fullName, role, isActive, password });

                if (IsDisposed)
                {
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadFromJsonAsync<UserError>();
                    lblStatus.Text = error?.Message ?? error?.Errors?.Values.SelectMany(messages => messages).FirstOrDefault()
                        ?? $"Không lưu được tài khoản. HTTP {(int)response.StatusCode}.";
                    return;
                }

                if (selected is not null && IsCurrentUser(selected) && password is not null)
                {
                    SignOutRequested?.Invoke(this, EventArgs.Empty);
                    return;
                }

                await LoadUsersAsync();
                if (!IsDisposed)
                {
                    lblStatus.Text = selected is null ? "Đã thêm tài khoản." : "Đã lưu thay đổi.";
                }
            });
        }

        private async Task LoadUsersAsync()
        {
            string keyword = Uri.EscapeDataString(txtSearch.Text.Trim());
            var users = await ApiClientService.GetFromJsonAsync<List<UserRow>>($"users?keyword={keyword}");
            if (!IsDisposed)
            {
                dgvUsers.DataSource = users;
                ResetEditor();
            }
        }

        private UserRow? GetSelectedUser()
        {
            return dgvUsers.SelectedRows.Count == 1 ? dgvUsers.SelectedRows[0].DataBoundItem as UserRow : null;
        }

        private void ResetEditor()
        {
            dgvUsers.ClearSelection();
            dgvUsers.CurrentCell = null;
            FillEditor(null);
        }

        private void FillEditor(UserRow? user)
        {
            bool isCurrentUser = user is not null && IsCurrentUser(user);
            txtUsername.Text = user?.Username ?? string.Empty;
            txtFullName.Text = user?.FullName ?? string.Empty;
            txtUsername.ReadOnly = user is not null;
            cboRole.SelectedValue = user?.Role ?? BookingRoles.Cashier;
            cboRole.Enabled = !isCurrentUser;
            chkActive.Checked = user?.IsActive ?? true;
            chkActive.Enabled = user is not null && !isCurrentUser;
            txtPassword.Clear();
            lblPassword.Text = user is null ? "Mật khẩu (ít nhất 8 ký tự)" : "Mật khẩu mới (bỏ trống để giữ)";
            btnSave.Text = user is null ? "Thêm tài khoản" : "Lưu thay đổi";
        }

        private static bool IsCurrentUser(UserRow user)
        {
            return user.Username.Equals(SessionManager.CurrentUsername, StringComparison.OrdinalIgnoreCase);
        }

        private async Task RunAsync(Func<Task> operation)
        {
            if (_busy)
            {
                return;
            }

            _busy = true;
            lblStatus.Text = string.Empty;
            dgvUsers.Enabled = false;
            grpEditor.Enabled = false;
            btnSearch.Enabled = false;
            try
            {
                await operation();
            }
            catch (Exception error)
            {
                if (!IsDisposed)
                {
                    lblStatus.Text = ApiClientService.GetErrorMessage(error);
                }
            }
            finally
            {
                _busy = false;
                if (!IsDisposed)
                {
                    dgvUsers.Enabled = true;
                    grpEditor.Enabled = true;
                    btnSearch.Enabled = true;
                }
            }
        }

        private sealed record RoleOption(string Code, string Name);
        private sealed record UserRow(int Id, string Username, string Role, bool IsActive, string FullName)
        {
            public string RoleName => BookingUi.RoleName(Role);
        }
        private sealed record UserError(string? Message, Dictionary<string, string[]>? Errors);
    }
}
