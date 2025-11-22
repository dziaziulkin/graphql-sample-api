namespace Sample.Api.GraphQL.Orders;

public sealed record class OrderItem(
    string ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal);
