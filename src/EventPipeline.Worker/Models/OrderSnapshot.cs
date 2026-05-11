using System.Text.Json.Serialization;
using EventPipeline.Data.Models;

namespace EventPipeline.Worker.Models;

public class OrderSnapshot
{
    [JsonPropertyName("Id")]
    public long Id { get; set; }

    [JsonPropertyName("CustomerId")]
    public long CustomerId { get; set; }

    [JsonPropertyName("Status")]
    public OrderStatus Status { get; set; }

    [JsonPropertyName("TotalAmount")]
    public decimal TotalAmount { get; set; }

    [JsonPropertyName("CreatedAt")]
    public DateTime CreatedAt { get; set; }

    [JsonPropertyName("UpdatedAt")]
    public DateTime UpdatedAt { get; set; }
}
