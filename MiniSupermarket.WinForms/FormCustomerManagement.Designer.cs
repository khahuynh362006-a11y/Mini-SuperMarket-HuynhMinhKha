namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
    {
        private System.ComponentModel.IContainer? components = null;

        private Label lblKeyword;
        private TextBox txtKeyword;
        private Button btnSearch;
        private Button btnLoad;
        private DataGridView dgvCustomers;
        private GroupBox grpInput;
        private Label lblCustomerId;
        private TextBox txtCustomerId;
        private Label lblCustomerName;
        private TextBox txtCustomerName;
        private Label lblPhoneNumber;
        private TextBox txtPhoneNumber;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblRewardPoints;
        private TextBox txtRewardPoints;
        private Label lblMembershipRank;
        private ComboBox cboMembershipRank;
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
            dgvCustomers = new DataGridView();
            grpInput = new GroupBox();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            cboMembershipRank = new ComboBox();
            lblMembershipRank = new Label();
            txtRewardPoints = new TextBox();
            lblRewardPoints = new Label();
            txtAddress = new TextBox();
            lblAddress = new Label();
            txtPhoneNumber = new TextBox();
            lblPhoneNumber = new Label();
            txtCustomerName = new TextBox();
            lblCustomerName = new Label();
            txtCustomerId = new TextBox();
            lblCustomerId = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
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
            txtKeyword.PlaceholderText = "Nhập tên hoặc số điện thoại...";
            txtKeyword.Size = new Size(310, 23);
            txtKeyword.TabIndex = 1;

            // btnSearch
            btnSearch.Location = new Point(402, 15);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(92, 28);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;

            // btnLoad
            btnLoad.Location = new Point(502, 15);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(92, 28);
            btnLoad.TabIndex = 3;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;

            // dgvCustomers
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dgvCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(16, 56);
            dgvCustomers.MultiSelect = false;
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(600, 456);
            dgvCustomers.TabIndex = 4;
            dgvCustomers.SelectionChanged += dgvCustomers_SelectionChanged;

            // grpInput
            grpInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            grpInput.Controls.Add(btnDelete);
            grpInput.Controls.Add(btnUpdate);
            grpInput.Controls.Add(btnAdd);
            grpInput.Controls.Add(cboMembershipRank);
            grpInput.Controls.Add(lblMembershipRank);
            grpInput.Controls.Add(txtRewardPoints);
            grpInput.Controls.Add(lblRewardPoints);
            grpInput.Controls.Add(txtAddress);
            grpInput.Controls.Add(lblAddress);
            grpInput.Controls.Add(txtPhoneNumber);
            grpInput.Controls.Add(lblPhoneNumber);
            grpInput.Controls.Add(txtCustomerName);
            grpInput.Controls.Add(lblCustomerName);
            grpInput.Controls.Add(txtCustomerId);
            grpInput.Controls.Add(lblCustomerId);
            grpInput.Location = new Point(632, 56);
            grpInput.Name = "grpInput";
            grpInput.Size = new Size(310, 456);
            grpInput.TabIndex = 5;
            grpInput.TabStop = false;
            grpInput.Text = "Thông tin khách hàng";

            // lblCustomerId
            lblCustomerId.AutoSize = true;
            lblCustomerId.Location = new Point(16, 28);
            lblCustomerId.Name = "lblCustomerId";
            lblCustomerId.Size = new Size(92, 15);
            lblCustomerId.TabIndex = 0;
            lblCustomerId.Text = "Mã khách hàng:";

            // txtCustomerId
            txtCustomerId.Location = new Point(16, 48);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.ReadOnly = true;
            txtCustomerId.Size = new Size(276, 23);
            txtCustomerId.TabIndex = 1;

            // lblCustomerName
            lblCustomerName.AutoSize = true;
            lblCustomerName.Location = new Point(16, 82);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(51, 15);
            lblCustomerName.TabIndex = 2;
            lblCustomerName.Text = "Họ tên:";

            // txtCustomerName
            txtCustomerName.Location = new Point(16, 102);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(276, 23);
            txtCustomerName.TabIndex = 3;

            // lblPhoneNumber
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Location = new Point(16, 136);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(82, 15);
            lblPhoneNumber.TabIndex = 4;
            lblPhoneNumber.Text = "Số điện thoại:";

            // txtPhoneNumber
            txtPhoneNumber.Location = new Point(16, 156);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(276, 23);
            txtPhoneNumber.TabIndex = 5;

            // lblAddress
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(16, 190);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(47, 15);
            lblAddress.TabIndex = 6;
            lblAddress.Text = "Địa chỉ:";

            // txtAddress
            txtAddress.Location = new Point(16, 210);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(276, 23);
            txtAddress.TabIndex = 7;

            // lblRewardPoints
            lblRewardPoints.AutoSize = true;
            lblRewardPoints.Location = new Point(16, 244);
            lblRewardPoints.Name = "lblRewardPoints";
            lblRewardPoints.Size = new Size(80, 15);
            lblRewardPoints.TabIndex = 8;
            lblRewardPoints.Text = "Điểm tích lũy:";

            // txtRewardPoints
            txtRewardPoints.Location = new Point(16, 264);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Size = new Size(276, 23);
            txtRewardPoints.TabIndex = 9;
            txtRewardPoints.Text = "0";

            // lblMembershipRank
            lblMembershipRank.AutoSize = true;
            lblMembershipRank.Location = new Point(16, 298);
            lblMembershipRank.Name = "lblMembershipRank";
            lblMembershipRank.Size = new Size(62, 15);
            lblMembershipRank.TabIndex = 10;
            lblMembershipRank.Text = "Hạng thẻ:";

            // cboMembershipRank
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.FormattingEnabled = true;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cboMembershipRank.Location = new Point(16, 318);
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Size = new Size(276, 23);
            cboMembershipRank.TabIndex = 11;

            // btnAdd
            btnAdd.Location = new Point(16, 366);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(85, 34);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;

            // btnUpdate
            btnUpdate.Enabled = false;
            btnUpdate.Location = new Point(111, 366);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(85, 34);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "Sửa";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;

            // btnDelete
            btnDelete.Enabled = false;
            btnDelete.Location = new Point(206, 366);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(85, 34);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;

            // FormCustomerManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(958, 528);
            Controls.Add(grpInput);
            Controls.Add(dgvCustomers);
            Controls.Add(btnLoad);
            Controls.Add(btnSearch);
            Controls.Add(txtKeyword);
            Controls.Add(lblKeyword);
            MinimumSize = new Size(820, 480);
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý Khách hàng - Siêu thị Mini";
            Load += FormCustomerManagement_Load;

            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
