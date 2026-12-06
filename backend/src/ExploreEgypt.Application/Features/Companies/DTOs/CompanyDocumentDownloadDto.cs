using System;
using System.Collections.Generic;
using System.Text;

namespace ExploreEgypt.Application.Features.Companies.DTOs;

public class CompanyDocumentDownloadDto
{
    public Stream Content { get; set; } = Stream.Null;
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
}
