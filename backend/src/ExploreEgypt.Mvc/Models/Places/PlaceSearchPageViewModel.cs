namespace ExploreEgypt.Mvc.Models.Places;

/// <summary>Published places returned by the API for the MVC catalog page.</summary>
public sealed class PlaceSearchPageViewModel
{
    /// <summary>Places on the current page.</summary>
    public IReadOnlyList<PlaceCardViewModel> Items { get; init; }
        = Array.Empty<PlaceCardViewModel>();

    /// <summary>One-based page number.</summary>
    public int Page { get; init; }

    /// <summary>Number of places requested per page.</summary>
    public int PageSize { get; init; }

    /// <summary>Total number of published places matching the request.</summary>
    public int TotalCount { get; init; }

    /// <summary>Total number of pages.</summary>
    public int TotalPages { get; init; }

    /// <summary>Indicates that the API could not be reached.</summary>
    public bool IsApiUnavailable { get; init; }

    /// <summary>Search text submitted from the catalog page.</summary>
    public string Search { get; init; } = string.Empty;

    /// <summary>Selected governorate identifier.</summary>
    public int? GovernorateId { get; init; }

    /// <summary>Selected category identifier.</summary>
    public int? CategoryId { get; init; }

    /// <summary>Selected hidden-gem state.</summary>
    public bool? IsHiddenGem { get; init; }

    /// <summary>Governorate choices for the filter form.</summary>
    public IReadOnlyList<CatalogFilterOptionViewModel> Governorates { get; init; }
        = Array.Empty<CatalogFilterOptionViewModel>();

    /// <summary>Category choices for the filter form.</summary>
    public IReadOnlyList<CatalogFilterOptionViewModel> Categories { get; init; }
        = Array.Empty<CatalogFilterOptionViewModel>();

    /// <summary>Creates a model that lets the page show a friendly API connection message.</summary>
    public static PlaceSearchPageViewModel ApiUnavailable() => new() { IsApiUnavailable = true };
}

/// <summary>Place information displayed in a catalog card.</summary>
public sealed class PlaceCardViewModel
{
    /// <summary>Unique place identifier.</summary>
    public Guid PlaceId { get; init; }

    /// <summary>Display name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Short description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Place address.</summary>
    public string Address { get; init; } = string.Empty;

    /// <summary>Governorate name.</summary>
    public string GovernorateName { get; init; } = string.Empty;

    /// <summary>Category name.</summary>
    public string CategoryName { get; init; } = string.Empty;

    /// <summary>Indicates that this place is a hidden gem.</summary>
    public bool IsHiddenGem { get; init; }

    /// <summary>Primary image URL, when available.</summary>
    public string? PrimaryImageUrl { get; init; }
}
