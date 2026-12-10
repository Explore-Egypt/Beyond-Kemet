using System;
using System.Collections.Generic;
using System.Text;
using ExploreEgypt.Domain.Entities.Marketplace;

namespace ExploreEgypt.Application.Features.Companies.DTOs;

/// <summary>Represents company document upload data.</summary>
public class CompanyDocumentUpload
{
    /// <summary>Gets or sets the document type.</summary>
    public CompanyDocumentType DocumentType { get; set; }
    /// <summary>Gets or sets the file name.</summary>
    public string FileName { get; set; } = string.Empty;
    /// <summary>Gets or sets the content type.</summary>
    public string ContentType { get; set; } = string.Empty;
    /// <summary>Gets or sets the file size bytes.</summary>
    public long FileSizeBytes { get; set; }
    /// <summary>Gets or sets the content.</summary>
    public Stream Content { get; set; } = Stream.Null;
}
