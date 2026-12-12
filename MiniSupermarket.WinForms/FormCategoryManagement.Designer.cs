namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblKeyword;
        private TextBox txtKeyword;
        private Button btnSearch;
        private Button btnLoad;
        private Button btnCustomers;
        private Button btnUsers;
        private Button btnLogout;
        private DataGridView dgvCategories;
        private GroupBox grpInput;
        private Label lblId;
        private TextBox txtId;
        private Label lblCategoryName;
        private TextBox txtCategoryName;
        private Label lblDescription;
        private TextBox txtDescription;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblKeyword = new Label();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            btnLoad = new Button();
            btnCustomers = new Button();
            btnUsers = new Button();
            btnLogout = new Button();
            dgvCategories = new DataGridView();
            grpInput = new GroupBox();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            txtDescription = new TextBox();
            lblDescription = new Label();
            txtCategoryName = new TextBox();
            lblCategoryName = new Label();
            txtId = new TextBox();
            lblId = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            grpInput.SuspendLayout();
            SuspendLayout();

            // lblKeyword
            lblKeyword.AutoSize = true;
            lblKeyword.Location = new Point(16, 20);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(57, 15);
            lblKeyword.TabIndex = 0;
            lblKeyword.Text = "Từ khóa:";

            // txtKeyword
            txtKeyword.Location = new Point(82, 17);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(220, 23);
            txtKeyword.TabIndex = 1;

            // btnSearch
            btnSearch.Location = new Point(310, 15);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(88, 28);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;

            // btnLoad
            btnLoad.Location = new Point(406, 15);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(88, 28);
            btnLoad.TabIndex = 3;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;

            // btnCustomers
            btnCustomers.Location = new Point(502, 15);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(104, 28);
            btnCustomers.TabIndex = 4;
            btnCustomers.Text = "Khách hàng";
            btnCustomers.UseVisualStyleBackColor = true;
            btnCustomers.Click += btnCustomers_Click;

            btnUsers.Location = new Point(614, 15);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(120, 28);
            btnUsers.TabIndex = 5;
            btnUsers.Text = "Người dùng";
            btnUsers.UseVisualStyleBackColor = true;
            btnUsers.Visible = false;
            btnUsers.Click += btnUsers_Click;

            btnLogout.Location = new Point(742, 15);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(108, 28);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;

            // dgvCategories
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Location = new Point(16, 56);
            dgvCategories.MultiSelect = false;
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(540, 412);
            dgvCategories.TabIndex = 7;
            dgvCategories.SelectionChanged += dgvCategories_SelectionChanged;

            // grpInput
            grpInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            grpInput.Controls.Add(btnDelete);
            grpInput.Controls.Add(btnUpdate);
            grpInput.Controls.Add(btnAdd);
            grpInput.Controls.Add(txtDescription);
            grpInput.Controls.Add(lblDescription);
            grpInput.Controls.Add(txtCategoryName);
            grpInput.Controls.Add(lblCategoryName);
            grpInput.Controls.Add(txtId);
            grpInput.Controls.Add(lblId);
            grpInput.Location = new Point(572, 56);
            grpInput.Name = "grpInput";
            grpInput.Size = new Size(300, 412);
            grpInput.TabIndex = 8;
            grpInput.TabStop = false;
            grpInput.Text = "Thông tin nhóm hàng";

            // lblId
            lblId.AutoSize = true;
            lblId.Location = new Point(16, 30);
            lblId.Name = "lblId";
            lblId.Size = new Size(88, 15);
            lblId.TabIndex = 0;
            lblId.Text = "Mã nhóm hàng:";

            // txtId
            txtId.Location = new Point(16, 50);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(266, 23);
            txtId.TabIndex = 1;

            // lblCategoryName
            lblCategoryName.AutoSize = true;
            lblCategoryName.Location = new Point(16, 88);
            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Size = new Size(92, 15);
            lblCategoryName.TabIndex = 2;
            lblCategoryName.Text = "Tên nhóm hàng:";

            // txtCategoryName
            txtCategoryName.Location = new Point(16, 108);
            txtCategoryName.MaxLength = 100;
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(266, 23);
            txtCategoryName.TabIndex = 3;

            // lblDescription
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(16, 146);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(42, 15);
            lblDescription.TabIndex = 4;
            lblDescription.Text = "Mô tả:";

            // txtDescription
            txtDescription.Location = new Point(16, 166);
            txtDescription.MaxLength = 255;
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(266, 95);
            txtDescription.TabIndex = 5;

            // btnAdd
            btnAdd.Location = new Point(16, 282);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(82, 32);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;

            // btnUpdate
            btnUpdate.Enabled = false;
            btnUpdate.Location = new Point(108, 282);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(82, 32);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "Sửa";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;

            // btnDelete
            btnDelete.Enabled = false;
            btnDelete.Location = new Point(194, 282);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 32);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;

            // FormCategoryManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(888, 484);
            Controls.Add(grpInput);
            Controls.Add(dgvCategories);
            Controls.Add(btnCustomers);
            Controls.Add(btnUsers);
            Controls.Add(btnLogout);
            Controls.Add(btnLoad);
            Controls.Add(btnSearch);
            Controls.Add(txtKeyword);
            Controls.Add(lblKeyword);
            MinimumSize = new Size(870, 420);
            Name = "FormCategoryManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Nhóm hàng - Siêu thị Mini";
            Load += FormCategoryManagement_Load;

            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
