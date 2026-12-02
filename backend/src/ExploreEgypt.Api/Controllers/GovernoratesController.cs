using ExploreEgypt.Application.Features.Places.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

[ApiController]
[Route("api/governorates")]
[AllowAnonymous]
public sealed class GovernoratesController : ControllerBase
{
    private readonly IPlaceCatalogService _placeCatalogService;

    public GovernoratesController(IPlaceCatalogService placeCatalogService)
    {
        _placeCatalogService = placeCatalogService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var governorates = await _placeCatalogService.GetGovernoratesAsync(
            cancellationToken);

        return Ok(governorates);
    }
}
