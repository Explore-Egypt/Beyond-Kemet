using ExploreEgypt.Application.Features.Marketplace.DTOs;

namespace ExploreEgypt.Application.Features.Marketplace.Interfaces;

/// <summary>Queries public, bookable tour departures associated with a place.</summary>
public interface IPlaceTourQueryService
{
    /// <summary>Gets upcoming departures that visit a published place.</summary>
    /// <param name="placeId">Unique identifier of the place.</param>
    /// <param name="cancellationToken">Token used to cancel the database query.</param>
    /// <returns>Null when the place is not public; otherwise available departures.</returns>
    Task<IReadOnlyList<PlaceAvailableTourResponse>?> GetAvailableToursForPlaceAsync(
        Guid placeId,
        CancellationToken cancellationToken);
}
