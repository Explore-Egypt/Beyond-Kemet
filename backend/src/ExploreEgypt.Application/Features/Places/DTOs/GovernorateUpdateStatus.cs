namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Describes the outcome of an attempt to update a governorate.</summary>
public enum GovernorateUpdateStatus
{
    /// <summary>The governorate was updated successfully.</summary>
    Updated,

    /// <summary>No governorate with the requested identifier exists.</summary>
    NotFound,

    /// <summary>Another governorate already uses the requested name.</summary>
    NameAlreadyExists
}
