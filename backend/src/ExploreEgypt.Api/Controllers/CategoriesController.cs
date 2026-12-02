using ExploreEgypt.Application.Features.Places.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

/// <summary>Provides the public list of categories used by catalog filters.</summary>
[ApiController]
[Route("api/categories")]
[AllowAnonymous]
public sealed class CategoriesController : ControllerBase
{
    private readonly IPlaceCatalogService _placeCatalogService;

    /// <summary>Creates the controller with the place catalog service.</summary>
    /// <param name="placeCatalogService">Service used to read categories.</param>
    public CategoriesController(IPlaceCatalogService placeCatalogService)
    {
        _placeCatalogService = placeCatalogService;
    }

    /// <summary>Gets all categories ordered by name.</summary>
    /// <param name="cancellationToken">Token used to cancel the database query.</param>
    /// <returns>The available categories, including their parent identifiers.</returns>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var categories = await _placeCatalogService.GetCategoriesAsync(
            cancellationToken);

        return Ok(categories);
    }
}
