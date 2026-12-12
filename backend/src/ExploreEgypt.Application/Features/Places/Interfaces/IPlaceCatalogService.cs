using ExploreEgypt.Application.Common.Results;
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
    /// <returns>The created governorate, or a failure result if the name exists.</returns>
    Task<Result<GovernorateResponse>> CreateGovernorateAsync(
        GovernorateRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Updates a governorate's name and description.</summary>
    /// <param name="governorateId">Identifier of the governorate to update.</param>
    /// <param name="request">Replacement governorate name and description.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    Task<Result<bool>> UpdateGovernorateAsync(
        int governorateId,
        GovernorateRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes a governorate that is not referenced by places.</summary>
    /// <param name="governorateId">Identifier of the governorate to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the delete operation.</returns>
    Task<Result<bool>> DeleteGovernorateAsync(
        int governorateId,
        CancellationToken cancellationToken = default);

    /// <summary>Gets categories for place-search filters.</summary>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>Categories ordered by name.</returns>
    Task<IReadOnlyList<CategoryLookupResponse>> GetCategoriesAsync(
        CancellationToken cancellationToken = default);

    /// <summary>Creates a category and validates its optional parent category.</summary>
    /// <param name="request">The category name, description, and optional parent identifier.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created category, or a failure result if the parent is invalid.</returns>
    Task<Result<CategoryManagementResponse>> CreateCategoryAsync(
        CategoryRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Updates a category and validates its parent relationship.</summary>
    /// <param name="categoryId">Identifier of the category to update.</param>
    /// <param name="request">Replacement category name, description, and parent identifier.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    Task<Result<bool>> UpdateCategoryAsync(
        int categoryId,
        CategoryRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes a category that has no places or child categories.</summary>
    /// <param name="categoryId">Identifier of the category to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the delete operation.</returns>
    Task<Result<bool>> DeleteCategoryAsync(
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

    /// <summary>Gets editable place details, including unpublished places, for an administrator.</summary>
    Task<PlaceManagementDetailsResponse?> GetPlaceForManagementAsync(
        Guid placeId,
        CancellationToken cancellationToken = default);

    /// <summary>Gets the most recently published places with a tracked publication time.</summary>
    /// <param name="take">Maximum number of places to return.</param>
    /// <param name="cancellationToken">Token used to cancel the database query.</param>
    /// <returns>Published places ordered by publication time, newest first.</returns>
    Task<IReadOnlyList<PlaceManagementListItemResponse>> GetRecentlyPublishedPlacesAsync(
        int take,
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
    Task<Result<CreatePlaceResponse>> CreatePlaceAsync(
        CreatePlaceRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Updates the editable fields of an existing place.</summary>
    /// <param name="placeId">Identifier of the place to update.</param>
    /// <param name="request">The replacement values for editable place fields.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    Task<Result<bool>> UpdatePlaceAsync(
        Guid placeId,
        UpdatePlaceRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Sets whether a place is visible in the public catalog.</summary>
    /// <param name="placeId">Identifier of the place.</param>
    /// <param name="isPublished">Whether the place should be published.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the publication-state operation.</returns>
    Task<Result<bool>> SetPlacePublishedAsync(
        Guid placeId,
        bool isPublished,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes a place only when no external records reference it.</summary>
    /// <param name="placeId">Identifier of the place to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the delete operation.</returns>
    Task<Result<bool>> DeletePlaceAsync(
        Guid placeId,
        CancellationToken cancellationToken = default);

    /// <summary>Attaches an image URL and display information to a place.</summary>
    /// <param name="placeId">Identifier of the place receiving the image.</param>
    /// <param name="request">Image URL, accessibility text, and display settings.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created image, or a failure result if the place does not exist.</returns>
    Task<Result<AddPlaceImageResponse>> AddPlaceImageAsync(
        Guid placeId,
        AddPlaceImageRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Updates an image attached to a place.</summary>
    /// <param name="placeId">Identifier of the place that owns the image.</param>
    /// <param name="placeImageId">Identifier of the image to update.</param>
    /// <param name="request">Replacement image URL and display settings.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    Task<Result<bool>> UpdatePlaceImageAsync(
        Guid placeId,
        Guid placeImageId,
        UpdatePlaceImageRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes an image attached to a place.</summary>
    /// <param name="placeId">Identifier of the place that owns the image.</param>
    /// <param name="placeImageId">Identifier of the image to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the delete operation.</returns>
    Task<Result<bool>> DeletePlaceImageAsync(
        Guid placeId,
        Guid placeImageId,
        CancellationToken cancellationToken = default);
}
