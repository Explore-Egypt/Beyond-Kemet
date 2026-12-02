using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Contains the name and description used to create or update a facility type.</summary>
public sealed class FacilityTypeRequest
{
    /// <summary>Name of the facility type.</summary>
    [Required]
    [StringLength(150, MinimumLength = 1)]
    public string Name { get; init; } = string.Empty;

    /// <summary>Description of the facility type.</summary>
    [Required(AllowEmptyStrings = true)]
    [StringLength(1000)]
    public string Description { get; init; } = string.Empty;
}
