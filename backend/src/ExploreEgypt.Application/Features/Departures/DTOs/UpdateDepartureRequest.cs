namespace ExploreEgypt.Application.Features.Departures.DTOs;

/// <summary>
/// Represents the data required to update a departure.
/// </summary>
public sealed class UpdateDepartureRequest
{
    /// <summary>
    /// Gets or sets the departure start date and time.
    /// </summary>
    public DateTime StartAt { get; set; }

    /// <summary>
    /// Gets or sets the departure end date and time.
    /// </summary>
    public DateTime EndAt { get; set; }

    /// <summary>
    /// Gets or sets the total number of available seats.
    /// </summary>
    public int Capacity { get; set; }
}