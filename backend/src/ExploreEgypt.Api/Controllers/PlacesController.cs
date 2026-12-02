using ExploreEgypt.Application.Features.Places.DTOs;
using ExploreEgypt.Application.Features.Places.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

/// <summary>Provides public catalog queries and administrator place-management endpoints.</summary>
[ApiController]
[Route("api/places")]
public sealed class PlacesController : ControllerBase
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
    /// <returns>The created draft, or 400 if its governorate or category does not exist.</returns>
    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create(
        [FromBody] CreatePlaceRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _placeCatalogService.CreatePlaceAsync(request, cancellationToken);

        return result is null ? BadRequest("GovernorateId or CategoryId is invalid.") :
            StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>Updates an existing place without changing its publication state.</summary>
    /// <param name="placeId">Identifier of the place to update.</param>
    /// <param name="request">Replacement values for editable place fields.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>204 when updated, 404 when the place is missing, or 400 for invalid references.</returns>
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

        return result switch
        {
            UpdatePlaceStatus.Updated => NoContent(),
            UpdatePlaceStatus.PlaceNotFound => NotFound(),
            UpdatePlaceStatus.InvalidReferences =>
                BadRequest("GovernorateId or CategoryId is invalid."),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    /// <summary>Publishes a place so it appears in public catalog queries.</summary>
    /// <param name="placeId">Identifier of the place to publish.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>204 when published, or 404 if the place does not exist.</returns>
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

        return result == PlacePublicationStatus.Updated ? NoContent() : NotFound();
    }

    /// <summary>Hides a place from public catalog queries.</summary>
    /// <param name="placeId">Identifier of the place to hide.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>204 when hidden, or 404 if the place does not exist.</returns>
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

        return result == PlacePublicationStatus.Updated ? NoContent() : NotFound();
    }

    /// <summary>Deletes a place that has no dependent user or tour records.</summary>
    /// <param name="placeId">Identifier of the place to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>204 when deleted, 404 when missing, or 409 when referenced.</returns>
    [HttpDelete("{placeId:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(
        Guid placeId,
        CancellationToken cancellationToken)
    {
        var result = await _placeCatalogService.DeletePlaceAsync(
            placeId,
            cancellationToken);

        return result switch
        {
            PlaceDeleteStatus.Deleted => NoContent(),
            PlaceDeleteStatus.NotFound => NotFound(),
            PlaceDeleteStatus.HasExternalReferences =>
                Conflict("The place is referenced by tours, reviews, favorites, or itineraries."),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    /// <summary>Attaches an image URL to a place. Administrator access is required.</summary>
    /// <param name="placeId">Identifier of the place receiving the image.</param>
    /// <param name="request">Image URL and display settings.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created image, or 404 if the place does not exist.</returns>
    [HttpPost("{placeId:guid}/images")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> AddImage(
        Guid placeId,
        [FromBody] AddPlaceImageRequest request,
        CancellationToken cancellationToken)
    {
        var image = await _placeCatalogService.AddPlaceImageAsync(
            placeId,
            request,
            cancellationToken);

        return image is null
            ? NotFound()
            : StatusCode(StatusCodes.Status201Created, image);
    }

    /// <summary>Updates an image attached to a place. Administrator access is required.</summary>
    /// <param name="placeId">Identifier of the place that owns the image.</param>
    /// <param name="placeImageId">Identifier of the image to update.</param>
    /// <param name="request">Replacement image URL and display settings.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>204 when updated, or 404 when the place or image is missing.</returns>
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

        return result switch
        {
            UpdatePlaceImageStatus.Updated => NoContent(),
            UpdatePlaceImageStatus.PlaceNotFound or
                UpdatePlaceImageStatus.ImageNotFound => NotFound(),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    /// <summary>Deletes an image attached to a place. Administrator access is required.</summary>
    /// <param name="placeId">Identifier of the place that owns the image.</param>
    /// <param name="placeImageId">Identifier of the image to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>204 when deleted, or 404 if the image does not exist for this place.</returns>
    [HttpDelete("{placeId:guid}/images/{placeImageId:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> DeleteImage(
        Guid placeId,
        Guid placeImageId,
        CancellationToken cancellationToken)
    {
        var deleted = await _placeCatalogService.DeletePlaceImageAsync(
            placeId,
            placeImageId,
            cancellationToken);

        return deleted ? NoContent() : NotFound();
    }

    /// <summary>Adds a fee to a place. Administrator access is required.</summary>
    /// <param name="placeId">Identifier of the place receiving the fee.</param>
    /// <param name="request">Fee name, amount, currency, dates, and active state.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created fee, or 404 if the place does not exist.</returns>
    [HttpPost("{placeId:guid}/fees")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> AddFee(
        Guid placeId,
        [FromBody] PlaceFeeRequest request,
        CancellationToken cancellationToken)
    {
        var fee = await _placeCatalogService.AddPlaceFeeAsync(
            placeId,
            request,
            cancellationToken);

        return fee is null
            ? NotFound()
            : StatusCode(StatusCodes.Status201Created, fee);
    }

    /// <summary>Updates a fee belonging to a place. Administrator access is required.</summary>
    /// <param name="placeId">Identifier of the place that owns the fee.</param>
    /// <param name="placeFeeId">Identifier of the fee to update.</param>
    /// <param name="request">Replacement fee information.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>204 when updated, or 404 if no matching fee exists.</returns>
    [HttpPut("{placeId:guid}/fees/{placeFeeId:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> UpdateFee(
        Guid placeId,
        Guid placeFeeId,
        [FromBody] PlaceFeeRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _placeCatalogService.UpdatePlaceFeeAsync(
            placeId,
            placeFeeId,
            request,
            cancellationToken);

        return result switch
        {
            UpdatePlaceFeeStatus.Updated => NoContent(),
            UpdatePlaceFeeStatus.NotFound => NotFound(),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    /// <summary>Deletes a fee belonging to a place. Administrator access is required.</summary>
    /// <param name="placeId">Identifier of the place that owns the fee.</param>
    /// <param name="placeFeeId">Identifier of the fee to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>204 when deleted, or 404 if no matching fee exists.</returns>
    [HttpDelete("{placeId:guid}/fees/{placeFeeId:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> DeleteFee(
        Guid placeId,
        Guid placeFeeId,
        CancellationToken cancellationToken)
    {
        var deleted = await _placeCatalogService.DeletePlaceFeeAsync(
            placeId,
            placeFeeId,
            cancellationToken);

        return deleted ? NoContent() : NotFound();
    }
}
