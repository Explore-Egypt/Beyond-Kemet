using ExploreEgypt.Mvc.Models.Tours;
using ExploreEgypt.Mvc.Models.Traveler;

namespace ExploreEgypt.Mvc.Services;

/// <summary>Runs authenticated traveler operations through the Explore Egypt API.</summary>
public interface ITravelerApiClient
{
    /// <summary>Gets the current traveler's saved places.</summary>
    Task<IReadOnlyList<FavoritePlaceViewModel>> GetFavoritesAsync(CancellationToken cancellationToken);

    /// <summary>Saves a place for the current traveler.</summary>
    Task<string> AddFavoriteAsync(Guid placeId, CancellationToken cancellationToken);

    /// <summary>Removes a saved place for the current traveler.</summary>
    Task<string> RemoveFavoriteAsync(Guid placeId, CancellationToken cancellationToken);

    /// <summary>Gets the current traveler's booking requests.</summary>
    Task<IReadOnlyList<TravelerBookingViewModel>> GetMyBookingsAsync(CancellationToken cancellationToken);

    /// <summary>Gets details for an upcoming departure.</summary>
    Task<TourDepartureViewModel?> GetDepartureAsync(Guid departureId, CancellationToken cancellationToken);

    /// <summary>Requests seats on a departure for the current traveler.</summary>
    Task<string> CreateBookingAsync(Guid departureId, int participantCount, CancellationToken cancellationToken);

    /// <summary>Cancels a booking owned by the current traveler.</summary>
    Task<string> CancelBookingAsync(Guid bookingId, CancellationToken cancellationToken);
}
