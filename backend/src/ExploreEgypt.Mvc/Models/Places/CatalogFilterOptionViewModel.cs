namespace ExploreEgypt.Mvc.Models.Places;

/// <summary>A governorate or category option used by the catalog filters.</summary>
public sealed class CatalogFilterOptionViewModel
{
    /// <summary>Numeric identifier used by the API filter.</summary>
    public int Id { get; init; }

    /// <summary>Option display name.</summary>
    public string Name { get; init; } = string.Empty;
}
