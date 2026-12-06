using System;
using System.Collections.Generic;
using System.Text;

using ExploreEgypt.Domain.Entities.Marketplace;

namespace ExploreEgypt.Application.Features.Companies.DTOs;

public class CompanyDocumentDto
{
    public Guid CompanyDocumentId { get; set; }
    public Guid CompanyId { get; set; }
    public CompanyDocumentType DocumentType { get; set; }
    public string OriginalFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public DateTime UploadedAt { get; set; }
}
