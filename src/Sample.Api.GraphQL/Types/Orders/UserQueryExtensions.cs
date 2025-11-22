using Sample.Api.GraphQL.Clients.Orders;
using Sample.Api.GraphQL.Orders;
using Sample.Api.GraphQL.Types.Users;

namespace Sample.Api.GraphQL.Types.Orders;

[ExtendObjectType(typeof(User))]
public sealed class UserQueryExtensions
{
    [UseOffsetPaging]
    [UseFiltering]
    [UseSorting]
    public Task<IReadOnlyCollection<Order>> Orders(
        [Parent] User user,
        OrdersQueryInput? input,
        [Service] IOrdersServiceClient ordersClient,
        CancellationToken cancellationToken)
    {
        return ordersClient.GetUserOrdersAsync(user.Id, input, cancellationToken);
    }
}
