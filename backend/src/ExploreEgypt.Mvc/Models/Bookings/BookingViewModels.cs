using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace ExploreEgypt.Mvc.Models.Bookings;

/// <summary>A booking returned by the Explore Egypt API.</summary>
public sealed class BookingViewModel
{
    public Guid BookingId { get; init; }
    public Guid TourId { get; init; }
    public Guid DepartureId { get; init; }
    public string TourTitle { get; init; } = string.Empty;
    public string TravelerName { get; init; } = string.Empty;
    public string TravelerEmail { get; init; } = string.Empty;
    public DateTime StartAt { get; init; }
    public DateTime EndAt { get; init; }
    public int ParticipantCount { get; init; }
    public decimal UnitPriceSnapshot { get; init; }
    public decimal TotalPriceSnapshot { get; init; }
    public string Currency { get; init; } = "EGP";
    public JsonElement Status { get; init; }
    public DateTime CreatedAt { get; init; }

    public string StatusLabel => Status.ValueKind switch
    {
        JsonValueKind.String => Status.GetString() ?? "Unknown",
        JsonValueKind.Number when Status.TryGetInt32(out var status) => status switch
        {
            0 => "Pending",
            1 => "Confirmed",
            2 => "Rejected",
            3 => "Cancelled",
            _ => "Unknown"
        },
        _ => "Unknown"
    };
}

/// <summary>Traveler input for requesting a place on one tour departure.</summary>
public sealed class CreateBookingViewModel
{
    [Required]
    public Guid DepartureId { get; set; }

    [Range(1, 500)]
    [Display(Name = "Travelers")]
    public int ParticipantCount { get; set; } = 1;
}

/// <summary>Booking list shown to a traveler.</summary>
public sealed class MyBookingsPageViewModel
{
    public IReadOnlyList<BookingViewModel> Items { get; init; } = [];
    public bool IsApiUnavailable { get; init; }
}
