using ExploreEgypt.Application.Features.PlaceReviews.DTOs;
using ExploreEgypt.Application.Features.PlaceReviews.Interfaces;
using ExploreEgypt.Domain.Entities.Engagement;
using ExploreEgypt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using ExploreEgypt.Application.Common.Results;

namespace ExploreEgypt.Infrastructure.Services;

public class PlaceReviewService : IPlaceReviewService
{
    private readonly ExploreEgyptDbContext _dbContext;

    public PlaceReviewService(ExploreEgyptDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<PlaceReviewDto>> GetByPlaceAsync(Guid placeId, CancellationToken cancellationToken = default)
    {
        var reviews = await _dbContext.PlaceReviews
            .AsNoTracking()
            .Include(x => x.Place)
            .Where(x => x.PlaceId == placeId && x.Status == PlaceReviewStatuses.Approved)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        return reviews.Select(Map).ToList();
    }

    public async Task<PlaceReviewDto?> GetByIdAsync(Guid reviewId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var review = await _dbContext.PlaceReviews
            .AsNoTracking()
            .Include(x => x.Place)
            .FirstOrDefaultAsync(x => x.ReviewId == reviewId
                && (isAdmin || x.Status == PlaceReviewStatuses.Approved),
                cancellationToken);

        return review is null ? null : Map(review);
    }

    public async Task<Result<PlaceReviewDto>> CreateAsync(Guid userId, CreatePlaceReviewRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Rating < 1 || request.Rating > 5)
        {
            return Result<PlaceReviewDto>.Failure(
                "Rating must be between 1 and 5.",
                errorCode: ResultErrorCode.Validation);
        }

        var place = await _dbContext.Places
            .FirstOrDefaultAsync(x => x.PlaceId == request.PlaceId, cancellationToken);

        if (place is null)
        {
            return Result<PlaceReviewDto>.Failure(
                "Place not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        if (!place.IsPublished)
        {
            return Result<PlaceReviewDto>.Failure(
                "This place is not published.",
                errorCode: ResultErrorCode.Conflict);
        }

        var alreadyReviewed = await _dbContext.PlaceReviews
            .AnyAsync(x => x.PlaceId == request.PlaceId && x.UserId == userId, cancellationToken);

        if (alreadyReviewed)
        {
            return Result<PlaceReviewDto>.Failure(
                "You have already reviewed this place.",
                errorCode: ResultErrorCode.Conflict);
        }

        var review = new PlaceReview
        {
            UserId = userId,
            Place = place,
            Rating = request.Rating,
            Comment = request.Comment.Trim(),
            Status = PlaceReviewStatuses.Approved
        };

        _dbContext.PlaceReviews.Add(review);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<PlaceReviewDto>.Success(Map(review), "Review created successfully.");
    }

    public async Task<Result<PlaceReviewDto>> UpdateAsync(Guid userId, Guid reviewId, UpdatePlaceReviewRequest request, CancellationToken cancellationToken = default)
    {
        var review = await _dbContext.PlaceReviews
            .Include(x => x.Place)
            .FirstOrDefaultAsync(x => x.ReviewId == reviewId, cancellationToken);

        if (review is null)
        {
            return Result<PlaceReviewDto>.Failure(
                "Review not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        if (review.UserId != userId)
        {
            return Result<PlaceReviewDto>.Failure(
                "You can only update your own review.",
                errorCode: ResultErrorCode.Forbidden);
        }

        if (request.Rating < 1 || request.Rating > 5)
        {
            return Result<PlaceReviewDto>.Failure(
                "Rating must be between 1 and 5.",
                errorCode: ResultErrorCode.Validation);
        }

        review.Rating = request.Rating;
        review.Comment = request.Comment.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<PlaceReviewDto>.Success(Map(review), "Review updated successfully.");
    }

    public async Task<Result<PlaceReviewDto>> DeleteAsync(Guid userId, Guid reviewId, CancellationToken cancellationToken = default)
    {
        var review = await _dbContext.PlaceReviews
            .Include(x => x.Place)
            .FirstOrDefaultAsync(x => x.ReviewId == reviewId, cancellationToken);

        if (review is null)
        {
            return Result<PlaceReviewDto>.Failure(
                "Review not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        if (review.UserId != userId)
        {
            return Result<PlaceReviewDto>.Failure(
                "You can only delete your own review.",
                errorCode: ResultErrorCode.Forbidden);
        }

        var dto = Map(review);

        _dbContext.PlaceReviews.Remove(review);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<PlaceReviewDto>.Success(dto, "Review deleted successfully.");
    }

    public async Task<Result<PlaceReviewDto>> UpdateStatusAsync(Guid reviewId, UpdatePlaceReviewStatusRequest request, CancellationToken cancellationToken = default)
    {
        var status = request.Status.Trim();

        if (!PlaceReviewStatuses.IsValid(status))
        {
            return Result<PlaceReviewDto>.Failure(
                "Invalid review status.",
                errorCode: ResultErrorCode.Validation);
        }

        var review = await _dbContext.PlaceReviews
            .Include(x => x.Place)
            .FirstOrDefaultAsync(x => x.ReviewId == reviewId, cancellationToken);

        if (review is null)
        {
            return Result<PlaceReviewDto>.Failure(
                "Review not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        review.Status = status;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<PlaceReviewDto>.Success(Map(review), "Review status updated successfully.");
    }

    private static PlaceReviewDto Map(PlaceReview review)
    {
        return new PlaceReviewDto
        {
            ReviewId = review.ReviewId,
            PlaceId = review.PlaceId,
            PlaceName = review.Place != null ? review.Place.Name : null,
            UserId = review.UserId,
            Rating = review.Rating,
            Comment = review.Comment,
            Status = review.Status,
            CreatedAt = review.CreatedAt
        };
    } 
}