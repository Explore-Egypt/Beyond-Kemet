using ExploreEgypt.Application.Features.Favorites.DTOs;
using ExploreEgypt.Application.Common.Results;

namespace ExploreEgypt.Application.Features.Favorites.Interfaces;

public interface IFavoriteService
{
    Task<IReadOnlyList<FavoriteDto>> GetMyFavoritesAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<Result<FavoriteDto>> AddAsync(Guid userId, AddFavoriteRequest request, CancellationToken cancellationToken = default);
    Task<Result<FavoriteDto>> RemoveAsync(Guid userId, Guid placeId, CancellationToken cancellationToken = default);
}