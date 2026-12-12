using ExploreEgypt.Mvc.Models.Tours;

namespace ExploreEgypt.Mvc.Services;

/// <summary>Reads and creates traveler reviews for tour companies.</summary>
public interface ICompanyReviewsApiClient
{
    /// <summary>Gets approved reviews for one company.</summary>
    Task<IReadOnlyList<CompanyReviewViewModel>> GetByCompanyAsync(Guid companyId, CancellationToken cancellationToken);

    /// <summary>Creates a review for one approved company.</summary>
    Task<string> CreateAsync(CompanyReviewFormViewModel model, CancellationToken cancellationToken);
}
