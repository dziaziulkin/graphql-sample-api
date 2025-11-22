namespace Sample.Services.Users.Contracts.Users;

public sealed record class GetUsersResponse(IReadOnlyCollection<UserResponse> Users);
