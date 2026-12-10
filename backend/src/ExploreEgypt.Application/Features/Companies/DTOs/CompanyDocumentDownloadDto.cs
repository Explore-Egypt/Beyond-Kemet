using System;
using System.Collections.Generic;
using System.Text;

namespace ExploreEgypt.Application.Features.Companies.DTOs;

/// <summary>Represents company document download data.</summary>
public class CompanyDocumentDownloadDto
{
    /// <summary>Gets or sets the content.</summary>
    public Stream Content { get; set; } = Stream.Null;
    /// <summary>Gets or sets the file name.</summary>
    public string FileName { get; set; } = string.Empty;
    /// <summary>Gets or sets the content type.</summary>
    public string ContentType { get; set; } = string.Empty;
}
