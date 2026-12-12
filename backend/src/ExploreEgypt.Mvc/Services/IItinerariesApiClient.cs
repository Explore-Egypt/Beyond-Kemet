using ExploreEgypt.Mvc.Models.Itineraries;

namespace ExploreEgypt.Mvc.Services;

public interface IItinerariesApiClient
{
    Task<IReadOnlyList<ItinerarySummaryViewModel>> GetMineAsync(CancellationToken cancellationToken);
    Task<ItineraryDetailsViewModel> GenerateAsync(GenerateItineraryFormViewModel request, CancellationToken cancellationToken);
    Task<ItineraryDetailsViewModel> GetByIdAsync(Guid itineraryId, CancellationToken cancellationToken);
    Task<ItineraryDetailsViewModel> UpdateAsync(UpdateItineraryFormViewModel request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid itineraryId, CancellationToken cancellationToken);
}
