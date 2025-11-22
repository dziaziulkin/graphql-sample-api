using Sample.Services.Orders.Domain.ValueObjects;

namespace Sample.Services.Orders.Domain.Returns;

public sealed record class ReturnRequest(
    ReturnId Id,
    OrderId OrderId,
    DateTime CreatedAt,
    string Reason,
    ReturnStatus Status,
    IReadOnlyCollection<ReturnItem> Items)
{
    public static ReturnRequest Create(OrderId orderId, IReadOnlyCollection<ReturnItem> items, string reason)
    {
        if (items.Count == 0)
        {
            throw new ArgumentException("A return must contain at least one item.", nameof(items));
        }

        reason = string.IsNullOrWhiteSpace(reason) ? "Unspecified reason" : reason.Trim();

        return new ReturnRequest(ReturnId.New(), orderId, DateTime.UtcNow, reason, ReturnStatus.Requested, items);
    }
}
