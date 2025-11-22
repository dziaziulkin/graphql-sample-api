namespace Sample.Api.GraphQL.Returns;

public sealed record class Return(
    Guid Id,
    Guid OrderId,
    DateTime CreatedAt,
    string Reason,
    ReturnStatus Status,
    IReadOnlyCollection<ReturnItem> Items);
