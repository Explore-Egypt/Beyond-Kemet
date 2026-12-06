using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ExploreEgypt.Application.Features.Companies.DTOs
{
    public class CreateCompanyRequest
    {
        [Required]
        [StringLength(200, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string LicenseNumber { get; set; } = string.Empty;
    }
}
