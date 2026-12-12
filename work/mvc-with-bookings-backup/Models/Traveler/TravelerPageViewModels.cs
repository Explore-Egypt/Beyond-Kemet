using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace ExploreEgypt.Mvc.Models.Traveler;

/// <summary>Favorite place shown in a traveler's saved places collection.</summary>
public sealed class FavoritePlaceViewModel
{
    /// <summary>Unique place identifier.</summary>
    public Guid PlaceId { get; init; }

    /// <summary>Place name returned by the favorites API.</summary>
    public string PlaceName { get; init; } = string.Empty;

    /// <summary>When the traveler saved this place.</summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>Place image, when available.</summary>
    public string? PrimaryImageUrl { get; init; }

    /// <summary>Place governorate, when available.</summary>
    public string GovernorateName { get; init; } = string.Empty;
}

/// <summary>Booking information shown to the traveler.</summary>
public sealed class TravelerBookingViewModel
{
    /// <summary>Unique booking identifier.</summary>
    public Guid BookingId { get; init; }

    /// <summary>Departure identifier.</summary>
    public Guid DepartureId { get; init; }

    /// <summary>Tour requested by the traveler.</summary>
    public string TourTitle { get; init; } = string.Empty;

    /// <summary>Departure start date and time.</summary>
    public DateTime StartAt { get; init; }

    /// <summary>Departure end date and time.</summary>
    public DateTime EndAt { get; init; }

    /// <summary>Number of travelers on the booking request.</summary>
    public int ParticipantCount { get; init; }

    /// <summary>Unit price captured when the booking was created.</summary>
    public decimal UnitPriceSnapshot { get; init; }

    /// <summary>Total price captured when the booking was created.</summary>
    public decimal TotalPriceSnapshot { get; init; }

    /// <summary>Price currency.</summary>
    public string Currency { get; init; } = "EGP";

    /// <summary>Status value returned by the API, represented as number or name.</summary>
    public JsonElement Status { get; init; }

    /// <summary>Time the booking request was created.</summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>Readable status label.</summary>
    public string StatusLabel => Status.ValueKind switch
    {
        JsonValueKind.String => Status.GetString() ?? "Unknown",
        JsonValueKind.Number when Status.TryGetInt32(out var value) => value switch
        {
            0 => "Pending",
            1 => "Confirmed",
            2 => "Rejected",
            3 => "Cancelled",
            _ => "Unknown"
        },
        _ => "Unknown"
    };

    /// <summary>Whether the booking may still be cancelled by its owner.</summary>
    public bool CanCancel => StatusLabel is "Pending" or "Confirmed";
}

/// <summary>Traveler's saved places page.</summary>
public sealed class FavoritesPageViewModel
{
    /// <summary>Saved places.</summary>
    public IReadOnlyList<FavoritePlaceViewModel> Items { get; init; } = [];

    /// <summary>Whether the favorites endpoint could not be reached.</summary>
    public bool IsApiUnavailable { get; init; }
}

/// <summary>Traveler's booking history page.</summary>
public sealed class MyBookingsPageViewModel
{
    /// <summary>Booking requests belonging to the signed-in traveler.</summary>
    public IReadOnlyList<TravelerBookingViewModel> Items { get; init; } = [];

    /// <summary>Whether the bookings endpoint could not be reached.</summary>
    public bool IsApiUnavailable { get; init; }
}

/// <summary>Data shown while a traveler requests a seat on a departure.</summary>
public sealed class CreateBookingPageViewModel
{
    /// <summary>Departure to request.</summary>
    public Guid DepartureId { get; set; }

    /// <summary>Tour containing the selected departure.</summary>
    public Guid TourId { get; set; }

    /// <summary>Tour title.</summary>
    public string TourTitle { get; set; } = string.Empty;

    /// <summary>Departure start time.</summary>
    public DateTime StartAt { get; set; }

    /// <summary>Departure end time.</summary>
    public DateTime EndAt { get; set; }

    /// <summary>Price for one traveler.</summary>
    public decimal PricePerPerson { get; set; }

    /// <summary>Price currency.</summary>
    public string Currency { get; set; } = "EGP";

    /// <summary>Number of travelers in the request.</summary>
    [Range(1, 20)]
    [Display(Name = "Number of travelers")]
    public int ParticipantCount { get; set; } = 1;
}
