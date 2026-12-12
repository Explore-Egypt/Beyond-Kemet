using ExploreEgypt.Application.Features.Places.DTOs;
using ExploreEgypt.Application.Features.Places.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

/// <summary>Provides public catalog queries and administrator place-management endpoints.</summary>
[ApiController]
[Route("api/places")]
public sealed class PlacesController : ApiControllerBase
{
    private readonly IPlaceCatalogService _placeCatalogService;

    /// <summary>Creates the controller with the place catalog service.</summary>
    /// <param name="placeCatalogService">Service used to query the public place catalog.</param>
    public PlacesController(IPlaceCatalogService placeCatalogService)
    {
        _placeCatalogService = placeCatalogService;
    }

    /// <summary>Searches published places with optional filters and pagination.</summary>
    /// <param name="search">Text to match against a place name, description, or address.</param>
    /// <param name="governorateId">Optional governorate filter.</param>
    /// <param name="categoryId">Optional category filter.</param>
    /// <param name="isHiddenGem">Optional filter for hidden-gem places.</param>
    /// <param name="page">One-based page number; values below one are normalized to one.</param>
    /// <param name="pageSize">Requested page size, capped at 50.</param>
    /// <param name="cancellationToken">Token used to cancel the database query.</param>
    /// <returns>A page of matching published places.</returns>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Search(
        [FromQuery] string? search,
        [FromQuery] int? governorateId,
        [FromQuery] int? categoryId,
        [FromQuery] bool? isHiddenGem,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var result = await _placeCatalogService.SearchPublishedPlacesAsync(
            search,
            governorateId,
            categoryId,
            isHiddenGem,
            page,
            pageSize,
            cancellationToken);

