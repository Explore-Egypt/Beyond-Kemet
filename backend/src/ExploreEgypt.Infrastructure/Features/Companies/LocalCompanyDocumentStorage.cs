
using ExploreEgypt.Application.Features.Companies.DTOs;
using ExploreEgypt.Application.Features.Companies.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace ExploreEgypt.Infrastructure.Features.Companies;

public class LocalCompanyDocumentStorage : ICompanyDocumentStorage
{
    private readonly string _storagePath;

    public LocalCompanyDocumentStorage(
        IHostEnvironment environment,
        IConfiguration configuration)
    {
        var configuredPath = configuration["CompanyDocuments:StoragePath"];

        _storagePath = string.IsNullOrWhiteSpace(configuredPath)
            ? Path.GetFullPath(Path.Combine(
                environment.ContentRootPath,
                "..",
                "..",
                "Storage",
                "CompanyDocuments"))
            : Path.GetFullPath(configuredPath);
    }

    public async Task<string> SaveAsync(
        Guid companyId,
        CompanyDocumentUpload document,
        CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(document.FileName).ToLowerInvariant();
        var storedFileName = $"{Guid.NewGuid():N}{extension}";

        var companyFolder = Path.Combine(
            _storagePath,
            companyId.ToString());

        Directory.CreateDirectory(companyFolder);

        var filePath = Path.Combine(companyFolder, storedFileName);

        await using var fileStream = new FileStream(
            filePath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            81920,
            useAsync: true);

        await document.Content.CopyToAsync(
            fileStream,
            cancellationToken);

        return storedFileName;
    }

    public Task DeleteAsync(
        Guid companyId,
        string storedFileName,
        CancellationToken cancellationToken = default)
    {
        var safeFileName = Path.GetFileName(storedFileName);

        if (safeFileName != storedFileName)
            throw new InvalidOperationException("Invalid stored file name.");

        var filePath = Path.Combine(
            _storagePath,
            companyId.ToString(),
            safeFileName);

        if (File.Exists(filePath))
            File.Delete(filePath);

        return Task.CompletedTask;
    }

    public Task<Stream?> OpenReadAsync(
        Guid companyId,
        string storedFileName,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var safeFileName = Path.GetFileName(storedFileName);

        if (safeFileName != storedFileName)
            return Task.FromResult<Stream?>(null);

        var filePath = Path.Combine(
            _storagePath,
            companyId.ToString(),
            safeFileName);

        if (!File.Exists(filePath))
            return Task.FromResult<Stream?>(null);

        Stream stream = new FileStream(
            filePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            81920,
            useAsync: true);

        return Task.FromResult<Stream?>(stream);
    }
}
