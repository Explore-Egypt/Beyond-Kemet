using ExploreEgypt.Application.Features.Companies.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

/// <summary>Provides public tour departures associated with a place.</summary>
[ApiController]
[Route("api/places/{placeId:guid}/tours")]
[AllowAnonymous]
public sealed class PlaceToursController : ControllerBase
{
    private readonly ICompanyService _companyService;

    /// <summary>Creates the controller with the company and tour service.</summary>
    /// <param name="companyService">Service used to retrieve matching tour departures.</param>
    public PlaceToursController(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    /// <summary>Gets upcoming published tour departures that include a place and have seats available.</summary>
    /// <param name="placeId">Identifier of the place included in a tour itinerary.</param>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>Matching departures, including tour, company, price, and remaining seats.</returns>
    [HttpGet]
    public async Task<IActionResult> GetAvailableTours(
        Guid placeId,
        CancellationToken cancellationToken)
    {
        var result = await _companyService.GetAvailableToursForPlaceAsync(
            placeId,
            cancellationToken);

        return result.Succeeded ? Ok(result.Data) : BadRequest(result);
    }
}
