using System;
using System.Collections.Generic;
using Inventory.Domain.Events;
using Inventory.Domain.Exceptions;
using Inventory.Domain.ValueObjects;

namespace Inventory.Domain.Aggregates;

public class Product
{
    public Sku Sku { get; private set; }
    public string Name { get; private set; }
    public Quantity Stock { get; private set; }
    public bool IsActive { get; private set; } = true;

    private readonly List<object> _domainEvents = new();
    public IReadOnlyCollection<object> DomainEvents => _domainEvents.AsReadOnly();

    private Product()
    {
        // Initialize non-nullable properties for serializers/ORMs that require a parameterless ctor
        Sku = new Sku("__uninitialized__");
        Name = string.Empty;
        Stock = Quantity.Zero;
    }

    public static Product Create(Sku sku, string name, Quantity initialStock)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name cannot be empty.", nameof(name));

        var product = new Product
        {
            Sku = sku,
            Name = name.Trim(),
            Stock = initialStock
        };

        product._domainEvents.Add(new ProductCreated(sku, product.Name, initialStock.Value));

        return product;
    }

    public void AddStock(Quantity amount)
    {
        if (amount.Value <= 0)
            throw new ArgumentException("Amount to add must be positive.", nameof(amount));

        Stock = Stock.Add(amount);
        _domainEvents.Add(new StockAdded(Sku, amount.Value));
    }

    public void RemoveStock(Quantity amount)
    {
        if (amount.Value <= 0)
            throw new ArgumentException("Amount to remove must be positive.", nameof(amount));

        if (amount.Value > Stock.Value)
            throw new InsufficientStockException(Sku, amount.Value, Stock.Value);

        Stock = Stock.Subtract(amount);
        _domainEvents.Add(new StockRemoved(Sku, amount.Value));
    }

    public void Reserve(ReservationId reservationId, Quantity amount)
    {
        if (!IsActive)
            throw new ProductDeactivatedException(Sku);

        if (amount.Value <= 0)
            throw new ArgumentException("Reservation amount must be positive.", nameof(amount));

        if (amount.Value > Stock.Value)
            throw new InsufficientStockException(Sku, amount.Value, Stock.Value);

        Stock = Stock.Subtract(amount);
        _domainEvents.Add(new StockReserved(Sku, reservationId, amount.Value));
    }

    public void ConfirmReservation(ReservationId reservationId, Quantity amount)
    {
        _domainEvents.Add(new ReservationConfirmed(Sku, reservationId, amount.Value));
    }

    public void CancelReservation(ReservationId reservationId, Quantity amount)
    {
        Stock = Stock.Add(amount);
        _domainEvents.Add(new ReservationCancelled(Sku, reservationId, amount.Value));
    }

    public void ExpireReservation(ReservationId reservationId, Quantity amount)
    {
        Stock = Stock.Add(amount);
        _domainEvents.Add(new ReservationExpired(Sku, reservationId, amount.Value));
    }

    public void Deactivate(string reason)
    {
        IsActive = false;
        _domainEvents.Add(new ProductDeactivated(Sku, reason));
    }

    public void ClearDomainEvents() => _domainEvents.Clear();
}
