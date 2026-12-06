
using ExploreEgypt.Application.Features.Companies.DTOs;

namespace ExploreEgypt.Application.Features.Companies.Interfaces;

public interface ICompanyDocumentStorage
{
    Task<string> SaveAsync(
        Guid companyId,
        CompanyDocumentUpload document,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid companyId,
        string storedFileName,
        CancellationToken cancellationToken = default);

    Task<Stream?> OpenReadAsync(
        Guid companyId,
        string storedFileName,
        CancellationToken cancellationToken = default);
}
