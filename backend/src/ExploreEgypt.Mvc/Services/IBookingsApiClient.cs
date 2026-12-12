using ExploreEgypt.Mvc.Models.Bookings;

namespace ExploreEgypt.Mvc.Services;

/// <summary>Runs traveler and company booking operations through the API.</summary>
public interface IBookingsApiClient
{
    Task<IReadOnlyList<BookingViewModel>> GetMyBookingsAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<BookingViewModel>> GetCompanyBookingsAsync(CancellationToken cancellationToken);
    Task<BookingViewModel> CreateBookingAsync(CreateBookingViewModel request, CancellationToken cancellationToken);
    Task<BookingViewModel> DecideBookingAsync(Guid bookingId, bool isAccepted, CancellationToken cancellationToken);
    Task CancelBookingAsync(Guid bookingId, CancellationToken cancellationToken);
}
