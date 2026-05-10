using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EventPipeline.Data.Models;

[Table("Orders")]
public class OrderEntity
{
    [Key]
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public OrderStatus Status { get; set; }

    [Precision(18, 2)]
    public decimal TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public enum OrderStatus
{
    Pending = 1,
    Processing = 2,
    Shipped = 3,
    Delivered = 4,
    Cancelled = 5,
}
