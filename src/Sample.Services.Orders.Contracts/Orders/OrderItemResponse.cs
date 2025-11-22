namespace Sample.Services.Orders.Contracts.Orders;

public sealed record class OrderItemResponse(string ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);
