namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Describes the outcome of an attempt to update a facility.</summary>
public enum FacilityUpdateStatus
{
    /// <summary>The facility was updated successfully.</summary>
    Updated,

    /// <summary>No facility with the requested identifier exists.</summary>
    NotFound,

    /// <summary>The requested facility type does not exist.</summary>
    InvalidFacilityType
}
