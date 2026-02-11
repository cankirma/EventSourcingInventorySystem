using System;

namespace Inventory.Domain.ValueObjects;

public sealed record ReservationId
{
    public Guid Value { get; }

    public ReservationId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("ReservationId cannot be empty.", nameof(value));
        Value = value;
    }

    public static ReservationId NewId() => new ReservationId(Guid.NewGuid());

    public override string ToString() => Value.ToString();

    public static implicit operator Guid(ReservationId id) => id.Value;
}
