namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Editable place details returned only to catalog administrators.</summary>
public sealed class PlaceManagementDetailsResponse
{
    /// <summary>Place identifier.</summary>
    public Guid PlaceId { get; init; }
    /// <summary>Governorate identifier.</summary>
    public int GovernorateId { get; init; }
    /// <summary>Category identifier.</summary>
    public int CategoryId { get; init; }
    /// <summary>Place name.</summary>
    public string Name { get; init; } = string.Empty;
    /// <summary>Place description.</summary>
    public string Description { get; init; } = string.Empty;
    /// <summary>Place address.</summary>
    public string Address { get; init; } = string.Empty;
    /// <summary>Latitude in decimal degrees.</summary>
    public decimal Latitude { get; init; }
    /// <summary>Longitude in decimal degrees.</summary>
    public decimal Longitude { get; init; }
    /// <summary>Whether the place is marked as a hidden gem.</summary>
    public bool IsHiddenGem { get; init; }
    /// <summary>Whether the place is publicly published.</summary>
    public bool IsPublished { get; init; }
    /// <summary>Images attached to the place.</summary>
    public IReadOnlyList<PlaceManagementImageResponse> Images { get; init; } = [];
}

/// <summary>Image data available in the administrator place editor.</summary>
public sealed class PlaceManagementImageResponse
{
    /// <summary>Image identifier.</summary>
    public Guid PlaceImageId { get; init; }
    /// <summary>Public image URL.</summary>
    public string ImageUrl { get; init; } = string.Empty;
    /// <summary>Accessible text for the image.</summary>
    public string AltText { get; init; } = string.Empty;
    /// <summary>Whether this is the primary image.</summary>
    public bool IsPrimary { get; init; }
    /// <summary>Position in the image gallery.</summary>
    public int DisplayOrder { get; init; }
}
