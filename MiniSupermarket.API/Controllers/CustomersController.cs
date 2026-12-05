using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/customers
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CustomersController : ControllerBase
    {
        // Danh sách 4 hạng thẻ thành viên hợp lệ theo đề bài
        private static readonly string[] _validRanks = { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" };

        // Dữ liệu mẫu lưu tạm trên RAM (In-Memory) phục vụ kiểm thử
        private static readonly List<Customer> _customers = new()
        {
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
            new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
            new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Quận Gò Vấp, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "Quận Bình Thạnh, TP. HCM", RewardPoints = 520, MembershipRank = "Bạch Kim" },
            new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "Quận Phú Nhuận, TP. HCM", RewardPoints = 80, MembershipRank = "Bạc" }
        };

        // 1. READ: Lấy toàn bộ danh sách khách hàng (GET /api/customers)
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_customers);
        }

        // 2. READ: Lấy chi tiết một khách hàng theo ID (GET /api/customers/{id})
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng!" });
            }

            return Ok(customer);
        }

        // 3. SEARCH: Tìm kiếm khách hàng theo Tên hoặc Số điện thoại (GET /api/customers/search?keyword=...)
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!" });
            }

            string cleanKeyword = keyword.Trim();
            var result = _customers
                .Where(c => c.CustomerName.Contains(cleanKeyword, StringComparison.OrdinalIgnoreCase)
                         || c.PhoneNumber.Contains(cleanKeyword, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(result);
        }

        // 4. CREATE: Thêm mới khách hàng (POST /api/customers)
        [HttpPost]
        public IActionResult Create([FromBody] Customer newCustomer)
        {
            if (!ValidateCustomerInput(newCustomer, out string errorMessage))
            {
                return BadRequest(new { message = errorMessage });
            }

            string phone = newCustomer.PhoneNumber.Trim();

            // Kiểm tra trùng số điện thoại
            if (_customers.Any(c => c.PhoneNumber == phone))
            {
                return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });
            }

            // Chuẩn hóa dữ liệu và tự động tăng ID
            newCustomer.CustomerId = _customers.Count > 0 ? _customers.Max(c => c.CustomerId) + 1 : 1;
            newCustomer.CustomerName = newCustomer.CustomerName.Trim();
            newCustomer.PhoneNumber = phone;
            newCustomer.Address = newCustomer.Address?.Trim();
            newCustomer.MembershipRank = string.IsNullOrWhiteSpace(newCustomer.MembershipRank)
                ? "Chuẩn"
                : newCustomer.MembershipRank.Trim();

            _customers.Add(newCustomer);

            return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
        }

        // 5. UPDATE: Cập nhật thông tin khách hàng (PUT /api/customers/{id})
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Customer updateCustomer)
        {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
            }

            if (!ValidateCustomerInput(updateCustomer, out string errorMessage))
            {
                return BadRequest(new { message = errorMessage });
            }

            string phone = updateCustomer.PhoneNumber.Trim();

            // Cho phép giữ số của chính khách hàng này, chỉ báo 409 nếu trùng với khách hàng khác
            if (_customers.Any(c => c.CustomerId != id && c.PhoneNumber == phone))
            {
                return Conflict(new { message = "Số điện thoại này đã thuộc về khách hàng khác!" });
            }

            customer.CustomerName = updateCustomer.CustomerName.Trim();
            customer.PhoneNumber = phone;
            customer.Address = updateCustomer.Address?.Trim();
            customer.RewardPoints = updateCustomer.RewardPoints;
            customer.MembershipRank = string.IsNullOrWhiteSpace(updateCustomer.MembershipRank)
                ? "Chuẩn"
                : updateCustomer.MembershipRank.Trim();

            return NoContent();
        }

        // 6. DELETE: Xóa khách hàng theo ID (DELETE /api/customers/{id})
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
            }

            _customers.Remove(customer);
            return NoContent();
        }

        // Kiểm tra dữ liệu đầu vào dùng chung cho Thêm và Sửa
        private static bool ValidateCustomerInput(Customer customer, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(customer.CustomerName) || string.IsNullOrWhiteSpace(customer.PhoneNumber))
            {
                errorMessage = "Tên khách hàng và số điện thoại không được để trống!";
                return false;
            }

            if (customer.CustomerName.Trim().Length < 2)
            {
                errorMessage = "Tên khách hàng phải từ 2 đến 100 ký tự!";
                return false;
            }

            string rank = string.IsNullOrWhiteSpace(customer.MembershipRank)
                ? "Chuẩn"
                : customer.MembershipRank.Trim();

            if (!_validRanks.Contains(rank))
            {
                errorMessage = "Hạng thẻ chỉ được chọn một trong 4 giá trị: Chuẩn, Bạc, Vàng, Bạch Kim!";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }
    }
}
