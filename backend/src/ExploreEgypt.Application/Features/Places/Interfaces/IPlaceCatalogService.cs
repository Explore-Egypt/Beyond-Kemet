using ExploreEgypt.Application.Features.Places.DTOs;

namespace ExploreEgypt.Application.Features.Places.Interfaces;

public interface IPlaceCatalogService
{
    Task<IReadOnlyList<GovernorateLookupResponse>> GetGovernoratesAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CategoryLookupResponse>> GetCategoriesAsync(
        CancellationToken cancellationToken = default);

    Task<PlaceSearchPageResponse> SearchPublishedPlacesAsync(
        string? search,
        int? governorateId,
        int? categoryId,
        bool? isHiddenGem,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<PlaceDetailsResponse?> GetPublishedPlaceByIdAsync(
        Guid placeId,
        CancellationToken cancellationToken = default);
}
