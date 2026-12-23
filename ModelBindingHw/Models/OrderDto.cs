using System.ComponentModel.DataAnnotations;

namespace ModelBindingHw.Models;

/// <summary>Order data sent by the client</summary>
public class OrderDto
{
    /// <summary>Order number</summary>
    [Required]
    public string Number { get; set; } = string.Empty;

    /// <summary>Total order amount</summary>
    public decimal Total { get; set; }

    /// <summary>Date and time when the order was created</summary>
    public DateTime CreatedAt { get; set; }
}
