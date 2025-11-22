using Microsoft.AspNetCore.Mvc;

namespace Sample.Services.Orders.Contracts.Orders;

public sealed record class GetOrdersRequest
{
    [FromRoute(Name = "userId")]
    public Guid UserId { get; init; }

    [FromQuery]
    public OrderStatus? Status { get; init; }
}
