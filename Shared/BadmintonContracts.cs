using System.ComponentModel.DataAnnotations;

namespace Badminton.Contracts;

public static class BookingRoles
{
    public const string Admin = "Admin";
    public const string Cashier = "Cashier";
    public const string Operations = "Operations";
    public const string FrontDesk = Admin + "," + Cashier;
    public const string CatalogManagers = Admin + "," + Operations;
    public const string Staff = Admin + "," + Cashier + "," + Operations;
}

public sealed record CourtItem(int Id, string Name, decimal HourlyRate, bool IsActive);
public sealed record CustomerItem(int Id, string Name, string Phone);
public sealed record ServiceItem(int Id, string Name, decimal Price, bool IsActive);

public sealed class CourtInput
{
    [Required, StringLength(80)]
    public string Name { get; init; } = string.Empty;

    [Range(0, 100_000_000)]
    public decimal HourlyRate { get; init; }

    public bool IsActive { get; init; } = true;
}

public sealed class CustomerInput
{
    [Required, StringLength(100)]
    public string Name { get; init; } = string.Empty;

    [Required, RegularExpression(@"^0[0-9]{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.")]
    public string Phone { get; init; } = string.Empty;
}

public sealed class ServiceInput
{
    [Required, StringLength(100)]
    public string Name { get; init; } = string.Empty;

    [Range(0, 100_000_000)]
    public decimal Price { get; init; }

    public bool IsActive { get; init; } = true;
}

public sealed class BookingInput
{
    [Range(1, int.MaxValue)]
    public int CourtId { get; init; }

    [Range(1, int.MaxValue)]
    public int CustomerId { get; init; }

    [Required]
    public DateOnly? PlayDate { get; init; }

    [Required, Range(0, 23)]
    public int? StartHour { get; init; }

    [StringLength(255)]
    public string? Notes { get; init; }
}

public sealed record BookingItem(
    int Id, int CourtId, string CourtName, int CustomerId, string CustomerName, string Phone,
    DateOnly PlayDate, int StartHour, decimal CourtRate, bool IsCancelled,
    string? Notes, decimal Total, decimal Paid);

public sealed record BookingServiceItem(int ServiceId, string ServiceName, int Quantity, decimal UnitPrice);
public sealed record PaymentItem(int Id, decimal Amount, string Method, bool IsRefund, DateTimeOffset RecordedAt);

public static class BookingTime
{
    public static readonly TimeSpan VietnamOffset = TimeSpan.FromHours(7);
    public static DateTime VietnamToday => DateTimeOffset.UtcNow.ToOffset(VietnamOffset).Date;
}

public sealed record ReportPayment(int Id, int BookingId, string Court, string Customer,
    decimal Amount, string Method, bool IsRefund, DateTimeOffset RecordedAt);
public sealed record CourtUsage(string Court, int Booked, int Cancelled);
public sealed record RevenueReport(IReadOnlyList<ReportPayment> Payments, IReadOnlyList<CourtUsage> Courts);

public sealed record BookingDetail(
    BookingItem Booking, IReadOnlyList<BookingServiceItem> Services, IReadOnlyList<PaymentItem> Payments);

public sealed class BookingServiceInput
{
    [Required, Range(0, 1000)]
    public int? Quantity { get; init; }
}

public sealed class PaymentInput
{
    [Range(0, 100_000_000)]
    public decimal Amount { get; init; }

    [Required, RegularExpression("^(Cash|Transfer)$")]
    public string Method { get; init; } = string.Empty;

    public bool IsRefund { get; init; }
}
