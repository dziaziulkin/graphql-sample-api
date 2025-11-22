using Sample.Api.GraphQL.Clients.Returns;
using Sample.Api.GraphQL.Returns;

namespace Sample.Api.GraphQL.Types;

public static partial class Mutation
{
    public static Task<Return> CreateReturn(
        CreateReturnInput input,
        [Service] IReturnsServiceClient returnsClient,
        CancellationToken cancellationToken)
        => returnsClient.CreateReturnAsync(input, cancellationToken);

    public static Task<Return?> UpdateReturn(
        Guid id,
        Guid userId,
        UpdateReturnInput input,
        [Service] IReturnsServiceClient returnsClient,
        CancellationToken cancellationToken)
        => returnsClient.UpdateReturnAsync(userId, id, input, cancellationToken);

    public static Task<bool> DeleteReturn(
        Guid id,
        Guid userId,
        [Service] IReturnsServiceClient returnsClient,
        CancellationToken cancellationToken)
        => returnsClient.DeleteReturnAsync(userId, id, cancellationToken);
}
