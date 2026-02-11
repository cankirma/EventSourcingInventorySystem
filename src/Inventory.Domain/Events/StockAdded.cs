using Inventory.Domain.ValueObjects;

namespace Inventory.Domain.Events;

public sealed record StockAdded(Sku Sku, int Amount);
