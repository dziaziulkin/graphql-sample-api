namespace Sample.Services.Orders.Domain.ValueObjects;

public readonly record struct ProductId(string Value)
{
    public override string ToString() => Value;

    public static implicit operator string(ProductId id) => id.Value;
    public static implicit operator ProductId(string value) => new(value);
}
