using System;
using Inventory.Domain.ValueObjects;

namespace Inventory.Domain.Exceptions;

public class InsufficientStockException : Exception
{
    public Sku ProductSku { get; }
    public int Requested { get; }
    public int Available { get; }

    public InsufficientStockException(Sku sku, int requested, int available)
        : base($"Insufficient stock for SKU '{sku}': requested={requested}, available={available}")
    {
        ProductSku = sku;
        Requested = requested;
        Available = available;
    }
}
