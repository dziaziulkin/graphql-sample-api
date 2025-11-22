using Sample.Api.GraphQL.Clients.Users;
using Sample.Api.GraphQL.Types.Users;

namespace Sample.Api.GraphQL.Types;

public static partial class Mutation
{
    public static Task<User> CreateUser(
        CreateUserInput input,
        [Service] IUsersServiceClient usersClient,
        CancellationToken cancellationToken)
        => usersClient.CreateUserAsync(input, cancellationToken);

    public static Task<User?> UpdateUser(
        Guid id,
        UpdateUserInput input,
        [Service] IUsersServiceClient usersClient,
        CancellationToken cancellationToken)
        => usersClient.UpdateUserAsync(id, input, cancellationToken);

    public static Task<bool> DeleteUser(
        Guid id,
        [Service] IUsersServiceClient usersClient,
        CancellationToken cancellationToken)
        => usersClient.DeleteUserAsync(id, cancellationToken);
}
