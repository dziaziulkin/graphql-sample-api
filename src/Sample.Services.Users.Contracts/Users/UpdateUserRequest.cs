namespace Sample.Services.Users.Contracts.Users;

public sealed record class UpdateUserRequest
{
    public string? Email { get; init; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public AddressRequest? Address { get; init; }
    public bool? IsActive { get; init; }
    public IReadOnlyCollection<string>? Roles { get; init; }
}
