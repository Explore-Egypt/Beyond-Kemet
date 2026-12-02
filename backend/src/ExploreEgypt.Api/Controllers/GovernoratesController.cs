using ExploreEgypt.Application.Features.Places.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

/// <summary>Provides the public list of governorates used by catalog filters.</summary>
[ApiController]
[Route("api/governorates")]
[AllowAnonymous]
public sealed class GovernoratesController : ControllerBase
{
    private readonly IPlaceCatalogService _placeCatalogService;

    /// <summary>Creates the controller with the place catalog service.</summary>
    /// <param name="placeCatalogService">Service used to read governorates.</param>
    public GovernoratesController(IPlaceCatalogService placeCatalogService)
    {
        _placeCatalogService = placeCatalogService;
    }

    /// <summary>Gets all governorates ordered by name.</summary>
    /// <param name="cancellationToken">Token used to cancel the database query.</param>
    /// <returns>The available governorates.</returns>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var governorates = await _placeCatalogService.GetGovernoratesAsync(
            cancellationToken);

        return Ok(governorates);
    }
}
