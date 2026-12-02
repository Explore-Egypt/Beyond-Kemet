namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Describes the outcome of an attempt to update a place fee.</summary>
public enum UpdatePlaceFeeStatus
{
    /// <summary>The fee was updated successfully.</summary>
    Updated,

    /// <summary>No matching fee exists for the requested place.</summary>
    NotFound
}
