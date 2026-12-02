using ExploreEgypt.Application.Features.Places.DTOs;

namespace ExploreEgypt.Application.Features.Places.Interfaces;

/// <summary>Defines read operations for public place-catalog endpoints.</summary>
public interface IPlaceCatalogService
{
    /// <summary>Gets governorates for place-search filters.</summary>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>Governorates ordered by name.</returns>
    Task<IReadOnlyList<GovernorateLookupResponse>> GetGovernoratesAsync(
        CancellationToken cancellationToken = default);

    /// <summary>Gets categories for place-search filters.</summary>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>Categories ordered by name.</returns>
    Task<IReadOnlyList<CategoryLookupResponse>> GetCategoriesAsync(
        CancellationToken cancellationToken = default);

    /// <summary>Searches published places using optional filters and pagination.</summary>
    /// <param name="search">Text to match against place names, descriptions, or addresses.</param>
    /// <param name="governorateId">Optional governorate identifier.</param>
    /// <param name="categoryId">Optional category identifier.</param>
    /// <param name="isHiddenGem">Optional hidden-gem filter.</param>
    /// <param name="page">One-based page number.</param>
    /// <param name="pageSize">Number of results requested per page.</param>
    /// <param name="cancellationToken">Token used to cancel database queries.</param>
    /// <returns>A page of places and pagination metadata.</returns>
    Task<PlaceSearchPageResponse> SearchPublishedPlacesAsync(
        string? search,
        int? governorateId,
        int? categoryId,
        bool? isHiddenGem,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>Gets public details for one published place.</summary>
    /// <param name="placeId">Unique identifier of the place.</param>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>The place details, or <see langword="null"/> if missing or unpublished.</returns>
    Task<PlaceDetailsResponse?> GetPublishedPlaceByIdAsync(
        Guid placeId,
        CancellationToken cancellationToken = default);

    /// <summary>Creates an unpublished place draft.</summary>
    /// <param name="request">The place information to save.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The identifier and publication state of the new place.</returns>
    Task<CreatePlaceResponse?> CreatePlaceAsync(
        CreatePlaceRequest request,
        CancellationToken cancellationToken = default);
}
