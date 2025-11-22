namespace Sample.Services.Orders.Contracts.Returns;

public sealed record class UpdateReturnRequest
{
    public ReturnStatus Status { get; init; }

    public string? Reason { get; init; }

    public IReadOnlyCollection<ReturnItemRequest> Items { get; init; } = [];
}
