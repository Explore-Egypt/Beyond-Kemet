namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Describes the outcome of an attempt to delete a facility.</summary>
public enum FacilityDeleteStatus
{
    /// <summary>The facility was deleted successfully.</summary>
    Deleted,

    /// <summary>No facility with the requested identifier exists.</summary>
    NotFound,

    /// <summary>The facility is linked to one or more places.</summary>
    InUse
}
