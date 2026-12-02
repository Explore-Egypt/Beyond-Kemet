using ExploreEgypt.Application.Features.Places.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

[ApiController]
[Route("api/places")]
[AllowAnonymous]
public sealed class PlacesController : ControllerBase
{
    private readonly IPlaceCatalogService _placeCatalogService;

    public PlacesController(IPlaceCatalogService placeCatalogService)
    {
        _placeCatalogService = placeCatalogService;
    }

    [HttpGet]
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

    [HttpGet("{placeId:guid}")]
    public async Task<IActionResult> GetById(
        Guid placeId,
        CancellationToken cancellationToken)
    {
        var place = await _placeCatalogService.GetPublishedPlaceByIdAsync(
            placeId,
            cancellationToken);

        return place is null ? NotFound() : Ok(place);
    }
}
