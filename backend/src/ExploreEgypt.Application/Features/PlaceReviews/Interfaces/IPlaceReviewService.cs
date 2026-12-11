using ExploreEgypt.Application.Features.PlaceReviews.DTOs;
using ExploreEgypt.Application.Common.Results;

namespace ExploreEgypt.Application.Features.PlaceReviews.Interfaces;

public interface IPlaceReviewService
{
    Task<IReadOnlyList<PlaceReviewDto>> GetByPlaceAsync(Guid placeId, CancellationToken cancellationToken = default);

    Task<PlaceReviewDto?> GetByIdAsync(Guid reviewId, bool isAdmin, CancellationToken cancellationToken = default);

    Task<Result<PlaceReviewDto>> CreateAsync(Guid userId, CreatePlaceReviewRequest request, CancellationToken cancellationToken = default);
    Task<Result<PlaceReviewDto>> UpdateAsync(Guid userId, Guid reviewId, UpdatePlaceReviewRequest request, CancellationToken cancellationToken = default);
    Task<Result<PlaceReviewDto>> DeleteAsync(Guid userId, Guid reviewId, CancellationToken cancellationToken = default);
    Task<Result<PlaceReviewDto>> UpdateStatusAsync(Guid reviewId, UpdatePlaceReviewStatusRequest request, CancellationToken cancellationToken = default);
}