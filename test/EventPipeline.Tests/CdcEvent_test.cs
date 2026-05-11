using System.Text.Json;
using EventPipeline.Data.Models;
using EventPipeline.Worker.Models;

namespace EventPipeline.Tests;

public class CdcEvent_test
{
    [Fact]
    public void Deserialize_Insert_ParsesOpAfterAndTsMs()
    {
        // Arrange
        var json = """
            {
                "op": "c",
                "before": null,
                "after": {
                    "Id": 1, "CustomerId": 42, "Status": 1,
                    "TotalAmount": 99.99, "CreatedAt": "2026-01-01T00:00:00",
                    "UpdatedAt": "2026-01-01T00:00:00"
                },
                "ts_ms": 1000000
            }
            """;

        // Act
        var evt = JsonSerializer.Deserialize<CdcEvent<OrderSnapshot>>(json);

        // Assert
        Assert.NotNull(evt);
        Assert.Equal("c", evt.Op);
        Assert.Null(evt.Before);
        Assert.NotNull(evt.After);
        Assert.Equal(1, evt.After.Id);
        Assert.Equal(42, evt.After.CustomerId);
        Assert.Equal(OrderStatus.Pending, evt.After.Status);
        Assert.Equal(1000000, evt.TsMs);
    }

    [Fact]
    public void Deserialize_Delete_HasBeforeAndNullAfter()
    {
        // Arrange
        var json = """
            {
                "op": "d",
                "before": {
                    "Id": 5, "CustomerId": 10, "Status": 1,
                    "TotalAmount": 10.00, "CreatedAt": "2026-01-01T00:00:00",
                    "UpdatedAt": "2026-01-01T00:00:00"
                },
                "after": null,
                "ts_ms": 2000000
            }
            """;

        // Act
        var evt = JsonSerializer.Deserialize<CdcEvent<OrderSnapshot>>(json);

        // Assert
        Assert.NotNull(evt);
        Assert.Equal("d", evt.Op);
        Assert.NotNull(evt.Before);
        Assert.Equal(5, evt.Before.Id);
        Assert.Null(evt.After);
    }
}
