using ExploreEgypt.Application.Features.CompanyReviews.DTOs;

namespace ExploreEgypt.Application.Features.CompanyReviews.Interfaces;

public interface ICompanyReviewService
{
    Task<IReadOnlyList<CompanyReviewDto>> GetByCompanyAsync(Guid companyId, CancellationToken cancellationToken = default);

    Task<CompanyReviewDto?> GetByIdAsync(Guid reviewId, bool isAdmin, CancellationToken cancellationToken = default);

    Task<CompanyReviewResult> CreateAsync(Guid userId, CreateCompanyReviewRequest request, CancellationToken cancellationToken = default);

    Task<CompanyReviewResult> UpdateAsync(Guid userId, Guid reviewId, UpdateCompanyReviewRequest request, CancellationToken cancellationToken = default);

    Task<CompanyReviewResult> DeleteAsync(Guid userId, Guid reviewId, CancellationToken cancellationToken = default);

    Task<CompanyReviewResult> UpdateStatusAsync(Guid reviewId, UpdateCompanyReviewStatusRequest request, CancellationToken cancellationToken = default);
}