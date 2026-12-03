using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.Facilities.DTOs;

public class CreateFacilityTypeRequest
{
    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }
}