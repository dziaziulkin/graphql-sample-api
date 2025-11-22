namespace Sample.Api.GraphQL.Returns;

public sealed record class UpdateReturnInput
{
    public Guid UserId { get; init; }

    public ReturnStatus Status { get; init; }

    public string? Reason { get; init; }

    public IReadOnlyCollection<ReturnItemInput> Items { get; init; } = [];
}
