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
    /// <summary>Indicates that the API could not be reached.</summary>
    public bool IsApiUnavailable { get; init; }
    /// <summary>Indicates that the tours endpoint could not be reached.</summary>
    public bool AreToursUnavailable { get; set; }
    /// <summary>Upcoming tour departures with seats available at this place.</summary>
    public IReadOnlyList<PlaceTourViewModel> AvailableTours { get; set; } = Array.Empty<PlaceTourViewModel>();
    /// <summary>Creates a model used to show an API connection error.</summary>
    public static PlaceDetailsViewModel ApiUnavailable() => new() { IsApiUnavailable = true };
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
