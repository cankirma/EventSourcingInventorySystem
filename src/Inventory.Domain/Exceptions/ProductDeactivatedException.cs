using System;
using Inventory.Domain.ValueObjects;

namespace Inventory.Domain.Exceptions;

public class ProductDeactivatedException : Exception
{
    public Sku ProductSku { get; }

    public ProductDeactivatedException(Sku sku)
        : base($"Product with SKU '{sku}' is deactivated and cannot be used.")
    {
        ProductSku = sku;
    }
}
