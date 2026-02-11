using System;
using Inventory.Domain.ValueObjects;

namespace Inventory.Domain.Exceptions;

public class ReservationNotFoundException : Exception
{
    public ReservationId ReservationId { get; }

    public ReservationNotFoundException(ReservationId reservationId)
        : base($"Reservation not found: {reservationId}")
    {
        ReservationId = reservationId;
    }
}
