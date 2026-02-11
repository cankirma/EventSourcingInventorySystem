using Inventory.Domain.ValueObjects;

namespace Inventory.Domain.Events;

public sealed record ReservationExpired(Sku Sku, ReservationId ReservationId, int Amount);
