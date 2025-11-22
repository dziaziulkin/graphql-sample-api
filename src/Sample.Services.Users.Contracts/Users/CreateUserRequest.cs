namespace Sample.Services.Users.Contracts.Users;

public sealed record class CreateUserRequest
{
    public string Email { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public AddressRequest? Address { get; init; }
    public IReadOnlyCollection<string>? Roles { get; init; }
}
