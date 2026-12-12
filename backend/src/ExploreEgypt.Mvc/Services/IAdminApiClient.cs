using ExploreEgypt.Mvc.Models.Admin;

namespace ExploreEgypt.Mvc.Services;

/// <summary>Provides administrator-only catalog operations through the API.</summary>
public interface IAdminApiClient
{
    /// <summary>Searches all places with an optional publication filter.</summary>
    Task<AdminPlacesPageViewModel> GetPlacesAsync(string? search, bool? isPublished, int page, CancellationToken cancellationToken);

    /// <summary>Changes a place's public visibility.</summary>
    Task SetPlacePublishedAsync(Guid placeId, bool isPublished, CancellationToken cancellationToken);
    Task<AdminPlaceFormViewModel?> GetPlaceDetailsAsync(Guid placeId, CancellationToken cancellationToken);
    Task<Guid> CreatePlaceAsync(AdminPlaceFormViewModel request, CancellationToken cancellationToken);
    Task UpdatePlaceAsync(AdminPlaceFormViewModel request, CancellationToken cancellationToken);
    Task AddPlaceImageAsync(Guid placeId, string imageUrl, string altText, CancellationToken cancellationToken);
    Task SetPrimaryPlaceImageAsync(Guid placeId, AdminPlaceImageViewModel image, CancellationToken cancellationToken);
    Task DeletePlaceImageAsync(Guid placeId, Guid imageId, CancellationToken cancellationToken);
    Task DeletePlaceAsync(Guid placeId, CancellationToken cancellationToken);

    /// <summary>Gets a company application by its identifier.</summary>
    Task<ExploreEgypt.Mvc.Models.Companies.CompanyDetailsViewModel?> GetCompanyAsync(Guid companyId, CancellationToken cancellationToken);

    /// <summary>Gets registration documents for one company application.</summary>
    Task<IReadOnlyList<AdminCompanyDocumentViewModel>> GetCompanyDocumentsAsync(Guid companyId, CancellationToken cancellationToken);

    /// <summary>Downloads one registration document.</summary>
    Task<(byte[] Content, string ContentType, string FileName)> DownloadCompanyDocumentAsync(Guid companyId, Guid documentId, CancellationToken cancellationToken);

    /// <summary>Approves or rejects a pending company application.</summary>
    Task ReviewCompanyAsync(Guid companyId, bool isApproved, CancellationToken cancellationToken);

    /// <summary>Gets a page of companies with an optional verification status.</summary>
    Task<AdminManagementPageViewModel<AdminCompanyViewModel>> GetCompaniesAsync(string? status, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>Gets a page of tours with an optional publication filter.</summary>
    Task<AdminManagementPageViewModel<AdminTourViewModel>> GetToursAsync(bool? isPublished, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>Gets the number of registered traveler accounts.</summary>
    Task<int> GetTravelerCountAsync(CancellationToken cancellationToken);

    /// <summary>Gets the newest published places for the dashboard.</summary>
    Task<IReadOnlyList<ManagedPlaceViewModel>> GetRecentlyPublishedPlacesAsync(CancellationToken cancellationToken);

    /// <summary>Gets totals and recent records for the administrator overview.</summary>
    Task<AdminOverviewViewModel> GetOverviewAsync(CancellationToken cancellationToken);
}
