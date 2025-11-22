using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using Sample.Api.GraphQL.Http;
using Sample.Api.GraphQL.Mappings;
using Sample.Api.GraphQL.Orders;
using Sample.Services.Orders.Contracts.Orders;
using Dapr.Client;

namespace Sample.Api.GraphQL.Clients.Orders;

internal sealed class OrdersServiceClient : IOrdersServiceClient
{
    private const string UsersRoute = "users";
    private const string OrdersRoute = "orders";

    private readonly HttpClient _httpClient;

    public OrdersServiceClient(IOptions<DaprServiceOptions> options)
    {
        var ordersAppId = string.IsNullOrWhiteSpace(options.Value.OrdersAppId)
            ? throw new InvalidOperationException("Orders Dapr app id must be configured.")
            : options.Value.OrdersAppId;
        _httpClient = DaprClient.CreateInvokeHttpClient(ordersAppId);
    }

    public Task<IReadOnlyCollection<Order>> GetUserOrdersAsync(Guid userId, OrdersQueryInput? query, CancellationToken cancellationToken)
        => GetOrdersAsync(userId, query, cancellationToken);

    public async Task<IReadOnlyCollection<Order>> GetOrdersAsync(Guid userId, OrdersQueryInput? query, CancellationToken cancellationToken)
    {
        var path = BuildOrdersPath(userId, query);
        using var response = await _httpClient.GetAsync(path, cancellationToken);
        if (response.IsNotFound())
        {
            return [];
        }

        var payload = await response.EnsureSuccessAndReadAsync<GetOrdersResponse>(cancellationToken);
        var result = payload?.Orders?.Select(order => order.ToGraphQLOrder()).ToList() ?? [];

        return result;
    }

    public async Task<Order?> GetOrderAsync(Guid userId, Guid id, CancellationToken cancellationToken)
    {
        var path = BuildOrderPath(userId, id);
        using var response = await _httpClient.GetAsync(path, cancellationToken);

        if (response.IsNotFound())
        {
            return null;
        }

        var payload = await response.EnsureSuccessAndReadAsync<GetOrderResponse>(cancellationToken);
        return payload?.Order is null ? null : payload.Order.ToGraphQLOrder();
    }

    public async Task<Order> CreateOrderAsync(CreateOrderInput input, CancellationToken cancellationToken)
    {
        var body = input.ToContractRequest();
        var path = BuildOrdersPath(input.UserId, null);
        using var response = await _httpClient.PostAsJsonAsync(path, body, cancellationToken);

        var payload = await response.EnsureSuccessAndReadAsync<CreateOrderResponse>(cancellationToken);

        if (payload?.Order is null)
        {
            throw new InvalidOperationException("Orders service did not return a created order.");
        }

        return payload.Order.ToGraphQLOrder();
    }

    public async Task<Order?> UpdateOrderAsync(Guid userId, Guid id, UpdateOrderInput input, CancellationToken cancellationToken)
    {
        var body = input.ToContractRequest();
        var path = BuildOrderPath(userId, id);
        using var response = await _httpClient.PutAsJsonAsync(path, body, cancellationToken);

        if (response.IsNotFound())
        {
            return null;
        }

        var payload = await response.EnsureSuccessAndReadAsync<UpdateOrderResponse>(cancellationToken);

        return payload?.Order is null ? null : payload.Order.ToGraphQLOrder();
    }

    public async Task<bool> DeleteOrderAsync(Guid userId, Guid id, CancellationToken cancellationToken)
    {
        var path = BuildOrderPath(userId, id);
        using var response = await _httpClient.DeleteAsync(path, cancellationToken);
        if (response.IsNotFound())
        {
            return false;
        }

        var payload = await response.EnsureSuccessAndReadAsync<DeleteOrderResponse>(cancellationToken);

        return payload?.Success ?? false;
    }

    private static string BuildOrdersPath(Guid userId, OrdersQueryInput? input)
    {
        var path = $"{UsersRoute}/{userId:D}/{OrdersRoute}";

        if (input?.Status.HasValue == true)
        {
            return QueryHelpers.AddQueryString(path, new Dictionary<string, string?>
            {
                ["status"] = input.Status.ToString()
            });
        }

        return path;
    }

    private static string BuildOrderPath(Guid userId, Guid orderId) =>
        $"{UsersRoute}/{userId:D}/{OrdersRoute}/{orderId:D}";
}
