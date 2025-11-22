using Microsoft.AspNetCore.Mvc;

namespace Sample.Services.Orders.Contracts.Orders;

public sealed record class DeleteOrderRequest
{
    [FromRoute(Name = "userId")]
    public Guid UserId { get; init; }

    [FromRoute(Name = "id")]
    public Guid Id { get; init; }
}
