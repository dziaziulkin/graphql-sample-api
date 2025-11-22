namespace Sample.Services.Users.Contracts.Users;

public sealed record class UserResponse(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    AddressResponse? Address,
    bool IsActive,
    DateTime CreatedAt,
    IReadOnlyCollection<string> Roles);
