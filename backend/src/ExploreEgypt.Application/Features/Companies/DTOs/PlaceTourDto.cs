namespace ExploreEgypt.Application.Features.Companies.DTOs;

/// <summary>Describes an upcoming published tour departure that visits a place.</summary>
public sealed class PlaceTourDto
{
    /// <summary>Gets or sets the tour identifier.</summary>
    public Guid TourId { get; set; }

    /// <summary>Gets or sets the departure identifier.</summary>
    public Guid DepartureId { get; set; }

    /// <summary>Gets or sets the tour title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the tour description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the approved tour company's name.</summary>
    public string CompanyName { get; set; } = string.Empty;

    /// <summary>Gets or sets the departure start time in UTC.</summary>
    public DateTime StartAt { get; set; }

    /// <summary>Gets or sets the departure end time in UTC.</summary>
    public DateTime EndAt { get; set; }

    /// <summary>Gets or sets the tour duration in days.</summary>
    public int DurationDays { get; set; }

    /// <summary>Gets or sets the per-person price.</summary>
    public decimal PricePerPerson { get; set; }

    /// <summary>Gets or sets the price currency.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of seats that remain available.</summary>
    public int AvailableSeats { get; set; }
}
