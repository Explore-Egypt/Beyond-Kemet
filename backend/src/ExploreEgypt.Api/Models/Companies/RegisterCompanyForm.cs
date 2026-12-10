
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ExploreEgypt.Api.Models.Companies;

/// <summary>Represents register company data.</summary>
public class RegisterCompanyForm
{
    /// <summary>Gets or sets the name.</summary>
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the license number.</summary>
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string LicenseNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the tourism license.</summary>
    [Required]
    public IFormFile TourismLicense { get; set; } = null!;

    /// <summary>Gets or sets the commercial registration.</summary>
    [Required]
    public IFormFile CommercialRegistration { get; set; } = null!;
}
