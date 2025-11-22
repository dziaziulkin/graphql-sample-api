using Sample.Api.GraphQL.Clients.Returns;
using Sample.Api.GraphQL.Orders;
using Sample.Api.GraphQL.Returns;

namespace Sample.Api.GraphQL.Types.Returns;

[ExtendObjectType(typeof(Order))]
public sealed class OrderQueryExtensions
{
    public Task<IReadOnlyCollection<Return>> Returns(
        [Parent] Order order,
        [Service] IReturnsServiceClient returnsClient,
        CancellationToken cancellationToken)
    {
        return returnsClient.GetReturnsAsync(order.UserId, order.Id, cancellationToken);
    }
}
