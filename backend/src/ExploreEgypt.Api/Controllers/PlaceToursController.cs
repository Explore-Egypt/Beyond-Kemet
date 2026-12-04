using ExploreEgypt.Application.Features.Marketplace.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

/// <summary>Provides public tour departures associated with a published place.</summary>
[ApiController]
[Route("api/places/{placeId:guid}/tours")]
public sealed class PlaceToursController : ControllerBase
{
    private readonly IPlaceTourQueryService _placeTourQueryService;

    /// <summary>Creates the controller.</summary>
    /// <param name="placeTourQueryService">Service used to find public tour departures.</param>
    public PlaceToursController(IPlaceTourQueryService placeTourQueryService)
    {
        _placeTourQueryService = placeTourQueryService;
    }

    /// <summary>Gets future tour departures with available seats that include the selected place.</summary>
    /// <param name="placeId">Identifier of a published place.</param>
    /// <param name="cancellationToken">Token used to cancel the database query.</param>
    /// <returns>Available tour departures, or 404 when the place is not public.</returns>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAvailableTours(
        Guid placeId,
        CancellationToken cancellationToken)
    {
        var tours = await _placeTourQueryService.GetAvailableToursForPlaceAsync(
            placeId,
            cancellationToken);

        return tours is null ? NotFound() : Ok(tours);
    }
}
