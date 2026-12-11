using ExploreEgypt.Application.Features.PlaceTours.DTOs;

namespace ExploreEgypt.Application.Features.PlaceTours.Interfaces;

/// <summary>Defines public queries for tours associated with published places.</summary>
public interface IPlaceTourQueryService
{
    /// <summary>Gets published tours from approved companies that visit a published place.</summary>
    /// <param name="placeId">The identifier of the place.</param>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>The matching tour summaries, or <see langword="null"/> if the place is missing or unpublished.</returns>
    Task<IReadOnlyList<PlaceTourSummaryResponse>?> GetPublishedToursForPlaceAsync(
        Guid placeId,
        CancellationToken cancellationToken = default);
}
