namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Describes the outcome of an attempt to update a facility type.</summary>
public enum FacilityTypeUpdateStatus
{
    /// <summary>The facility type was updated successfully.</summary>
    Updated,

    /// <summary>No facility type with the requested identifier exists.</summary>
    NotFound,

    /// <summary>Another facility type already uses the requested name.</summary>
    NameAlreadyExists
}
