using EventPipeline.Data.Models;

namespace EventPipeline.Services.Orders;

public record CreateOrderRequest(long CustomerId, List<CreateOrderItemRequest> Items);

public record CreateOrderItemRequest(long ProductId, int Quantity, decimal Price);

public record UpdateOrderStatusRequest(OrderStatus Status);
