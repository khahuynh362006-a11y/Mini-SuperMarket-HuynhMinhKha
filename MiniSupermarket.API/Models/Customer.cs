using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models;

public sealed class Customer
{
    public int Id { get; set; }
    [MaxLength(100)] public string Name { get; set; } = string.Empty;
    [MaxLength(10)] public string Phone { get; set; } = string.Empty;
}
