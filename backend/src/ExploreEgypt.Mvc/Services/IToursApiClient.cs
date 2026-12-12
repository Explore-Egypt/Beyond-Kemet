using ExploreEgypt.Mvc.Models.Tours;

namespace ExploreEgypt.Mvc.Services;

/// <summary>Reads published tours and their public itinerary information from the API.</summary>
public interface IToursApiClient
{
    /// <summary>Gets tours currently published for travelers.</summary>
    /// <param name="cancellationToken">Token used to cancel the request.</param>
    /// <returns>Published tours.</returns>
    Task<IReadOnlyList<PublicTourViewModel>> GetPublishedToursAsync(
        CancellationToken cancellationToken);

    /// <summary>Searches future tour departures across companies.</summary>
    Task<IReadOnlyList<PublicTourOfferViewModel>> SearchPublicTourOffersAsync(
        TourSearchFilters filters,
        CancellationToken cancellationToken);

    /// <summary>Gets a published tour with stops and upcoming departures.</summary>
    /// <param name="tourId">Unique tour identifier.</param>
    /// <param name="cancellationToken">Token used to cancel the request.</param>
    /// <returns>Tour details, or null when the tour does not exist.</returns>
    Task<TourDetailsPageViewModel?> GetPublishedTourAsync(
        Guid tourId,
        CancellationToken cancellationToken);
}
