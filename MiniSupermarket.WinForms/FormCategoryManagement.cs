namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        private bool CanDelete => SessionManager.CurrentRole == "Admin";

        public FormCategoryManagement()
        {
            InitializeComponent();
        }

        // Sự kiện Form vừa mở: tự động tải danh sách nhóm hàng
        private async void FormCategoryManagement_Load(object sender, EventArgs e)
        {
            Text = $"Quản lý Nhóm hàng - Quyền hiện tại: {SessionManager.CurrentRole}";
            btnUsers.Visible = SessionManager.CurrentRole == "Admin";
            if (!CanDelete)
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Chỉ Admin)";
            }
            await LoadDataAsync();
        }

        // Gọi API GET lấy toàn bộ danh sách nhóm hàng và hiển thị lên DataGridView
        private async Task LoadDataAsync()
        {
            try
            {
                var categories = await ApiClientService.GetFromJsonAsync<List<CategoryDto>>("categories");
                dgvCategories.DataSource = categories;
                ResetSelectionAndInputs();
            }
            catch (Exception ex)
            {
                ShowApiConnectionError(ex);
            }
        }

        // Nút Tải lại danh sách
        private async void btnLoad_Click(object sender, EventArgs e)
        {
            txtKeyword.Text = string.Empty;
            await LoadDataAsync();
        }

        // Mở form Quản lý Khách hàng để demo
        private void btnCustomers_Click(object sender, EventArgs e)
        {
            using var formCustomer = new FormCustomerManagement();
            formCustomer.ShowDialog(this);
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Retry;
        }

        private void btnUsers_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole == "Admin")
            {
                using var formUsers = new FormUserManagement();
                if (formUsers.ShowDialog(this) == DialogResult.Retry)
                {
                    DialogResult = DialogResult.Retry;
                }
            }
        }

        // Đồng bộ ô nhập khi chọn dòng bằng chuột hoặc bàn phím.
        private void dgvCategories_SelectionChanged(object? sender, EventArgs e)
        {
            var category = dgvCategories.SelectedRows.Count == 1
                ? dgvCategories.SelectedRows[0].DataBoundItem as CategoryDto
                : null;

            btnUpdate.Enabled = category is not null;
            btnDelete.Enabled = CanDelete && category is not null;
            txtId.Text = category?.CategoryId.ToString() ?? string.Empty;
            if (category is null)
            {
                return;
            }

            txtCategoryName.Text = category.CategoryName;
            txtDescription.Text = category.Description ?? string.Empty;
        }

        // Nút Thêm mới (POST /api/categories)
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhóm hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCategoryName.Focus();
                return;
            }

            var newCategory = new
            {
                CategoryName = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };

            try
            {
                using var response = await ApiClientService.PostAsJsonAsync("categories", newCategory);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm mới nhóm hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync();
                }
                else
                {
                    MessageBox.Show("Thêm mới thất bại! Vui lòng kiểm tra lại dữ liệu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                ShowApiConnectionError(ex);
            }
        }

        // Nút Sửa (PUT /api/categories/{id})
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id))
            {
                MessageBox.Show("Vui lòng chọn một nhóm hàng trong danh sách hiện tại trước khi sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Tên nhóm hàng không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCategoryName.Focus();
                return;
            }

            var updateCategory = new
            {
                CategoryId = id,
                CategoryName = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };

            try
            {
                using var response = await ApiClientService.PutAsJsonAsync($"categories/{id}", updateCategory);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật nhóm hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại! Nhóm hàng có thể không còn tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                ShowApiConnectionError(ex);
            }
        }

        // Nút Xóa (DELETE /api/categories/{id})
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!CanDelete)
            {
                return;
            }

            if (!TryGetSelectedId(out int id))
            {
                MessageBox.Show("Vui lòng chọn một nhóm hàng trong danh sách hiện tại trước khi xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa nhóm hàng ID = {id}?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using var response = await ApiClientService.DeleteAsync($"categories/{id}");
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa nhóm hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync();
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                {
                    MessageBox.Show("Không thể xóa nhóm hàng đang có sản phẩm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Xóa thất bại! Nhóm hàng có thể không còn tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                ShowApiConnectionError(ex);
            }
        }

        // Nút Tìm kiếm (GET /api/categories/search?keyword=...)
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadDataAsync();
                return;
            }

            try
            {
                var result = await ApiClientService.GetFromJsonAsync<List<CategoryDto>>($"categories/search?keyword={Uri.EscapeDataString(keyword)}");
                dgvCategories.DataSource = result;

                // Bỏ lựa chọn cũ và xóa ô nhập để tránh sửa/xóa nhầm dòng đã biến mất khỏi kết quả tìm kiếm
                ResetSelectionAndInputs();
            }
            catch (Exception ex)
            {
                ShowApiConnectionError(ex);
            }
        }

        // Kiểm tra xem người dùng có đang chọn một dòng hợp lệ trong danh sách hiện tại không
        private bool TryGetSelectedId(out int id)
        {
            id = 0;
            if (dgvCategories.SelectedRows.Count != 1 ||
                dgvCategories.SelectedRows[0].DataBoundItem is not CategoryDto category)
            {
                return false;
            }

            id = category.CategoryId;
            return txtId.Text == id.ToString();
        }

        // Bỏ chọn dòng trên bảng, xóa trắng ô nhập liệu và khóa nút Sửa/Xóa
        private void ResetSelectionAndInputs()
        {
            dgvCategories.ClearSelection();
            dgvCategories.CurrentCell = null;

            txtId.Text = string.Empty;
            txtCategoryName.Text = string.Empty;
            txtDescription.Text = string.Empty;

            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }

        private void ShowApiConnectionError(Exception ex)
        {
            if (!IsDisposed)
            {
                MessageBox.Show(this, ApiClientService.GetErrorMessage(ex), "Lỗi API",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // Lớp DTO trung gian tại Client hứng dữ liệu JSON trả về từ Server
    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
