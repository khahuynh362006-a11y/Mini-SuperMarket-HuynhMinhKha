using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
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

        private readonly SupermarketDbContext _context;

        public CustomersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. READ: Lấy toàn bộ danh sách khách hàng (GET /api/customers)
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var customers = await _context.Customers.AsNoTracking()
                .OrderBy(c => c.CustomerId)
                .ToListAsync(cancellationToken);
            return Ok(customers);
        }

        // 2. READ: Lấy chi tiết một khách hàng theo ID (GET /api/customers/{id})
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var customer = await _context.Customers.AsNoTracking()
                .FirstOrDefaultAsync(c => c.CustomerId == id, cancellationToken);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng!" });
            }

            return Ok(customer);
        }

        // 3. SEARCH: Tìm kiếm khách hàng theo Tên hoặc Số điện thoại (GET /api/customers/search?keyword=...)
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? keyword, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!" });
            }

            string cleanKeyword = keyword.Trim();
            var result = await _context.Customers.AsNoTracking()
                .Where(c => c.CustomerName.Contains(cleanKeyword) || c.PhoneNumber.Contains(cleanKeyword))
                .OrderBy(c => c.CustomerId)
                .ToListAsync(cancellationToken);

            return Ok(result);
        }

        // 4. CREATE: Thêm mới khách hàng (POST /api/customers)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Customer newCustomer, CancellationToken cancellationToken)
        {
            if (!ValidateCustomerInput(newCustomer, out string errorMessage))
            {
                return BadRequest(new { message = errorMessage });
            }

            newCustomer.CustomerId = 0;
            newCustomer.CustomerName = newCustomer.CustomerName.Trim();
            newCustomer.PhoneNumber = newCustomer.PhoneNumber.Trim();
            newCustomer.Address = newCustomer.Address?.Trim();
            newCustomer.MembershipRank = string.IsNullOrWhiteSpace(newCustomer.MembershipRank)
                ? "Chuẩn"
                : newCustomer.MembershipRank.Trim();

            _context.Customers.Add(newCustomer);
            try
            {
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (IsDuplicatePhone(ex))
            {
                return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });
            }

            return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
        }

        // 5. UPDATE: Cập nhật thông tin khách hàng (PUT /api/customers/{id})
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Customer updateCustomer, CancellationToken cancellationToken)
        {
            var customer = await _context.Customers.FindAsync([id], cancellationToken);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
            }

            if (!ValidateCustomerInput(updateCustomer, out string errorMessage))
            {
                return BadRequest(new { message = errorMessage });
            }

            customer.CustomerName = updateCustomer.CustomerName.Trim();
            customer.PhoneNumber = updateCustomer.PhoneNumber.Trim();
            customer.Address = updateCustomer.Address?.Trim();
            customer.RewardPoints = updateCustomer.RewardPoints;
            customer.MembershipRank = string.IsNullOrWhiteSpace(updateCustomer.MembershipRank)
                ? "Chuẩn"
                : updateCustomer.MembershipRank.Trim();

            try
            {
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
            }
            catch (DbUpdateException ex) when (IsDuplicatePhone(ex))
            {
                return Conflict(new { message = "Số điện thoại này đã thuộc về khách hàng khác!" });
            }

            return NoContent();
        }

        // 6. DELETE: Xóa khách hàng theo ID (DELETE /api/customers/{id})
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var customer = await _context.Customers.FindAsync([id], cancellationToken);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
            }

            _context.Customers.Remove(customer);
            try
            {
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
            }

            return NoContent();
        }

        // Ràng buộc duy nhất trong CSDL chặn số trùng cả khi hai yêu cầu ghi đồng thời.
        private static bool IsDuplicatePhone(DbUpdateException exception) =>
            exception.InnerException is SqlException { Number: 2601 or 2627 };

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
