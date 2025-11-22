using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using Sample.Api.GraphQL.Http;
using Sample.Api.GraphQL.Mappings;
using Sample.Api.GraphQL.Types.Users;
using Sample.Services.Users.Contracts.Users;
using Dapr.Client;

namespace Sample.Api.GraphQL.Clients.Users;

internal sealed class UsersServiceClient : IUsersServiceClient
{
    private const string UsersRoute = "users";

    private readonly HttpClient _httpClient;

    public UsersServiceClient(IOptions<DaprServiceOptions> options)
    {
        var usersAppId = string.IsNullOrWhiteSpace(options.Value.UsersAppId)
            ? throw new InvalidOperationException("Users Dapr app id must be configured.")
            : options.Value.UsersAppId;
        _httpClient = DaprClient.CreateInvokeHttpClient(usersAppId);
    }

    public async Task<IReadOnlyCollection<User>> GetUsersAsync(CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync(UsersRoute, cancellationToken);
        if (response.IsNotFound())
        {
            return [];
        }

        var payload = await response.EnsureSuccessAndReadAsync<GetUsersResponse>(cancellationToken);
        return payload?.Users?.Select(user => user.ToGraphQLUser()).ToList() ?? [];
    }

    public async Task<User?> GetUserAsync(Guid id, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync($"{UsersRoute}/{id:D}", cancellationToken);
        if (response.IsNotFound())
        {
            return null;
        }

        var payload = await response.EnsureSuccessAndReadAsync<GetUserResponse>(cancellationToken);
        return payload?.User is null ? null : payload.User.ToGraphQLUser();
    }

    public async Task<User> CreateUserAsync(CreateUserInput input, CancellationToken cancellationToken)
    {
        var body = input.ToContractRequest();

        using var response = await _httpClient.PostAsJsonAsync(UsersRoute, body, cancellationToken);

        var payload = await response.EnsureSuccessAndReadAsync<CreateUserResponse>(cancellationToken);
        if (payload?.User is null)
        {
            throw new InvalidOperationException("Users service did not return a created user.");
        }

        return payload.User.ToGraphQLUser();
    }

    public async Task<User?> UpdateUserAsync(Guid id, UpdateUserInput input, CancellationToken cancellationToken)
    {
        var body = input.ToContractRequest();

        using var response = await _httpClient.PutAsJsonAsync($"{UsersRoute}/{id:D}", body, cancellationToken);
        if (response.IsNotFound())
        {
            return null;
        }

        var payload = await response.EnsureSuccessAndReadAsync<UpdateUserResponse>(cancellationToken);
        return payload?.User is null ? null : payload.User.ToGraphQLUser();
    }

    public async Task<bool> DeleteUserAsync(Guid id, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.DeleteAsync($"{UsersRoute}/{id:D}", cancellationToken);
        if (response.IsNotFound())
        {
            return false;
        }

        var payload = await response.EnsureSuccessAndReadAsync<DeleteUserResponse>(cancellationToken);
        return payload?.Success ?? false;
    }

    private static string BuildUsersPath(bool? isActive)
    {
        if (!isActive.HasValue)
        {
            return UsersRoute;
        }

        return QueryHelpers.AddQueryString(
            UsersRoute,
            new Dictionary<string, string?> { ["isActive"] = isActive.Value.ToString().ToLowerInvariant() });
    }

}
