namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Describes the outcome of an attempt to update a place.</summary>
public enum UpdatePlaceStatus
{
    /// <summary>The place was updated successfully.</summary>
    Updated,

    /// <summary>No place with the requested identifier exists.</summary>
    PlaceNotFound,

    /// <summary>The requested governorate or category does not exist.</summary>
    InvalidReferences
}
