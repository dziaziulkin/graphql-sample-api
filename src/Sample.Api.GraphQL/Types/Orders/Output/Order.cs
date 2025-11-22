namespace Sample.Api.GraphQL.Orders;

public sealed record class Order(
    Guid Id,
    Guid UserId,
    DateTime CreatedAt,
    OrderStatus Status,
    decimal Total,
    IReadOnlyCollection<OrderItem> Items);
