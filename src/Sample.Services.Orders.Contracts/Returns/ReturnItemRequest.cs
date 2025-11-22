namespace Sample.Services.Orders.Contracts.Returns;

public sealed record class ReturnItemRequest
{
    public string ProductId { get; init; } = string.Empty;
    public int Quantity { get; init; }
}
