using Sample.Api.GraphQL.Clients.Returns;
using Sample.Api.GraphQL.Returns;

namespace Sample.Api.GraphQL.Types;

public static partial class Query
{
    [UseOffsetPaging]
    [UseFiltering]
    [UseSorting]
    public static Task<IReadOnlyCollection<Return>> Returns(
        Guid userId,
        Guid? orderId,
        [Service] IReturnsServiceClient returnsClient,
        CancellationToken cancellationToken)
        => returnsClient.GetReturnsAsync(userId, orderId, cancellationToken);

    public static Task<Return?> Return(
        Guid id,
        Guid userId,
        [Service] IReturnsServiceClient returnsClient,
        CancellationToken cancellationToken)
        => returnsClient.GetReturnAsync(userId, id, cancellationToken);
}
