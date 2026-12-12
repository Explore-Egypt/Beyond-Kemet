namespace ExploreEgypt.Mvc.Models.Tours;

/// <summary>Public tour information used by the tours catalog and details pages.</summary>
public class PublicTourViewModel
{
    /// <summary>Unique tour identifier.</summary>
    public Guid TourId { get; init; }

    /// <summary>Company that owns the tour.</summary>
    public Guid CompanyId { get; init; }

    /// <summary>Tour title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Tour description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Price for one traveler.</summary>
    public decimal PricePerPerson { get; init; }

    /// <summary>Currency code for the displayed price.</summary>
    public string Currency { get; init; } = "EGP";

    /// <summary>Planned tour length in days.</summary>
    public int DurationDays { get; init; }

    /// <summary>Indicates whether the tour is published for public browsing.</summary>
    public bool IsPublished { get; init; }
}

/// <summary>One ordered place on a tour itinerary.</summary>
public sealed class TourStopViewModel
{
    /// <summary>Place identifier associated with this stop.</summary>
    public Guid PlaceId { get; init; }

    /// <summary>One-based position in the itinerary.</summary>
    public int StopOrder { get; init; }

    /// <summary>Place name when the public place endpoint is available.</summary>
    public string PlaceName { get; init; } = string.Empty;

    /// <summary>Governorate containing the stop, when available.</summary>
    public string GovernorateName { get; init; } = string.Empty;
}

/// <summary>Upcoming date for a public tour.</summary>
public sealed class TourDepartureViewModel
{
    /// <summary>Tour containing this departure.</summary>
    public Guid TourId { get; init; }

    /// <summary>Title of the tour containing this departure.</summary>
    public string TourTitle { get; init; } = string.Empty;

    /// <summary>Unique departure identifier.</summary>
    public Guid DepartureId { get; init; }

    /// <summary>Departure start time.</summary>
    public DateTime StartAt { get; init; }

    /// <summary>Departure end time.</summary>
    public DateTime EndAt { get; init; }

    /// <summary>Seats still available on this departure.</summary>
    public int AvailableSeats { get; init; }

}

/// <summary>Complete public tour information shown on a details page.</summary>
public sealed class TourDetailsPageViewModel : PublicTourViewModel
{
    /// <summary>Ordered places visited during this tour.</summary>
    public IReadOnlyList<TourStopViewModel> Stops { get; init; } = [];

    /// <summary>Upcoming departures for this tour.</summary>
    public IReadOnlyList<TourDepartureViewModel> Departures { get; init; } = [];

    /// <summary>Indicates that one or more related tour details could not be loaded.</summary>
    public bool HasPartialData { get; init; }

    /// <summary>Approved traveler reviews for the tour's company.</summary>
    public IReadOnlyList<CompanyReviewViewModel> CompanyReviews { get; set; } = [];

    /// <summary>Whether the company reviews endpoint could not be reached.</summary>
    public bool AreCompanyReviewsUnavailable { get; set; }

    /// <summary>Whether the current traveler already reviewed the company.</summary>
    public bool HasReviewedCompany { get; set; }
}

/// <summary>Approved traveler review shown on a company tour page.</summary>
public sealed class CompanyReviewViewModel
{
    /// <summary>Review identifier.</summary>
    public Guid ReviewId { get; init; }
    /// <summary>Company identifier.</summary>
    public Guid CompanyId { get; init; }
    /// <summary>Reviewing user identifier.</summary>
    public Guid UserId { get; init; }
    /// <summary>Rating from one to five.</summary>
    public int Rating { get; init; }
    /// <summary>Review text.</summary>
    public string Comment { get; init; } = string.Empty;
    /// <summary>Review status.</summary>
    public string Status { get; init; } = string.Empty;
    /// <summary>Creation time.</summary>
    public DateTime CreatedAt { get; init; }
}

/// <summary>Traveler input for creating a company review.</summary>
public sealed class CompanyReviewFormViewModel
{
    /// <summary>Company being reviewed.</summary>
    [System.ComponentModel.DataAnnotations.Required]
    public Guid CompanyId { get; set; }
    /// <summary>Rating from one to five.</summary>
    [System.ComponentModel.DataAnnotations.Range(1, 5)]
    public int Rating { get; set; }
    /// <summary>Optional review text.</summary>
    [System.ComponentModel.DataAnnotations.StringLength(2000)]
    public string? Comment { get; set; } = string.Empty;
}

/// <summary>Optional catalog information used by the public tour list.</summary>
public sealed class ToursCatalogViewModel
{
    /// <summary>Upcoming departure offers returned by the public search API.</summary>
    public IReadOnlyList<PublicTourOfferViewModel> Items { get; init; } = [];

    public TourSearchFilters Filters { get; init; } = new();
    public IReadOnlyList<ExploreEgypt.Mvc.Models.Places.CatalogFilterOptionViewModel> Governorates { get; init; } = [];
    public string? ValidationMessage { get; init; }

    /// <summary>Indicates that the tours endpoint could not be reached.</summary>
    public bool IsApiUnavailable { get; init; }
}

/// <summary>A single bookable tour departure displayed in the comparison catalog.</summary>
public sealed class PublicTourOfferViewModel
{
    public Guid TourId { get; init; }
    public Guid DepartureId { get; init; }
    public Guid CompanyId { get; init; }
    public string CompanyName { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal PricePerPerson { get; init; }
    public string Currency { get; init; } = "EGP";
    public int DurationDays { get; init; }
    public DateTime StartAt { get; init; }
    public DateTime EndAt { get; init; }
    public int AvailableSeats { get; init; }
    public int? GovernorateId { get; init; }
    public string GovernorateName { get; init; } = string.Empty;
}

/// <summary>Filters submitted for the cross-company tour comparison catalog.</summary>
public sealed class TourSearchFilters
{
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string Currency { get; set; } = "EGP";
    public DateOnly? DepartureFrom { get; set; }
    public DateOnly? DepartureTo { get; set; }
    public int? GovernorateId { get; set; }
}
