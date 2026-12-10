using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Contains replacement information for an image attached to a place.</summary>
public sealed class UpdatePlaceImageRequest
{
    /// <summary>Absolute URL for the image.</summary>
    [Required]
    [Url]
    [StringLength(2048)]
    public string ImageUrl { get; init; } = string.Empty;

    /// <summary>Accessible description of the image.</summary>
    [Required(AllowEmptyStrings = true)]
    [StringLength(500)]
    public string AltText { get; init; } = string.Empty;

    /// <summary>Whether this image should be the place's primary image.</summary>
    public bool IsPrimary { get; init; }

    /// <summary>Position of the image in the place's image list.</summary>
    [Range(0, int.MaxValue)]
    public int DisplayOrder { get; init; }
}
