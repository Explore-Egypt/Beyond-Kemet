using ExploreEgypt.Domain.Entities.Marketplace;

namespace ExploreEgypt.Application.Features.Departures.DTOs;

/// <summary>
/// Represents the details of a departure returned by the API.
/// </summary>
public sealed class DepartureResponse
{
    /// <summary>
    /// Gets or sets the unique identifier of the departure.
    /// </summary>
    public Guid DepartureId { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the tour.
    /// </summary>
    public Guid TourId { get; set; }

    /// <summary>
    /// Gets or sets the title of the associated tour.
    /// </summary>
    public string TourTitle { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the departure start date and time.
    /// </summary>
    public DateTime StartAt { get; set; }

    /// <summary>
    /// Gets or sets the departure end date and time.
    /// </summary>
    public DateTime EndAt { get; set; }

    /// <summary>
    /// Gets or sets the total capacity of the departure.
    /// </summary>
    public int Capacity { get; set; }

    /// <summary>
    /// Gets or sets the number of confirmed participants.
    /// </summary>
    public int ConfirmedParticipants { get; set; }

    /// <summary>
    /// Gets or sets the number of remaining available seats.
    /// </summary>
    public int AvailableSeats { get; set; }

    /// <summary>
    /// Gets or sets the current status of the departure.
    /// </summary>
    public DepartureStatus Status { get; set; }
}