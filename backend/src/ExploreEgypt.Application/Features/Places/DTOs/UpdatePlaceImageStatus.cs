namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Describes the outcome of an attempt to update a place image.</summary>
public enum UpdatePlaceImageStatus
{
    /// <summary>The image was updated successfully.</summary>
    Updated,

    /// <summary>No place with the requested identifier exists.</summary>
    PlaceNotFound,

    /// <summary>No image with the requested identifier belongs to the place.</summary>
    ImageNotFound
}
