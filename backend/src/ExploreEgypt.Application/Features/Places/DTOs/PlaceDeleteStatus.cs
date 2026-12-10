namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Describes the outcome of an attempt to delete a place.</summary>
public enum PlaceDeleteStatus
{
    /// <summary>The place and its owned catalog data were deleted successfully.</summary>
    Deleted,

    /// <summary>No place with the requested identifier exists.</summary>
    NotFound,

    /// <summary>The place is referenced by user or tour data and cannot be deleted.</summary>
    HasExternalReferences
}
