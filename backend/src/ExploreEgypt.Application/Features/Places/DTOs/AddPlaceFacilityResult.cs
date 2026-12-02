namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Contains the outcome of adding a facility link to a place.</summary>
public sealed class AddPlaceFacilityResult
{
    /// <summary>Result status of the add operation.</summary>
    public AddPlaceFacilityStatus Status { get; init; }

    /// <summary>The created link, when the operation succeeded.</summary>
    public PlaceFacilityResponse? Link { get; init; }
}
