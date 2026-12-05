using System.Net;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        private bool CanDelete => SessionManager.CurrentRole == "Admin";

        public FormCustomerManagement()
        {
            InitializeComponent();
            cboMembershipRank.SelectedIndex = 0;
        }

        // Tự động tải danh sách khách hàng khi mở Form
        private async void FormCustomerManagement_Load(object sender, EventArgs e)
        {
            Text = $"Quản lý Khách hàng - Quyền hiện tại: {SessionManager.CurrentRole}";
            if (!CanDelete)
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Chỉ Admin)";
            }
             await LoadCustomersAsync();
            await LoadCustomersAsync();
        }

        // Gọi API GET lấy toàn bộ danh sách khách hàng đổ lên DataGridView
        private async Task LoadCustomersAsync()
        {
            try
            {
                var customers = await ApiClientService.GetFromJsonAsync<List<CustomerDto>>("customers");
                dgvCustomers.DataSource = customers;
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
            await LoadCustomersAsync();
        }

        // Đồng bộ ô nhập khi chọn dòng bằng chuột hoặc bàn phím.
        private void dgvCustomers_SelectionChanged(object? sender, EventArgs e)
        {
            var customer = dgvCustomers.SelectedRows.Count == 1
                ? dgvCustomers.SelectedRows[0].DataBoundItem as CustomerDto
                : null;

            btnUpdate.Enabled = customer is not null;
            btnDelete.Enabled = CanDelete && customer is not null;
            txtCustomerId.Text = customer?.CustomerId.ToString() ?? string.Empty;
            if (customer is null)
            {
                return;
            }

            txtCustomerName.Text = customer.CustomerName;
            txtPhoneNumber.Text = customer.PhoneNumber;
            txtAddress.Text = customer.Address ?? string.Empty;
            txtRewardPoints.Text = customer.RewardPoints.ToString();

            string rank = customer.MembershipRank;
            cboMembershipRank.SelectedItem = cboMembershipRank.Items.Contains(rank) ? rank : "Chuẩn";
        }

        // Nút Thêm mới (POST /api/customers)
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryValidateInputs(out int points))
            {
                return;
            }

            var newCustomer = new
            {
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = cboMembershipRank.SelectedItem?.ToString() ?? "Chuẩn"
            };

            try
            {
                using var response = await ApiClientService.PostAsJsonAsync("customers", newCustomer);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm khách hàng mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                }
                else if (response.StatusCode == HttpStatusCode.Conflict)
                {
                    // Giữ nguyên dữ liệu đang nhập để người dùng sửa lại số điện thoại bị trùng
                    MessageBox.Show("Số điện thoại này đã tồn tại trong hệ thống! Vui lòng sửa lại số điện thoại.", "Trùng số điện thoại (409)", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPhoneNumber.Focus();
                }
                else
                {
                    MessageBox.Show("Thêm mới thất bại! Vui lòng kiểm tra lại thông tin.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                ShowApiConnectionError(ex);
            }
        }

        // Nút Sửa (PUT /api/customers/{id})
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id))
            {
                MessageBox.Show("Vui lòng chọn một khách hàng trong danh sách hiện tại trước khi sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryValidateInputs(out int points))
            {
                return;
            }

            var updateCustomer = new
            {
                CustomerId = id,
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = cboMembershipRank.SelectedItem?.ToString() ?? "Chuẩn"
            };

            try
            {
                using var response = await ApiClientService.PutAsJsonAsync($"customers/{id}", updateCustomer);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                }
                else if (response.StatusCode == HttpStatusCode.Conflict)
                {
                    // Giữ nguyên dữ liệu đang nhập để người dùng sửa lại số điện thoại bị trùng
                    MessageBox.Show("Số điện thoại này đã thuộc về khách hàng khác! Vui lòng sửa lại số điện thoại.", "Trùng số điện thoại (409)", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPhoneNumber.Focus();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại! Khách hàng có thể không còn tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                ShowApiConnectionError(ex);
            }
        }

        // Nút Xóa (DELETE /api/customers/{id})
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!CanDelete)
            {
                return;
            }

            if (!TryGetSelectedId(out int id))
            {
                MessageBox.Show("Vui lòng chọn một khách hàng trong danh sách hiện tại trước khi xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa khách hàng ID = {id}?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using var response = await ApiClientService.DeleteAsync($"customers/{id}");
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại! Khách hàng có thể không còn tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                ShowApiConnectionError(ex);
            }
        }

        // Nút Tìm kiếm theo Tên hoặc Số điện thoại (GET /api/customers/search?keyword=...)
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadCustomersAsync();
                return;
            }

            try
            {
                var result = await ApiClientService.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={Uri.EscapeDataString(keyword)}");
                dgvCustomers.DataSource = result;
                ResetSelectionAndInputs();
            }
            catch (Exception ex)
            {
                ShowApiConnectionError(ex);
            }
        }

        // Kiểm tra dữ liệu nhập trước khi gửi lên API
        private bool TryValidateInputs(out int points)
        {
            points = 0;

            if (txtCustomerName.Text.Trim().Length is < 2 or > 100)
            {
                MessageBox.Show("Tên khách hàng phải từ 2 đến 100 ký tự!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomerName.Focus();
                return false;
            }

            if (!Regex.IsMatch(txtPhoneNumber.Text.Trim(), @"^0[0-9]{9}$"))
            {
                MessageBox.Show("Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhoneNumber.Focus();
                return false;
            }

            if (txtAddress.Text.Trim().Length > 250)
            {
                MessageBox.Show("Địa chỉ không được vượt quá 250 ký tự!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAddress.Focus();
                return false;
            }

            if (!int.TryParse(txtRewardPoints.Text.Trim(), out points) || points is < 0 or > 1000000)
            {
                MessageBox.Show("Điểm tích lũy phải là số nguyên từ 0 đến 1.000.000!", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRewardPoints.Focus();
                return false;
            }

            return true;
        }

        // Kiểm tra xem có dòng nào đang được chọn trong danh sách hiện tại không
        private bool TryGetSelectedId(out int id)
        {
            id = 0;
            if (dgvCustomers.SelectedRows.Count != 1 ||
                dgvCustomers.SelectedRows[0].DataBoundItem is not CustomerDto customer)
            {
                return false;
            }

            id = customer.CustomerId;
            return txtCustomerId.Text == id.ToString();
        }

        // Bỏ chọn dòng cũ, đưa ô nhập về mặc định và khóa nút Sửa/Xóa
        private void ResetSelectionAndInputs()
        {
            dgvCustomers.ClearSelection();
            dgvCustomers.CurrentCell = null;

            txtCustomerId.Text = string.Empty;
            txtCustomerName.Text = string.Empty;
            txtPhoneNumber.Text = string.Empty;
            txtAddress.Text = string.Empty;
            txtRewardPoints.Text = "0";
            cboMembershipRank.SelectedIndex = 0;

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
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
