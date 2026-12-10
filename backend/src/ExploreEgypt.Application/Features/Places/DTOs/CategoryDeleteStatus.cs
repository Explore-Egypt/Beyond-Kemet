namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Describes the outcome of an attempt to delete a category.</summary>
public enum CategoryDeleteStatus
{
    /// <summary>The category was deleted successfully.</summary>
    Deleted,

    /// <summary>No category with the requested identifier exists.</summary>
    NotFound,

    /// <summary>The category is referenced by places or child categories.</summary>
    InUse
}
