using EventPipeline.Data.Models;
using EventPipeline.Worker.Handlers;
using EventPipeline.Worker.Infrastructure;
using EventPipeline.Worker.Models;
using Moq;

namespace EventPipeline.Tests;

public class OrderAnalyticsHandler_test
{
    private static OrderSnapshot MakeSnapshot() => new()
    {
        Id = 1,
        CustomerId = 2,
        Status = OrderStatus.Pending,
        TotalAmount = 10m,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow,
    };

    [Theory]
    [InlineData("c")]
    [InlineData("u")]
    [InlineData("r")]
    public async Task HandleAsync_NonDeleteOp_InsertsAfterSnapshot(string op)
    {
        // Arrange
        var client = new Mock<IClickHouseClient>();
        var handler = new OrderAnalyticsHandler(client.Object);
        var snapshot = MakeSnapshot();
        var evt = new CdcEvent<OrderSnapshot> { Op = op, After = snapshot, TsMs = 12345 };

        // Act
        await handler.HandleAsync(evt, CancellationToken.None);

        // Assert
        client.Verify(c => c.InsertAsync(snapshot, op, 12345, CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_DeleteOp_InsertsBeforeSnapshot()
    {
        // Arrange
        var client = new Mock<IClickHouseClient>();
        var handler = new OrderAnalyticsHandler(client.Object);
        var snapshot = MakeSnapshot();
        var evt = new CdcEvent<OrderSnapshot> { Op = "d", Before = snapshot, After = null, TsMs = 99999 };

        // Act
        await handler.HandleAsync(evt, CancellationToken.None);

        // Assert
        client.Verify(c => c.InsertAsync(snapshot, "d", 99999, CancellationToken.None), Times.Once);
    }
}
