using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models;

public sealed class CourtService
{
    public int Id { get; set; }
    [MaxLength(100)] public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
}
