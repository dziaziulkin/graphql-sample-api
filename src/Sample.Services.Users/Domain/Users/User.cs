using Sample.Services.Users.Domain.ValueObjects;

namespace Sample.Services.Users.Domain.Users;

public sealed record class User(
    UserId Id,
    EmailAddress Email,
    PersonName Name,
    Address? Address,
    bool IsActive,
    DateTime CreatedAt,
    IReadOnlyCollection<string> Roles)
{
    public static User Create(
        EmailAddress email,
        PersonName name,
        Address? address,
        IReadOnlyCollection<string>? roles,
        UserId? id = null)
    {
        return new User(id ?? UserId.New(), email, name, address, true, DateTime.UtcNow, roles ?? []);
    }
}
