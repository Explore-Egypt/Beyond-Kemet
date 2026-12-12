using ExploreEgypt.Application.Features.CompanyReviews.DTOs;
using ExploreEgypt.Application.Features.CompanyReviews.Interfaces;
using ExploreEgypt.Domain.Entities.Engagement;
using ExploreEgypt.Domain.Entities.Marketplace;
using ExploreEgypt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using ExploreEgypt.Application.Common.Results;

namespace ExploreEgypt.Infrastructure.Services;

public class CompanyReviewService : ICompanyReviewService
{
    private readonly ExploreEgyptDbContext _dbContext;

    public CompanyReviewService(ExploreEgyptDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<CompanyReviewDto>> GetByCompanyAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        var reviews = await _dbContext.CompanyReviews
            .AsNoTracking()
            .Include(x => x.Company)
            .Where(x => x.CompanyId == companyId && x.Status == CompanyReviewStatuses.Approved)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        return reviews.Select(Map).ToList();
    }

    public async Task<CompanyReviewDto?> GetByIdAsync(Guid reviewId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var review = await _dbContext.CompanyReviews
            .AsNoTracking()
            .Include(x => x.Company)
            .FirstOrDefaultAsync(x => x.ReviewId == reviewId
                && (isAdmin || x.Status == CompanyReviewStatuses.Approved),
                cancellationToken);

        return review is null ? null : Map(review);
    }

    public async Task<Result<CompanyReviewDto>> CreateAsync(Guid userId, CreateCompanyReviewRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Rating < 1 || request.Rating > 5)
        {
            return Result<CompanyReviewDto>.Failure(
                "Rating must be between 1 and 5.",
                errorCode: ResultErrorCode.Validation);
        }

        var company = await _dbContext.Companies
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId, cancellationToken);

        if (company is null)
        {
            return Result<CompanyReviewDto>.Failure(
                "Company not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        if (company.VerificationStatus != CompanyVerificationStatus.Approved)
        {
            return Result<CompanyReviewDto>.Failure(
                "This company is not approved.",
                errorCode: ResultErrorCode.Conflict);
        }

        var alreadyReviewed = await _dbContext.CompanyReviews
            .AnyAsync(x => x.CompanyId == request.CompanyId && x.UserId == userId, cancellationToken);

        if (alreadyReviewed)
        {
            return Result<CompanyReviewDto>.Failure(
                "You have already reviewed this company.",
                errorCode: ResultErrorCode.Conflict);
        }

        var review = new CompanyReview
        {
            UserId = userId,
            Company = company,
            Rating = request.Rating,
            Comment = request.Comment?.Trim() ?? string.Empty,
            Status = CompanyReviewStatuses.Approved
        };

        _dbContext.CompanyReviews.Add(review);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<CompanyReviewDto>.Success(Map(review), "Review created successfully.");
    }

    public async Task<Result<CompanyReviewDto>> UpdateAsync(Guid userId, Guid reviewId, UpdateCompanyReviewRequest request, CancellationToken cancellationToken = default)
    {
        var review = await _dbContext.CompanyReviews
            .Include(x => x.Company)
            .FirstOrDefaultAsync(x => x.ReviewId == reviewId, cancellationToken);

        if (review is null)
        {
            return Result<CompanyReviewDto>.Failure(
                "Review not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        if (review.UserId != userId)
        {
            return Result<CompanyReviewDto>.Failure(
                "You can only update your own review.",
                errorCode: ResultErrorCode.Forbidden);
        }

        if (request.Rating < 1 || request.Rating > 5)
        {
            return Result<CompanyReviewDto>.Failure(
                "Rating must be between 1 and 5.",
                errorCode: ResultErrorCode.Validation);
        }

        review.Rating = request.Rating;
        review.Comment = request.Comment?.Trim() ?? string.Empty;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<CompanyReviewDto>.Success(Map(review), "Review updated successfully.");
    }
    public async Task<Result<CompanyReviewDto>> DeleteAsync(Guid userId, Guid reviewId, CancellationToken cancellationToken = default)
    {
        var review = await _dbContext.CompanyReviews
            .Include(x => x.Company)
            .FirstOrDefaultAsync(x => x.ReviewId == reviewId, cancellationToken);

        if (review is null)
        {
            return Result<CompanyReviewDto>.Failure(
                "Review not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        if (review.UserId != userId)
        {
            return Result<CompanyReviewDto>.Failure(
                "You can only delete your own review.",
                errorCode: ResultErrorCode.Forbidden);
        }

        var dto = Map(review);

        _dbContext.CompanyReviews.Remove(review);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<CompanyReviewDto>.Success(dto, "Review deleted successfully.");
    }

    public async Task<Result<CompanyReviewDto>> UpdateStatusAsync(Guid reviewId, UpdateCompanyReviewStatusRequest request, CancellationToken cancellationToken = default)
    {
        var status = request.Status.Trim();

        if (!CompanyReviewStatuses.IsValid(status))
        {
            return Result<CompanyReviewDto>.Failure(
                "Invalid review status.",
                errorCode: ResultErrorCode.Validation);
        }

        var review = await _dbContext.CompanyReviews
            .Include(x => x.Company)
            .FirstOrDefaultAsync(x => x.ReviewId == reviewId, cancellationToken);

        if (review is null)
        {
            return Result<CompanyReviewDto>.Failure(
                "Review not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        review.Status = status;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<CompanyReviewDto>.Success(Map(review), "Review status updated successfully.");
    }

    private static CompanyReviewDto Map(CompanyReview review)
    {
        return new CompanyReviewDto
        {
            ReviewId = review.ReviewId,
            CompanyId = review.CompanyId,
            CompanyName = review.Company != null ? review.Company.Name : null,
            UserId = review.UserId,
            Rating = review.Rating,
            Comment = review.Comment,
            Status = review.Status,
            CreatedAt = review.CreatedAt
        };
    }
}
