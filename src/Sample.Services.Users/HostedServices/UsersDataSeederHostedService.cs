using Sample.Services.Users.Domain.ValueObjects;
using Sample.Services.Users.Services;

namespace Sample.Services.Users.HostedServices;

public sealed class UsersDataSeederHostedService : IHostedService
{
    private readonly ILogger<UsersDataSeederHostedService> _logger;
    private readonly IUserService _userService;

    private static readonly UserSeed[] Seeds =
    [
        new(
            new UserId(Guid.Parse("9b2bd8d1-3050-4c0e-b55a-2e88be18284d")),
            new EmailAddress("ava.carter@example.com"),
            new PersonName("Ava", "Carter"),
            new Address("245 Market St", "Suite 300", "San Francisco", "CA", "94105", "USA"),
            ["customer", "beta-tester"],
            true),
        new(
            new UserId(Guid.Parse("1fd86ad0-69b4-46e3-9780-83aac06cdd0d")),
            new EmailAddress("liam.nguyen@example.com"),
            new PersonName("Liam", "Nguyen"),
            new Address("88 King St", null, "Seattle", "WA", "98104", "USA"),
            ["customer"],
            true),
        new(
            new UserId(Guid.Parse("7b86b1c3-0f41-4d23-ae44-d750ce3f4bec")),
            new EmailAddress("monica.patel@example.com"),
            new PersonName("Monica", "Patel"),
            null,
            ["support"],
            false)
    ];

    public UsersDataSeederHostedService(ILogger<UsersDataSeederHostedService> logger, IUserService userService)
    {
        _logger = logger;
        _userService = userService;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var existing = (await _userService.GetAllAsync(cancellationToken)).ToList();

        if (existing.Count > 0)
        {
            _logger.LogInformation("Users store already contains {UserCount} users. Skipping seeding.", existing.Count);
            return;
        }

        foreach (var seed in Seeds)
        {
            var user = await _userService.CreateAsync(
                seed.Email,
                seed.Name,
                seed.Address,
                seed.Roles,
                cancellationToken,
                seed.Id);

            if (!seed.IsActive)
            {
                await _userService.UpdateAsync(user.Id, null, null, null, false, null, cancellationToken);
            }
        }

        _logger.LogInformation("Seeded {UserCount} users for quick testing.", Seeds.Length);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private sealed record UserSeed(
        UserId Id,
        EmailAddress Email,
        PersonName Name,
        Address? Address,
        IReadOnlyCollection<string> Roles,
        bool IsActive);
}
