namespace ExploreEgypt.Application.Features.Places.DTOs;

public sealed class PlaceListItemResponse
{
    public Guid PlaceId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public string GovernorateName { get; init; } = string.Empty;
    public string CategoryName { get; init; } = string.Empty;
    public bool IsHiddenGem { get; init; }
    public string? PrimaryImageUrl { get; init; }
}
