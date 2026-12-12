using ExploreEgypt.Mvc.Models.Places;

namespace ExploreEgypt.Mvc.Services;

/// <summary>Reads published place data from the Explore Egypt API.</summary>
public interface IPlacesApiClient
{
    /// <summary>Searches published places and gets one page of results.</summary>
    /// <param name="search">Optional text to search for in place names, descriptions, and addresses.</param>
    /// <param name="page">One-based page number.</param>
    /// <param name="cancellationToken">Token used to cancel the outgoing HTTP request.</param>
    /// <returns>A page of published places.</returns>
    Task<PlaceSearchPageViewModel> GetPublishedPlacesAsync(
        string? search,
        int? governorateId,
        int? categoryId,
        bool? isHiddenGem,
        int page,
        CancellationToken cancellationToken);

    /// <summary>Gets the public governorate and category choices for catalog filters.</summary>
    /// <param name="cancellationToken">Token used to cancel the outgoing HTTP requests.</param>
    /// <returns>Filter choices returned by the API.</returns>
    Task<(IReadOnlyList<CatalogFilterOptionViewModel> Governorates,
        IReadOnlyList<CatalogFilterOptionViewModel> Categories)> GetCatalogFiltersAsync(
        CancellationToken cancellationToken);

    /// <summary>Gets the public details for one published place.</summary>
    /// <param name="placeId">Unique identifier of the place.</param>
    /// <param name="cancellationToken">Token used to cancel the outgoing HTTP request.</param>
    /// <returns>The place details, or null when the place is not found.</returns>
    Task<PlaceDetailsViewModel?> GetPublishedPlaceAsync(
        Guid placeId,
        CancellationToken cancellationToken);

    /// <summary>Gets upcoming tour departures that have seats for a published place.</summary>
    /// <param name="placeId">Unique identifier of the place.</param>
    /// <param name="cancellationToken">Token used to cancel the outgoing HTTP request.</param>
    /// <returns>Available tour departures.</returns>
    Task<IReadOnlyList<PlaceTourViewModel>> GetAvailableToursAsync(
        Guid placeId,
        CancellationToken cancellationToken);
}
