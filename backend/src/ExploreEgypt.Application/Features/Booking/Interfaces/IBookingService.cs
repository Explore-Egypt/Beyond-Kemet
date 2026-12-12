using ExploreEgypt.Application.Common.Results;
using ExploreEgypt.Application.Features.Booking.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExploreEgypt.Application.Features.Booking.Interfaces
{
    public interface IBookingService
    {
        /// <summary>
        /// Creates a booking request for the authenticated traveler.
        /// </summary>
        /// <param name="travelerId">The unique identifier of the traveler.</param>
        /// <param name="request">The booking details submitted by the traveler.</param>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        /// <returns>The result containing the created booking details.</returns>
        Task<Result<BookingResponse>> CreateBookingAsync(
            Guid travelerId,
            CreateBookingRequest request,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves all bookings belonging to the specified traveler.
        /// </summary>
        /// <param name="travelerId">The unique identifier of the traveler.</param>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        /// <returns>The result containing the traveler's bookings.</returns>
        Task<Result<IReadOnlyList<BookingResponse>>> GetMyBookingsAsync(
            Guid travelerId,
            CancellationToken cancellationToken = default);

        /// <summary>Retrieves booking requests for tours owned by one of the signed-in user's companies.</summary>
        /// <param name="companyUserId">The signed-in company member.</param>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        /// <returns>The company's booking requests, or a forbidden result when the user has no company membership.</returns>
        Task<Result<IReadOnlyList<BookingResponse>>> GetCompanyBookingsAsync(
            Guid companyUserId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Processes a company's decision on a booking request.
        /// </summary>
        /// <param name="bookingId">The unique identifier of the booking.</param>
        /// <param name="companyUserId">The unique identifier of the company member making the decision.</param>
        /// <param name="request">The decision submitted by the company.</param>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        /// <returns>The result containing the updated booking details.</returns>
        Task<Result<BookingResponse>> DecideBookingAsync(
            Guid bookingId,
            Guid companyUserId,
            BookingDecisionRequest request,
            CancellationToken cancellationToken = default);



        /// <summary>
        /// Cancels a booking owned by the specified traveler.
        /// </summary>
        /// <param name="bookingId">The unique identifier of the booking.</param>
        /// <param name="travelerId">The unique identifier of the traveler requesting cancellation.</param>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        /// <returns>The result containing the cancelled booking details.</returns>
        Task<Result<BookingResponse>> CancelBookingAsync(
            Guid bookingId,
            Guid travelerId,
            CancellationToken cancellationToken = default);

    }



}
