using EventPipeline.Data;
using EventPipeline.Data.Models;
using EventPipeline.Services.Orders;
using Microsoft.EntityFrameworkCore;

namespace EventPipeline.Tests;

public class OrderService_test
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_ReturnsPendingOrderWithCorrectTotal()
    {
        // Arrange
        await using var ctx = CreateContext();
        var service = new OrderService(ctx);
        var request = new CreateOrderRequest(
            42,
            [new CreateOrderItemRequest(1, 2, 10.00m), new CreateOrderItemRequest(2, 1, 5.00m)]
        );

        // Act
        var result = await service.CreateAsync(request);

        // Assert
        Assert.Equal(42, result.CustomerId);
        Assert.Equal(OrderStatus.Pending, result.Status);
        Assert.Equal(25.00m, result.TotalAmount);
        Assert.Equal(2, result.Items.Count);
    }

    [Fact]
    public async Task UpdateStatusAsync_ExistingOrder_ReturnsOrderWithNewStatus()
    {
        // Arrange
        await using var ctx = CreateContext();
        var service = new OrderService(ctx);
        var created = await service.CreateAsync(
            new CreateOrderRequest(1, [new CreateOrderItemRequest(1, 1, 10m)])
        );

        // Act
        var result = await service.UpdateStatusAsync(created.Id, OrderStatus.Shipped);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(OrderStatus.Shipped, result.Status);
        Assert.Equal(created.CreatedAt, result.CreatedAt);
    }

    [Fact]
    public async Task UpdateStatusAsync_NonExistentOrder_ReturnsNull()
    {
        // Arrange
        await using var ctx = CreateContext();
        var service = new OrderService(ctx);

        // Act
        var result = await service.UpdateStatusAsync(999, OrderStatus.Shipped);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAsync_ExistingOrder_ReturnsOrderWithItems()
    {
        // Arrange
        await using var ctx = CreateContext();
        var service = new OrderService(ctx);
        var created = await service.CreateAsync(
            new CreateOrderRequest(7, [new CreateOrderItemRequest(3, 2, 15m)])
        );

        // Act
        var result = await service.GetAsync(created.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(7, result.CustomerId);
        Assert.Single(result.Items);
        Assert.Equal(3, result.Items[0].ProductId);
    }

    [Fact]
    public async Task GetAsync_NonExistentOrder_ReturnsNull()
    {
        // Arrange
        await using var ctx = CreateContext();
        var service = new OrderService(ctx);

        // Act
        var result = await service.GetAsync(999);

        // Assert
        Assert.Null(result);
    }
}
