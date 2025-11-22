namespace Sample.Api.GraphQL.Types.Users;

public sealed record class CreateUserInput
{
    public string Email { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public AddressInput? Address { get; init; }
    public IReadOnlyCollection<string>? Roles { get; init; }
}
