using ExploreEgypt.Application.Features.Places.DTOs;

namespace ExploreEgypt.Application.Features.Places.Interfaces;

/// <summary>Defines query and management operations for the place catalog.</summary>
public interface IPlaceCatalogService
{
    /// <summary>Gets governorates for place-search filters.</summary>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>Governorates ordered by name.</returns>
    Task<IReadOnlyList<GovernorateLookupResponse>> GetGovernoratesAsync(
        CancellationToken cancellationToken = default);

    /// <summary>Creates a governorate unless its name is already in use.</summary>
    /// <param name="request">The governorate name and description.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created governorate, or <see langword="null"/> if the name exists.</returns>
    Task<GovernorateResponse?> CreateGovernorateAsync(
        GovernorateRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Updates a governorate's name and description.</summary>
    /// <param name="governorateId">Identifier of the governorate to update.</param>
    /// <param name="request">Replacement governorate name and description.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    Task<GovernorateUpdateStatus> UpdateGovernorateAsync(
        int governorateId,
        GovernorateRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes a governorate that is not referenced by places.</summary>
    /// <param name="governorateId">Identifier of the governorate to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the delete operation.</returns>
    Task<GovernorateDeleteStatus> DeleteGovernorateAsync(
        int governorateId,
        CancellationToken cancellationToken = default);

    /// <summary>Gets facility types ordered by name.</summary>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>The available facility types.</returns>
    Task<IReadOnlyList<FacilityTypeResponse>> GetFacilityTypesAsync(
        CancellationToken cancellationToken = default);

    /// <summary>Creates a facility type unless its name is already in use.</summary>
    /// <param name="request">The facility type name and description.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created facility type, or <see langword="null"/> if its name exists.</returns>
    Task<FacilityTypeResponse?> CreateFacilityTypeAsync(
        FacilityTypeRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Updates a facility type's name and description.</summary>
    /// <param name="facilityTypeId">Identifier of the facility type to update.</param>
    /// <param name="request">Replacement facility type name and description.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    Task<FacilityTypeUpdateStatus> UpdateFacilityTypeAsync(
        int facilityTypeId,
        FacilityTypeRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes a facility type that no facilities use.</summary>
    /// <param name="facilityTypeId">Identifier of the facility type to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the delete operation.</returns>
    Task<FacilityTypeDeleteStatus> DeleteFacilityTypeAsync(
        int facilityTypeId,
        CancellationToken cancellationToken = default);

    /// <summary>Gets facilities, optionally filtered by facility type.</summary>
    /// <param name="facilityTypeId">Optional facility type filter.</param>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>The matching facilities.</returns>
    Task<IReadOnlyList<FacilityResponse>> GetFacilitiesAsync(
        int? facilityTypeId = null,
        CancellationToken cancellationToken = default);

    /// <summary>Creates a facility after validating its facility type.</summary>
    /// <param name="request">The facility name, type, address, and coordinates.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created facility, or <see langword="null"/> if its type is missing.</returns>
    Task<FacilityResponse?> CreateFacilityAsync(
        FacilityRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Updates a facility after validating its facility type.</summary>
    /// <param name="facilityId">Identifier of the facility to update.</param>
    /// <param name="request">Replacement facility information.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    Task<FacilityUpdateStatus> UpdateFacilityAsync(
        Guid facilityId,
        FacilityRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes a facility that is not linked to any places.</summary>
    /// <param name="facilityId">Identifier of the facility to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the delete operation.</returns>
    Task<FacilityDeleteStatus> DeleteFacilityAsync(
        Guid facilityId,
        CancellationToken cancellationToken = default);

    /// <summary>Gets facilities linked to a place.</summary>
    /// <param name="placeId">Identifier of the place.</param>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>The links, or <see langword="null"/> if the place does not exist.</returns>
    Task<IReadOnlyList<PlaceFacilityResponse>?> GetPlaceFacilitiesAsync(
        Guid placeId,
        CancellationToken cancellationToken = default);

    /// <summary>Links a facility to a place with an optional distance.</summary>
    /// <param name="placeId">Identifier of the place.</param>
    /// <param name="request">The facility identifier and optional distance.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The result and created link, if successful.</returns>
    Task<AddPlaceFacilityResult> AddPlaceFacilityAsync(
        Guid placeId,
        PlaceFacilityRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Updates the distance for an existing place-facility link.</summary>
    /// <param name="placeId">Identifier of the place.</param>
    /// <param name="facilityId">Identifier of the linked facility.</param>
    /// <param name="distanceKm">Replacement distance, or <see langword="null"/> if unknown.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    Task<PlaceFacilityUpdateStatus> UpdatePlaceFacilityAsync(
        Guid placeId,
        Guid facilityId,
        decimal? distanceKm,
        CancellationToken cancellationToken = default);

    /// <summary>Removes a facility link from a place.</summary>
    /// <param name="placeId">Identifier of the place.</param>
    /// <param name="facilityId">Identifier of the linked facility.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns><see langword="true"/> if the link was removed; otherwise, <see langword="false"/>.</returns>
    Task<bool> DeletePlaceFacilityAsync(
        Guid placeId,
        Guid facilityId,
        CancellationToken cancellationToken = default);

    /// <summary>Gets categories for place-search filters.</summary>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>Categories ordered by name.</returns>
    Task<IReadOnlyList<CategoryLookupResponse>> GetCategoriesAsync(
        CancellationToken cancellationToken = default);

    /// <summary>Creates a category and validates its optional parent category.</summary>
    /// <param name="request">The category name, description, and optional parent identifier.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created category, or <see langword="null"/> if the parent is invalid.</returns>
    Task<CategoryManagementResponse?> CreateCategoryAsync(
        CategoryRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Updates a category and validates its parent relationship.</summary>
    /// <param name="categoryId">Identifier of the category to update.</param>
    /// <param name="request">Replacement category name, description, and parent identifier.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    Task<CategoryUpdateStatus> UpdateCategoryAsync(
        int categoryId,
        CategoryRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes a category that has no places or child categories.</summary>
    /// <param name="categoryId">Identifier of the category to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the delete operation.</returns>
    Task<CategoryDeleteStatus> DeleteCategoryAsync(
        int categoryId,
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

    /// <summary>Searches all places for administrator management, including drafts.</summary>
    /// <param name="search">Optional text filter for place names, descriptions, and addresses.</param>
    /// <param name="governorateId">Optional governorate filter.</param>
    /// <param name="categoryId">Optional category filter.</param>
    /// <param name="isPublished">Optional publication-state filter.</param>
    /// <param name="page">One-based page number.</param>
    /// <param name="pageSize">Number of results requested per page.</param>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>A page of administrator place results.</returns>
    Task<PlaceManagementPageResponse> SearchPlacesForManagementAsync(
        string? search,
        int? governorateId,
        int? categoryId,
        bool? isPublished,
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

    /// <summary>Updates the editable fields of an existing place.</summary>
    /// <param name="placeId">Identifier of the place to update.</param>
    /// <param name="request">The replacement values for editable place fields.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    Task<UpdatePlaceStatus> UpdatePlaceAsync(
        Guid placeId,
        UpdatePlaceRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Sets whether a place is visible in the public catalog.</summary>
    /// <param name="placeId">Identifier of the place.</param>
    /// <param name="isPublished">Whether the place should be published.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the publication-state operation.</returns>
    Task<PlacePublicationStatus> SetPlacePublishedAsync(
        Guid placeId,
        bool isPublished,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes a place only when no external records reference it.</summary>
    /// <param name="placeId">Identifier of the place to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the delete operation.</returns>
    Task<PlaceDeleteStatus> DeletePlaceAsync(
        Guid placeId,
        CancellationToken cancellationToken = default);

    /// <summary>Attaches an image URL and display information to a place.</summary>
    /// <param name="placeId">Identifier of the place receiving the image.</param>
    /// <param name="request">Image URL, accessibility text, and display settings.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created image, or <see langword="null"/> if the place does not exist.</returns>
    Task<AddPlaceImageResponse?> AddPlaceImageAsync(
        Guid placeId,
        AddPlaceImageRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Updates an image attached to a place.</summary>
    /// <param name="placeId">Identifier of the place that owns the image.</param>
    /// <param name="placeImageId">Identifier of the image to update.</param>
    /// <param name="request">Replacement image URL and display settings.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    Task<UpdatePlaceImageStatus> UpdatePlaceImageAsync(
        Guid placeId,
        Guid placeImageId,
        UpdatePlaceImageRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes an image attached to a place.</summary>
    /// <param name="placeId">Identifier of the place that owns the image.</param>
    /// <param name="placeImageId">Identifier of the image to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns><see langword="true"/> if the image was deleted; otherwise, <see langword="false"/>.</returns>
    Task<bool> DeletePlaceImageAsync(
        Guid placeId,
        Guid placeImageId,
        CancellationToken cancellationToken = default);

    /// <summary>Adds a fee to an existing place.</summary>
    /// <param name="placeId">Identifier of the place receiving the fee.</param>
    /// <param name="request">Fee name, amount, currency, dates, and active state.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created fee, or <see langword="null"/> if the place does not exist.</returns>
    Task<CreatePlaceFeeResponse?> AddPlaceFeeAsync(
        Guid placeId,
        PlaceFeeRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Replaces the editable values of a fee belonging to a place.</summary>
    /// <param name="placeId">Identifier of the place that owns the fee.</param>
    /// <param name="placeFeeId">Identifier of the fee to update.</param>
    /// <param name="request">Replacement fee name, amount, currency, dates, and state.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    Task<UpdatePlaceFeeStatus> UpdatePlaceFeeAsync(
        Guid placeId,
        Guid placeFeeId,
        PlaceFeeRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes a fee belonging to a place.</summary>
    /// <param name="placeId">Identifier of the place that owns the fee.</param>
    /// <param name="placeFeeId">Identifier of the fee to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns><see langword="true"/> if the fee was deleted; otherwise, <see langword="false"/>.</returns>
    Task<bool> DeletePlaceFeeAsync(
        Guid placeId,
        Guid placeFeeId,
        CancellationToken cancellationToken = default);
}
