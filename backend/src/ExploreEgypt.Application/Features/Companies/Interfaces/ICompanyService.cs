
using ExploreEgypt.Application.Features.Companies.DTOs;
using ExploreEgypt.Domain.Entities.Marketplace;


namespace ExploreEgypt.Application.Features.Companies.Interfaces;

/// <summary>Defines company, tour, tour stop, and departure operations.</summary>
public interface ICompanyService
{
    // Companies
    /// <summary>Registers a company for a user and stores the required licenses.</summary>
    Task<CompanyResult> RegisterCompanyAsync(
        Guid userId,
        CreateCompanyRequest request,
        CompanyDocumentUpload tourismLicense,
        CompanyDocumentUpload commercialRegistration,
        CancellationToken cancellationToken = default);

    /// <summary>Retrieves the company associated with a user.</summary>
    Task<DataResult<CompanyDetailsDto>> GetMyCompanyAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>Retrieves a company by its identifier.</summary>
    Task<DataResult<CompanyDetailsDto>> GetCompanyByIdAsync(
        Guid companyId,
        CancellationToken cancellationToken = default);

    /// <summary>Lists companies for administrator review and status tracking.</summary>
    Task<AdminManagementPageDto<AdminCompanyManagementDto>> GetCompaniesForManagementAsync(
        CompanyVerificationStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>Lists published and unpublished tours for administrator tracking.</summary>
    Task<AdminManagementPageDto<AdminTourManagementDto>> GetToursForManagementAsync(
        bool? isPublished,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>Updates the company associated with a user.</summary>
    Task<OperationResult> UpdateCompanyAsync(
        Guid userId,
        UpdateCompanyRequest request,
        CancellationToken cancellationToken = default);

    // Company Members
    /// <summary>Retrieves the members of a user's company.</summary>
    Task<DataResult<List<CompanyMemberDto>>> GetMembersAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>Adds a member to a user's company.</summary>
    Task<OperationResult> AddMemberAsync(
        Guid userId,
        AddCompanyMemberRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Removes a member from a user's company.</summary>
    Task<OperationResult> RemoveMemberAsync(
        Guid userId,
        Guid memberId,
        CancellationToken cancellationToken = default);

    // Company Verification

    /// <summary>Retrieves the verification documents for a company.</summary>
    Task<DataResult<List<CompanyDocumentDto>>> GetCompanyDocumentsAsync(
        Guid companyId,
        CancellationToken cancellationToken = default);

    /// <summary>Downloads a verification document belonging to a company.</summary>
    Task<DataResult<CompanyDocumentDownloadDto>> DownloadCompanyDocumentAsync(
        Guid companyId,
        Guid documentId,
        CancellationToken cancellationToken = default);

    /// <summary>Records an administrator's verification decision for a company.</summary>
    Task<OperationResult> ReviewCompanyAsync(
        Guid adminId,
        Guid companyId,
        ReviewCompanyRequest request,
        CancellationToken cancellationToken = default);

    // Tours
    /// <summary>Creates a tour for a user's company.</summary>
    Task<DataResult<Guid>> CreateTourAsync(
        Guid userId,
        CreateTourRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Retrieves tours belonging to a user's company.</summary>
    Task<DataResult<List<TourDto>>> GetMyToursAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>Retrieves tours that are published for public discovery.</summary>
    Task<DataResult<List<TourDto>>> GetPublishedToursAsync(
        CancellationToken cancellationToken = default);

    /// <summary>Gets upcoming available departures for published tours that visit a place.</summary>
    /// <param name="placeId">Identifier of the place included as a tour stop.</param>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>Published tour departures that are open, upcoming, and have seats remaining.</returns>
    Task<DataResult<List<PlaceTourDto>>> GetAvailableToursForPlaceAsync(
        Guid placeId,
        CancellationToken cancellationToken = default);

    /// <summary>Retrieves a tour by its identifier.</summary>
    Task<DataResult<TourDto>> GetTourByIdAsync(
        Guid tourId,
        CancellationToken cancellationToken = default);

    /// <summary>Updates a tour owned by a user's company.</summary>
    Task<OperationResult> UpdateTourAsync(
        Guid userId,
        Guid tourId,
        UpdateTourRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes a tour owned by a user's company.</summary>
    Task<OperationResult> DeleteTourAsync(
        Guid userId,
        Guid tourId,
        CancellationToken cancellationToken = default);

    /// <summary>Changes whether a tour owned by a user's company is published.</summary>
    Task<OperationResult> SetTourPublishedAsync(
        Guid userId,
        Guid tourId,
        bool isPublished,
        CancellationToken cancellationToken = default);

    // Tour Stops
    /// <summary>Retrieves the ordered place stops for a tour.</summary>
    Task<DataResult<List<TourStopDto>>> GetTourStopsAsync(
        Guid tourId,
        CancellationToken cancellationToken = default);

    /// <summary>Adds a place as a stop on a tour.</summary>
    Task<OperationResult> AddTourStopAsync(
        Guid userId,
        Guid tourId,
        AddTourStopRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Updates a place stop on a tour.</summary>
    Task<OperationResult> UpdateTourStopAsync(
        Guid userId,
        Guid tourId,
        Guid stopId,
        UpdateTourStopRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Removes a place stop from a tour.</summary>
    Task<OperationResult> RemoveTourStopAsync(
        Guid userId,
        Guid tourId,
        Guid stopId,
        CancellationToken cancellationToken = default);

    /// <summary>Changes the order of a tour's place stops.</summary>
    Task<OperationResult> ReorderTourStopsAsync(
        Guid userId,
        Guid tourId,
        ReorderTourStopsRequest request,
        CancellationToken cancellationToken = default);

    // Departures
    /// <summary>Creates a scheduled departure for a tour.</summary>
    Task<DataResult<Guid>> CreateDepartureAsync(
        Guid userId,
        Guid tourId,
        CreateDepartureRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Retrieves the scheduled departures for a tour.</summary>
    Task<DataResult<List<DepartureDto>>> GetDeparturesAsync(
        Guid tourId,
        CancellationToken cancellationToken = default);

    /// <summary>Retrieves a departure by its identifier.</summary>
    Task<DataResult<DepartureDto>> GetDepartureByIdAsync(
        Guid departureId,
        CancellationToken cancellationToken = default);

    /// <summary>Updates a scheduled departure.</summary>
    Task<OperationResult> UpdateDepartureAsync(
        Guid userId,
        Guid departureId,
        UpdateDepartureRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Cancels a scheduled departure.</summary>
    Task<OperationResult> CancelDepartureAsync(
        Guid userId,
        Guid departureId,
        CancellationToken cancellationToken = default);
}
