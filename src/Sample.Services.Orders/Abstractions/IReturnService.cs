using Sample.Services.Orders.Domain.Returns;
using Sample.Services.Orders.Domain.ValueObjects;

namespace Sample.Services.Orders.Abstractions;

public interface IReturnService
{
    Task<IEnumerable<ReturnRequest>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ReturnRequest?> GetByIdAsync(ReturnId id, CancellationToken cancellationToken = default);
    Task<ReturnRequest> CreateAsync(OrderId orderId, IReadOnlyCollection<ReturnItem> items, string reason, CancellationToken cancellationToken = default);
    Task<ReturnRequest?> UpdateAsync(ReturnId id, ReturnStatus status, string? reason, IReadOnlyCollection<ReturnItem> items, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(ReturnId id, CancellationToken cancellationToken = default);
}
