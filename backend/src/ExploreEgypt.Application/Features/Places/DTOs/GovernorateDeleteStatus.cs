namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Describes the outcome of an attempt to delete a governorate.</summary>
public enum GovernorateDeleteStatus
{
    /// <summary>The governorate was deleted successfully.</summary>
    Deleted,

    /// <summary>No governorate with the requested identifier exists.</summary>
    NotFound,

    /// <summary>The governorate cannot be deleted while places use it.</summary>
    HasPlaces
}
