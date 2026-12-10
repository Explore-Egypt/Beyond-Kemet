using ExploreEgypt.Application.Features.Places.DTOs;
using ExploreEgypt.Application.Features.Places.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

/// <summary>Provides public governorate lookups and administrator management operations.</summary>
[ApiController]
[Route("api/governorates")]
public sealed class GovernoratesController : ControllerBase
{
    private readonly IPlaceCatalogService _placeCatalogService;

    /// <summary>Creates the controller with the place catalog service.</summary>
    /// <param name="placeCatalogService">Service used to query and manage governorates.</param>
    public GovernoratesController(IPlaceCatalogService placeCatalogService)
    {
        _placeCatalogService = placeCatalogService;
    }

    /// <summary>Gets all governorates ordered by name.</summary>
    /// <param name="cancellationToken">Token used to cancel the database query.</param>
    /// <returns>The available governorates.</returns>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var governorates = await _placeCatalogService.GetGovernoratesAsync(
            cancellationToken);

        return Ok(governorates);
    }

    /// <summary>Creates a governorate. Administrator access is required.</summary>
    /// <param name="request">The governorate name and description.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created governorate, or 409 if its name already exists.</returns>
    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create(
        [FromBody] GovernorateRequest request,
        CancellationToken cancellationToken)
    {
        var governorate = await _placeCatalogService.CreateGovernorateAsync(
            request,
            cancellationToken);

        return governorate is null
            ? Conflict("A governorate with this name already exists.")
            : StatusCode(StatusCodes.Status201Created, governorate);
    }

    /// <summary>Updates a governorate. Administrator access is required.</summary>
    /// <param name="governorateId">Identifier of the governorate to update.</param>
    /// <param name="request">Replacement governorate name and description.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>204 when updated, 404 when missing, or 409 when the name is taken.</returns>
    [HttpPut("{governorateId:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Update(
        int governorateId,
        [FromBody] GovernorateRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _placeCatalogService.UpdateGovernorateAsync(
            governorateId,
            request,
            cancellationToken);

        return result switch
        {
            GovernorateUpdateStatus.Updated => NoContent(),
            GovernorateUpdateStatus.NotFound => NotFound(),
            GovernorateUpdateStatus.NameAlreadyExists =>
                Conflict("A governorate with this name already exists."),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    /// <summary>Deletes an unused governorate. Administrator access is required.</summary>
    /// <param name="governorateId">Identifier of the governorate to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>204 when deleted, 404 when missing, or 409 while places use it.</returns>
    [HttpDelete("{governorateId:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(
        int governorateId,
        CancellationToken cancellationToken)
    {
        var result = await _placeCatalogService.DeleteGovernorateAsync(
            governorateId,
            cancellationToken);

        return result switch
        {
            GovernorateDeleteStatus.Deleted => NoContent(),
            GovernorateDeleteStatus.NotFound => NotFound(),
            GovernorateDeleteStatus.HasPlaces =>
                Conflict("The governorate cannot be deleted while places use it."),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}
