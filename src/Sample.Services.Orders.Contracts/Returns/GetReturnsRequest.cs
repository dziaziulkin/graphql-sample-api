using Microsoft.AspNetCore.Mvc;

namespace Sample.Services.Orders.Contracts.Returns;

public sealed record class GetReturnsRequest
{
    [FromRoute(Name = "userId")]
    public Guid UserId { get; init; }

    [FromQuery]
    public Guid? OrderId { get; init; }
}
