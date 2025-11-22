namespace Sample.Api.GraphQL.Returns;

public sealed record class CreateReturnInput
{
    public Guid UserId { get; init; }

    public Guid OrderId { get; init; }

    public string? Reason { get; init; }

    public IReadOnlyCollection<ReturnItemInput> Items { get; init; } = [];
}
