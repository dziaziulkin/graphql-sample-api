using Sample.Services.Orders.Domain.Orders;
using Sample.Services.Orders.Domain.ValueObjects;

namespace Sample.Services.Orders.Abstractions;

public interface IOrderService
{
    Task<IReadOnlyCollection<Order>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Order?> GetByIdAsync(OrderId id, CancellationToken cancellationToken = default);
    Task<Order> CreateAsync(UserId userId, IReadOnlyCollection<OrderItem> items, CancellationToken cancellationToken = default);
    Task<Order?> UpdateAsync(OrderId id, OrderStatus status, IReadOnlyCollection<OrderItem> items, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(OrderId id, CancellationToken cancellationToken = default);
}
