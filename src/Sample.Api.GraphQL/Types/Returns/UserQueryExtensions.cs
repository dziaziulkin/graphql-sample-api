using Sample.Api.GraphQL.Clients.Returns;
using Sample.Api.GraphQL.Returns;
using Sample.Api.GraphQL.Types.Users;

namespace Sample.Api.GraphQL.Types.Returns;

[ExtendObjectType(typeof(User))]
public sealed class UserQueryExtensions
{
    public Task<IReadOnlyCollection<Return>> Returns(
        [Parent] User user,
        Guid? orderId,
        [Service] IReturnsServiceClient returnsClient,
        CancellationToken cancellationToken)
    {
        return returnsClient.GetReturnsAsync(user.Id, orderId, cancellationToken);
    }
}
