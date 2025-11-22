using Sample.Services.Orders.Domain.ValueObjects;

namespace Sample.Services.Orders.Domain.Orders;

public sealed record class OrderItem(ProductId ProductId, string ProductName, int Quantity, decimal UnitPrice)
{
    public decimal LineTotal => Quantity * UnitPrice;

    public static OrderItem Create(ProductId productId, string productName, int quantity, decimal unitPrice)
    {
        if (string.IsNullOrWhiteSpace(productName))
        {
            throw new ArgumentException("Product name is required.", nameof(productName));
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");
        }

        if (unitPrice < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "Unit price cannot be negative.");
        }

        return new OrderItem(productId, productName.Trim(), quantity, unitPrice);
    }
}
