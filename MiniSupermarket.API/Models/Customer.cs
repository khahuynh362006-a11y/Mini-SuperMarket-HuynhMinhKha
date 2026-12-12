using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models
{
    // Lớp biểu diễn thực thể Khách hàng thân thiết trong siêu thị mini
    [Table("Customers")]
    public class Customer
    {
        // Mã định danh khách hàng (Khóa chính)
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerId { get; set; }

        // Họ và tên khách hàng (Bắt buộc)
        [Required(ErrorMessage = "Họ và tên khách hàng không được để trống!")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên khách hàng phải từ 2 đến 100 ký tự!")]
        public string CustomerName { get; set; } = string.Empty;

        // Số điện thoại liên hệ / tra cứu tích điểm (Bắt buộc, lưu chuỗi để giữ số 0 đầu)
        [Required(ErrorMessage = "Số điện thoại không được để trống!")]
        [RegularExpression(@"^0[0-9]{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0!")]
        [Column(TypeName = "varchar(15)")]
        public string PhoneNumber { get; set; } = string.Empty;

        // Địa chỉ khách hàng (Có thể để trống)
        [StringLength(200, ErrorMessage = "Địa chỉ không được vượt quá 200 ký tự!")]
        public string? Address { get; set; }

        // Điểm tích lũy thành viên (Mặc định là 0)
        [Range(0, 1000000, ErrorMessage = "Điểm tích lũy phải từ 0 đến 1.000.000!")]
        public int RewardPoints { get; set; } = 0;

        // Hạng thẻ thành viên (Chuẩn, Bạc, Vàng, Bạch Kim)
        [StringLength(50, ErrorMessage = "Hạng thẻ không được vượt quá 50 ký tự!")]
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
