using ExploreEgypt.Mvc.Models.Places;

namespace ExploreEgypt.Mvc.Services;

/// <summary>Reads and creates place reviews through the Explore Egypt API.</summary>
public interface IPlaceReviewsApiClient
{
    /// <summary>Gets approved reviews for one published place.</summary>
    Task<IReadOnlyList<PlaceReviewViewModel>> GetByPlaceAsync(Guid placeId, CancellationToken cancellationToken);

    /// <summary>Creates a review for the signed-in traveler.</summary>
    Task<string> CreateAsync(PlaceReviewFormViewModel model, CancellationToken cancellationToken);
}
