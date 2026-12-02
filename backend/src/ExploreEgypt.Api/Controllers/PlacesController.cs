using ExploreEgypt.Application.Features.Places.Interfaces;
using ExploreEgypt.Application.Features.Places.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

/// <summary>Provides public search and detail endpoints for published places.</summary>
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
}