        return Ok(result);
    }

    /// <summary>Searches all places for administrators, including unpublished drafts.</summary>
    /// <param name="search">Optional text filter.</param>
    /// <param name="governorateId">Optional governorate filter.</param>
    /// <param name="categoryId">Optional category filter.</param>
    /// <param name="isPublished">Optional publication-state filter.</param>
    /// <param name="page">One-based page number.</param>
    /// <param name="pageSize">Requested page size, capped at 50.</param>
    /// <param name="cancellationToken">Token used to cancel the database query.</param>
    /// <returns>A page of places visible to administrators.</returns>
    [HttpGet("management")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetForManagement(
        [FromQuery] string? search,
        [FromQuery] int? governorateId,
        [FromQuery] int? categoryId,
        [FromQuery] bool? isPublished,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var result = await _placeCatalogService.SearchPlacesForManagementAsync(
            search,
            governorateId,
            categoryId,
            isPublished,
            page,
            pageSize,
            cancellationToken);

        return Ok(result);
    }

    /// <summary>Gets editable details for a place, including drafts.</summary>
    [HttpGet("management/{placeId:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetManagementDetails(Guid placeId, CancellationToken cancellationToken)
    {
        var place = await _placeCatalogService.GetPlaceForManagementAsync(placeId, cancellationToken);
        return place is null ? NotFound() : Ok(place);
    }

    /// <summary>Gets the most recently published places for the administrator dashboard.</summary>
    /// <param name="take">Maximum number of places to return, capped at 20.</param>
    /// <param name="cancellationToken">Token used to cancel the database query.</param>
    /// <returns>The latest published places known to have a publication timestamp.</returns>
    [HttpGet("management/recently-published")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetRecentlyPublished(
        [FromQuery] int take = 5,
        CancellationToken cancellationToken = default)
    {
        var places = await _placeCatalogService.GetRecentlyPublishedPlacesAsync(
            Math.Clamp(take, 1, 20), cancellationToken);

        return Ok(places);
    }

    /// <summary>Gets the public details for one published place.</summary>
    /// <param name="placeId">Unique identifier of the place.</param>
    /// <param name="cancellationToken">Token used to cancel the database query.</param>
    /// <returns>The place details, or 404 when the place is missing or unpublished.</returns>
    [HttpGet("{placeId:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(
        Guid placeId,
        CancellationToken cancellationToken)
    {
        var place = await _placeCatalogService.GetPublishedPlaceByIdAsync(
            placeId,
            cancellationToken);

        return place is null ? NotFound() : Ok(place);
    }

    /// <summary>Creates a place draft. Administrator access is required.</summary>
    /// <param name="request">The new place information.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created draft, or 404 if its governorate or category does not exist.</returns>
    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create(
        [FromBody] CreatePlaceRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _placeCatalogService.CreatePlaceAsync(request, cancellationToken);

        return result.Succeeded
            ? StatusCode(StatusCodes.Status201Created, result)
            : HandleResult(result);
    }

    /// <summary>Updates an existing place without changing its publication state.</summary>
    /// <param name="placeId">Identifier of the place to update.</param>
    /// <param name="request">Replacement values for editable place fields.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>200 when updated, 404 when the place is missing, or 404 for invalid references.</returns>
    [HttpPut("{placeId:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Update(
        Guid placeId,
        [FromBody] UpdatePlaceRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _placeCatalogService.UpdatePlaceAsync(
            placeId,
            request,
            cancellationToken);

        return HandleResult(result);
    }

    /// <summary>Publishes a place so it appears in public catalog queries.</summary>
    /// <param name="placeId">Identifier of the place to publish.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>200 when published, or 404 if the place does not exist.</returns>
    [HttpPatch("{placeId:guid}/publish")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Publish(
        Guid placeId,
        CancellationToken cancellationToken)
    {
        var result = await _placeCatalogService.SetPlacePublishedAsync(
            placeId,
            isPublished: true,
            cancellationToken);

        return HandleResult(result);
    }

    /// <summary>Hides a place from public catalog queries.</summary>
    /// <param name="placeId">Identifier of the place to hide.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>200 when hidden, or 404 if the place does not exist.</returns>
    [HttpPatch("{placeId:guid}/hide")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Hide(
        Guid placeId,
        CancellationToken cancellationToken)
    {
        var result = await _placeCatalogService.SetPlacePublishedAsync(
            placeId,
            isPublished: false,
            cancellationToken);

        return HandleResult(result);
    }

    /// <summary>Deletes a place that has no dependent user or tour records.</summary>
    /// <param name="placeId">Identifier of the place to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>200 when deleted, 404 when missing, or 409 when referenced.</returns>
    [HttpDelete("{placeId:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(
        Guid placeId,
        CancellationToken cancellationToken)
    {
        var result = await _placeCatalogService.DeletePlaceAsync(
            placeId,
            cancellationToken);

        return HandleResult(result);
    }


    /// <summary>Adds an image URL to an existing place.</summary>
    /// <param name="placeId">Identifier of the place that owns the image.</param>
    /// <param name="request">The image URL, alternative text, and display metadata.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created image, or 404 if the place does not exist.</returns>
    [HttpPost("{placeId:guid}/images")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> AddImage(
        Guid placeId,
        [FromBody] AddPlaceImageRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _placeCatalogService.AddPlaceImageAsync(
            placeId,
            request,
            cancellationToken);

        return result.Succeeded
            ? StatusCode(StatusCodes.Status201Created, result)
            : HandleResult(result);
    }
    /// <summary>Updates an image attached to a place.</summary>
    /// <param name="placeId">Identifier of the place that owns the image.</param>
    /// <param name="placeImageId">Identifier of the image to update.</param>
    /// <param name="request">Replacement image information.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>200 when updated, 404 when the place or image is missing.</returns>
    [HttpPut("{placeId:guid}/images/{placeImageId:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> UpdateImage(
        Guid placeId,
        Guid placeImageId,
        [FromBody] UpdatePlaceImageRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _placeCatalogService.UpdatePlaceImageAsync(
            placeId,
            placeImageId,
            request,
            cancellationToken);

        return HandleResult(result);
    }

    /// <summary>Deletes an image attached to a place.</summary>
    /// <param name="placeId">Identifier of the place that owns the image.</param>
    /// <param name="placeImageId">Identifier of the image to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>200 when deleted, or 404 if the place or image does not exist.</returns>
    [HttpDelete("{placeId:guid}/images/{placeImageId:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> DeleteImage(
        Guid placeId,
        Guid placeImageId,
        CancellationToken cancellationToken)
    {
        var result = await _placeCatalogService.DeletePlaceImageAsync(
            placeId,
            placeImageId,
            cancellationToken);

        return HandleResult(result);
    }

}
