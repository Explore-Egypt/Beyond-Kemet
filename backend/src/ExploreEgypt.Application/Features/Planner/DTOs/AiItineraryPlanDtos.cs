namespace ExploreEgypt.Application.Features.Planner.DTOs;

/// <summary>
/// Input for an AI provider: the candidates the service loaded from the database
/// plus the traveler's constraints. The provider decides how they are spread over
/// the days and never touches the database itself.
/// </summary>
public class AiItineraryPlanRequest
{
    /// <summary>Gets or sets the requested title, which may be empty.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of days to plan for.</summary>
    public int DurationDays { get; set; }

    /// <summary>Gets or sets the maximum number of places per day.</summary>
    public int MaxPlacesPerDay { get; set; }

    /// <summary>Gets or sets the area label shown to the traveler.</summary>
    public string AreaPreference { get; set; } = string.Empty;

    /// <summary>Gets or sets the budget for entry fees, when one was set.</summary>
    public decimal? Budget { get; set; }

    /// <summary>Gets or sets the places the provider may use.</summary>
    public List<AiPlaceCandidate> Candidates { get; set; } = new();
}

/// <summary>A published place offered to the planner.</summary>
public class AiPlaceCandidate
{
    /// <summary>Gets or sets the place identifier.</summary>
    public Guid PlaceId { get; set; }

    /// <summary>Gets or sets the place name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the place description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the governorate name.</summary>
    public string GovernorateName { get; set; } = string.Empty;

    /// <summary>Gets or sets the category name.</summary>
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the place is a hidden gem.</summary>
    public bool IsHiddenGem { get; set; }

    /// <summary>Gets or sets the sum of the currently active fees of the place, in EGP.</summary>
    public decimal EntryCost { get; set; }

    /// <summary>Latitude used to group geographically close stops.</summary>
    public decimal Latitude { get; set; }

    /// <summary>Longitude used to group geographically close stops.</summary>
    public decimal Longitude { get; set; }
}

/// <summary>A day-by-day plan produced by a planner.</summary>
public class AiItineraryPlan
{
    /// <summary>Gets or sets the plan title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the planned stops.</summary>
    public List<AiItineraryPlanItem> Items { get; set; } = new();

    /// <summary>Gets or sets notes explaining how the plan was built.</summary>
    public List<string> Notes { get; set; } = new();
}

/// <summary>One stop proposed by a planner.</summary>
public class AiItineraryPlanItem
{
    /// <summary>Gets or sets the place identifier, which must be one of the candidates.</summary>
    public Guid PlaceId { get; set; }

    /// <summary>Gets or sets the day this stop belongs to, starting at 1.</summary>
    public int DayNumber { get; set; }

    /// <summary>Gets or sets the position of the stop inside its day, starting at 1.</summary>
    public int ItemOrder { get; set; }

    /// <summary>Gets or sets the note shown with the stop.</summary>
    public string Notes { get; set; } = string.Empty;
}
