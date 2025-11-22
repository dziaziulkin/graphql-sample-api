using Sample.Services.Users.Domain.Users;
using Sample.Services.Users.Domain.ValueObjects;

namespace Sample.Services.Users.Services;

public interface IUserService
{
    Task<IEnumerable<User>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<User?> GetByIdAsync(UserId id, CancellationToken cancellationToken = default);
    Task<User> CreateAsync(
        EmailAddress email,
        PersonName name,
        Address? address,
        IReadOnlyCollection<string>? roles,
        CancellationToken cancellationToken = default,
        UserId? userId = null);

    Task<User?> UpdateAsync(
        UserId id,
        EmailAddress? email,
        PersonName? name,
        Address? address,
        bool? isActive,
        IReadOnlyCollection<string>? roles,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(UserId id, CancellationToken cancellationToken = default);
}
