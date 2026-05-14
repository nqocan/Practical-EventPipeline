using EventPipeline.Data.Models;
using EventPipeline.Worker.Consumers;
using EventPipeline.Worker.Handlers;
using EventPipeline.Worker.Models;
using Moq;

namespace EventPipeline.Tests;

public class OrderCdcConsumer_test
{
    private static CdcEvent<OrderSnapshot> MakeEvent(string op = "c") =>
        new()
        {
            Op = op,
            After = new OrderSnapshot
            {
                Id = 1,
                CustomerId = 1,
                Status = OrderStatus.Pending,
                TotalAmount = 10m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            },
            TsMs = 1000,
        };

    [Fact]
    public async Task HandleAsync_BothHandlersSucceed_DlqNotCalled()
    {
        // Arrange
        var search = new Mock<IOrderEventHandler>();
        var analytics = new Mock<IOrderEventHandler>();
        var dlqCalled = false;
        var consumer = new OrderCdcConsumer(search.Object, analytics.Object);

        // Act
        await consumer.HandleAsync(
            MakeEvent(),
            _ => { dlqCalled = true; return Task.CompletedTask; },
            CancellationToken.None
        );

        // Assert
        Assert.False(dlqCalled);
        search.Verify(
            h => h.HandleAsync(It.IsAny<CdcEvent<OrderSnapshot>>(), It.IsAny<CancellationToken>()),
            Times.Once
        );
        analytics.Verify(
            h => h.HandleAsync(It.IsAny<CdcEvent<OrderSnapshot>>(), It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task HandleAsync_SearchFails_DlqCalledAnalyticsSkipped()
    {
        // Arrange
        var search = new Mock<IOrderEventHandler>();
        search
            .Setup(h =>
                h.HandleAsync(It.IsAny<CdcEvent<OrderSnapshot>>(), It.IsAny<CancellationToken>())
            )
            .ThrowsAsync(new Exception("fail"));
        var analytics = new Mock<IOrderEventHandler>();
        var dlqCalled = false;
        var consumer = new OrderCdcConsumer(search.Object, analytics.Object);

        // Act
        await consumer.HandleAsync(
            MakeEvent(),
            _ => { dlqCalled = true; return Task.CompletedTask; },
            CancellationToken.None
        );

        // Assert
        Assert.True(dlqCalled);
        analytics.Verify(
            h => h.HandleAsync(It.IsAny<CdcEvent<OrderSnapshot>>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
    }

    [Fact]
    public async Task HandleAsync_AnalyticsFails_DlqCalled()
    {
        // Arrange
        var search = new Mock<IOrderEventHandler>();
        var analytics = new Mock<IOrderEventHandler>();
        analytics
            .Setup(h =>
                h.HandleAsync(It.IsAny<CdcEvent<OrderSnapshot>>(), It.IsAny<CancellationToken>())
            )
            .ThrowsAsync(new Exception("fail"));
        var dlqCalled = false;
        var consumer = new OrderCdcConsumer(search.Object, analytics.Object);

        // Act
        await consumer.HandleAsync(
            MakeEvent(),
            _ => { dlqCalled = true; return Task.CompletedTask; },
            CancellationToken.None
        );

        // Assert
        Assert.True(dlqCalled);
    }
}
