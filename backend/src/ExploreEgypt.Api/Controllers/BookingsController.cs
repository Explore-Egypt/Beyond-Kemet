using ExploreEgypt.Application.Features.Booking.DTOs;
using ExploreEgypt.Application.Features.Booking.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

/// <summary>
/// Provides API endpoints for managing bookings.
/// </summary>
[ApiController]
[Route("api")]
[Authorize]
public class BookingsController : ApiControllerBase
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




   
}
