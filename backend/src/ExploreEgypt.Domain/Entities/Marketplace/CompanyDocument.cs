namespace ExploreEgypt.Domain.Entities.Marketplace;

public class CompanyDocument
{
    public Guid CompanyDocumentId { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public CompanyDocumentType DocumentType { get; set; }
    public string OriginalFileName { get; set; } = string.Empty;
    public string StoredFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    public Company? Company { get; set; }
}
