namespace ExploreEgypt.Mvc.Models.Places;

/// <summary>Place information shown on the MVC details page.</summary>
public sealed class PlaceDetailsViewModel
{
    /// <summary>Unique place identifier.</summary>
    public Guid PlaceId { get; init; }
    /// <summary>Place name.</summary>
    public string Name { get; init; } = string.Empty;
    /// <summary>Full place description.</summary>
    public string Description { get; init; } = string.Empty;
    /// <summary>Place address.</summary>
    public string Address { get; init; } = string.Empty;
    /// <summary>Geographic latitude.</summary>
    public decimal Latitude { get; init; }
    /// <summary>Geographic longitude.</summary>
    public decimal Longitude { get; init; }
    /// <summary>Governorate name.</summary>
    public string GovernorateName { get; init; } = string.Empty;
    /// <summary>Category name.</summary>
    public string CategoryName { get; init; } = string.Empty;
    /// <summary>Indicates that this place is a hidden gem.</summary>
    public bool IsHiddenGem { get; init; }
    /// <summary>Images ordered for display.</summary>
    public IReadOnlyList<PlaceImageViewModel> Images { get; init; } = Array.Empty<PlaceImageViewModel>();
    /// <summary>Current fees returned by the Places API.</summary>
    public IReadOnlyList<PlaceFeeViewModel> Fees { get; init; } = Array.Empty<PlaceFeeViewModel>();
    /// <summary>Facilities associated with the place.</summary>
    public IReadOnlyList<NearbyFacilityViewModel> NearbyFacilities { get; init; } = Array.Empty<NearbyFacilityViewModel>();
    /// <summary>Indicates that the API could not be reached.</summary>
    public bool IsApiUnavailable { get; init; }
    /// <summary>Indicates that the tours endpoint could not be reached.</summary>
    public bool AreToursUnavailable { get; set; }
    /// <summary>Upcoming tour departures with seats available at this place.</summary>
    public IReadOnlyList<PlaceTourViewModel> AvailableTours { get; set; } = Array.Empty<PlaceTourViewModel>();
    /// <summary>Approved traveler reviews for this place.</summary>
    public IReadOnlyList<PlaceReviewViewModel> Reviews { get; set; } = Array.Empty<PlaceReviewViewModel>();
    /// <summary>Whether the reviews endpoint could not be reached.</summary>
    public bool AreReviewsUnavailable { get; set; }
    /// <summary>Whether the current traveler has already reviewed this place.</summary>
    public bool HasReviewed { get; set; }
    /// <summary>Average approved review rating.</summary>
    public double AverageRating => Reviews.Count == 0 ? 0 : Reviews.Average(review => review.Rating);
    /// <summary>Creates a model used to show an API connection error.</summary>
    public static PlaceDetailsViewModel ApiUnavailable() => new() { IsApiUnavailable = true };
}

/// <summary>Approved place review shown to visitors.</summary>
public sealed class PlaceReviewViewModel
{
    /// <summary>Review identifier.</summary>
    public Guid ReviewId { get; init; }
    /// <summary>Place identifier.</summary>
    public Guid PlaceId { get; init; }
    /// <summary>Author identifier used to identify the current traveler's review.</summary>
    public Guid UserId { get; init; }
    /// <summary>Rating from one to five.</summary>
    public int Rating { get; init; }
    /// <summary>Review text.</summary>
    public string Comment { get; init; } = string.Empty;
    /// <summary>Review moderation status.</summary>
    public string Status { get; init; } = string.Empty;
    /// <summary>Creation time.</summary>
    public DateTime CreatedAt { get; init; }
}

/// <summary>A currently valid fee displayed on a place details page.</summary>
public sealed class PlaceFeeViewModel
{
    /// <summary>Fee label, such as an entrance fee.</summary>
    public string FeeName { get; init; } = string.Empty;

    /// <summary>Fee amount.</summary>
    public decimal Amount { get; init; }

    /// <summary>Three-letter currency code.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>First date on which the fee is valid, when specified.</summary>
    public DateTime? ValidFrom { get; init; }

    /// <summary>Last date on which the fee is valid, when specified.</summary>
    public DateTime? ValidTo { get; init; }
}

/// <summary>A facility associated with a place.</summary>
public sealed class NearbyFacilityViewModel
{
    /// <summary>Facility display name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Facility type.</summary>
    public string FacilityType { get; init; } = string.Empty;

    /// <summary>Distance from the place in kilometers, when known.</summary>
    public decimal? DistanceKm { get; init; }
}

/// <summary>An upcoming tour departure shown on a place page.</summary>
public sealed class PlaceTourViewModel
{
    public Guid TourId { get; init; }
    public Guid DepartureId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string CompanyName { get; init; } = string.Empty;
    public DateTime StartAt { get; init; }
    public DateTime EndAt { get; init; }
    public int DurationDays { get; init; }
    public decimal PricePerPerson { get; init; }
    public string Currency { get; init; } = string.Empty;
    public int AvailableSeats { get; init; }
}

/// <summary>Image information displayed in the place gallery.</summary>
public sealed class PlaceImageViewModel
{
    /// <summary>Public image URL.</summary>
    public string ImageUrl { get; init; } = string.Empty;
    /// <summary>Accessible description of the image.</summary>
    public string AltText { get; init; } = string.Empty;
    /// <summary>Indicates whether this is the primary image.</summary>
    public bool IsPrimary { get; init; }
    /// <summary>Image position in the gallery.</summary>
    public int DisplayOrder { get; init; }
}
