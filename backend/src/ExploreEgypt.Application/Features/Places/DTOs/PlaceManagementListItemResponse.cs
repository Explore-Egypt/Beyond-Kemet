namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Place data shown in administrator catalog listings.</summary>
public sealed class PlaceManagementListItemResponse
{
    /// <summary>Unique identifier of the place.</summary>
    public Guid PlaceId { get; init; }

    /// <summary>Name of the place.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Description of the place.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Street or location address.</summary>
    public string Address { get; init; } = string.Empty;

    /// <summary>Latitude in decimal degrees.</summary>
    public decimal Latitude { get; init; }

    /// <summary>Longitude in decimal degrees.</summary>
    public decimal Longitude { get; init; }

    /// <summary>Name of the place's governorate.</summary>
    public string GovernorateName { get; init; } = string.Empty;

    /// <summary>Name of the place's category.</summary>
    public string CategoryName { get; init; } = string.Empty;

    /// <summary>Indicates whether the place is a hidden gem.</summary>
    public bool IsHiddenGem { get; init; }

    /// <summary>Indicates whether the place is visible in public catalog queries.</summary>
    public bool IsPublished { get; init; }

    /// <summary>UTC timestamp when the place was most recently published.</summary>
    public DateTime? PublishedAt { get; init; }

    /// <summary>URL of the primary image, when one is configured.</summary>
    public string? PrimaryImageUrl { get; init; }
}
