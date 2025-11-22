namespace Sample.Services.Users.Contracts.Users;

public sealed record class GetUserRequest
{
    public Guid Id { get; init; }
}
