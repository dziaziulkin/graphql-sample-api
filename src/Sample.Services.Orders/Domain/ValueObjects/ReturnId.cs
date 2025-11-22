namespace Sample.Services.Orders.Domain.ValueObjects;

public readonly record struct ReturnId(Guid Value)
{
    public static ReturnId New() => new(Guid.NewGuid());

    public override string ToString() => Value.ToString();

    public static implicit operator Guid(ReturnId id) => id.Value;
    public static implicit operator ReturnId(Guid value) => new(value);
}
