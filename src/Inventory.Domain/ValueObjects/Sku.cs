using System;

namespace Inventory.Domain.ValueObjects;

public sealed record Sku
{
    public string Value { get; }

    public Sku(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("SKU cannot be null or empty.", nameof(value));

        Value = value.Trim();
    }

    public override string ToString() => Value;

    public static implicit operator string(Sku s) => s.Value;

    public static Sku From(string value) => new Sku(value);
}
