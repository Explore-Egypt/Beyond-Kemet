namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>A page of place-search results and its pagination metadata.</summary>
public sealed class PlaceSearchPageResponse
{
    /// <summary>Places included on this page.</summary>
    public IReadOnlyList<PlaceListItemResponse> Items { get; init; }
        = Array.Empty<PlaceListItemResponse>();

    /// <summary>One-based page number.</summary>
    public int Page { get; init; }

    /// <summary>Maximum number of items requested per page.</summary>
    public int PageSize { get; init; }

    /// <summary>Total number of matching places before pagination.</summary>
    public int TotalCount { get; init; }

    /// <summary>Total number of pages for the current page size.</summary>
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}
