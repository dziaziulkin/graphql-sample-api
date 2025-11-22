namespace Sample.Api.GraphQL.Types.Users;

public sealed record class User(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    Address? Address,
    bool IsActive,
    DateTime CreatedAt,
    IReadOnlyCollection<string> Roles);
