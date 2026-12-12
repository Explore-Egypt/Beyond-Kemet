
using System.ComponentModel.DataAnnotations;
using ExploreEgypt.Domain.Entities.Marketplace;

namespace ExploreEgypt.Application.Features.Companies.DTOs;

// Companies
/// <summary>Represents update company data.</summary>
public class UpdateCompanyRequest
{
    /// <summary>Gets or sets the name.</summary>
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
}

/// <summary>Represents company details data.</summary>
public class CompanyDetailsDto
{
    /// <summary>Gets or sets the company identifier.</summary>
    public Guid CompanyId { get; set; }
    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Gets or sets the license number.</summary>
    public string LicenseNumber { get; set; } = string.Empty;
    /// <summary>Gets or sets the verification status.</summary>
    public CompanyVerificationStatus VerificationStatus { get; set; }
    /// <summary>Gets or sets the created at.</summary>
    public DateTime CreatedAt { get; set; }
    /// <summary>Gets or sets a value indicating whether primary contact.</summary>
    public bool IsPrimaryContact { get; set; }
}

// Company Members
/// <summary>Represents add company member data.</summary>
public class AddCompanyMemberRequest
{
    /// <summary>Gets or sets the user identifier.</summary>
    [Required]
    public Guid UserId { get; set; }
}

/// <summary>Represents company member data.</summary>
public class CompanyMemberDto
{
    /// <summary>Gets or sets the company member identifier.</summary>
    public Guid CompanyMemberId { get; set; }
    /// <summary>Gets or sets the user identifier.</summary>
    public Guid UserId { get; set; }
    /// <summary>Gets or sets a value indicating whether primary contact.</summary>
    public bool IsPrimaryContact { get; set; }
    /// <summary>Gets or sets the joined at.</summary>
    public DateTime JoinedAt { get; set; }
}

// Company Verification
/// <summary>Represents review company data.</summary>
public class ReviewCompanyRequest
{
    /// <summary>Gets or sets the status.</summary>
    [Required]
    public CompanyVerificationStatus Status { get; set; }
}

// Tours
/// <summary>Represents create tour data.</summary>
public class CreateTourRequest
{
    /// <summary>Gets or sets the title.</summary>
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    [StringLength(4000)]
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the price per person.</summary>
    [Range(0, double.MaxValue)]
    public decimal PricePerPerson { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    [Required]
    [StringLength(3, MinimumLength = 3)]
    public string Currency { get; set; } = "EGP";

    /// <summary>Gets or sets the duration days.</summary>
    [Range(1, 365)]
    public int DurationDays { get; set; }
}

/// <summary>Represents update tour data.</summary>
public class UpdateTourRequest : CreateTourRequest
{
}

/// <summary>Represents tour data.</summary>
public class TourDto
{
    /// <summary>Gets or sets the tour identifier.</summary>
    public Guid TourId { get; set; }
    /// <summary>Gets or sets the company identifier.</summary>
    public Guid CompanyId { get; set; }
    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;
    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;
    /// <summary>Gets or sets the price per person.</summary>
    public decimal PricePerPerson { get; set; }
    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = string.Empty;
    /// <summary>Gets or sets the duration days.</summary>
    public int DurationDays { get; set; }
    /// <summary>Gets or sets a value indicating whether published.</summary>
    public bool IsPublished { get; set; }
}

// Tour Stops
/// <summary>Represents add tour stop data.</summary>
public class AddTourStopRequest
{
    /// <summary>Gets or sets the place identifier.</summary>
    [Required]
    public Guid PlaceId { get; set; }

    /// <summary>Gets or sets the stop order.</summary>
    [Range(1, int.MaxValue)]
    public int StopOrder { get; set; }
}

/// <summary>Represents update tour stop data.</summary>
public class UpdateTourStopRequest
{
    /// <summary>Gets or sets the place identifier.</summary>
    [Required]
    public Guid PlaceId { get; set; }

    /// <summary>Gets or sets the stop order.</summary>
    [Range(1, int.MaxValue)]
    public int StopOrder { get; set; }
}

/// <summary>Represents reorder tour stops data.</summary>
public class ReorderTourStopsRequest
{
    /// <summary>Gets or sets the tour stop ids.</summary>
    [Required]
    public List<Guid> TourStopIds { get; set; } = new();
}

/// <summary>Represents tour stop data.</summary>
public class TourStopDto
{
    /// <summary>Gets or sets the tour stop identifier.</summary>
    public Guid TourStopId { get; set; }
    /// <summary>Gets or sets the tour identifier.</summary>
    public Guid TourId { get; set; }
    /// <summary>Gets or sets the place identifier.</summary>
    public Guid PlaceId { get; set; }
    /// <summary>Gets or sets the stop order.</summary>
    public int StopOrder { get; set; }
}

// Departures
/// <summary>Represents create departure data.</summary>
public class CreateDepartureRequest
{
    /// <summary>Gets or sets the start at.</summary>
    public DateTime StartAt { get; set; }
    /// <summary>Gets or sets the end at.</summary>
    public DateTime EndAt { get; set; }

    /// <summary>Gets or sets the capacity.</summary>
    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }
}

/// <summary>Represents update departure data.</summary>
public class UpdateDepartureRequest : CreateDepartureRequest
{
    /// <summary>Gets or sets the status.</summary>
    public DepartureStatus Status { get; set; }
}

/// <summary>Represents departure data.</summary>
public class DepartureDto
{
    /// <summary>Gets or sets the departure identifier.</summary>
    public Guid DepartureId { get; set; }
    /// <summary>Gets or sets the tour identifier.</summary>
    public Guid TourId { get; set; }
    /// <summary>Gets or sets the start at.</summary>
    public DateTime StartAt { get; set; }
    /// <summary>Gets or sets the end at.</summary>
    public DateTime EndAt { get; set; }
    /// <summary>Gets or sets the capacity.</summary>
    public int Capacity { get; set; }
    /// <summary>Gets or sets the seats remaining after confirmed bookings.</summary>
    public int AvailableSeats { get; set; }
    /// <summary>Gets or sets the status.</summary>
    public DepartureStatus Status { get; set; }
}



