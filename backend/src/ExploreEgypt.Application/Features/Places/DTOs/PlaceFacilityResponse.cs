namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Describes a facility linked to a place.</summary>
public sealed class PlaceFacilityResponse
{
    /// <summary>Unique identifier of the place-facility link.</summary>
    public Guid PlaceFacilityId { get; init; }

    /// <summary>Identifier of the place.</summary>
    public Guid PlaceId { get; init; }

    /// <summary>Identifier of the facility.</summary>
    public Guid FacilityId { get; init; }

    /// <summary>Name of the facility.</summary>
    public string FacilityName { get; init; } = string.Empty;

    /// <summary>Name of the facility type.</summary>
    public string FacilityTypeName { get; init; } = string.Empty;

    /// <summary>Distance from the place to the facility in kilometers, if known.</summary>
    public decimal? DistanceKm { get; init; }
}
