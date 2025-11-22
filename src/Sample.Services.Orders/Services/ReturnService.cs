using System.Collections.Concurrent;
using Sample.Services.Orders.Abstractions;
using Sample.Services.Orders.Domain.Returns;
using Sample.Services.Orders.Domain.ValueObjects;

namespace Sample.Services.Orders.Services;

public sealed class ReturnService : IReturnService
{
    private readonly ConcurrentDictionary<ReturnId, ReturnRequest> _returns = new();
    private readonly IOrderService _orderService;

    public ReturnService(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public Task<IEnumerable<ReturnRequest>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IEnumerable<ReturnRequest>>(_returns.Values.ToList());

    public Task<ReturnRequest?> GetByIdAsync(ReturnId id, CancellationToken cancellationToken = default)
    {
        _returns.TryGetValue(id, out var request);
        return Task.FromResult(request);
    }

    public async Task<ReturnRequest> CreateAsync(
        OrderId orderId,
        IReadOnlyCollection<ReturnItem> items,
        string reason,
        CancellationToken cancellationToken = default)
    {
        var order = await _orderService.GetByIdAsync(orderId, cancellationToken);

        if (order is null)
        {
            throw new InvalidOperationException($"Order '{orderId}' does not exist.");
        }

        var request = ReturnRequest.Create(orderId, items, reason);
        _returns[request.Id] = request;
        return request;
    }

    public Task<ReturnRequest?> UpdateAsync(
        ReturnId id,
        ReturnStatus status,
        string? reason,
        IReadOnlyCollection<ReturnItem> items,
        CancellationToken cancellationToken = default)
    {
        if (!_returns.TryGetValue(id, out var existing))
        {
            return Task.FromResult<ReturnRequest?>(null);
        }

        var updated = existing with
        {
            Status = status,
            Reason = string.IsNullOrWhiteSpace(reason) ? existing.Reason : reason.Trim(),
            Items = items
        };

        _returns[id] = updated;

        return Task.FromResult<ReturnRequest?>(updated);
    }

    public Task<bool> DeleteAsync(ReturnId id, CancellationToken cancellationToken = default)
    {
        var removed = _returns.TryRemove(id, out _);

        return Task.FromResult(removed);
    }
}
