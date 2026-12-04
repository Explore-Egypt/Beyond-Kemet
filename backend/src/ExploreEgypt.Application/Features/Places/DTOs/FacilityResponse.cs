namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Describes a facility in the place catalog.</summary>
public sealed class FacilityResponse
{
    /// <summary>Unique identifier of the facility.</summary>
    public Guid FacilityId { get; init; }

    /// <summary>Identifier of the facility type.</summary>
    public int FacilityTypeId { get; init; }

    /// <summary>Name of the facility.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Street address or location description.</summary>
    public string Address { get; init; } = string.Empty;

    /// <summary>Latitude in decimal degrees, when known.</summary>
    public decimal? Latitude { get; init; }

    /// <summary>Longitude in decimal degrees, when known.</summary>
    public decimal? Longitude { get; init; }
}
