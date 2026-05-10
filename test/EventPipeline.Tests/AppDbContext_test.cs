using EventPipeline.Data;
using EventPipeline.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace EventPipeline.Tests;

public class AppDbContext_test
{
    private static AppDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public void DbSets_AreRegistered()
    {
        // Arrange
        using var ctx = CreateInMemoryContext();

        // Act
        var orderType = ctx.Model.FindEntityType(typeof(OrderEntity));
        var orderItemType = ctx.Model.FindEntityType(typeof(OrderItemEntity));

        // Assert
        Assert.NotNull(orderType);
        Assert.NotNull(orderItemType);
    }
}
