namespace Sample.Services.Orders.Contracts.Returns;

public sealed record class ReturnResponse(
    Guid Id,
    Guid OrderId,
    DateTime CreatedAt,
    string Reason,
    ReturnStatus Status,
    IReadOnlyCollection<ReturnItemResponse> Items);
