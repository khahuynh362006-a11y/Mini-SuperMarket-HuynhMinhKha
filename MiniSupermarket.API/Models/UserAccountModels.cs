using System.ComponentModel.DataAnnotations;
using Badminton.Contracts;

namespace MiniSupermarket.API.Models
{
    public sealed record UserSummary(int Id, string Username, string Role, bool IsActive, string FullName);

    public sealed class CreateUserRequest
    {
        [Required]
        [RegularExpression(@"^[a-zA-Z0-9_.-]{3,32}$",
            ErrorMessage = "Tên tài khoản phải dài 3–32 ký tự, chỉ gồm chữ cái, chữ số, dấu chấm, gạch ngang hoặc gạch dưới.")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(128, MinimumLength = 8, ErrorMessage = "Mật khẩu phải dài 8–128 ký tự.")]
        public string Password { get; set; } = string.Empty;

        [Required]
        [AllowedValues(BookingRoles.Admin, BookingRoles.Cashier, BookingRoles.Operations, ErrorMessage = "Vai trò phải là Admin, Cashier hoặc Operations.")]
        public string Role { get; set; } = BookingRoles.Cashier;

        [StringLength(100)]
        public string? FullName { get; set; }
    }

    public sealed class UpdateUserRequest
    {
        [Required]
        [AllowedValues(BookingRoles.Admin, BookingRoles.Cashier, BookingRoles.Operations, ErrorMessage = "Vai trò phải là Admin, Cashier hoặc Operations.")]
        public string Role { get; set; } = string.Empty;

        [Required(ErrorMessage = "Cần gửi trạng thái hoạt động của tài khoản.")]
        public bool? IsActive { get; set; }

        [StringLength(128, MinimumLength = 8, ErrorMessage = "Mật khẩu mới phải dài 8–128 ký tự.")]
        public string? Password { get; set; }

        [StringLength(100)]
        public string? FullName { get; set; }
    }
}
