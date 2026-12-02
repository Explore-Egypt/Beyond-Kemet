namespace ExploreEgypt.Application.Features.Places.DTOs;

public sealed class CategoryLookupResponse
{
    public int CategoryId { get; init; }
    public int? ParentCategoryId { get; init; }
    public string Name { get; init; } = string.Empty;
}
