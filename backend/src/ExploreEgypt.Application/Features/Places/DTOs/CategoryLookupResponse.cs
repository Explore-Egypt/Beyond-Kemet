namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Category fields returned to populate place-search filters.</summary>
public sealed class CategoryLookupResponse
{
    /// <summary>Numeric category identifier.</summary>
    public int CategoryId { get; init; }

    /// <summary>Identifier of the parent category, when this is a subcategory.</summary>
    public int? ParentCategoryId { get; init; }

    /// <summary>Category display name.</summary>
    public string Name { get; init; } = string.Empty;
}
