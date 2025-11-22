using Dapr.Client;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using Sample.Api.GraphQL.Http;
using Sample.Api.GraphQL.Mappings;
using Sample.Api.GraphQL.Returns;
using Sample.Services.Orders.Contracts.Returns;

namespace Sample.Api.GraphQL.Clients.Returns;

internal sealed class ReturnsServiceClient : IReturnsServiceClient
{
    private const string UsersRoute = "users";
    private const string ReturnsRoute = "returns";

    private readonly HttpClient _httpClient;

    public ReturnsServiceClient(IOptions<DaprServiceOptions> options)
    {
        var returnsAppId = string.IsNullOrWhiteSpace(options.Value.ReturnsAppId)
            ? throw new InvalidOperationException("Returns Dapr app id must be configured.")
            : options.Value.ReturnsAppId;

        _httpClient = DaprClient.CreateInvokeHttpClient(returnsAppId);
    }

    public async Task<IReadOnlyCollection<Return>> GetReturnsAsync(Guid userId, Guid? orderId, CancellationToken cancellationToken)
    {
        var path = BuildReturnsPath(userId, orderId);
        using var response = await _httpClient.GetAsync(path, cancellationToken);
        if (response.IsNotFound())
        {
            return [];
        }

        var payload = await response.EnsureSuccessAndReadAsync<GetReturnsResponse>(cancellationToken);
        return payload?.Returns?.Select(returnResponse => returnResponse.ToGraphQLReturn()).ToList() ?? [];
    }

    public async Task<Return?> GetReturnAsync(Guid userId, Guid id, CancellationToken cancellationToken)
    {
        var path = BuildReturnPath(userId, id);
        using var response = await _httpClient.GetAsync(path, cancellationToken);
        if (response.IsNotFound())
        {
            return null;
        }

        var payload = await response.EnsureSuccessAndReadAsync<GetReturnResponse>(cancellationToken);
        return payload?.Return is null ? null : payload.Return.ToGraphQLReturn();
    }

    public async Task<Return> CreateReturnAsync(CreateReturnInput input, CancellationToken cancellationToken)
    {
        var body = input.ToContractRequest();
        var path = BuildReturnsPath(input.UserId, null);
        using var response = await _httpClient.PostAsJsonAsync(path, body, cancellationToken);

        var payload = await response.EnsureSuccessAndReadAsync<CreateReturnResponse>(cancellationToken);

        if (payload?.Return is null)
        {
            throw new InvalidOperationException("Returns service did not return a created return request.");
        }

        return payload.Return.ToGraphQLReturn();
    }

    public async Task<Return?> UpdateReturnAsync(Guid userId, Guid id, UpdateReturnInput input, CancellationToken cancellationToken)
    {
        var body = input.ToContractRequest();
        var path = BuildReturnPath(userId, id);
        using var response = await _httpClient.PutAsJsonAsync(path, body, cancellationToken);

        if (response.IsNotFound())
        {
            return null;
        }

        var payload = await response.EnsureSuccessAndReadAsync<UpdateReturnResponse>(cancellationToken);

        return payload?.Return is null ? null : payload.Return.ToGraphQLReturn();
    }

    public async Task<bool> DeleteReturnAsync(Guid userId, Guid id, CancellationToken cancellationToken)
    {
        var path = BuildReturnPath(userId, id);
        using var response = await _httpClient.DeleteAsync(path, cancellationToken);

        if (response.IsNotFound())
        {
            return false;
        }

        var payload = await response.EnsureSuccessAndReadAsync<DeleteReturnResponse>(cancellationToken);

        return payload?.Success ?? false;
    }

    private static string BuildReturnsPath(Guid userId, Guid? orderId)
    {
        var path = $"{UsersRoute}/{userId:D}/{ReturnsRoute}";

        if (orderId.HasValue)
        {
            return QueryHelpers.AddQueryString(
                path,
                new Dictionary<string, string?>
                {
                    ["orderId"] = orderId.Value.ToString("D")
                });
        }

        return path;
    }

    private static string BuildReturnPath(Guid userId, Guid returnId) =>
        $"{UsersRoute}/{userId:D}/{ReturnsRoute}/{returnId:D}";
}
