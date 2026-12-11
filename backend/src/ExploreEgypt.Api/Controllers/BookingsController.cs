
using System.Security.Claims;
using ExploreEgypt.Application.Features.Booking.DTOs;
using ExploreEgypt.Application.Features.Booking.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ExploreEgypt.Application.Common.Results;

namespace ExploreEgypt.Api.Controllers;

/// <summary>
/// Provides API endpoints for managing bookings.
/// </summary>
[ApiController]
[Route("api")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    /// <summary>
    /// Initializes a new instance of the BookingsController class.
    /// </summary>
    /// <param name="bookingService">The booking application service.</param>
    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    /// <summary>
    /// Creates a booking request for the authenticated traveler.
    /// </summary>
    /// <param name="request">The booking details.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The created booking or an error response.</returns>
    [HttpPost("bookings")]
    public async Task<IActionResult> CreateBooking(
        [FromBody] CreateBookingRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var travelerId))
        {
            return Unauthorized();
        }

        var result = await _bookingService.CreateBookingAsync(
            travelerId,
            request,
            cancellationToken);

        return HandleResult(result);
    }

    /// <summary>
    /// Retrieves all bookings belonging to the authenticated traveler.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The traveler's bookings.</returns>
    [HttpGet("bookings/my")]
    public async Task<IActionResult> GetMyBookings(
        CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var travelerId))
        {
            return Unauthorized();
        }

        var result = await _bookingService.GetMyBookingsAsync(
            travelerId,
            cancellationToken);

        return HandleResult(result);
    }

    /// <summary>Retrieves bookings for tours owned by the signed-in company.</summary>
    /// <param name="cancellationToken">A token to cancel the database query.</param>
    /// <returns>The company's booking requests.</returns>
    [HttpGet("company/bookings")]
    public async Task<IActionResult> GetCompanyBookings(CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var companyUserId))
        {
            return Unauthorized();
        }

        var result = await _bookingService.GetCompanyBookingsAsync(companyUserId, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// Accepts or rejects a booking request on behalf of a company member.
    /// </summary>
    /// <param name="bookingId">The unique identifier of the booking.</param>
    /// <param name="request">The company's decision.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The updated booking or an error response.</returns>
    [HttpPatch("company/bookings/{bookingId:guid}/decision")]
    public async Task<IActionResult> DecideBooking(
        Guid bookingId,
        [FromBody] BookingDecisionRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var companyUserId))
        {
            return Unauthorized();
        }

        var result = await _bookingService.DecideBookingAsync(
            bookingId,
            companyUserId,
            request,
            cancellationToken);

        return HandleResult(result);
    }

    /// <summary>
    /// Attempts to retrieve the authenticated user's identifier.
    /// </summary>
    /// <param name="userId">The parsed user identifier.</param>
    /// <returns>True if the identifier is valid; otherwise, false.</returns>
    private bool TryGetCurrentUserId(out Guid userId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(value, out userId);
    }



    /// <summary>
    /// Cancels a booking owned by the authenticated traveler.
    /// </summary>
    /// <param name="bookingId">The unique identifier of the booking.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The result of the cancellation operation.</returns>
    [HttpPatch("bookings/{bookingId:guid}/cancel")]
    public async Task<IActionResult> CancelBooking(
        Guid bookingId,
        CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var travelerId))
        {
            return Unauthorized();
        }

        var result = await _bookingService.CancelBookingAsync(
            bookingId,
            travelerId,
            cancellationToken);

        return HandleResult(result);
    }




    /// <summary>
    /// Converts an application result into the appropriate HTTP response.
    /// </summary>
    /// <typeparam name="T">The type of data returned by the operation.</typeparam>
    /// <param name="result">The application operation result.</param>
    /// <returns>The corresponding HTTP response.</returns>
    private IActionResult HandleResult<T>(Result<T> result)
    {
        if (result.Succeeded)
        {
            return Ok(result);
        }

        return result.ErrorCode switch
        {
            ResultErrorCode.Validation => BadRequest(result),
            ResultErrorCode.NotFound => NotFound(result),
            ResultErrorCode.Forbidden => StatusCode(
                StatusCodes.Status403Forbidden,
                result),
            ResultErrorCode.Conflict => Conflict(result),
            _ => BadRequest(result)
        };
    }
}
