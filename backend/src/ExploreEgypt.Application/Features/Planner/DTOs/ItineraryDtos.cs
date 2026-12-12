using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.Planner.DTOs;

/// <summary>Request body for creating an itinerary by hand.</summary>
public class CreateItineraryRequest
{
    /// <summary>Gets or sets the itinerary title.</summary>
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of days in the plan.</summary>
    [Range(1, 365)]
    public int DurationDays { get; set; } = 1;

    /// <summary>Gets or sets the free-text area preference, for example "Cairo, Aswan".</summary>
    [StringLength(200)]
    public string AreaPreference { get; set; } = string.Empty;

    /// <summary>Gets or sets the optional budget for the whole trip.</summary>
    [Range(0, double.MaxValue)]
    public decimal? Budget { get; set; }

    /// <summary>Gets or sets the planned stops.</summary>
    public List<CreateItineraryItemRequest> Items { get; set; } = new();
}

/// <summary>One planned stop inside an itinerary request.</summary>
public class CreateItineraryItemRequest
{
    /// <summary>Gets or sets the identifier of the place to visit.</summary>
    [Required]
    public Guid PlaceId { get; set; }

    /// <summary>Gets or sets the day this stop belongs to, starting at 1.</summary>
    [Range(1, 365)]
    public int DayNumber { get; set; } = 1;

    /// <summary>Gets or sets the position of the stop inside its day, starting at 1.</summary>
    [Range(1, 100)]
    public int ItemOrder { get; set; } = 1;

    /// <summary>Gets or sets an optional note shown with the stop.</summary>
    [StringLength(1000)]
    public string Notes { get; set; } = string.Empty;
}

/// <summary>Request body for replacing an existing itinerary.</summary>
public class UpdateItineraryRequest : CreateItineraryRequest
{
}

/// <summary>Request body for generating a plan from published places.</summary>
public class GenerateItineraryRequest
{
    /// <summary>Gets or sets an optional title; the planner writes one when it is empty.</summary>
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of days to plan for.</summary>
    [Range(1, 30)]
    public int DurationDays { get; set; } = 3;

    /// <summary>Gets or sets the maximum number of places to visit per day.</summary>
    [Range(1, 10)]
    public int MaxPlacesPerDay { get; set; } = 3;

    /// <summary>Gets or sets an optional governorate filter.</summary>
    public int? GovernorateId { get; set; }

    /// <summary>Gets or sets an optional category filter.</summary>
    public int? CategoryId { get; set; }

    /// <summary>Gets or sets the optional budget for entry fees.</summary>
    [Range(0, double.MaxValue)]
    public decimal? Budget { get; set; }

    /// <summary>Gets or sets a value indicating whether hidden gems may be used.</summary>
    public bool IncludeHiddenGems { get; set; } = true;

    /// <summary>Gets or sets an optional area label; the governorate name is used when it is empty.</summary>
    [StringLength(200)]
    public string AreaPreference { get; set; } = string.Empty;
}

/// <summary>Short itinerary description used by the list endpoint.</summary>
public class ItinerarySummaryDto
{
    /// <summary>Gets or sets the itinerary identifier.</summary>
    public Guid ItineraryId { get; set; }

    /// <summary>Gets or sets the itinerary title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of days in the plan.</summary>
    public int DurationDays { get; set; }

    /// <summary>Gets or sets the area preference.</summary>
    public string AreaPreference { get; set; } = string.Empty;

    /// <summary>Gets or sets the budget, when one was set.</summary>
    public decimal? Budget { get; set; }

    /// <summary>Gets or sets the creation timestamp.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Gets or sets the number of stops in the plan.</summary>
    public int ItemCount { get; set; }

    /// <summary>Gets or sets the sum of the currently active entry fees of the stops.</summary>
    public decimal EstimatedEntryCost { get; set; }
}

/// <summary>Full itinerary with its ordered stops.</summary>
public class ItineraryDetailsDto
{
    /// <summary>Gets or sets the itinerary identifier.</summary>
    public Guid ItineraryId { get; set; }

    /// <summary>Gets or sets the identifier of the traveler who owns the itinerary.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the itinerary title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of days in the plan.</summary>
    public int DurationDays { get; set; }

    /// <summary>Gets or sets the area preference.</summary>
    public string AreaPreference { get; set; } = string.Empty;

    /// <summary>Gets or sets the budget, when one was set.</summary>
    public decimal? Budget { get; set; }

    /// <summary>Gets or sets the creation timestamp.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Gets or sets the sum of the currently active entry fees of the stops.</summary>
    public decimal EstimatedEntryCost { get; set; }

    /// <summary>Gets or sets the stops ordered by day and position.</summary>
    public List<ItineraryItemDto> Items { get; set; } = new();
}

/// <summary>One stop of an itinerary.</summary>
public class ItineraryItemDto
{
    /// <summary>Gets or sets the itinerary item identifier.</summary>
    public Guid ItineraryItemId { get; set; }

    /// <summary>Gets or sets the place identifier.</summary>
    public Guid PlaceId { get; set; }

    /// <summary>Gets or sets the place name.</summary>
    public string PlaceName { get; set; } = string.Empty;

    /// <summary>Gets or sets the governorate name of the place.</summary>
    public string GovernorateName { get; set; } = string.Empty;

    /// <summary>Gets or sets the category name of the place.</summary>
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>Gets or sets the day this stop belongs to, starting at 1.</summary>
    public int DayNumber { get; set; }

    /// <summary>Gets or sets the position of the stop inside its day, starting at 1.</summary>
    public int ItemOrder { get; set; }

    /// <summary>Gets or sets the note shown with the stop.</summary>
    public string Notes { get; set; } = string.Empty;

    /// <summary>Gets or sets the currently active entry cost of the place.</summary>
    public decimal EntryCost { get; set; }

    /// <summary>Published places within practical visiting distance of this stop.</summary>
    public List<NearbyItineraryPlaceDto> NearbyPlaces { get; set; } = new();
}

/// <summary>A nearby published place that could be added to the same itinerary day.</summary>
public class NearbyItineraryPlaceDto
{
    /// <summary>Identifier of the suggested place.</summary>
    public Guid PlaceId { get; set; }
    /// <summary>Name of the suggested place.</summary>
    public string PlaceName { get; set; } = string.Empty;
    /// <summary>Governorate of the suggested place.</summary>
    public string GovernorateName { get; set; } = string.Empty;
    /// <summary>Category of the suggested place.</summary>
    public string CategoryName { get; set; } = string.Empty;
    /// <summary>Straight-line distance from the itinerary stop in kilometers.</summary>
    public decimal DistanceKm { get; set; }
    /// <summary>Current entry fee total in EGP.</summary>
    public decimal EntryCost { get; set; }
}

/// <summary>Result of the generate endpoint: the saved plan plus how it was built.</summary>
public class GeneratedItineraryDto
{
    /// <summary>Gets or sets the saved itinerary.</summary>
    public ItineraryDetailsDto Itinerary { get; set; } = new();

    /// <summary>Gets or sets the name of the planner that produced the plan.</summary>
    public string Provider { get; set; } = string.Empty;

    /// <summary>Gets or sets the human readable notes about the plan.</summary>
    public List<string> PlanNotes { get; set; } = new();
}
