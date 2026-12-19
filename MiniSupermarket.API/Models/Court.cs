using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models;

public sealed class Court
{
    public int Id { get; set; }
    [MaxLength(80)] public string Name { get; set; } = string.Empty;
    public decimal HourlyRate { get; set; }
    public bool IsActive { get; set; }
}
