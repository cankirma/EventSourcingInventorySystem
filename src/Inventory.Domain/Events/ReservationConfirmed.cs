using Inventory.Domain.ValueObjects;

namespace Inventory.Domain.Events;

public sealed record ReservationConfirmed(Sku Sku, ReservationId ReservationId, int Amount);
