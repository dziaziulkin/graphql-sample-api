namespace Sample.Services.Orders.Contracts.Returns;

public sealed record class GetReturnsResponse(IReadOnlyCollection<ReturnResponse> Returns);
