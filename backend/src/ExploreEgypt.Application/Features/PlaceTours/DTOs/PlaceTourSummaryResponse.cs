namespace ExploreEgypt.Application.Features.PlaceTours.DTOs;

/// <summary>Provides the public summary of a published tour that visits a place.</summary>
public sealed class PlaceTourSummaryResponse
{
    /// <summary>Gets the unique identifier of the tour.</summary>
    public Guid TourId { get; init; }

    /// <summary>Gets the title of the tour.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the name of the approved company that offers the tour.</summary>
    public string CompanyName { get; init; } = string.Empty;

    /// <summary>Gets the tour description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the price per person.</summary>
    public decimal PricePerPerson { get; init; }

    /// <summary>Gets the three-letter currency code.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the duration of the tour in days.</summary>
    public int DurationDays { get; init; }
}
