namespace Sample.Api.GraphQL.Orders;

public sealed record class OrdersQueryInput
{
    public OrderStatus? Status { get; init; }
}
