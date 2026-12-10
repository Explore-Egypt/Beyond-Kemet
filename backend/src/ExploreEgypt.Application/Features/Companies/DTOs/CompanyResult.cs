using System;
using System.Collections.Generic;
using System.Text;

namespace ExploreEgypt.Application.Features.Companies.DTOs
{
    /// <summary>Represents the outcome of a company operation.</summary>
    public class CompanyResult
    {
        /// <summary>Gets or sets whether the operation succeeded.</summary>
        public bool Succeeded { get; set; }

        /// <summary>Gets or sets the company identifier when available.</summary>
        public Guid? CompanyId { get; set; }

        /// <summary>Gets or sets a user-facing operation message.</summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>Gets or sets validation or operation errors.</summary>
        public IList<string> Errors { get; set; } = new List<string>();
    }
}
