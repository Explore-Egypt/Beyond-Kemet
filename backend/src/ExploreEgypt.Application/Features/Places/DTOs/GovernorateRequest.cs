using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Contains the name and description used to create or update a governorate.</summary>
public sealed class GovernorateRequest
{
    /// <summary>Name of the governorate.</summary>
    [Required]
    [StringLength(150, MinimumLength = 1)]
    public string Name { get; init; } = string.Empty;

    /// <summary>Description of the governorate.</summary>
    [Required(AllowEmptyStrings = true)]
    [StringLength(1000)]
    public string Description { get; init; } = string.Empty;
}
