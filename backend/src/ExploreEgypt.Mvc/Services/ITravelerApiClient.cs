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

}
