namespace ExploreEgypt.Application.Features.Places.DTOs;

public sealed class PlaceSearchPageResponse
{
    public IReadOnlyList<PlaceListItemResponse> Items { get; init; }
        = Array.Empty<PlaceListItemResponse>();
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}
