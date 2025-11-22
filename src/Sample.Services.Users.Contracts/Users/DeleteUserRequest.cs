namespace Sample.Services.Users.Contracts.Users;

public sealed record class DeleteUserRequest
{
    public Guid Id { get; init; }
}
