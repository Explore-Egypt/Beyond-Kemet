using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Contains the information used to create or update a category.</summary>
public sealed class CategoryRequest
{
    /// <summary>Optional identifier of the parent category.</summary>
    [Range(1, int.MaxValue)]
    public int? ParentCategoryId { get; init; }

    /// <summary>Name of the category.</summary>
    [Required]
    [StringLength(150, MinimumLength = 1)]
    public string Name { get; init; } = string.Empty;

    /// <summary>Description of the category.</summary>
    [Required(AllowEmptyStrings = true)]
    [StringLength(1000)]
    public string Description { get; init; } = string.Empty;
}
