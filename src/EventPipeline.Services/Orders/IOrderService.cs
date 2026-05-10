using EventPipeline.Data.Models;

namespace EventPipeline.Services.Orders;

public interface IOrderService
{
    Task<OrderResponse> CreateAsync(CreateOrderRequest request);
    Task<OrderResponse?> UpdateStatusAsync(long id, OrderStatus status);
    Task<OrderResponse?> GetAsync(long id);
}
