namespace Sample.Api.GraphQL.Orders;

public sealed record class CreateOrderInput
{
    public Guid UserId { get; init; }
    public IReadOnlyCollection<OrderItemInput> Items { get; init; } = [];
}
