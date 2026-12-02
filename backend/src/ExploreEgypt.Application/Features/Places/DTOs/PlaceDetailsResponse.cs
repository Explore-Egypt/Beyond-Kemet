namespace ExploreEgypt.Application.Features.Places.DTOs;

public sealed class PlaceDetailsResponse
{
    public Guid PlaceId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public decimal Latitude { get; init; }
    public decimal Longitude { get; init; }
    public string GovernorateName { get; init; } = string.Empty;
    public string CategoryName { get; init; } = string.Empty;
    public bool IsHiddenGem { get; init; }
    public IReadOnlyList<PlaceImageResponse> Images { get; init; }
        = Array.Empty<PlaceImageResponse>();
    public IReadOnlyList<PlaceFeeResponse> Fees { get; init; }
        = Array.Empty<PlaceFeeResponse>();
    public IReadOnlyList<NearbyFacilityResponse> NearbyFacilities { get; init; }
        = Array.Empty<NearbyFacilityResponse>();
}

public sealed class PlaceImageResponse
{
    public string ImageUrl { get; init; } = string.Empty;
    public string AltText { get; init; } = string.Empty;
    public bool IsPrimary { get; init; }
    public int DisplayOrder { get; init; }
}

public sealed class PlaceFeeResponse
{
    public string FeeName { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Currency { get; init; } = string.Empty;
    public DateTime? ValidFrom { get; init; }
    public DateTime? ValidTo { get; init; }
}

public sealed class NearbyFacilityResponse
{
    public string Name { get; init; } = string.Empty;
    public string FacilityType { get; init; } = string.Empty;
    public decimal? DistanceKm { get; init; }
}
