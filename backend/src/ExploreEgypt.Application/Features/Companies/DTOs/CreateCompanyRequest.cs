using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ExploreEgypt.Application.Features.Companies.DTOs
{
    /// <summary>Represents create company data.</summary>
    public class CreateCompanyRequest
    {
        /// <summary>Gets or sets the name.</summary>
        [Required]
        [StringLength(200, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        /// <summary>Gets or sets the license number.</summary>
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string LicenseNumber { get; set; } = string.Empty;
    }
}
