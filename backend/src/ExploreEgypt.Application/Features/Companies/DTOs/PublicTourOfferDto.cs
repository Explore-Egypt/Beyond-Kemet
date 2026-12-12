namespace ExploreEgypt.Application.Features.Companies.DTOs;

/// <summary>A public tour departure offer that travelers can compare across companies.</summary>
public sealed class PublicTourOfferDto
{
    /// <summary>Tour identifier.</summary>
    public Guid TourId { get; set; }
    /// <summary>Departure identifier offered for booking.</summary>
    public Guid DepartureId { get; set; }
    /// <summary>Approved company identifier.</summary>
    public Guid CompanyId { get; set; }
    /// <summary>Public company name.</summary>
    public string CompanyName { get; set; } = string.Empty;
    /// <summary>Tour title.</summary>
    public string Title { get; set; } = string.Empty;
    /// <summary>Tour description.</summary>
    public string Description { get; set; } = string.Empty;
    /// <summary>Current price for one participant.</summary>
    public decimal PricePerPerson { get; set; }
    /// <summary>Currency used for the person price.</summary>
    public string Currency { get; set; } = "EGP";
    /// <summary>Tour duration in days.</summary>
    public int DurationDays { get; set; }
    /// <summary>Scheduled departure start in UTC.</summary>
    public DateTime StartAt { get; set; }
    /// <summary>Scheduled departure end in UTC.</summary>
    public DateTime EndAt { get; set; }
    /// <summary>Seats remaining after confirmed bookings.</summary>
    public int AvailableSeats { get; set; }
    /// <summary>Governorate matching the selected filter, or the first itinerary stop.</summary>
    public int? GovernorateId { get; set; }
    /// <summary>Display name of the selected or primary governorate.</summary>
    public string GovernorateName { get; set; } = string.Empty;
}
