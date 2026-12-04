using ExploreEgypt.Application.Features.Places.DTOs;
using ExploreEgypt.Application.Features.Places.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

/// <summary>Provides facility type lookups and administrator management operations.</summary>
[ApiController]
[Route("api/facility-types")]
public sealed class FacilityTypesController : ControllerBase
{
    private readonly IPlaceCatalogService _placeCatalogService;

    /// <summary>Creates the controller with the place catalog service.</summary>
    /// <param name="placeCatalogService">Service used to query and manage facility types.</param>
    public FacilityTypesController(IPlaceCatalogService placeCatalogService)
    {
        _placeCatalogService = placeCatalogService;
    }

    /// <summary>Gets all facility types ordered by name.</summary>
    /// <param name="cancellationToken">Token used to cancel the database query.</param>
    /// <returns>The available facility types.</returns>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var facilityTypes = await _placeCatalogService.GetFacilityTypesAsync(
            cancellationToken);

        return Ok(facilityTypes);
    }

    /// <summary>Creates a facility type. Administrator access is required.</summary>
    /// <param name="request">The facility type name and description.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created facility type, or 409 if its name already exists.</returns>
    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create(
        [FromBody] FacilityTypeRequest request,
        CancellationToken cancellationToken)
    {
        var facilityType = await _placeCatalogService.CreateFacilityTypeAsync(
            request,
            cancellationToken);

        return facilityType is null
            ? Conflict("A facility type with this name already exists.")
            : StatusCode(StatusCodes.Status201Created, facilityType);
    }

    /// <summary>Updates a facility type. Administrator access is required.</summary>
    /// <param name="facilityTypeId">Identifier of the facility type to update.</param>
    /// <param name="request">Replacement facility type name and description.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>204 when updated, 404 when missing, or 409 when the name is taken.</returns>
    [HttpPut("{facilityTypeId:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Update(
        int facilityTypeId,
        [FromBody] FacilityTypeRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _placeCatalogService.UpdateFacilityTypeAsync(
            facilityTypeId,
            request,
            cancellationToken);

        return result switch
        {
            FacilityTypeUpdateStatus.Updated => NoContent(),
            FacilityTypeUpdateStatus.NotFound => NotFound(),
            FacilityTypeUpdateStatus.NameAlreadyExists =>
                Conflict("A facility type with this name already exists."),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    /// <summary>Deletes an unused facility type. Administrator access is required.</summary>
    /// <param name="facilityTypeId">Identifier of the facility type to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>204 when deleted, 404 when missing, or 409 while facilities use it.</returns>
    [HttpDelete("{facilityTypeId:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(
        int facilityTypeId,
        CancellationToken cancellationToken)
    {
        var result = await _placeCatalogService.DeleteFacilityTypeAsync(
            facilityTypeId,
            cancellationToken);

        return result switch
        {
            FacilityTypeDeleteStatus.Deleted => NoContent(),
            FacilityTypeDeleteStatus.NotFound => NotFound(),
            FacilityTypeDeleteStatus.InUse =>
                Conflict("The facility type cannot be deleted while facilities use it."),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}
