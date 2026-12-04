namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Detailed public information for a published place.</summary>
public sealed class PlaceDetailsResponse
{
    /// <summary>Unique place identifier.</summary>
    public Guid PlaceId { get; init; }

    /// <summary>Place display name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Full place description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Street or location address.</summary>
    public string Address { get; init; } = string.Empty;

    /// <summary>Geographic latitude in decimal degrees.</summary>
    public decimal Latitude { get; init; }

    /// <summary>Geographic longitude in decimal degrees.</summary>
    public decimal Longitude { get; init; }

    /// <summary>Name of the governorate containing the place.</summary>
    public string GovernorateName { get; init; } = string.Empty;

    /// <summary>Name of the place's category.</summary>
    public string CategoryName { get; init; } = string.Empty;

    /// <summary>Indicates whether the place is classified as a hidden gem.</summary>
    public bool IsHiddenGem { get; init; }

    /// <summary>Images configured for the place, ordered by display order.</summary>
    public IReadOnlyList<PlaceImageResponse> Images { get; init; }
        = Array.Empty<PlaceImageResponse>();

    /// <summary>Fees that are active and valid today.</summary>
    public IReadOnlyList<PlaceFeeResponse> Fees { get; init; }
        = Array.Empty<PlaceFeeResponse>();

    /// <summary>Facilities linked to the place with their distance, when known.</summary>
    public IReadOnlyList<NearbyFacilityResponse> NearbyFacilities { get; init; }
        = Array.Empty<NearbyFacilityResponse>();
}

/// <summary>Image metadata returned as part of place details.</summary>
public sealed class PlaceImageResponse
{
    /// <summary>Public URL of the image.</summary>
    public string ImageUrl { get; init; } = string.Empty;

    /// <summary>Alternative text describing the image.</summary>
    public string AltText { get; init; } = string.Empty;

    /// <summary>Indicates whether this is the primary image for the place.</summary>
    public bool IsPrimary { get; init; }

    /// <summary>Position used to order the image in a gallery.</summary>
    public int DisplayOrder { get; init; }
}

/// <summary>Currently valid fee information for a place.</summary>
public sealed class PlaceFeeResponse
{
    /// <summary>Fee label, such as entrance fee.</summary>
    public string FeeName { get; init; } = string.Empty;

    /// <summary>Fee amount.</summary>
    public decimal Amount { get; init; }

    /// <summary>Three-letter currency code.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>First date on which the fee is valid, when specified.</summary>
    public DateTime? ValidFrom { get; init; }

    /// <summary>Last date on which the fee is valid, when specified.</summary>
    public DateTime? ValidTo { get; init; }
}

/// <summary>A facility associated with a place.</summary>
public sealed class NearbyFacilityResponse
{
    /// <summary>Facility display name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Type of facility.</summary>
    public string FacilityType { get; init; } = string.Empty;

    /// <summary>Distance from the place in kilometers, when known.</summary>
    public decimal? DistanceKm { get; init; }
}
