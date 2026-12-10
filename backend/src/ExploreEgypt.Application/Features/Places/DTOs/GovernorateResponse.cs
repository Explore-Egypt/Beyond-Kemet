namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Describes a governorate returned after a management operation.</summary>
public sealed class GovernorateResponse
{
    /// <summary>Unique identifier of the governorate.</summary>
    public int GovernorateId { get; init; }

    /// <summary>Name of the governorate.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Description of the governorate.</summary>
    public string Description { get; init; } = string.Empty;
}
