using ExploreEgypt.Application.Features.Places.DTOs;
using ExploreEgypt.Application.Features.Places.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

/// <summary>Provides facility lookups and administrator management operations.</summary>
[ApiController]
[Route("api/facilities")]
public sealed class FacilitiesController : ControllerBase
{
    private readonly IPlaceCatalogService _placeCatalogService;

    /// <summary>Creates the controller with the place catalog service.</summary>
    /// <param name="placeCatalogService">Service used to query and manage facilities.</param>
    public FacilitiesController(IPlaceCatalogService placeCatalogService)
    {
        _placeCatalogService = placeCatalogService;
    }

    /// <summary>Gets facilities, optionally filtered by facility type.</summary>
    /// <param name="facilityTypeId">Optional facility type filter.</param>
    /// <param name="cancellationToken">Token used to cancel the database query.</param>
    /// <returns>The matching facilities.</returns>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? facilityTypeId,
        CancellationToken cancellationToken)
    {
        var facilities = await _placeCatalogService.GetFacilitiesAsync(
            facilityTypeId,
            cancellationToken);

        return Ok(facilities);
    }

    /// <summary>Creates a facility. Administrator access is required.</summary>
    /// <param name="request">The facility name, type, address, and coordinates.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created facility, or 400 if its type does not exist.</returns>
    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create(
        [FromBody] FacilityRequest request,
        CancellationToken cancellationToken)
    {
        var facility = await _placeCatalogService.CreateFacilityAsync(
            request,
            cancellationToken);

        return facility is null
            ? BadRequest("FacilityTypeId does not refer to an existing facility type.")
            : StatusCode(StatusCodes.Status201Created, facility);
    }

    /// <summary>Updates a facility. Administrator access is required.</summary>
    /// <param name="facilityId">Identifier of the facility to update.</param>
    /// <param name="request">Replacement facility information.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>204 when updated, 404 when missing, or 400 for an invalid type.</returns>
    [HttpPut("{facilityId:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Update(
        Guid facilityId,
        [FromBody] FacilityRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _placeCatalogService.UpdateFacilityAsync(
            facilityId,
            request,
            cancellationToken);

        return result switch
        {
            FacilityUpdateStatus.Updated => NoContent(),
            FacilityUpdateStatus.NotFound => NotFound(),
            FacilityUpdateStatus.InvalidFacilityType =>
                BadRequest("FacilityTypeId does not refer to an existing facility type."),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    /// <summary>Deletes an unused facility. Administrator access is required.</summary>
    /// <param name="facilityId">Identifier of the facility to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>204 when deleted, 404 when missing, or 409 while places use it.</returns>
    [HttpDelete("{facilityId:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(
        Guid facilityId,
        CancellationToken cancellationToken)
    {
        var result = await _placeCatalogService.DeleteFacilityAsync(
            facilityId,
            cancellationToken);

        return result switch
        {
            FacilityDeleteStatus.Deleted => NoContent(),
            FacilityDeleteStatus.NotFound => NotFound(),
            FacilityDeleteStatus.InUse =>
                Conflict("The facility cannot be deleted while it is linked to places."),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}
