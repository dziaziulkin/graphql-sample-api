using Sample.Api.GraphQL.Returns;

namespace Sample.Api.GraphQL.Clients.Returns;

public interface IReturnsServiceClient
{
    Task<IReadOnlyCollection<Return>> GetReturnsAsync(Guid userId, Guid? orderId, CancellationToken cancellationToken);

    Task<Return?> GetReturnAsync(Guid userId, Guid id, CancellationToken cancellationToken);

    Task<Return> CreateReturnAsync(CreateReturnInput input, CancellationToken cancellationToken);

    Task<Return?> UpdateReturnAsync(Guid userId, Guid id, UpdateReturnInput input, CancellationToken cancellationToken);

    Task<bool> DeleteReturnAsync(Guid userId, Guid id, CancellationToken cancellationToken);
}
