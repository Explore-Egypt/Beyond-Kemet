namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Describes the outcome of an attempt to delete a facility type.</summary>
public enum FacilityTypeDeleteStatus
{
    /// <summary>The facility type was deleted successfully.</summary>
    Deleted,

    /// <summary>No facility type with the requested identifier exists.</summary>
    NotFound,

    /// <summary>The facility type cannot be deleted while facilities use it.</summary>
    InUse
}
