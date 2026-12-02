namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Governorate fields returned to populate place-search filters.</summary>
public sealed class GovernorateLookupResponse
{
    /// <summary>Numeric governorate identifier.</summary>
    public int GovernorateId { get; init; }

    /// <summary>Governorate display name.</summary>
    public string Name { get; init; } = string.Empty;
}
