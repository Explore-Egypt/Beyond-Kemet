namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Compact place data returned by catalog search.</summary>
public sealed class PlaceListItemResponse
{
    /// <summary>Unique place identifier.</summary>
    public Guid PlaceId { get; init; }

    /// <summary>Place display name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Place description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Street or location address.</summary>
    public string Address { get; init; } = string.Empty;

    /// <summary>Name of the place's governorate.</summary>
    public string GovernorateName { get; init; } = string.Empty;

    /// <summary>Name of the place's category.</summary>
    public string CategoryName { get; init; } = string.Empty;

    /// <summary>Indicates whether the place is classified as a hidden gem.</summary>
    public bool IsHiddenGem { get; init; }

    /// <summary>URL of the primary image, when one is configured.</summary>
    public string? PrimaryImageUrl { get; init; }
}
