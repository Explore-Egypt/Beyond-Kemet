using System.Security.Claims;
using ExploreEgypt.Application.Features.PlaceReviews.DTOs;
using ExploreEgypt.Application.Features.PlaceReviews.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

[ApiController]
[Route("api/place-reviews")]
[Authorize]
public class PlaceReviewsController : ControllerBase
{
    private readonly IPlaceReviewService _placeReviewService;

    public PlaceReviewsController(IPlaceReviewService placeReviewService)
    {
        _placeReviewService = placeReviewService;
    }

    [HttpGet("/api/places/{placeId:guid}/reviews")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByPlace(Guid placeId, CancellationToken cancellationToken)
    {
        var reviews = await _placeReviewService.GetByPlaceAsync(placeId, cancellationToken);

        return Ok(reviews);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var review = await _placeReviewService.GetByIdAsync(id, User.IsInRole("Admin"), cancellationToken);

        if (review is null)
        {
            return NotFound();
        }

        return Ok(review);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePlaceReviewRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _placeReviewService.CreateAsync(userId, request, cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePlaceReviewRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _placeReviewService.UpdateAsync(userId, id, request, cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _placeReviewService.DeleteAsync(userId, id, cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("{id:guid}/status")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdatePlaceReviewStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await _placeReviewService.UpdateStatusAsync(id, request, cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    private bool TryGetCurrentUserId(out Guid userId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(value, out userId);
    }
}
