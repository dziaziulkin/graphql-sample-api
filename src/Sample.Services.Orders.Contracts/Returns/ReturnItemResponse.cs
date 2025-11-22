namespace Sample.Services.Orders.Contracts.Returns;

public sealed record class ReturnItemResponse(string ProductId, int Quantity);
