using Sample.Api.GraphQL.Orders;

namespace Sample.Api.GraphQL.Clients.Orders;

public interface IOrdersServiceClient
{
    Task<IReadOnlyCollection<Order>> GetOrdersAsync(Guid userId, OrdersQueryInput? input, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<Order>> GetUserOrdersAsync(Guid userId, OrdersQueryInput? input, CancellationToken cancellationToken);

    Task<Order?> GetOrderAsync(Guid userId, Guid id, CancellationToken cancellationToken);

    Task<Order> CreateOrderAsync(CreateOrderInput input, CancellationToken cancellationToken);

    Task<Order?> UpdateOrderAsync(Guid userId, Guid id, UpdateOrderInput input, CancellationToken cancellationToken);

    Task<bool> DeleteOrderAsync(Guid userId, Guid id, CancellationToken cancellationToken);
}
