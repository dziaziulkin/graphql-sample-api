using Sample.Api.GraphQL.Clients.Users;
using Sample.Api.GraphQL.Types.Users;

namespace Sample.Api.GraphQL.Types;

public static partial class Query
{
    [UseOffsetPaging]
    [UseFiltering]
    [UseSorting]
    public static Task<IReadOnlyCollection<User>> Users(
        [Service] IUsersServiceClient usersClient,
        CancellationToken cancellationToken)
        => usersClient.GetUsersAsync(cancellationToken);

    public static Task<User?> User(
        Guid id,
        [Service] IUsersServiceClient usersClient,
        CancellationToken cancellationToken)
        => usersClient.GetUserAsync(id, cancellationToken);
}
