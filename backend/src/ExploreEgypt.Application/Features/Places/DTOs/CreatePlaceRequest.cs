using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Contains the information required to create a place draft.</summary>
public sealed class CreatePlaceRequest
{
    /// <summary>Identifier of the governorate containing the place.</summary>
    [Range(1, int.MaxValue)]
    public int GovernorateId { get; init; }

    /// <summary>Identifier of the place category.</summary>
    [Range(1, int.MaxValue)]
    public int CategoryId { get; init; }

    /// <summary>Name of the place.</summary>
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Name { get; init; } = string.Empty;

    /// <summary>Description of the place.</summary>
    [StringLength(4000)]
    public string Description { get; init; } = string.Empty;

    /// <summary>Street address or location description.</summary>
    [StringLength(500)]
    public string Address { get; init; } = string.Empty;

    /// <summary>Latitude in decimal degrees.</summary>
    [Range(typeof(decimal), "-90", "90")]
    public decimal Latitude { get; init; }

    /// <summary>Longitude in decimal degrees.</summary>
    [Range(typeof(decimal), "-180", "180")]
    public decimal Longitude { get; init; }

    /// <summary>Whether the place is considered a hidden gem.</summary>
    public bool IsHiddenGem { get; init; }
}
