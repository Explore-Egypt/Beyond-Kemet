namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Describes a category returned after a management operation.</summary>
public sealed class CategoryManagementResponse
{
    /// <summary>Unique identifier of the category.</summary>
    public int CategoryId { get; init; }

    /// <summary>Identifier of the parent category, if any.</summary>
    public int? ParentCategoryId { get; init; }

    /// <summary>Name of the category.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Description of the category.</summary>
    public string Description { get; init; } = string.Empty;
}
