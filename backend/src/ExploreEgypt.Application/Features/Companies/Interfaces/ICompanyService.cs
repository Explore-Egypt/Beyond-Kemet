
using ExploreEgypt.Application.Features.Companies.DTOs;
using ExploreEgypt.Domain.Entities.Marketplace;


namespace ExploreEgypt.Application.Features.Companies.Interfaces;

public interface ICompanyService
{
    // Companies
    Task<CompanyResult> RegisterCompanyAsync(
        Guid userId,
        CreateCompanyRequest request,
        CompanyDocumentUpload tourismLicense,
        CompanyDocumentUpload commercialRegistration,
        CancellationToken cancellationToken = default);

    Task<DataResult<CompanyDetailsDto>> GetMyCompanyAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<DataResult<CompanyDetailsDto>> GetCompanyByIdAsync(
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<OperationResult> UpdateCompanyAsync(
        Guid userId,
        UpdateCompanyRequest request,
        CancellationToken cancellationToken = default);

    // Company Members
    Task<DataResult<List<CompanyMemberDto>>> GetMembersAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<OperationResult> AddMemberAsync(
        Guid userId,
        AddCompanyMemberRequest request,
        CancellationToken cancellationToken = default);

    Task<OperationResult> RemoveMemberAsync(
        Guid userId,
        Guid memberId,
        CancellationToken cancellationToken = default);

    // Company Verification

    Task<DataResult<List<CompanyDocumentDto>>> GetCompanyDocumentsAsync(
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<DataResult<CompanyDocumentDownloadDto>> DownloadCompanyDocumentAsync(
        Guid companyId,
        Guid documentId,
        CancellationToken cancellationToken = default);

    Task<OperationResult> ReviewCompanyAsync(
        Guid adminId,
        Guid companyId,
        ReviewCompanyRequest request,
        CancellationToken cancellationToken = default);

    // Tours
    Task<DataResult<Guid>> CreateTourAsync(
        Guid userId,
        CreateTourRequest request,
        CancellationToken cancellationToken = default);

    Task<DataResult<List<TourDto>>> GetMyToursAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<DataResult<List<TourDto>>> GetPublishedToursAsync(
        CancellationToken cancellationToken = default);

    Task<DataResult<TourDto>> GetTourByIdAsync(
        Guid tourId,
        CancellationToken cancellationToken = default);

    Task<OperationResult> UpdateTourAsync(
        Guid userId,
        Guid tourId,
        UpdateTourRequest request,
        CancellationToken cancellationToken = default);

    Task<OperationResult> DeleteTourAsync(
        Guid userId,
        Guid tourId,
        CancellationToken cancellationToken = default);

    Task<OperationResult> SetTourPublishedAsync(
        Guid userId,
        Guid tourId,
        bool isPublished,
        CancellationToken cancellationToken = default);

    // Tour Stops
    Task<DataResult<List<TourStopDto>>> GetTourStopsAsync(
        Guid tourId,
        CancellationToken cancellationToken = default);

    Task<OperationResult> AddTourStopAsync(
        Guid userId,
        Guid tourId,
        AddTourStopRequest request,
        CancellationToken cancellationToken = default);

    Task<OperationResult> UpdateTourStopAsync(
        Guid userId,
        Guid tourId,
        Guid stopId,
        UpdateTourStopRequest request,
        CancellationToken cancellationToken = default);

    Task<OperationResult> RemoveTourStopAsync(
        Guid userId,
        Guid tourId,
        Guid stopId,
        CancellationToken cancellationToken = default);

    Task<OperationResult> ReorderTourStopsAsync(
        Guid userId,
        Guid tourId,
        ReorderTourStopsRequest request,
        CancellationToken cancellationToken = default);

    // Departures
    Task<DataResult<Guid>> CreateDepartureAsync(
        Guid userId,
        Guid tourId,
        CreateDepartureRequest request,
        CancellationToken cancellationToken = default);

    Task<DataResult<List<DepartureDto>>> GetDeparturesAsync(
        Guid tourId,
        CancellationToken cancellationToken = default);

    Task<DataResult<DepartureDto>> GetDepartureByIdAsync(
        Guid departureId,
        CancellationToken cancellationToken = default);

    Task<OperationResult> UpdateDepartureAsync(
        Guid userId,
        Guid departureId,
        UpdateDepartureRequest request,
        CancellationToken cancellationToken = default);

    Task<OperationResult> CancelDepartureAsync(
        Guid userId,
        Guid departureId,
        CancellationToken cancellationToken = default);
}
