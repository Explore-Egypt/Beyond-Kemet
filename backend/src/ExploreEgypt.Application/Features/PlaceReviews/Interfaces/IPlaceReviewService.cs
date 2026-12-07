using ExploreEgypt.Application.Features.PlaceReviews.DTOs;

namespace ExploreEgypt.Application.Features.PlaceReviews.Interfaces;

public interface IPlaceReviewService
{
    Task<IReadOnlyList<PlaceReviewDto>> GetByPlaceAsync(Guid placeId, CancellationToken cancellationToken = default);

    Task<PlaceReviewDto?> GetByIdAsync(Guid reviewId, bool isAdmin, CancellationToken cancellationToken = default);

    Task<PlaceReviewResult> CreateAsync(Guid userId, CreatePlaceReviewRequest request, CancellationToken cancellationToken = default);

    Task<PlaceReviewResult> UpdateAsync(Guid userId, Guid reviewId, UpdatePlaceReviewRequest request, CancellationToken cancellationToken = default);

    Task<PlaceReviewResult> DeleteAsync(Guid userId, Guid reviewId, CancellationToken cancellationToken = default);

    Task<PlaceReviewResult> UpdateStatusAsync(Guid reviewId, UpdatePlaceReviewStatusRequest request, CancellationToken cancellationToken = default);
}