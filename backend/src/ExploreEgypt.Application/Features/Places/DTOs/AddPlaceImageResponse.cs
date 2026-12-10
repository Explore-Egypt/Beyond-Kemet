namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Describes an image attached to a place.</summary>
public sealed class AddPlaceImageResponse
{
    /// <summary>Unique identifier assigned to the image.</summary>
    public Guid PlaceImageId { get; init; }

    /// <summary>Identifier of the place that owns this image.</summary>
    public Guid PlaceId { get; init; }

    /// <summary>Absolute URL of the image.</summary>
    public string ImageUrl { get; init; } = string.Empty;

    /// <summary>Accessible description of the image.</summary>
    public string AltText { get; init; } = string.Empty;

    /// <summary>Whether this is the place's primary image.</summary>
    public bool IsPrimary { get; init; }

    /// <summary>Position of the image in the place's image list.</summary>
    public int DisplayOrder { get; init; }
}
