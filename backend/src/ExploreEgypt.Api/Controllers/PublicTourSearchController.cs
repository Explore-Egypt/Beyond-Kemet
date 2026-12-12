using ExploreEgypt.Application.Features.Companies.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

/// <summary>Provides filterable public tour offers from approved companies.</summary>
[ApiController]
[Route("api/public/tours")]
[AllowAnonymous]
public sealed class PublicTourSearchController(ICompanyService companyService) : ControllerBase
{
    /// <summary>Searches future departures by person price, date range, and a governorate on the itinerary.</summary>
    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] string? currency,
        [FromQuery] DateOnly? departureFrom,
        [FromQuery] DateOnly? departureTo,
        [FromQuery] int? governorateId,
        CancellationToken cancellationToken)
    {
        if (minPrice < 0 || maxPrice < 0 || (minPrice.HasValue && maxPrice.HasValue && minPrice > maxPrice))
        {
            return BadRequest(new { message = "Enter a valid price range." });
        }

        if ((!string.IsNullOrWhiteSpace(currency) && currency.Trim().Length != 3)
            || ((minPrice.HasValue || maxPrice.HasValue) && string.IsNullOrWhiteSpace(currency)))
        {
            return BadRequest(new { message = "Choose a three-letter currency for the price filter." });
        }

        if (departureFrom.HasValue && departureTo.HasValue && departureFrom > departureTo)
        {
            return BadRequest(new { message = "The end date must be on or after the start date." });
        }

        if (governorateId is <= 0)
        {
            return BadRequest(new { message = "Choose a valid destination." });
        }

        var offers = await companyService.SearchPublicTourOffersAsync(
            minPrice,
            maxPrice,
            currency,
            departureFrom,
            departureTo,
            governorateId,
            cancellationToken);

        return Ok(offers);
    }
}
