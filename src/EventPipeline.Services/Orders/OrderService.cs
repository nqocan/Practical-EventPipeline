using EventPipeline.Data;
using EventPipeline.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace EventPipeline.Services.Orders;

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;

    public OrderService(AppDbContext db) => _db = db;

    public async Task<OrderResponse> CreateAsync(CreateOrderRequest request)
    {
        var order = new OrderEntity
        {
            CustomerId = request.CustomerId,
            Status = OrderStatus.Pending,
            TotalAmount = request.Items.Sum(i => i.Price * i.Quantity),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        var items = request
            .Items.Select(i => new OrderItemEntity
            {
                OrderId = order.Id,
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                Price = i.Price,
            })
            .ToList();
        _db.OrderItems.AddRange(items);
        await _db.SaveChangesAsync();

        return ToResponse(order, items);
    }

    public async Task<OrderResponse?> UpdateStatusAsync(long id, OrderStatus status)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order is null)
            return null;

        order.Status = status;
        order.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var items = await _db.OrderItems.Where(i => i.OrderId == id).ToListAsync();
        return ToResponse(order, items);
    }

    public async Task<OrderResponse?> GetAsync(long id)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order is null)
            return null;

        var items = await _db.OrderItems.Where(i => i.OrderId == id).ToListAsync();
        return ToResponse(order, items);
    }

    private static OrderResponse ToResponse(OrderEntity order, List<OrderItemEntity> items) =>
        new(
            order.Id,
            order.CustomerId,
            order.Status,
            order.TotalAmount,
            order.CreatedAt,
            order.UpdatedAt,
            items
                .Select(i => new OrderItemResponse(
                    i.Id,
                    i.OrderId,
                    i.ProductId,
                    i.Quantity,
                    i.Price
                ))
                .ToList()
        );
}
