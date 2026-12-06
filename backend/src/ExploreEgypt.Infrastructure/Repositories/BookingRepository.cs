using System;
using System.Collections.Generic;
using System.Text;

using ExploreEgypt.Application.Features.Bookings.Interfaces;
using ExploreEgypt.Domain.Entities.Booking;
using ExploreEgypt.Domain.Entities.Marketplace;
using ExploreEgypt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ExploreEgypt.Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly ExploreEgyptDbContext _dbContext;

    public BookingRepository(ExploreEgyptDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Booking?> GetByIdAsync(
        Guid bookingId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Bookings
            .FirstOrDefaultAsync(
                booking => booking.BookingId == bookingId,
                cancellationToken);
    }

    public async Task<ICollection<Booking>> GetByTravelerIdAsync(
        Guid travelerId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Bookings
            .AsNoTracking()
            .Where(booking => booking.TravelerId == travelerId)
            .OrderByDescending(booking => booking.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        Booking booking,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.Bookings.AddAsync(booking, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }


    /// <summary>
    /// Retrieves a departure with its associated tour.
    /// </summary>
    /// <param name="departureId">The unique identifier of the departure.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The departure with its tour, or null if it does not exist.</returns>

    public async Task<Departure?> GetDepartureWithTourAsync(Guid departureId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Departures
         .Include(departure => departure.Tour)
         .FirstOrDefaultAsync(
             departure => departure.DepartureId == departureId,
             cancellationToken);
    }
}

