using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using ExploreEgypt.Mvc.Models.Tours;

namespace ExploreEgypt.Mvc.Models.Companies;

/// <summary>Form data submitted when a traveler applies to register a company.</summary>
public sealed class CompanyApplicationViewModel
{
    /// <summary>Registered company name.</summary>
    [Required, StringLength(200, MinimumLength = 2)]
    [Display(Name = "Company name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Tourism license identifier.</summary>
    [Required, StringLength(100, MinimumLength = 3)]
    [Display(Name = "License number")]
    public string LicenseNumber { get; set; } = string.Empty;

    /// <summary>Tourism license file in PDF, JPG, JPEG, or PNG format.</summary>
    [Required]
    [Display(Name = "Tourism license document")]
    public IFormFile? TourismLicense { get; set; }

    /// <summary>Commercial registration file in PDF, JPG, JPEG, or PNG format.</summary>
    [Required]
    [Display(Name = "Commercial registration document")]
    public IFormFile? CommercialRegistration { get; set; }
}

/// <summary>Company information returned for the authenticated company member.</summary>
public sealed class CompanyDetailsViewModel
{
    /// <summary>Company identifier.</summary>
    public Guid CompanyId { get; init; }

    /// <summary>Company display name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Company license number.</summary>
    public string LicenseNumber { get; init; } = string.Empty;

    /// <summary>Application submission time.</summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>Whether the current member is the company's primary contact.</summary>
    public bool IsPrimaryContact { get; init; }

    /// <summary>Verification state represented as a string or enum number.</summary>
    public JsonElement VerificationStatus { get; init; }

    /// <summary>Readable verification state.</summary>
    public string VerificationStatusLabel => VerificationStatus.ValueKind switch
    {
        JsonValueKind.String => VerificationStatus.GetString() ?? "Unknown",
        JsonValueKind.Number when VerificationStatus.TryGetInt32(out var status) => status switch
        {
            0 => "Pending",
            1 => "Approved",
            2 => "Rejected",
            _ => "Unknown"
        },
        _ => "Unknown"
    };
}

/// <summary>Tour data shown in a company workspace.</summary>
public sealed class CompanyTourViewModel
{
    /// <summary>Tour identifier.</summary>
    public Guid TourId { get; init; }

    /// <summary>Tour title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Tour description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Price per traveler.</summary>
    public decimal PricePerPerson { get; init; }

    /// <summary>Currency code.</summary>
    public string Currency { get; init; } = "EGP";

    /// <summary>Duration in days.</summary>
    public int DurationDays { get; init; }

    /// <summary>Whether the tour is visible in the public catalog.</summary>
    public bool IsPublished { get; init; }
}

/// <summary>Departure schedule managed by a company.</summary>
public sealed class CompanyDepartureViewModel
{
    /// <summary>Departure identifier.</summary>
    public Guid DepartureId { get; init; }

    /// <summary>Tour identifier.</summary>
    public Guid TourId { get; init; }

    /// <summary>Departure start.</summary>
    public DateTime StartAt { get; init; }

    /// <summary>Departure end.</summary>
    public DateTime EndAt { get; init; }

    /// <summary>Departure capacity.</summary>
    public int Capacity { get; init; }

    /// <summary>Departure state represented as a string or enum number.</summary>
    public JsonElement Status { get; init; }

    /// <summary>Readable departure state.</summary>
    public string StatusLabel => Status.ValueKind switch
    {
        JsonValueKind.String => Status.GetString() ?? "Unknown",
        JsonValueKind.Number when Status.TryGetInt32(out var state) => state switch
        {
            0 => "Open",
            1 => "Cancelled",
            _ => "Unknown"
        },
        _ => "Unknown"
    };
}

/// <summary>Booking request information shown to its tour-owning company.</summary>
public sealed class CompanyBookingViewModel
{
    /// <summary>Booking identifier.</summary>
    public Guid BookingId { get; init; }
    /// <summary>Departure identifier.</summary>
    public Guid DepartureId { get; init; }
    /// <summary>Tour title.</summary>
    public string TourTitle { get; init; } = string.Empty;
    /// <summary>Departure start time.</summary>
    public DateTime StartAt { get; init; }
    /// <summary>Requested participant count.</summary>
    public int ParticipantCount { get; init; }
    /// <summary>Total price saved for this booking.</summary>
    public decimal TotalPriceSnapshot { get; init; }
    /// <summary>Currency code.</summary>
    public string Currency { get; init; } = "EGP";
    /// <summary>Booking state represented as a string or enum number.</summary>
    public JsonElement Status { get; init; }
    /// <summary>Readable booking state.</summary>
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
}

/// <summary>Form data for creating or updating a tour.</summary>
public sealed class CompanyTourFormViewModel
{
    /// <summary>Tour title.</summary>
    [Required, StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Tour description.</summary>
    [StringLength(4000)]
    public string Description { get; set; } = string.Empty;

    /// <summary>Price per traveler.</summary>
    [Range(typeof(decimal), "0", "100000000")]
    [Display(Name = "Price per person")]
    public decimal PricePerPerson { get; set; }

    /// <summary>Currency code.</summary>
    [Required, StringLength(3, MinimumLength = 3)]
    public string Currency { get; set; } = "EGP";

    /// <summary>Tour duration in days.</summary>
    [Range(1, 365)]
    [Display(Name = "Duration in days")]
    public int DurationDays { get; set; } = 1;
}

/// <summary>Form data for creating a scheduled tour departure.</summary>
public sealed class CompanyDepartureFormViewModel
{
    /// <summary>Departure start date and time.</summary>
    [Required]
    [Display(Name = "Starts at")]
    public DateTime StartAt { get; set; }

    /// <summary>Departure end date and time.</summary>
    [Required]
    [Display(Name = "Ends at")]
    public DateTime EndAt { get; set; }

    /// <summary>Maximum traveler count.</summary>
    [Range(1, 500)]
    public int Capacity { get; set; } = 1;
}

/// <summary>One ordered place selected for a company tour itinerary.</summary>
public sealed class CompanyTourStopViewModel
{
    /// <summary>Tour-stop identifier.</summary>
    public Guid TourStopId { get; init; }

    /// <summary>Tour identifier.</summary>
    public Guid TourId { get; init; }

    /// <summary>Place identifier.</summary>
    public Guid PlaceId { get; init; }

    /// <summary>Position in the itinerary.</summary>
    public int StopOrder { get; init; }

    /// <summary>Place display name.</summary>
    public string PlaceName { get; init; } = string.Empty;
}

/// <summary>Form data for adding a place to a tour itinerary.</summary>
public sealed class AddCompanyTourStopViewModel
{
    /// <summary>Selected published place identifier.</summary>
    [Required]
    public Guid PlaceId { get; set; }

    /// <summary>One-based position in the tour.</summary>
    [Range(1, 100)]
    public int StopOrder { get; set; } = 1;
}

/// <summary>A published place that a company may add to a tour itinerary.</summary>
public sealed class CompanyPlaceOptionViewModel
{
    /// <summary>Place identifier.</summary>
    public Guid PlaceId { get; init; }

    /// <summary>Place name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Governorate name.</summary>
    public string GovernorateName { get; init; } = string.Empty;
}

/// <summary>Company workspace data.</summary>
public sealed class CompanyWorkspaceViewModel
{
    /// <summary>Current company's profile.</summary>
    public CompanyDetailsViewModel Company { get; init; } = new();

    /// <summary>Current company's tours.</summary>
    public IReadOnlyList<CompanyTourViewModel> Tours { get; init; } = [];

    /// <summary>Available departure schedules grouped by tour.</summary>
    public IReadOnlyDictionary<Guid, IReadOnlyList<CompanyDepartureViewModel>> Departures { get; init; }
        = new Dictionary<Guid, IReadOnlyList<CompanyDepartureViewModel>>();

    /// <summary>Ordered itinerary stops grouped by tour.</summary>
    public IReadOnlyDictionary<Guid, IReadOnlyList<CompanyTourStopViewModel>> Stops { get; init; }
        = new Dictionary<Guid, IReadOnlyList<CompanyTourStopViewModel>>();

    /// <summary>Published places available for company itineraries.</summary>
    public IReadOnlyList<CompanyPlaceOptionViewModel> AvailablePlaces { get; init; } = [];

    /// <summary>Bookings submitted for the company's tours.</summary>
    public IReadOnlyList<CompanyBookingViewModel> Bookings { get; init; } = [];

    /// <summary>Published traveler reviews of this company.</summary>
    public IReadOnlyList<CompanyReviewViewModel> CompanyReviews { get; init; } = [];

    /// <summary>Optional success or error feedback for a workspace action.</summary>
    public string? Notice { get; init; }
}
