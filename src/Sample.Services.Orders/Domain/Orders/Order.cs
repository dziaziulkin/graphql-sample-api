using Sample.Services.Orders.Domain.ValueObjects;

namespace Sample.Services.Orders.Domain.Orders;

public sealed record class Order(
    OrderId Id,
    UserId UserId,
    DateTime CreatedAt,
    OrderStatus Status,
    IReadOnlyCollection<OrderItem> Items)
{
    public decimal Total => Items.Sum(item => item.LineTotal);

    public static Order Create(UserId userId, IReadOnlyCollection<OrderItem> items)
    {
        if (items.Count == 0)
        {
            throw new ArgumentException("An order must contain at least one item.", nameof(items));
        }

        return new Order(OrderId.New(), userId, DateTime.UtcNow, OrderStatus.Pending, items);
    }
}
