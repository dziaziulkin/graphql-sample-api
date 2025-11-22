using Microsoft.AspNetCore.Mvc;

namespace Sample.Services.Orders.Contracts.Returns;

public sealed record class DeleteReturnRequest
{
    [FromRoute(Name = "userId")]
    public Guid UserId { get; init; }

    [FromRoute(Name = "id")]
    public Guid Id { get; init; }
}
