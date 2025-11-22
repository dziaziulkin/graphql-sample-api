using Sample.Api.GraphQL.Clients.Orders;
using Sample.Api.GraphQL.Orders;

namespace Sample.Api.GraphQL.Types;

public static partial class Mutation
{
    public static Task<Order> CreateOrder(
        CreateOrderInput input,
        [Service] IOrdersServiceClient ordersClient,
        CancellationToken cancellationToken)
        => ordersClient.CreateOrderAsync(input, cancellationToken);

    public static Task<Order?> UpdateOrder(
        Guid id,
        Guid userId,
        UpdateOrderInput input,
        [Service] IOrdersServiceClient ordersClient,
        CancellationToken cancellationToken)
        => ordersClient.UpdateOrderAsync(userId, id, input, cancellationToken);

    public static Task<bool> DeleteOrder(
        Guid id,
        Guid userId,
        [Service] IOrdersServiceClient ordersClient,
        CancellationToken cancellationToken)
        => ordersClient.DeleteOrderAsync(userId, id, cancellationToken);
}
