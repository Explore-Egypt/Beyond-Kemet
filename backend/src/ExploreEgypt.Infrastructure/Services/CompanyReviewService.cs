using ExploreEgypt.Application.Features.CompanyReviews.DTOs;
using ExploreEgypt.Application.Features.CompanyReviews.Interfaces;
using ExploreEgypt.Domain.Entities.Engagement;
using ExploreEgypt.Domain.Entities.Marketplace;
using ExploreEgypt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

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

    public async Task<CompanyReviewResult> CreateAsync(Guid userId, CreateCompanyReviewRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Rating < 1 || request.Rating > 5)
        {
            return CompanyReviewResult.Failure("Rating must be between 1 and 5.");
        }

        var company = await _dbContext.Companies
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId, cancellationToken);

        if (company is null)
        {
            return CompanyReviewResult.Failure("Company not found.");
        }
        if (company.VerificationStatus != CompanyVerificationStatus.Approved)
        {
            return CompanyReviewResult.Failure("This company is not approved.");
        }

        var alreadyReviewed = await _dbContext.CompanyReviews
            .AnyAsync(x => x.CompanyId == request.CompanyId && x.UserId == userId, cancellationToken);

        if (alreadyReviewed)
        {
            return CompanyReviewResult.Failure("You have already reviewed this company.");
        }

        var review = new CompanyReview
        {
            UserId = userId,
            Company = company,
            Rating = request.Rating,
            Comment = request.Comment.Trim(),
            Status = CompanyReviewStatuses.Approved
        };

        _dbContext.CompanyReviews.Add(review);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return CompanyReviewResult.Success(Map(review), "Review created successfully.");
    }

    public async Task<CompanyReviewResult> UpdateAsync(Guid userId, Guid reviewId, UpdateCompanyReviewRequest request, CancellationToken cancellationToken = default)
    {
        var review = await _dbContext.CompanyReviews
            .Include(x => x.Company)
            .FirstOrDefaultAsync(x => x.ReviewId == reviewId, cancellationToken);

        if (review is null)
        {
            return CompanyReviewResult.Failure("Review not found.");
        }

        if (review.UserId != userId)
        {
            return CompanyReviewResult.Failure("You can only update your own review.");
        }

        if (request.Rating < 1 || request.Rating > 5)
        {
            return CompanyReviewResult.Failure("Rating must be between 1 and 5.");
        }

        review.Rating = request.Rating;
        review.Comment = request.Comment.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);

        return CompanyReviewResult.Success(Map(review), "Review updated successfully.");
    }

    public async Task<CompanyReviewResult> DeleteAsync(Guid userId, Guid reviewId, CancellationToken cancellationToken = default)
    {
        var review = await _dbContext.CompanyReviews
            .Include(x => x.Company)
            .FirstOrDefaultAsync(x => x.ReviewId == reviewId, cancellationToken);

        if (review is null)
        {
            return CompanyReviewResult.Failure("Review not found.");
        }

        if (review.UserId != userId)
        {
            return CompanyReviewResult.Failure("You can only delete your own review.");
        }

        var dto = Map(review);

        _dbContext.CompanyReviews.Remove(review);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return CompanyReviewResult.Success(dto, "Review deleted successfully.");
    }

    public async Task<CompanyReviewResult> UpdateStatusAsync(Guid reviewId, UpdateCompanyReviewStatusRequest request, CancellationToken cancellationToken = default)
    {
        var status = request.Status.Trim();

        if (!CompanyReviewStatuses.IsValid(status))
        {
            return CompanyReviewResult.Failure("Invalid review status.");
        }

        var review = await _dbContext.CompanyReviews
            .Include(x => x.Company)
            .FirstOrDefaultAsync(x => x.ReviewId == reviewId, cancellationToken);

        if (review is null)
        {
            return CompanyReviewResult.Failure("Review not found.");
        }

        review.Status = status;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return CompanyReviewResult.Success(Map(review), "Review status updated successfully.");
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