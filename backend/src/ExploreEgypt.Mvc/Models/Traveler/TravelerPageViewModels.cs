using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Mvc.Models.Traveler;

/// <summary>Favorite place shown in a traveler's saved places collection.</summary>
public sealed class FavoritePlaceViewModel
{
    /// <summary>Unique place identifier.</summary>
    public Guid PlaceId { get; init; }

    /// <summary>Place name returned by the favorites API.</summary>
    public string PlaceName { get; init; } = string.Empty;

    /// <summary>When the traveler saved this place.</summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>Place image, when available.</summary>
    public string? PrimaryImageUrl { get; init; }

    /// <summary>Place governorate, when available.</summary>
    public string GovernorateName { get; init; } = string.Empty;
}

/// <summary>Traveler's saved places page.</summary>
public sealed class FavoritesPageViewModel
{
    /// <summary>Saved places.</summary>
    public IReadOnlyList<FavoritePlaceViewModel> Items { get; init; } = [];

    /// <summary>Whether the favorites endpoint could not be reached.</summary>
    public bool IsApiUnavailable { get; init; }
}

