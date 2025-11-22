using Sample.Services.Orders.Domain.ValueObjects;

namespace Sample.Services.Orders.Domain.Returns;

public sealed record class ReturnItem(ProductId ProductId, int Quantity)
{
    public static ReturnItem Create(ProductId productId, int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");
        }

        return new ReturnItem(productId, quantity);
    }
}
