
using ExploreEgypt.Application.Features.Companies.DTOs;

namespace ExploreEgypt.Application.Features.Companies.Interfaces;

/// <summary>Defines operations for company document.</summary>
public interface ICompanyDocumentStorage
{
    /// <summary>Performs the save async operation.</summary>
    Task<string> SaveAsync(
        Guid companyId,
        CompanyDocumentUpload document,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes async.</summary>
    Task DeleteAsync(
        Guid companyId,
        string storedFileName,
        CancellationToken cancellationToken = default);

    /// <summary>Performs the open read async operation.</summary>
    Task<Stream?> OpenReadAsync(
        Guid companyId,
        string storedFileName,
        CancellationToken cancellationToken = default);
}
