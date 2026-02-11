using Inventory.Domain.ValueObjects;

namespace Inventory.Domain.Events;

public sealed record StockRemoved(Sku Sku, int Amount);
