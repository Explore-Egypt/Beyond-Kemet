namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Describes a fee created for a place.</summary>
public sealed class CreatePlaceFeeResponse
{
    /// <summary>Unique identifier assigned to the fee.</summary>
    public Guid PlaceFeeId { get; init; }

    /// <summary>Identifier of the place that owns the fee.</summary>
    public Guid PlaceId { get; init; }

    /// <summary>Name or visitor category for this fee.</summary>
    public string FeeName { get; init; } = string.Empty;

    /// <summary>Fee amount.</summary>
    public decimal Amount { get; init; }

    /// <summary>Three-letter currency code.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>First date on which the fee applies, if limited.</summary>
    public DateTime? ValidFrom { get; init; }

    /// <summary>Last date on which the fee applies, if limited.</summary>
    public DateTime? ValidTo { get; init; }

    /// <summary>Whether the fee is active.</summary>
    public bool IsActive { get; init; }
}
