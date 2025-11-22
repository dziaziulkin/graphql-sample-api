namespace Sample.Services.Orders.Contracts.Orders;

public sealed record class GetOrdersResponse(IReadOnlyCollection<OrderResponse> Orders);
