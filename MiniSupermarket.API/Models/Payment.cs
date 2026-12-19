using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models;

public sealed class Payment
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public decimal Amount { get; set; }
    [MaxLength(12)] public string Method { get; set; } = string.Empty;
    public bool IsRefund { get; set; }
    public DateTimeOffset RecordedAt { get; set; }
}
