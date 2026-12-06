using ExploreEgypt.Domain.Entities.Marketplace;
using System;
using System.Collections.Generic;
using System.Text;
using BookingEntity = ExploreEgypt.Domain.Entities.Booking.Booking;
namespace ExploreEgypt.Application.Features.Bookings.Interfaces;

public interface IBookingRepository
{
    Task<BookingEntity?> GetByIdAsync(
        Guid bookingId,
        CancellationToken cancellationToken = default);

    Task<ICollection<BookingEntity>> GetByTravelerIdAsync(
        Guid travelerId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        BookingEntity booking,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves a departure with its associated tour.
    /// </summary>
    /// <param name="departureId">The unique identifier of the departure.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The departure with its tour, or null if it does not exist.</returns>
    Task<Departure?> GetDepartureWithTourAsync(
        Guid departureId,
        CancellationToken cancellationToken = default);
}