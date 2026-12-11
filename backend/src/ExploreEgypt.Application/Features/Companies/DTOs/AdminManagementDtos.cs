using ExploreEgypt.Domain.Entities.Marketplace;

namespace ExploreEgypt.Application.Features.Companies.DTOs;

/// <summary>Company information used by administrator dashboards and lists.</summary>
public sealed class AdminCompanyManagementDto
{
    /// <summary>Company identifier.</summary>
    public Guid CompanyId { get; init; }
    /// <summary>Registered company name.</summary>
    public string Name { get; init; } = string.Empty;
    /// <summary>License number.</summary>
    public string LicenseNumber { get; init; } = string.Empty;
    /// <summary>Company verification state.</summary>
    public CompanyVerificationStatus VerificationStatus { get; init; }
    /// <summary>Registration time.</summary>
    public DateTime CreatedAt { get; init; }
    /// <summary>Number of company members.</summary>
    public int MemberCount { get; init; }
    /// <summary>Number of tours owned by the company.</summary>
    public int TourCount { get; init; }
}

/// <summary>Tour information used by administrator dashboards and lists.</summary>
public sealed class AdminTourManagementDto
{
    /// <summary>Tour identifier.</summary>
    public Guid TourId { get; init; }
    /// <summary>Company identifier.</summary>
    public Guid CompanyId { get; init; }
    /// <summary>Company name.</summary>
    public string CompanyName { get; init; } = string.Empty;
    /// <summary>Tour title.</summary>
    public string Title { get; init; } = string.Empty;
    /// <summary>Price per traveler.</summary>
    public decimal PricePerPerson { get; init; }
    /// <summary>Currency code.</summary>
    public string Currency { get; init; } = string.Empty;
    /// <summary>Duration in days.</summary>
    public int DurationDays { get; init; }
    /// <summary>Whether the tour is publicly visible.</summary>
    public bool IsPublished { get; init; }
    /// <summary>Number of itinerary stops.</summary>
    public int StopCount { get; init; }
    /// <summary>Number of scheduled departures.</summary>
    public int DepartureCount { get; init; }
}

/// <summary>A paginated administrator-management result.</summary>
public sealed class AdminManagementPageDto<TItem>
{
    /// <summary>Items on the current page.</summary>
    public IReadOnlyList<TItem> Items { get; init; } = [];
    /// <summary>One-based current page.</summary>
    public int Page { get; init; }
    /// <summary>Maximum number of items per page.</summary>
    public int PageSize { get; init; }
    /// <summary>Total items matching the filters.</summary>
    public int TotalCount { get; init; }
    /// <summary>Total number of pages.</summary>
    public int TotalPages { get; init; }
}
