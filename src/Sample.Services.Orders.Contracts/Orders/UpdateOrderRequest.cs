using Microsoft.AspNetCore.Mvc;

namespace Sample.Services.Orders.Contracts.Orders;

public sealed record class UpdateOrderRequest
{
    

    [FromBody]
    public OrderStatus Status { get; init; }

    [FromBody]
    public IReadOnlyCollection<OrderItemRequest> Items { get; init; } = [];
}
