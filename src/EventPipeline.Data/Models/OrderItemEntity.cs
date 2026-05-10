using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EventPipeline.Data.Models;

[Table("OrderItems")]
public class OrderItemEntity
{
    [Key]
    public long Id { get; set; }
    public long OrderId { get; set; }
    public long ProductId { get; set; }
    public int Quantity { get; set; }

    [Precision(18, 2)]
    public decimal Price { get; set; }
}
