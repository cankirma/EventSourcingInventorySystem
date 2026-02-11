using Inventory.Domain.ValueObjects;

namespace Inventory.Domain.Events;

public sealed record StockReserved(Sku Sku, ReservationId ReservationId, int Amount);
