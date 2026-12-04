using System.Net;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        // Kết nối đến API /api/customers qua HTTPS của MiniSupermarket.API
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7174/api/")
        };

        public FormCustomerManagement()
        {
            InitializeComponent();
            cboMembershipRank.SelectedIndex = 0;
        }

        // Tự động tải danh sách khách hàng khi mở Form
        private async void FormCustomerManagement_Load(object sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }

        // Gọi API GET lấy toàn bộ danh sách khách hàng đổ lên DataGridView
        private async Task LoadCustomersAsync()
        {
            try
            {
                var customers = await _client.GetFromJsonAsync<List<CustomerDto>>("customers");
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
            btnDelete.Enabled = customer is not null;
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
                var response = await _client.PostAsJsonAsync("customers", newCustomer);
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
                var response = await _client.PutAsJsonAsync($"customers/{id}", updateCustomer);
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
                var response = await _client.DeleteAsync($"customers/{id}");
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
                var result = await _client.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={Uri.EscapeDataString(keyword)}");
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

            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên khách hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomerName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhoneNumber.Focus();
                return false;
            }

            if (!int.TryParse(txtRewardPoints.Text.Trim(), out points) || points < 0)
            {
                MessageBox.Show("Điểm tích lũy phải là số nguyên lớn hơn hoặc bằng 0!", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        // Thông báo lỗi thân thiện khi API chưa chạy hoặc mất kết nối
        private void ShowApiConnectionError(Exception ex)
        {
            MessageBox.Show(
                "Không thể kết nối đến Web API (https://localhost:7174).\nVui lòng kiểm tra xem project MiniSupermarket.API đã được chạy chưa.\n\nChi tiết: " + ex.Message,
                "Lỗi kết nối API",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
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
