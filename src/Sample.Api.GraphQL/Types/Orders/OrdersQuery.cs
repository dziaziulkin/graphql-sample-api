using Sample.Api.GraphQL.Clients.Orders;
using Sample.Api.GraphQL.Orders;

namespace Sample.Api.GraphQL.Types;

public static partial class Query
{
    [UseOffsetPaging]
    [UseFiltering<OrdersFilterType>]
    [UseSorting]
    public static Task<IReadOnlyCollection<Order>> Orders(
        Guid userId,
        OrdersQueryInput? input,
        [Service] IOrdersServiceClient ordersClient,
        CancellationToken cancellationToken)
        => ordersClient.GetOrdersAsync(userId, input, cancellationToken);

    public static Task<Order?> Order(
        Guid id,
        Guid userId,
        [Service] IOrdersServiceClient ordersClient,
        CancellationToken cancellationToken)
        => ordersClient.GetOrderAsync(userId, id, cancellationToken);
}
