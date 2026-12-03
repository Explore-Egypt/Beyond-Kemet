using ExploreEgypt.Application.Features.Favorites.DTOs;

namespace ExploreEgypt.Application.Features.Favorites.Interfaces;

public interface IFavoriteService
{
    Task<IReadOnlyList<FavoriteDto>> GetMyFavoritesAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<FavoriteResult> AddAsync(Guid userId, AddFavoriteRequest request, CancellationToken cancellationToken = default);

    Task<FavoriteResult> RemoveAsync(Guid userId, Guid placeId, CancellationToken cancellationToken = default);
}