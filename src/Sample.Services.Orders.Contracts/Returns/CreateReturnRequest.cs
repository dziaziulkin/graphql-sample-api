namespace Sample.Services.Orders.Contracts.Returns;

public sealed record class CreateReturnRequest
{
    public Guid OrderId { get; init; }
    public string Reason { get; init; } = string.Empty;

    public IReadOnlyCollection<ReturnItemRequest> Items { get; init; } = [];
}
