using System.ComponentModel.DataAnnotations;
using ExploreEgypt.Mvc.Models.Places;

namespace ExploreEgypt.Mvc.Models.Itineraries;

public sealed class ItineraryCatalogViewModel
{
    public IReadOnlyList<ItinerarySummaryViewModel> Items { get; init; } = [];
    public bool IsApiUnavailable { get; init; }
}

public sealed class ItinerarySummaryViewModel
{
    public Guid ItineraryId { get; init; }
    public string Title { get; init; } = string.Empty;
    public int DurationDays { get; init; }
    public string AreaPreference { get; init; } = string.Empty;
    public decimal? Budget { get; init; }
    public DateTime CreatedAt { get; init; }
    public int ItemCount { get; init; }
    public decimal EstimatedEntryCost { get; init; }
}

public sealed class ItineraryDetailsViewModel
{
    public Guid ItineraryId { get; init; }
    public string Title { get; init; } = string.Empty;
    public int DurationDays { get; init; }
    public string AreaPreference { get; init; } = string.Empty;
    public decimal? Budget { get; init; }
    public DateTime CreatedAt { get; init; }
    public decimal EstimatedEntryCost { get; init; }
    public IReadOnlyList<ItineraryItemViewModel> Items { get; init; } = [];
    public string Provider { get; set; } = string.Empty;
    public IReadOnlyList<string> PlanNotes { get; set; } = [];
}

public sealed class GeneratedItineraryResponseViewModel
{
    public ItineraryDetailsViewModel Itinerary { get; init; } = new();
    public string Provider { get; init; } = string.Empty;
    public IReadOnlyList<string> PlanNotes { get; init; } = [];
}

public sealed class ItineraryItemViewModel
{
    public Guid ItineraryItemId { get; init; }
    public Guid PlaceId { get; init; }
    public string PlaceName { get; init; } = string.Empty;
    public string GovernorateName { get; init; } = string.Empty;
    public string CategoryName { get; init; } = string.Empty;
    public int DayNumber { get; init; }
    public int ItemOrder { get; init; }
    public string Notes { get; init; } = string.Empty;
    public decimal EntryCost { get; init; }
    public IReadOnlyList<NearbyItineraryPlaceViewModel> NearbyPlaces { get; init; } = [];
    public IReadOnlyList<PlaceTourViewModel> AvailableTours { get; set; } = [];
    public bool AreAvailableToursUnavailable { get; set; }
}

public sealed class NearbyItineraryPlaceViewModel
{
    public Guid PlaceId { get; init; }
    public string PlaceName { get; init; } = string.Empty;
    public string GovernorateName { get; init; } = string.Empty;
    public string CategoryName { get; init; } = string.Empty;
    public decimal DistanceKm { get; init; }
    public decimal EntryCost { get; init; }
}

public sealed class GenerateItineraryFormViewModel
{
    [StringLength(200)]
    [Display(Name = "Plan title")]
    public string Title { get; set; } = string.Empty;

    [Range(1, 30)]
    [Display(Name = "Trip duration (days)")]
    public int DurationDays { get; set; } = 3;

    [Range(1, 10)]
    [Display(Name = "Places per day")]
    public int MaxPlacesPerDay { get; set; } = 3;

    [Display(Name = "Governorate")]
    public int? GovernorateId { get; set; }

    [Display(Name = "Category")]
    public int? CategoryId { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    [Display(Name = "Budget for entry fees (EGP)")]
    public decimal? Budget { get; set; }

    [Display(Name = "Include hidden gems")]
    public bool IncludeHiddenGems { get; set; } = true;

    [StringLength(200)]
    [Display(Name = "Area label")]
    public string AreaPreference { get; set; } = string.Empty;

    public IReadOnlyList<CatalogFilterOptionViewModel> Governorates { get; set; } = [];
    public IReadOnlyList<CatalogFilterOptionViewModel> Categories { get; set; } = [];
}

public sealed class UpdateItineraryFormViewModel
{
    public Guid ItineraryId { get; set; }

    [Required, StringLength(200, MinimumLength = 3)]
    [Display(Name = "Plan title")]
    public string Title { get; set; } = string.Empty;

    [Range(1, 365)]
    [Display(Name = "Trip duration (days)")]
    public int DurationDays { get; set; }

    [StringLength(200)]
    [Display(Name = "Area")]
    public string AreaPreference { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal? Budget { get; set; }

    public List<UpdateItineraryItemFormViewModel> Items { get; set; } = [];
}

public sealed class UpdateItineraryItemFormViewModel
{
    public Guid PlaceId { get; set; }

    [Range(1, 365)]
    public int DayNumber { get; set; }

    [Range(1, 100)]
    public int ItemOrder { get; set; }

    [StringLength(1000)]
    public string Notes { get; set; } = string.Empty;
}
