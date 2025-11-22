using Sample.Api.GraphQL.Clients.Users;
using Sample.Api.GraphQL.Orders;

namespace Sample.Api.GraphQL.Types.Users;

[ExtendObjectType(typeof(Order))]
public sealed class OrderQueryExtensions
{
    public Task<User?> User(
        [Parent] Order order,
        [Service] IUsersServiceClient usersClient,
        CancellationToken cancellationToken)
    {
        return usersClient.GetUserAsync(order.UserId, cancellationToken);
    }
}
