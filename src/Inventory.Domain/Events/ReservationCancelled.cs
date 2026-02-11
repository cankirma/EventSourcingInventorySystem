using Inventory.Domain.ValueObjects;

namespace Inventory.Domain.Events;

public sealed record ReservationCancelled(Sku Sku, ReservationId ReservationId, int Amount);
