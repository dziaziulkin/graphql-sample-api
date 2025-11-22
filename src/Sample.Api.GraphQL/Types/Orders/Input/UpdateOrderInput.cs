namespace Sample.Api.GraphQL.Orders;

public sealed record class UpdateOrderInput
{
    public OrderStatus Status { get; init; }
    public IReadOnlyCollection<OrderItemInput> Items { get; init; } = [];
}
