using Inventory.Domain.ValueObjects;

namespace Inventory.Domain.Events;

public sealed record ProductCreated(Sku Sku, string Name, int InitialStock);
