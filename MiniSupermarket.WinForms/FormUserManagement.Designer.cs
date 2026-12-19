namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
    {
        private TextBox txtSearch;
        private Button btnSearch;
        private DataGridView dgvUsers;
        private GroupBox grpEditor;
        private TextBox txtUsername;
        private TextBox txtFullName;
        private ComboBox cboRole;
        private CheckBox chkActive;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblStatus;
        private Button btnNew;
        private Button btnSave;

        private void InitializeComponent()
        {
            var lblSearch = new Label();
            var lblUsername = new Label();
            var lblRole = new Label();
            var lblFullName = new Label();
            txtFullName = new TextBox();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dgvUsers = new DataGridView();
            grpEditor = new GroupBox();
            txtUsername = new TextBox();
            cboRole = new ComboBox();
            chkActive = new CheckBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblStatus = new Label();
            btnNew = new Button();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            grpEditor.SuspendLayout();
            SuspendLayout();

            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(16, 20);
            lblSearch.Text = "Tên tài khoản";

            txtSearch.Location = new Point(109, 17);
            txtSearch.Name = "txtSearch";
            txtSearch.AccessibleName = "Tìm tên tài khoản";
            txtSearch.Size = new Size(250, 23);
            txtSearch.TabIndex = 0;

            btnSearch.Location = new Point(367, 15);
            btnSearch.Size = new Size(96, 27);
            btnSearch.Text = "Tìm kiếm";
            btnSearch.TabIndex = 1;
            btnSearch.Click += btnSearch_Click;

            dgvUsers.Location = new Point(16, 56);
            dgvUsers.Size = new Size(500, 331);
            dgvUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.MultiSelect = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.TabIndex = 2;
            dgvUsers.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "Mã", FillWeight = 40 },
                new DataGridViewTextBoxColumn { DataPropertyName = "Username", HeaderText = "Tài khoản", FillWeight = 135 },
                new DataGridViewTextBoxColumn { DataPropertyName = "FullName", HeaderText = "Họ và tên", FillWeight = 145 },
                new DataGridViewTextBoxColumn { DataPropertyName = "RoleName", HeaderText = "Vai trò" },
                new DataGridViewCheckBoxColumn { DataPropertyName = "IsActive", HeaderText = "Hoạt động" });
            dgvUsers.SelectionChanged += dgvUsers_SelectionChanged;

            grpEditor.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpEditor.Location = new Point(530, 56);
            grpEditor.Size = new Size(282, 347);
            grpEditor.Text = "Thông tin tài khoản";
            grpEditor.TabIndex = 3;

            lblUsername.Location = new Point(16, 30);
            lblUsername.AutoSize = true;
            lblUsername.Text = "Tên tài khoản";
            txtUsername.Location = new Point(16, 50);
            txtUsername.Size = new Size(250, 23);
            txtUsername.Name = "txtUsername";
            txtUsername.AccessibleName = "Tên tài khoản";
            txtUsername.TabIndex = 0;

            lblFullName.Location = new Point(16, 82);
            lblFullName.AutoSize = true;
            lblFullName.Text = "Họ và tên";
            txtFullName.Location = new Point(16, 102);
            txtFullName.Size = new Size(250, 23);
            txtFullName.AccessibleName = "Họ và tên";
            txtFullName.MaxLength = 100;
            txtFullName.TabIndex = 1;

            lblRole.Location = new Point(16, 137);
            lblRole.AutoSize = true;
            lblRole.Text = "Vai trò";
            cboRole.Location = new Point(16, 157);
            cboRole.Size = new Size(250, 23);
            cboRole.AccessibleName = "Vai trò";
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.TabIndex = 2;

            chkActive.Location = new Point(16, 193);
            chkActive.AutoSize = true;
            chkActive.Text = "Đang hoạt động";
            chkActive.TabIndex = 3;

            lblPassword.Location = new Point(16, 226);
            lblPassword.AutoSize = true;
            txtPassword.Location = new Point(16, 246);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(250, 23);
            txtPassword.AccessibleName = "Mật khẩu";
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.TabIndex = 4;

            btnNew.Location = new Point(16, 291);
            btnNew.Size = new Size(95, 32);
            btnNew.Text = "Nhập mới";
            btnNew.TabIndex = 5;
            btnNew.Click += btnNew_Click;

            btnSave.Location = new Point(121, 291);
            btnSave.Size = new Size(145, 32);
            btnSave.TabIndex = 6;
            btnSave.Click += btnSave_Click;

            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.Location = new Point(16, 399);
            lblStatus.Size = new Size(796, 42);

            grpEditor.Controls.AddRange(new Control[]
            {
                lblUsername, txtUsername, lblFullName, txtFullName, lblRole, cboRole, chkActive, lblPassword, txtPassword, btnNew, btnSave
            });
            Controls.AddRange(new Control[] { lblSearch, txtSearch, btnSearch, dgvUsers, grpEditor, lblStatus });
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(828, 454);
            MinimumSize = Size.Empty;
            StartPosition = FormStartPosition.CenterParent;
            Name = "FormUserManagement";
            Text = "Quản lý người dùng";
            Load += FormUserManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            grpEditor.ResumeLayout(false);
            grpEditor.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
