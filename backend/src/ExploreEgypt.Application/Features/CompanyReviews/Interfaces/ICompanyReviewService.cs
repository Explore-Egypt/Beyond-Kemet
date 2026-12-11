using ExploreEgypt.Application.Features.CompanyReviews.DTOs;
using ExploreEgypt.Application.Common.Results;

namespace ExploreEgypt.Application.Features.CompanyReviews.Interfaces;

public interface ICompanyReviewService
{
    Task<IReadOnlyList<CompanyReviewDto>> GetByCompanyAsync(Guid companyId, CancellationToken cancellationToken = default);

    Task<CompanyReviewDto?> GetByIdAsync(Guid reviewId, bool isAdmin, CancellationToken cancellationToken = default);

    Task<Result<CompanyReviewDto>> CreateAsync(Guid userId, CreateCompanyReviewRequest request, CancellationToken cancellationToken = default);
    Task<Result<CompanyReviewDto>> UpdateAsync(Guid userId, Guid reviewId, UpdateCompanyReviewRequest request, CancellationToken cancellationToken = default);
    Task<Result<CompanyReviewDto>> DeleteAsync(Guid userId, Guid reviewId, CancellationToken cancellationToken = default);
    Task<Result<CompanyReviewDto>> UpdateStatusAsync(Guid reviewId, UpdateCompanyReviewStatusRequest request, CancellationToken cancellationToken = default);
}