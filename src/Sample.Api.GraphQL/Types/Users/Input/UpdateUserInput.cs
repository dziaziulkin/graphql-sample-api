namespace Sample.Api.GraphQL.Types.Users;

public sealed record class UpdateUserInput
{
    public string? Email { get; init; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public AddressInput? Address { get; init; }
    public bool? IsActive { get; init; }
    public IReadOnlyCollection<string>? Roles { get; init; }
}
