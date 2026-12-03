using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.Facilities.DTOs;

public class UpdateFacilityRequest
{
    [Required]
    public int FacilityTypeId { get; set; }

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Address { get; set; }

    [Range(-90, 90)]
    public decimal? Latitude { get; set; }

    [Range(-180, 180)]
    public decimal? Longitude { get; set; }
}
