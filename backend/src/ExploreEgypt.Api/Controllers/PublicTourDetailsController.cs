using ExploreEgypt.Application.Features.Companies.Interfaces;
using ExploreEgypt.Domain.Entities.Marketplace;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

/// <summary>Provides public itinerary and departure details for published tours.</summary>
[ApiController]
[Route("api/public/tours/{tourId:guid}")]
[AllowAnonymous]
public sealed class PublicTourDetailsController : ControllerBase
{
    private readonly ICompanyService _companyService;

    /// <summary>Creates the controller with the company and tour service.</summary>
    /// <param name="companyService">Service used to retrieve tour information.</param>
    public PublicTourDetailsController(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    /// <summary>Gets the ordered stops of a published tour.</summary>
    /// <param name="tourId">Identifier of the tour.</param>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>Ordered tour stops or 404 when the tour is not public.</returns>
    [HttpGet("stops")]
    public async Task<IActionResult> GetStops(
        Guid tourId,
        CancellationToken cancellationToken)
    {
        var tour = await _companyService.GetTourByIdAsync(tourId, cancellationToken);
        if (!tour.Succeeded)
        {
            return NotFound(tour);
        }

        var stops = await _companyService.GetTourStopsAsync(tourId, cancellationToken);
        return stops.Succeeded ? Ok(stops.Data) : NotFound(stops);
    }

    /// <summary>Gets the departure schedule of a published tour.</summary>
    /// <param name="tourId">Identifier of the tour.</param>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>Tour departures or 404 when the tour is not public.</returns>
    [HttpGet("departures")]
    public async Task<IActionResult> GetDepartures(
        Guid tourId,
        CancellationToken cancellationToken)
    {
        var tour = await _companyService.GetTourByIdAsync(tourId, cancellationToken);
        if (!tour.Succeeded)
        {
            return NotFound(tour);
        }

        var departures = await _companyService.GetDeparturesAsync(tourId, cancellationToken);
        if (!departures.Succeeded)
        {
            return NotFound(departures);
        }

        var upcomingDepartures = departures.Data?
            .Where(departure => departure.Status == DepartureStatus.Open
                && departure.StartAt > DateTime.UtcNow)
            .ToList() ?? [];

        return Ok(upcomingDepartures);
    }
}
