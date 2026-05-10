using EventPipeline.Data;
using EventPipeline.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace EventPipeline.Tests;

public class db_dev_setup
{
    private static AppDbContext CreateDbContext() =>
        new(
            new DbContextOptionsBuilder<AppDbContext>()
                .UseMySql(
                    "Server=localhost;Database=eventpipeline_dev;User=root;Password=root;",
                    new MySqlServerVersion(new Version(8, 0, 36))
                )
                .Options
        );

    [FactDebugOnly]
    public async Task GenerateDevData()
    {
        using var db = CreateDbContext();
        await db.Database.EnsureDeletedAsync();
        await db.Database.EnsureCreatedAsync();
        await SeedOrders(db);
    }

    private static async Task SeedOrders(AppDbContext db)
    {
        var now = DateTime.UtcNow;

        db.Orders.AddRange(
            new OrderEntity
            {
                Id = 1,
                CustomerId = 101,
                Status = OrderStatus.Delivered,
                TotalAmount = 109.97m,
                CreatedAt = now,
                UpdatedAt = now,
            },
            new OrderEntity
            {
                Id = 2,
                CustomerId = 102,
                Status = OrderStatus.Delivered,
                TotalAmount = 129.95m,
                CreatedAt = now,
                UpdatedAt = now,
            },
            new OrderEntity
            {
                Id = 3,
                CustomerId = 103,
                Status = OrderStatus.Shipped,
                TotalAmount = 89.98m,
                CreatedAt = now,
                UpdatedAt = now,
            },
            new OrderEntity
            {
                Id = 4,
                CustomerId = 101,
                Status = OrderStatus.Processing,
                TotalAmount = 49.99m,
                CreatedAt = now,
                UpdatedAt = now,
            },
            new OrderEntity
            {
                Id = 5,
                CustomerId = 104,
                Status = OrderStatus.Pending,
                TotalAmount = 199.93m,
                CreatedAt = now,
                UpdatedAt = now,
            },
            new OrderEntity
            {
                Id = 6,
                CustomerId = 102,
                Status = OrderStatus.Cancelled,
                TotalAmount = 24.99m,
                CreatedAt = now,
                UpdatedAt = now,
            },
            new OrderEntity
            {
                Id = 7,
                CustomerId = 105,
                Status = OrderStatus.Delivered,
                TotalAmount = 79.98m,
                CreatedAt = now,
                UpdatedAt = now,
            },
            new OrderEntity
            {
                Id = 8,
                CustomerId = 103,
                Status = OrderStatus.Processing,
                TotalAmount = 149.97m,
                CreatedAt = now,
                UpdatedAt = now,
            },
            new OrderEntity
            {
                Id = 9,
                CustomerId = 106,
                Status = OrderStatus.Shipped,
                TotalAmount = 59.98m,
                CreatedAt = now,
                UpdatedAt = now,
            },
            new OrderEntity
            {
                Id = 10,
                CustomerId = 104,
                Status = OrderStatus.Pending,
                TotalAmount = 34.99m,
                CreatedAt = now,
                UpdatedAt = now,
            }
        );

        db.OrderItems.AddRange(
            new OrderItemEntity
            {
                Id = 1,
                OrderId = 1,
                ProductId = 201,
                Quantity = 2,
                Price = 29.99m,
            },
            new OrderItemEntity
            {
                Id = 2,
                OrderId = 1,
                ProductId = 205,
                Quantity = 1,
                Price = 49.99m,
            },
            new OrderItemEntity
            {
                Id = 3,
                OrderId = 2,
                ProductId = 210,
                Quantity = 1,
                Price = 19.99m,
            },
            new OrderItemEntity
            {
                Id = 4,
                OrderId = 2,
                ProductId = 212,
                Quantity = 3,
                Price = 9.99m,
            },
            new OrderItemEntity
            {
                Id = 5,
                OrderId = 2,
                ProductId = 215,
                Quantity = 1,
                Price = 79.99m,
            },
            new OrderItemEntity
            {
                Id = 6,
                OrderId = 3,
                ProductId = 201,
                Quantity = 1,
                Price = 29.99m,
            },
            new OrderItemEntity
            {
                Id = 7,
                OrderId = 3,
                ProductId = 220,
                Quantity = 2,
                Price = 29.99m,
            },
            new OrderItemEntity
            {
                Id = 8,
                OrderId = 4,
                ProductId = 205,
                Quantity = 1,
                Price = 49.99m,
            },
            new OrderItemEntity
            {
                Id = 9,
                OrderId = 5,
                ProductId = 230,
                Quantity = 1,
                Price = 99.99m,
            },
            new OrderItemEntity
            {
                Id = 10,
                OrderId = 5,
                ProductId = 212,
                Quantity = 5,
                Price = 9.99m,
            },
            new OrderItemEntity
            {
                Id = 11,
                OrderId = 5,
                ProductId = 235,
                Quantity = 1,
                Price = 49.99m,
            },
            new OrderItemEntity
            {
                Id = 12,
                OrderId = 6,
                ProductId = 240,
                Quantity = 1,
                Price = 24.99m,
            },
            new OrderItemEntity
            {
                Id = 13,
                OrderId = 7,
                ProductId = 201,
                Quantity = 1,
                Price = 29.99m,
            },
            new OrderItemEntity
            {
                Id = 14,
                OrderId = 7,
                ProductId = 245,
                Quantity = 1,
                Price = 49.99m,
            },
            new OrderItemEntity
            {
                Id = 15,
                OrderId = 8,
                ProductId = 250,
                Quantity = 2,
                Price = 39.99m,
            },
            new OrderItemEntity
            {
                Id = 16,
                OrderId = 8,
                ProductId = 212,
                Quantity = 3,
                Price = 9.99m,
            },
            new OrderItemEntity
            {
                Id = 17,
                OrderId = 8,
                ProductId = 255,
                Quantity = 1,
                Price = 39.99m,
            },
            new OrderItemEntity
            {
                Id = 18,
                OrderId = 9,
                ProductId = 260,
                Quantity = 1,
                Price = 29.99m,
            },
            new OrderItemEntity
            {
                Id = 19,
                OrderId = 9,
                ProductId = 265,
                Quantity = 1,
                Price = 29.99m,
            },
            new OrderItemEntity
            {
                Id = 20,
                OrderId = 10,
                ProductId = 270,
                Quantity = 1,
                Price = 34.99m,
            }
        );

        await db.SaveChangesAsync();
    }
}
