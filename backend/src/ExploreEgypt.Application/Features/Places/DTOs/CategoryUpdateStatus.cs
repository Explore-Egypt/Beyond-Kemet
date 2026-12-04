namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Describes the outcome of an attempt to update a category.</summary>
public enum CategoryUpdateStatus
{
    /// <summary>The category was updated successfully.</summary>
    Updated,

    /// <summary>No category with the requested identifier exists.</summary>
    NotFound,

    /// <summary>The parent category is missing or would create a cycle.</summary>
    InvalidParent
}
