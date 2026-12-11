using ExploreEgypt.Application.Features.PlaceTours.DTOs;
using ExploreEgypt.Application.Features.PlaceTours.Interfaces;
using ExploreEgypt.Domain.Entities.Marketplace;
using ExploreEgypt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ExploreEgypt.Infrastructure.Features.PlaceTours;

/// <summary>Reads public tour summaries associated with places.</summary>
public sealed class PlaceTourQueryService : IPlaceTourQueryService
{
    private readonly ExploreEgyptDbContext _dbContext;

    /// <summary>Creates the query service.</summary>
    /// <param name="dbContext">Database context used to query places and tours.</param>
    public PlaceTourQueryService(ExploreEgyptDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PlaceTourSummaryResponse>?> GetPublishedToursForPlaceAsync(
        Guid placeId,
        CancellationToken cancellationToken = default)
    {
        var placeIsPublished = await _dbContext.Places
            .AsNoTracking()
            .AnyAsync(
                place => place.PlaceId == placeId && place.IsPublished,
                cancellationToken);

        if (!placeIsPublished)
        {
            return null;
        }

        return await _dbContext.Tours
            .AsNoTracking()
            .Where(tour =>
                tour.IsPublished &&
                tour.Company.VerificationStatus == CompanyVerificationStatus.Approved &&
                tour.Stops.Any(stop => stop.PlaceId == placeId))
            .OrderBy(tour => tour.Title)
            .ThenBy(tour => tour.TourId)
            .Select(tour => new PlaceTourSummaryResponse
            {
                TourId = tour.TourId,
                Title = tour.Title,
                CompanyName = tour.Company.Name,
                Description = tour.Description,
                PricePerPerson = tour.PricePerPerson,
                Currency = tour.Currency,
                DurationDays = tour.DurationDays
            })
            .ToListAsync(cancellationToken);
    }
}
