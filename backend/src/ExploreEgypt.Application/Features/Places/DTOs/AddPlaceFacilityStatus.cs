namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Describes the outcome of an attempt to add a facility link.</summary>
public enum AddPlaceFacilityStatus
{
    /// <summary>The facility was linked to the place successfully.</summary>
    Added,

    /// <summary>No place with the requested identifier exists.</summary>
    PlaceNotFound,

    /// <summary>No facility with the requested identifier exists.</summary>
    FacilityNotFound,

    /// <summary>The facility is already linked to the place.</summary>
    AlreadyLinked
}
