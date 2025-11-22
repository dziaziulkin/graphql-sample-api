using System.Collections.Concurrent;
using Sample.Services.Orders.Abstractions;
using Sample.Services.Orders.Domain.Orders;
using Sample.Services.Orders.Domain.ValueObjects;

namespace Sample.Services.Orders.Services;

public sealed class OrderService : IOrderService
{
    private readonly ConcurrentDictionary<OrderId, Order> _orders = new();

    public Task<IReadOnlyCollection<Order>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyCollection<Order>>(_orders.Values.ToList());

    public Task<Order?> GetByIdAsync(OrderId id, CancellationToken cancellationToken = default)
    {
        _orders.TryGetValue(id, out var order);

        return Task.FromResult(order);
    }

    public Task<Order> CreateAsync(
        UserId userId,
        IReadOnlyCollection<OrderItem> items,
        CancellationToken cancellationToken = default)
    {
        var order = Order.Create(userId, items);

        _orders[order.Id] = order;

        return Task.FromResult(order);
    }

    public Task<Order?> UpdateAsync(
        OrderId id,
        OrderStatus status,
        IReadOnlyCollection<OrderItem> items,
        CancellationToken cancellationToken = default)
    {
        if (!_orders.TryGetValue(id, out var existing))
        {
            return Task.FromResult<Order?>(null);
        }

        var updated = existing with
        {
            Status = status,
            Items = items
        };

        _orders[id] = updated;

        return Task.FromResult<Order?>(updated);
    }

    public Task<bool> DeleteAsync(OrderId id, CancellationToken cancellationToken = default)
    {
        var removed = _orders.TryRemove(id, out _);

        return Task.FromResult(removed);
    }
}
