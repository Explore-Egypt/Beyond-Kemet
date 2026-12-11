using ExploreEgypt.Application.Features.PlaceTours.DTOs;
using ExploreEgypt.Application.Features.PlaceTours.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

/// <summary>Provides public tour queries by place.</summary>
[ApiController]
[Route("api/places")]
[AllowAnonymous]
public sealed class PlaceToursController : ControllerBase
{
    private readonly IPlaceTourQueryService _placeTourQueryService;

    /// <summary>Creates the controller with the place-tour query service.</summary>
    /// <param name="placeTourQueryService">Service used to find tours that visit a place.</param>
    public PlaceToursController(IPlaceTourQueryService placeTourQueryService)
    {
        _placeTourQueryService = placeTourQueryService;
    }

    /// <summary>Gets published tours from approved companies that visit a published place.</summary>
    /// <param name="placeId">Unique identifier of the place.</param>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>A list of tour summaries, or 404 if the place is missing or unpublished.</returns>
    [HttpGet("{placeId:guid}/tours")]
    [ProducesResponseType(typeof(IReadOnlyList<PlaceTourSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPublishedToursForPlace(
        Guid placeId,
        CancellationToken cancellationToken)
    {
        var tours = await _placeTourQueryService.GetPublishedToursForPlaceAsync(
            placeId,
            cancellationToken);

        return tours is null ? NotFound() : Ok(tours);
    }
}
