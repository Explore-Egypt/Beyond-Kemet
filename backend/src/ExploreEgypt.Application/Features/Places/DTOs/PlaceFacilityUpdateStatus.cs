namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Describes the outcome of an attempt to update a place-facility link.</summary>
public enum PlaceFacilityUpdateStatus
{
    /// <summary>The link was updated successfully.</summary>
    Updated,

    /// <summary>No place with the requested identifier exists.</summary>
    PlaceNotFound,

    /// <summary>The requested facility is not linked to the place.</summary>
    LinkNotFound
}
