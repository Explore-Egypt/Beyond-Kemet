namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Describes a facility type returned by a catalog endpoint.</summary>
public sealed class FacilityTypeResponse
{
    /// <summary>Unique identifier of the facility type.</summary>
    public int FacilityTypeId { get; init; }

    /// <summary>Name of the facility type.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Description of the facility type.</summary>
    public string Description { get; init; } = string.Empty;
}
