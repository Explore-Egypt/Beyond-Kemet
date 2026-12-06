
using System.ComponentModel.DataAnnotations;
using ExploreEgypt.Domain.Entities.Marketplace;

namespace ExploreEgypt.Application.Features.Companies.DTOs;

// Companies
public class UpdateCompanyRequest
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
}

public class CompanyDetailsDto
{
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public CompanyVerificationStatus VerificationStatus { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsPrimaryContact { get; set; }
}

// Company Members
public class AddCompanyMemberRequest
{
    [Required]
    public Guid UserId { get; set; }
}

public class CompanyMemberDto
{
    public Guid CompanyMemberId { get; set; }
    public Guid UserId { get; set; }
    public bool IsPrimaryContact { get; set; }
    public DateTime JoinedAt { get; set; }
}

// Company Verification
public class ReviewCompanyRequest
{
    [Required]
    public CompanyVerificationStatus Status { get; set; }
}

// Tours
public class CreateTourRequest
{
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [StringLength(4000)]
    public string Description { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal PricePerPerson { get; set; }

    [Required]
    [StringLength(3, MinimumLength = 3)]
    public string Currency { get; set; } = "EGP";

    [Range(1, 365)]
    public int DurationDays { get; set; }
}

public class UpdateTourRequest : CreateTourRequest
{
}

public class TourDto
{
    public Guid TourId { get; set; }
    public Guid CompanyId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal PricePerPerson { get; set; }
    public string Currency { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public bool IsPublished { get; set; }
}

// Tour Stops
public class AddTourStopRequest
{
    [Required]
    public Guid PlaceId { get; set; }

    [Range(1, int.MaxValue)]
    public int StopOrder { get; set; }
}

public class UpdateTourStopRequest
{
    [Required]
    public Guid PlaceId { get; set; }

    [Range(1, int.MaxValue)]
    public int StopOrder { get; set; }
}

public class ReorderTourStopsRequest
{
    [Required]
    public List<Guid> TourStopIds { get; set; } = new();
}

public class TourStopDto
{
    public Guid TourStopId { get; set; }
    public Guid TourId { get; set; }
    public Guid PlaceId { get; set; }
    public int StopOrder { get; set; }
}

// Departures
public class CreateDepartureRequest
{
    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }

    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }
}

public class UpdateDepartureRequest : CreateDepartureRequest
{
    public DepartureStatus Status { get; set; }
}

public class DepartureDto
{
    public Guid DepartureId { get; set; }
    public Guid TourId { get; set; }
    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }
    public int Capacity { get; set; }
    public DepartureStatus Status { get; set; }
}

// Common Results
public class OperationResult
{
    public bool Succeeded { get; set; }
    public string Message { get; set; } = string.Empty;
    public IList<string> Errors { get; set; } = new List<string>();

    public static OperationResult Success(string message)
    {
        return new OperationResult
        {
            Succeeded = true,
            Message = message
        };
    }

    public static OperationResult Failure(string message)
    {
        return new OperationResult
        {
            Succeeded = false,
            Message = message,
            Errors = new List<string> { message }
        };
    }
}

public class DataResult<T> : OperationResult
{
    public T? Data { get; set; }

    public static DataResult<T> Success(T data, string message = "")
    {
        return new DataResult<T>
        {
            Succeeded = true,
            Data = data,
            Message = message
        };
    }

    public new static DataResult<T> Failure(string message)
    {
        return new DataResult<T>
        {
            Succeeded = false,
            Message = message,
            Errors = new List<string> { message }
        };
    }
}
