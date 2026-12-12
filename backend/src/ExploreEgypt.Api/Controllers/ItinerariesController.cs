using ExploreEgypt.Application.Features.Planner.DTOs;
using ExploreEgypt.Application.Features.Planner.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

/// <summary>
/// Provides API endpoints for traveler itineraries and the trip planner.
/// </summary>
[ApiController]
[Route("api/itineraries")]
[Authorize]
public class ItinerariesController : ApiControllerBase
{
    private readonly IItineraryService _itineraryService;

    /// <summary>
    /// Initializes a new instance of the ItinerariesController class.
    /// </summary>
    /// <param name="itineraryService">The itinerary application service.</param>
    public ItinerariesController(IItineraryService itineraryService)
    {
        _itineraryService = itineraryService;
    }

    /// <summary>
    /// Creates an itinerary for the authenticated traveler.
    /// </summary>
    /// <param name="request">The itinerary details.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The created itinerary or an error response.</returns>
    [HttpPost]
    public async Task<IActionResult> CreateItinerary(
        [FromBody] CreateItineraryRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _itineraryService.CreateAsync(
            userId,
            request,
            cancellationToken);

        if (!result.Succeeded)
        {
            return HandleResult(result);
        }

        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>
    /// Retrieves the itineraries belonging to the authenticated traveler.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The traveler's itineraries, newest first.</returns>
    [HttpGet("me")]
    public async Task<IActionResult> GetMyItineraries(
        CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _itineraryService.GetMyItinerariesAsync(
            userId,
            cancellationToken);

        return HandleResult(result);
    }

    /// <summary>
    /// Retrieves one itinerary for its owner or for an administrator.
    /// </summary>
    /// <param name="itineraryId">Identifier of the itinerary.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The itinerary, a forbidden response when it belongs to another traveler, or not found.</returns>
    [HttpGet("{itineraryId:guid}")]
    public async Task<IActionResult> GetItineraryById(
        Guid itineraryId,
        CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _itineraryService.GetByIdAsync(
            userId,
            User.IsInRole("Admin"),
            itineraryId,
            cancellationToken);

        return HandleResult(result);
    }

    /// <summary>
    /// Replaces an itinerary owned by the authenticated traveler.
    /// </summary>
    /// <param name="itineraryId">Identifier of the itinerary.</param>
    /// <param name="request">The new itinerary content.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The updated itinerary or an error response.</returns>
    [HttpPut("{itineraryId:guid}")]
    public async Task<IActionResult> UpdateItinerary(
        Guid itineraryId,
        [FromBody] UpdateItineraryRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _itineraryService.UpdateAsync(
            userId,
            itineraryId,
            request,
            cancellationToken);

        return HandleResult(result);
    }

    /// <summary>
    /// Deletes an itinerary owned by the authenticated traveler.
    /// </summary>
    /// <param name="itineraryId">Identifier of the itinerary.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The identifier of the deleted itinerary or an error response.</returns>
    [HttpDelete("{itineraryId:guid}")]
    public async Task<IActionResult> DeleteItinerary(
        Guid itineraryId,
        CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _itineraryService.DeleteAsync(
            userId,
            itineraryId,
            cancellationToken);

        return HandleResult(result);
    }

    /// <summary>
    /// Builds a day-by-day plan from published places and saves it.
    /// </summary>
    /// <param name="request">The filters, duration and budget of the plan.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The saved plan with the notes of the planner that produced it.</returns>
    [HttpPost("generate")]
    public async Task<IActionResult> GenerateItinerary(
        [FromBody] GenerateItineraryRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _itineraryService.GenerateAsync(
            userId,
            request,
            cancellationToken);

        if (!result.Succeeded)
        {
            return HandleResult(result);
        }

        return StatusCode(StatusCodes.Status201Created, result);
    }
}
