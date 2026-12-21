using System.ComponentModel.DataAnnotations;

namespace ModelBindingHw.DTO;

public class OrderDTO
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    [Required]
    public string Number { get; set; } = string.Empty;
    
    [Required]
    [Range(0.01, 100000)]
    public decimal Total { get; set; }
    
}