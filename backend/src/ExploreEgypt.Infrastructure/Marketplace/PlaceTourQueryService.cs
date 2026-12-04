using ExploreEgypt.Application.Features.Marketplace.DTOs;
using ExploreEgypt.Application.Features.Marketplace.Interfaces;
using ExploreEgypt.Domain.Entities.Booking;
using ExploreEgypt.Domain.Entities.Marketplace;
using ExploreEgypt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ExploreEgypt.Infrastructure.Marketplace;

/// <summary>Reads published tour departures that have seats available.</summary>
public sealed class PlaceTourQueryService : IPlaceTourQueryService
{
    private readonly ExploreEgyptDbContext _dbContext;

    /// <summary>Creates the query service.</summary>
    /// <param name="dbContext">Database context used to read places and tours.</param>
    public PlaceTourQueryService(ExploreEgyptDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PlaceAvailableTourResponse>?> GetAvailableToursForPlaceAsync(
        Guid placeId,
        CancellationToken cancellationToken)
    {
        var placeIsPublished = await _dbContext.Places
            .AnyAsync(place => place.PlaceId == placeId && place.IsPublished, cancellationToken);

        if (!placeIsPublished)
        {
            return null;
        }

        var now = DateTime.UtcNow;
        var departures = await _dbContext.Departures
            .AsNoTracking()
            .Where(departure =>
                departure.Tour.IsPublished &&
                departure.Tour.Company.VerificationStatus == CompanyVerificationStatus.Approved &&
                departure.Tour.Stops.Any(stop => stop.PlaceId == placeId) &&
                departure.Status == DepartureStatus.Open &&
                departure.StartAt > now)
            .Select(departure => new
            {
                departure.TourId,
                departure.DepartureId,
                departure.Tour.Title,
                departure.Tour.Description,
                CompanyName = departure.Tour.Company.Name,
                departure.StartAt,
                departure.EndAt,
                departure.Tour.DurationDays,
                departure.Tour.PricePerPerson,
                departure.Tour.Currency,
                departure.Capacity,
                BookedSeats = departure.Bookings
                    .Where(booking =>
                        booking.Status == BookingStatus.Pending ||
                        booking.Status == BookingStatus.Confirmed)
                    .Sum(booking => (int?)booking.ParticipantCount) ?? 0
            })
            .Where(departure => departure.Capacity > departure.BookedSeats)
            .OrderBy(departure => departure.StartAt)
            .ToListAsync(cancellationToken);

        return departures
            .Select(departure => new PlaceAvailableTourResponse
            {
                TourId = departure.TourId,
                DepartureId = departure.DepartureId,
                Title = departure.Title,
                Description = departure.Description,
                CompanyName = departure.CompanyName,
                StartAt = departure.StartAt,
                EndAt = departure.EndAt,
                DurationDays = departure.DurationDays,
                PricePerPerson = departure.PricePerPerson,
                Currency = departure.Currency,
                AvailableSeats = departure.Capacity - departure.BookedSeats
            })
            .ToArray();
    }
}
