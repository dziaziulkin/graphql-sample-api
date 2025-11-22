using System.Collections.Concurrent;
using Sample.Services.Users.Domain.Users;
using Sample.Services.Users.Domain.ValueObjects;

namespace Sample.Services.Users.Services;

public sealed class UserService : IUserService
{
    private readonly ConcurrentDictionary<UserId, User> _users = new();

    public Task<IEnumerable<User>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IEnumerable<User>>(_users.Values.ToList());

    public Task<User?> GetByIdAsync(UserId id, CancellationToken cancellationToken = default)
    {
        _users.TryGetValue(id, out var user);
        return Task.FromResult(user);
    }

    public Task<User> CreateAsync(
        EmailAddress email,
        PersonName name,
        Address? address,
        IReadOnlyCollection<string>? roles,
        CancellationToken cancellationToken = default,
        UserId? userId = null)
    {
        var user = User.Create(email, name, address, roles, userId);
        _users[user.Id] = user;
        return Task.FromResult(user);
    }

    public Task<User?> UpdateAsync(
        UserId id,
        EmailAddress? email,
        PersonName? name,
        Address? address,
        bool? isActive,
        IReadOnlyCollection<string>? roles,
        CancellationToken cancellationToken = default)
    {
        if (!_users.TryGetValue(id, out var existing))
        {
            return Task.FromResult<User?>(null);
        }

        var updated = existing with
        {
            Email = email ?? existing.Email,
            Name = name ?? existing.Name,
            Address = address ?? existing.Address,
            IsActive = isActive ?? existing.IsActive,
            Roles = roles?.ToList() ?? existing.Roles
        };

        _users[id] = updated;
        return Task.FromResult<User?>(updated);
    }

    public Task<bool> DeleteAsync(UserId id, CancellationToken cancellationToken = default)
    {
        var removed = _users.TryRemove(id, out _);
        return Task.FromResult(removed);
    }
}
