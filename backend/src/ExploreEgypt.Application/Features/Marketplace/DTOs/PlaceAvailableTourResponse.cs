namespace ExploreEgypt.Application.Features.Marketplace.DTOs;

/// <summary>A published tour departure with remaining capacity that visits a place.</summary>
public sealed class PlaceAvailableTourResponse
{
    /// <summary>Identifier of the published tour.</summary>
    public Guid TourId { get; init; }

    /// <summary>Identifier of this scheduled departure.</summary>
    public Guid DepartureId { get; init; }

    /// <summary>Tour title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Tour description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Name of the approved tour company.</summary>
    public string CompanyName { get; init; } = string.Empty;

    /// <summary>Scheduled departure date and time in UTC.</summary>
    public DateTime StartAt { get; init; }

    /// <summary>Scheduled end date and time in UTC.</summary>
    public DateTime EndAt { get; init; }

    /// <summary>Tour duration in days.</summary>
    public int DurationDays { get; init; }

    /// <summary>Price for one traveler.</summary>
    public decimal PricePerPerson { get; init; }

    /// <summary>Three-letter currency code.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Number of places still available on this departure.</summary>
    public int AvailableSeats { get; init; }
}
