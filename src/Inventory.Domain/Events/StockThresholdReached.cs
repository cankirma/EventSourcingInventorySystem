using Inventory.Domain.ValueObjects;

namespace Inventory.Domain.Events;

public sealed record StockThresholdReached(Sku Sku, int CurrentStock, int Threshold);
