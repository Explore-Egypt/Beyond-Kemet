using ExploreEgypt.Mvc.Models.Companies;

namespace ExploreEgypt.Mvc.Services;

/// <summary>Runs company registration and workspace operations through the Explore Egypt API.</summary>
public interface ICompanyApiClient
{
    /// <summary>Gets the company associated with the signed-in user, if any.</summary>
    Task<CompanyDetailsViewModel?> GetMyCompanyAsync(CancellationToken cancellationToken);

    /// <summary>Submits company details and supporting documents for administrator review.</summary>
    Task RegisterCompanyAsync(CompanyApplicationViewModel model, CancellationToken cancellationToken);

    /// <summary>Gets the signed-in company's tours.</summary>
    Task<IReadOnlyList<CompanyTourViewModel>> GetMyToursAsync(CancellationToken cancellationToken);

    /// <summary>Updates one tour owned by the signed-in company.</summary>
    Task UpdateTourAsync(Guid tourId, CompanyTourFormViewModel model, CancellationToken cancellationToken);

    /// <summary>Deletes a company tour when the API confirms it has no scheduled departures.</summary>
    Task DeleteTourAsync(Guid tourId, CancellationToken cancellationToken);

    /// <summary>Gets the ordered places included in one tour.</summary>
    Task<IReadOnlyList<CompanyTourStopViewModel>> GetTourStopsAsync(Guid tourId, CancellationToken cancellationToken);

    /// <summary>Adds one published place to a tour itinerary.</summary>
    Task AddTourStopAsync(Guid tourId, AddCompanyTourStopViewModel model, CancellationToken cancellationToken);

    /// <summary>Sets the order of stops in one tour itinerary.</summary>
    Task ReorderTourStopsAsync(Guid tourId, IReadOnlyList<Guid> stopIds, CancellationToken cancellationToken);

    /// <summary>Removes one stop from a tour itinerary.</summary>
    Task RemoveTourStopAsync(Guid tourId, Guid stopId, CancellationToken cancellationToken);

    /// <summary>Changes whether a company tour is visible in the public catalog.</summary>
    Task SetTourPublishedAsync(Guid tourId, bool isPublished, CancellationToken cancellationToken);

    /// <summary>Creates a tour for the signed-in company.</summary>
    Task CreateTourAsync(CompanyTourFormViewModel model, CancellationToken cancellationToken);

    /// <summary>Gets all departure dates for one company tour.</summary>
    Task<IReadOnlyList<CompanyDepartureViewModel>> GetDeparturesAsync(Guid tourId, CancellationToken cancellationToken);

    /// <summary>Creates a departure for a company tour.</summary>
    Task CreateDepartureAsync(Guid tourId, CompanyDepartureFormViewModel model, CancellationToken cancellationToken);

    /// <summary>Updates the time and capacity of an open departure.</summary>
    Task UpdateDepartureAsync(Guid departureId, CompanyDepartureFormViewModel model, CancellationToken cancellationToken);

    /// <summary>Cancels an open departure while preserving its history.</summary>
    Task CancelDepartureAsync(Guid departureId, CancellationToken cancellationToken);

}
