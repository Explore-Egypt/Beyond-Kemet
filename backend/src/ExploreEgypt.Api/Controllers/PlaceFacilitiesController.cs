using ExploreEgypt.Application.Features.Places.DTOs;
using ExploreEgypt.Application.Features.Places.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

/// <summary>Manages links between places and facilities. Administrator access is required.</summary>
[ApiController]
[Route("api/places/{placeId:guid}/facilities")]
[Authorize(Policy = "AdminOnly")]
public sealed class PlaceFacilitiesController : ControllerBase
{
    private readonly IPlaceCatalogService _placeCatalogService;

    /// <summary>Creates the controller with the place catalog service.</summary>
    /// <param name="placeCatalogService">Service used to manage place-facility links.</param>
    public PlaceFacilitiesController(IPlaceCatalogService placeCatalogService)
    {
        _placeCatalogService = placeCatalogService;
    }

    /// <summary>Gets the facilities linked to a place.</summary>
    /// <param name="placeId">Identifier of the place.</param>
    /// <param name="cancellationToken">Token used to cancel the database query.</param>
    /// <returns>The links, or 404 if the place does not exist.</returns>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        Guid placeId,
        CancellationToken cancellationToken)
    {
        var links = await _placeCatalogService.GetPlaceFacilitiesAsync(
            placeId,
            cancellationToken);

        return links is null ? NotFound() : Ok(links);
    }

    /// <summary>Links a facility to a place. Administrator access is required.</summary>
    /// <param name="placeId">Identifier of the place.</param>
    /// <param name="request">The facility identifier and optional distance.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created link, or an error when an entity is missing or already linked.</returns>
    [HttpPost]
    public async Task<IActionResult> Add(
        Guid placeId,
        [FromBody] PlaceFacilityRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _placeCatalogService.AddPlaceFacilityAsync(
            placeId,
            request,
            cancellationToken);

        return result.Status switch
        {
            AddPlaceFacilityStatus.Added =>
                StatusCode(StatusCodes.Status201Created, result.Link),
            AddPlaceFacilityStatus.PlaceNotFound => NotFound("Place was not found."),
            AddPlaceFacilityStatus.FacilityNotFound =>
                BadRequest("FacilityId does not refer to an existing facility."),
            AddPlaceFacilityStatus.AlreadyLinked =>
                Conflict("This facility is already linked to the place."),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    /// <summary>Updates the distance for a linked facility.</summary>
    /// <param name="placeId">Identifier of the place.</param>
    /// <param name="facilityId">Identifier of the linked facility.</param>
    /// <param name="request">The optional updated distance.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>204 when updated, or 404 when the place or link is missing.</returns>
    [HttpPut("{facilityId:guid}")]
    public async Task<IActionResult> Update(
        Guid placeId,
        Guid facilityId,
        [FromBody] UpdatePlaceFacilityRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _placeCatalogService.UpdatePlaceFacilityAsync(
            placeId,
            facilityId,
            request.DistanceKm,
            cancellationToken);

        return result switch
        {
            PlaceFacilityUpdateStatus.Updated => NoContent(),
            PlaceFacilityUpdateStatus.PlaceNotFound or
                PlaceFacilityUpdateStatus.LinkNotFound => NotFound(),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    /// <summary>Removes a facility link from a place.</summary>
    /// <param name="placeId">Identifier of the place.</param>
    /// <param name="facilityId">Identifier of the linked facility.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>204 when removed, or 404 if the link does not exist.</returns>
    [HttpDelete("{facilityId:guid}")]
    public async Task<IActionResult> Delete(
        Guid placeId,
        Guid facilityId,
        CancellationToken cancellationToken)
    {
        var deleted = await _placeCatalogService.DeletePlaceFacilityAsync(
            placeId,
            facilityId,
            cancellationToken);

        return deleted ? NoContent() : NotFound();
    }
}
