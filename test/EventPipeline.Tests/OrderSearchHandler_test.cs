using EventPipeline.Data.Models;
using EventPipeline.Worker.Handlers;
using EventPipeline.Worker.Infrastructure;
using EventPipeline.Worker.Models;
using Moq;

namespace EventPipeline.Tests;

public class OrderSearchHandler_test
{
    private static OrderSnapshot MakeSnapshot(long id = 1) =>
        new()
        {
            Id = id,
            CustomerId = 42,
            Status = OrderStatus.Pending,
            TotalAmount = 99.99m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

    private static CdcEvent<OrderSnapshot> MakeEvent(
        string op,
        OrderSnapshot? before = null,
        OrderSnapshot? after = null
    ) =>
        new()
        {
            Op = op,
            Before = before,
            After = after,
            TsMs = 1000,
        };

    [Theory]
    [InlineData("c")]
    [InlineData("u")]
    [InlineData("r")]
    public async Task HandleAsync_CreateUpdateSnapshot_CallsUpsert(string op)
    {
        // Arrange
        var client = new Mock<IElasticsearchClient>();
        var handler = new OrderSearchHandler(client.Object);
        var snapshot = MakeSnapshot();
        var evt = MakeEvent(op, after: snapshot);

        // Act
        await handler.HandleAsync(evt, CancellationToken.None);

        // Assert
        client.Verify(c => c.UpsertAsync(snapshot, CancellationToken.None), Times.Once);
        client.Verify(
            c => c.DeleteAsync(It.IsAny<long>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
    }

    [Fact]
    public async Task HandleAsync_UnknownOp_ThrowsInvalidOperationException()
    {
        // Arrange
        var client = new Mock<IElasticsearchClient>();
        var handler = new OrderSearchHandler(client.Object);
        var evt = MakeEvent("t");

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.HandleAsync(evt, CancellationToken.None)
        );
    }

    [Fact]
    public async Task HandleAsync_Delete_CallsDeleteWithBeforeId()
    {
        // Arrange
        var client = new Mock<IElasticsearchClient>();
        var handler = new OrderSearchHandler(client.Object);
        var snapshot = MakeSnapshot(id: 7);
        var evt = MakeEvent("d", before: snapshot);

        // Act
        await handler.HandleAsync(evt, CancellationToken.None);

        // Assert
        client.Verify(c => c.DeleteAsync(7, CancellationToken.None), Times.Once);
        client.Verify(
            c => c.UpsertAsync(It.IsAny<OrderSnapshot>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
    }
}
