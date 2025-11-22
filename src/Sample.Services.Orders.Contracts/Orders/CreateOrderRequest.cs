using Microsoft.AspNetCore.Mvc;

namespace Sample.Services.Orders.Contracts.Orders;

public sealed record class CreateOrderRequest
{
    public IReadOnlyCollection<OrderItemRequest> Items { get; init; } = [];
}
