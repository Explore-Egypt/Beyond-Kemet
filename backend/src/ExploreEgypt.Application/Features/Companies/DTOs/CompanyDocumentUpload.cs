using System;
using System.Collections.Generic;
using System.Text;
using ExploreEgypt.Domain.Entities.Marketplace;

namespace ExploreEgypt.Application.Features.Companies.DTOs;

public class CompanyDocumentUpload
{
    public CompanyDocumentType DocumentType { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public Stream Content { get; set; } = Stream.Null;
}
