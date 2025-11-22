using Sample.Api.GraphQL.Types.Users;

namespace Sample.Api.GraphQL.Clients.Users;

public interface IUsersServiceClient
{
    Task<IReadOnlyCollection<User>> GetUsersAsync(CancellationToken cancellationToken);

    Task<User?> GetUserAsync(Guid id, CancellationToken cancellationToken);

    Task<User> CreateUserAsync(CreateUserInput input, CancellationToken cancellationToken);

    Task<User?> UpdateUserAsync(Guid id, UpdateUserInput input, CancellationToken cancellationToken);

    Task<bool> DeleteUserAsync(Guid id, CancellationToken cancellationToken);
}
