namespace Sample.Services.Orders.Contracts.Orders;

public sealed record class OrderResponse(
    Guid Id,
    Guid UserId,
    DateTime CreatedAt,
    OrderStatus Status,
    decimal Total,
    IReadOnlyCollection<OrderItemResponse> Items);
