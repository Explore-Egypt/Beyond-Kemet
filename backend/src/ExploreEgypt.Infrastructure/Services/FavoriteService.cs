using ExploreEgypt.Application.Features.Favorites.DTOs;
using ExploreEgypt.Application.Features.Favorites.Interfaces;
using ExploreEgypt.Domain.Entities.Engagement;
using ExploreEgypt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using ExploreEgypt.Application.Common.Results;

namespace ExploreEgypt.Infrastructure.Services;

public class FavoriteService : IFavoriteService
{
    private readonly ExploreEgyptDbContext _dbContext;

    public FavoriteService(ExploreEgyptDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<FavoriteDto>> GetMyFavoritesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var favorites = await _dbContext.Favorites
            .AsNoTracking()
            .Include(x => x.Place)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        return favorites.Select(Map).ToList();
    }

    public async Task<Result<FavoriteDto>> AddAsync(Guid userId, AddFavoriteRequest request, CancellationToken cancellationToken = default)
    {
        var place = await _dbContext.Places
            .FirstOrDefaultAsync(x => x.PlaceId == request.PlaceId, cancellationToken);

        if (place is null)
        {
            return Result<FavoriteDto>.Failure(
                "Place not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        var alreadyFavorite = await _dbContext.Favorites
            .AnyAsync(x => x.UserId == userId && x.PlaceId == request.PlaceId, cancellationToken);

        if (alreadyFavorite)
        {
            return Result<FavoriteDto>.Failure(
                "This place is already in your favorites.",
                errorCode: ResultErrorCode.Conflict);
        }

        var favorite = new Favorite
        {
            UserId = userId,
            Place = place
        };

        _dbContext.Favorites.Add(favorite);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<FavoriteDto>.Success(Map(favorite), "Place added to favorites.");
    }

    public async Task<Result<FavoriteDto>> RemoveAsync(Guid userId, Guid placeId, CancellationToken cancellationToken = default)
    {
        var favorite = await _dbContext.Favorites
            .Include(x => x.Place)
            .FirstOrDefaultAsync(x => x.UserId == userId && x.PlaceId == placeId, cancellationToken);

        if (favorite is null)
        {
            return Result<FavoriteDto>.Failure(
                "Favorite not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        var dto = Map(favorite);

        _dbContext.Favorites.Remove(favorite);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<FavoriteDto>.Success(dto, "Place removed from favorites.");
    }

    private static FavoriteDto Map(Favorite favorite)
    {
        return new FavoriteDto
        {
            PlaceId = favorite.PlaceId,
            PlaceName = favorite.Place != null ? favorite.Place.Name : null,
            CreatedAt = favorite.CreatedAt
        };
    }
}