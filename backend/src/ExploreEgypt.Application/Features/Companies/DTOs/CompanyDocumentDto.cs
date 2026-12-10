using System;
using System.Collections.Generic;
using System.Text;

using ExploreEgypt.Domain.Entities.Marketplace;

namespace ExploreEgypt.Application.Features.Companies.DTOs;

/// <summary>Represents company document data.</summary>
public class CompanyDocumentDto
{
    /// <summary>Gets or sets the company document identifier.</summary>
    public Guid CompanyDocumentId { get; set; }
    /// <summary>Gets or sets the company identifier.</summary>
    public Guid CompanyId { get; set; }
    /// <summary>Gets or sets the document type.</summary>
    public CompanyDocumentType DocumentType { get; set; }
    /// <summary>Gets or sets the original file name.</summary>
    public string OriginalFileName { get; set; } = string.Empty;
    /// <summary>Gets or sets the content type.</summary>
    public string ContentType { get; set; } = string.Empty;
    /// <summary>Gets or sets the file size bytes.</summary>
    public long FileSizeBytes { get; set; }
    /// <summary>Gets or sets the uploaded at.</summary>
    public DateTime UploadedAt { get; set; }
}
