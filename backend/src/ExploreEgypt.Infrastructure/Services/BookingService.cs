
using ExploreEgypt.Application.Common.Results;
using ExploreEgypt.Application.Features.Booking.DTOs;
using ExploreEgypt.Application.Features.Booking.Interfaces;
using ExploreEgypt.Domain.Entities.Marketplace;
using ExploreEgypt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Data;

using BookingEntity = ExploreEgypt.Domain.Entities.Booking.Booking;
using BookingStatus = ExploreEgypt.Domain.Entities.Booking.BookingStatus;

namespace ExploreEgypt.Infrastructure.Services;

/// <summary>
/// Provides operations for managing traveler bookings.
/// </summary>
public class BookingService : IBookingService
{
    private readonly ExploreEgyptDbContext _dbContext;

    /// <summary>
    /// Initializes a new instance of the BookingService class.
    /// </summary>
    /// <param name="dbContext">The application's database context.</param>
    public BookingService(ExploreEgyptDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Creates a booking request for the authenticated traveler.
    /// </summary>
    /// <param name="travelerId">The unique identifier of the traveler.</param>
    /// <param name="request">The booking details submitted by the traveler.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The result containing the created booking details.</returns>
    public async Task<Result<BookingResponse>> CreateBookingAsync(
        Guid travelerId,
        CreateBookingRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.ParticipantCount <= 0)
        {
              return Result<BookingResponse>.Failure(
             "Participant count must be greater than zero.",
             errorCode: ResultErrorCode.Validation);
        }

        var departure = await _dbContext.Departures
            .Include(departure => departure.Tour)
            .FirstOrDefaultAsync(
                departure => departure.DepartureId == request.DepartureId,
                cancellationToken);

        if (departure is null)
        {
            return Result<BookingResponse>.Failure(
             "The requested departure was not found.",
             errorCode: ResultErrorCode.NotFound);
        }

        if (departure.Status != DepartureStatus.Open)
        {
            return Result<BookingResponse>.Failure(
                "This departure is not open for bookings.",
                 errorCode: ResultErrorCode.Conflict);
        }

        if (!departure.Tour.IsPublished)
        {
            return Result<BookingResponse>.Failure(
                "The tour is not currently published.",
                errorCode: ResultErrorCode.Conflict);
        }

        var booking = new BookingEntity
        {
            BookingId = Guid.NewGuid(),
            DepartureId = departure.DepartureId,
            TravelerId = travelerId,
            ParticipantCount = request.ParticipantCount,
            UnitPriceSnapshot = departure.Tour.PricePerPerson,
            TotalPriceSnapshot =
                departure.Tour.PricePerPerson * request.ParticipantCount,
            Currency = departure.Tour.Currency,
            Status = BookingStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        await _dbContext.Bookings.AddAsync(
            booking,
            cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);

        var response = new BookingResponse
        {
            BookingId = booking.BookingId,
            TourId = departure.Tour.TourId,
            DepartureId = booking.DepartureId,
            TourTitle = departure.Tour.Title,
            StartAt = departure.StartAt,
            EndAt = departure.EndAt,
            ParticipantCount = booking.ParticipantCount,
            UnitPriceSnapshot = booking.UnitPriceSnapshot,
            TotalPriceSnapshot = booking.TotalPriceSnapshot,
            Currency = booking.Currency,
            Status = booking.Status,
            CreatedAt = booking.CreatedAt
        };
        var traveler = await _dbContext.Users.AsNoTracking()
            .Where(user => user.Id == travelerId)
            .Select(user => new { user.FullName, user.Email })
            .FirstOrDefaultAsync(cancellationToken);
        response.TravelerName = traveler?.FullName ?? string.Empty;
        response.TravelerEmail = traveler?.Email ?? string.Empty;

        return Result<BookingResponse>.Success(
            response,
            "Booking request created successfully.");
    }


    /// <summary>
    /// Processes a company's decision on a booking request.
    /// </summary>
    /// <param name="bookingId">The unique identifier of the booking.</param>
    /// <param name="companyUserId">The unique identifier of the company member making the decision.</param>
    /// <param name="request">The decision submitted by the company.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The result containing the updated booking details.</returns>
    public async Task<Result<BookingResponse>> DecideBookingAsync(
        Guid bookingId,
        Guid companyUserId,
        BookingDecisionRequest request,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        var booking = await _dbContext.Bookings
            .Include(booking => booking.Departure)
                .ThenInclude(departure => departure.Tour)
            .FirstOrDefaultAsync(
                booking => booking.BookingId == bookingId,
                cancellationToken);

        if (booking is null)
        {
            return Result<BookingResponse>.Failure(
                "Booking was not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        var companyId = booking.Departure.Tour.CompanyId;

        var isCompanyMember = await _dbContext.CompanyMembers
            .AnyAsync(
                member => member.UserId == companyUserId
                    && member.CompanyId == companyId,
                cancellationToken);

        if (!isCompanyMember)
        {
            return Result<BookingResponse>.Failure(
                "You are not authorized to manage this booking.",
                errorCode: ResultErrorCode.Forbidden);
        }

        if (booking.Status != BookingStatus.Pending)
        {
            return Result<BookingResponse>.Failure(
                "Only pending bookings can be processed.",
                errorCode: ResultErrorCode.Conflict);
        }

        if (request.IsAccepted)
        {
            if (booking.Departure.Status != DepartureStatus.Open)
            {
                return Result<BookingResponse>.Failure(
                    "This departure is not open.",
                    errorCode: ResultErrorCode.Conflict);
            }

            var confirmedParticipants = await _dbContext.Bookings
                .Where(existingBooking =>
                    existingBooking.DepartureId == booking.DepartureId
                    && existingBooking.Status == BookingStatus.Confirmed)
                .SumAsync(
                    existingBooking => (int?)existingBooking.ParticipantCount,
                    cancellationToken) ?? 0;

            var requestedTotal =
                confirmedParticipants + booking.ParticipantCount;

            if (requestedTotal > booking.Departure.Capacity)
            {
                return Result<BookingResponse>.Failure(
                    "There are not enough available seats.",
                    errorCode: ResultErrorCode.Conflict);
            }

            booking.Status = BookingStatus.Confirmed;
        }
        else
        {
            booking.Status = BookingStatus.Rejected;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        var response = new BookingResponse
        {
            BookingId = booking.BookingId,
            TourId = booking.Departure.Tour.TourId,
            DepartureId = booking.DepartureId,
            TourTitle = booking.Departure.Tour.Title,
            StartAt = booking.Departure.StartAt,
            EndAt = booking.Departure.EndAt,
            ParticipantCount = booking.ParticipantCount,
            UnitPriceSnapshot = booking.UnitPriceSnapshot,
            TotalPriceSnapshot = booking.TotalPriceSnapshot,
            Currency = booking.Currency,
            Status = booking.Status,
            CreatedAt = booking.CreatedAt
        };
        var traveler = await _dbContext.Users.AsNoTracking()
            .Where(user => user.Id == booking.TravelerId)
            .Select(user => new { user.FullName, user.Email })
            .FirstOrDefaultAsync(cancellationToken);
        response.TravelerName = traveler?.FullName ?? string.Empty;
        response.TravelerEmail = traveler?.Email ?? string.Empty;

        return Result<BookingResponse>.Success(
            response,
            request.IsAccepted
                ? "Booking confirmed successfully."
                : "Booking rejected successfully.");
    }



    /// <summary>
    /// Retrieves all bookings belonging to the specified traveler.
    /// </summary>
    /// <param name="travelerId">The unique identifier of the traveler.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The result containing the traveler's bookings.</returns>
    public async Task<Result<IReadOnlyList<BookingResponse>>> GetMyBookingsAsync(
        Guid travelerId,
        CancellationToken cancellationToken = default)
    {
        var responses = await _dbContext.Bookings
            .AsNoTracking()
            .Where(booking => booking.TravelerId == travelerId)
            .OrderByDescending(booking => booking.CreatedAt)
            .Select(booking => new BookingResponse
            {
                BookingId = booking.BookingId,
                TourId = booking.Departure.Tour.TourId,
                DepartureId = booking.DepartureId,
                TourTitle = booking.Departure.Tour.Title,
                StartAt = booking.Departure.StartAt,
                EndAt = booking.Departure.EndAt,
                ParticipantCount = booking.ParticipantCount,
                UnitPriceSnapshot = booking.UnitPriceSnapshot,
                TotalPriceSnapshot = booking.TotalPriceSnapshot,
                Currency = booking.Currency,
                Status = booking.Status,
                CreatedAt = booking.CreatedAt,
                TravelerName = _dbContext.Users.Where(user => user.Id == booking.TravelerId).Select(user => user.FullName).FirstOrDefault() ?? string.Empty,
                TravelerEmail = _dbContext.Users.Where(user => user.Id == booking.TravelerId).Select(user => user.Email).FirstOrDefault() ?? string.Empty
            })
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<BookingResponse>>.Success(
            responses,
            "Bookings retrieved successfully.");
    }

    /// <summary>Retrieves booking requests belonging to the signed-in user's companies.</summary>
    public async Task<Result<IReadOnlyList<BookingResponse>>> GetCompanyBookingsAsync(
        Guid companyUserId,
        CancellationToken cancellationToken = default)
    {
        var hasCompanyMembership = await _dbContext.CompanyMembers
            .AnyAsync(member => member.UserId == companyUserId, cancellationToken);

        if (!hasCompanyMembership)
        {
            return Result<IReadOnlyList<BookingResponse>>.Failure(
                "The signed-in user does not belong to a company.",
                errorCode: ResultErrorCode.Forbidden);
        }

        var bookings = await _dbContext.Bookings
            .AsNoTracking()
            .Where(booking => _dbContext.CompanyMembers.Any(member =>
                member.UserId == companyUserId &&
                member.CompanyId == booking.Departure.Tour.CompanyId))
            .OrderByDescending(booking => booking.CreatedAt)
            .Select(booking => new BookingResponse
            {
                BookingId = booking.BookingId,
                TourId = booking.Departure.Tour.TourId,
                DepartureId = booking.DepartureId,
                TourTitle = booking.Departure.Tour.Title,
                TravelerName = _dbContext.Users.Where(user => user.Id == booking.TravelerId).Select(user => user.FullName).FirstOrDefault() ?? string.Empty,
                TravelerEmail = _dbContext.Users.Where(user => user.Id == booking.TravelerId).Select(user => user.Email).FirstOrDefault() ?? string.Empty,
                StartAt = booking.Departure.StartAt,
                EndAt = booking.Departure.EndAt,
                ParticipantCount = booking.ParticipantCount,
                UnitPriceSnapshot = booking.UnitPriceSnapshot,
                TotalPriceSnapshot = booking.TotalPriceSnapshot,
                Currency = booking.Currency,
                Status = booking.Status,
                CreatedAt = booking.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<BookingResponse>>.Success(
            bookings,
            "Company bookings retrieved successfully.");
    }



    /// <summary>
    /// Cancels a booking owned by the specified traveler.
    /// </summary>
    /// <param name="bookingId">The unique identifier of the booking.</param>
    /// <param name="travelerId">The unique identifier of the traveler requesting cancellation.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The result containing the cancelled booking details.</returns>
    public async Task<Result<BookingResponse>> CancelBookingAsync(
        Guid bookingId,
        Guid travelerId,
        CancellationToken cancellationToken = default)
    {
        var booking = await _dbContext.Bookings
            .Include(b => b.Departure)
            .ThenInclude(d => d.Tour)
            .FirstOrDefaultAsync(
                b => b.BookingId == bookingId,
                cancellationToken);

        if (booking is null)
        {
            return Result<BookingResponse>.Failure(
                "Booking was not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        if (booking.TravelerId != travelerId)
        {
            return Result<BookingResponse>.Failure(
                "You are not authorized to cancel this booking.",
                errorCode: ResultErrorCode.Forbidden);
        }

        if (booking.Status != BookingStatus.Pending &&
            booking.Status != BookingStatus.Confirmed)
        {
            return Result<BookingResponse>.Failure(
                "Only pending or confirmed bookings can be cancelled.",
                errorCode: ResultErrorCode.Conflict);
        }

        booking.Status = BookingStatus.Cancelled;

        await _dbContext.SaveChangesAsync(cancellationToken);

        var response = new BookingResponse
        {
            BookingId = booking.BookingId,
            TourId = booking.Departure.Tour.TourId,
            DepartureId = booking.DepartureId,
            TourTitle = booking.Departure.Tour.Title,
            StartAt = booking.Departure.StartAt,
            EndAt = booking.Departure.EndAt,
            ParticipantCount = booking.ParticipantCount,
            UnitPriceSnapshot = booking.UnitPriceSnapshot,
            TotalPriceSnapshot = booking.TotalPriceSnapshot,
            Currency = booking.Currency,
            Status = booking.Status,
            CreatedAt = booking.CreatedAt
        };
        var traveler = await _dbContext.Users.AsNoTracking()
            .Where(user => user.Id == booking.TravelerId)
            .Select(user => new { user.FullName, user.Email })
            .FirstOrDefaultAsync(cancellationToken);
        response.TravelerName = traveler?.FullName ?? string.Empty;
        response.TravelerEmail = traveler?.Email ?? string.Empty;

        return Result<BookingResponse>.Success(
            response,
            "Booking was cancelled successfully.");
    }


}
