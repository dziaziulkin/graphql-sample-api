namespace Sample.Api.GraphQL.Returns;

public sealed record class ReturnItemInput
{
    public string ProductId { get; init; } = string.Empty;

    public int Quantity { get; init; }
}
