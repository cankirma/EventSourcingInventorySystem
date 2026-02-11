using System;

namespace Inventory.Domain.ValueObjects;

public readonly record struct Quantity
{
    public int Value { get; }

    public Quantity(int value)
    {
        if (value < 0)
            throw new ArgumentOutOfRangeException(nameof(value), "Quantity cannot be negative.");

        Value = value;
    }

    public static Quantity Zero => new Quantity(0);

    public Quantity Add(Quantity other) => new Quantity(checked(Value + other.Value));

    public Quantity Subtract(Quantity other)
    {
        if (other.Value > Value)
            throw new InvalidOperationException("Resulting quantity would be negative.");
        return new Quantity(Value - other.Value);
    }

    public override string ToString() => Value.ToString();
}
