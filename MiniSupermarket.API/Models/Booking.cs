using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models;

public sealed class Booking
{
    public int Id { get; set; }
    public int CourtId { get; set; }
    public Court Court { get; set; } = null!;
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public DateOnly PlayDate { get; set; }
    public int StartHour { get; set; }
    public decimal CourtRate { get; set; }
    public bool IsCancelled { get; set; }
    [MaxLength(255)] public string? Notes { get; set; }

    // Lịch đặt, dịch vụ và thanh toán cùng dùng phiên bản này để phát hiện thao tác đồng thời.
    public int Revision { get; set; }

    public List<BookingService> Services { get; } = [];
    public List<Payment> Payments { get; } = [];

    [NotMapped] public decimal Total => CourtRate + Services.Sum(service => service.UnitPrice * service.Quantity);
    [NotMapped] public decimal Paid => Payments.Sum(payment => payment.IsRefund ? -payment.Amount : payment.Amount);
}
