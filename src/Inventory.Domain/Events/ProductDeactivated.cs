using Inventory.Domain.ValueObjects;

namespace Inventory.Domain.Events;

public sealed record ProductDeactivated(Sku Sku, string Reason);
