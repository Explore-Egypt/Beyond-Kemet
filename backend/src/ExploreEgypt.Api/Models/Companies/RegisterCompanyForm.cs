
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ExploreEgypt.Api.Models.Companies;

public class RegisterCompanyForm
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string LicenseNumber { get; set; } = string.Empty;

    [Required]
    public IFormFile TourismLicense { get; set; } = null!;

    [Required]
    public IFormFile CommercialRegistration { get; set; } = null!;
}
