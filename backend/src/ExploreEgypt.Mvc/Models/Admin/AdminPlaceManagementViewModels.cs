using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using ExploreEgypt.Mvc.Models.Companies;
using ExploreEgypt.Mvc.Models.Places;

namespace ExploreEgypt.Mvc.Models.Admin;

/// <summary>One place and its publication state in the administrator catalog.</summary>
public sealed class ManagedPlaceViewModel
{
    /// <summary>Place identifier.</summary>
    public Guid PlaceId { get; init; }

    /// <summary>Place name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Place address.</summary>
    public string Address { get; init; } = string.Empty;

    /// <summary>Governorate name.</summary>
    public string GovernorateName { get; init; } = string.Empty;

    /// <summary>Category name.</summary>
    public string CategoryName { get; init; } = string.Empty;

    /// <summary>Whether the place appears in the public catalog.</summary>
    public bool IsPublished { get; init; }

    /// <summary>UTC timestamp when the place was most recently published.</summary>
    public DateTime? PublishedAt { get; init; }

    /// <summary>Whether the place is marked as a hidden gem.</summary>
    public bool IsHiddenGem { get; init; }
}

/// <summary>Filters and results for the administrator place catalog.</summary>
public sealed class AdminPlacesPageViewModel
{
    /// <summary>Optional search text.</summary>
    public string? Search { get; set; }

    /// <summary>Optional publication-state filter.</summary>
    public bool? IsPublished { get; set; }

    /// <summary>Current page.</summary>
    public int Page { get; set; } = 1;

    /// <summary>Total number of matching places.</summary>
    public int TotalCount { get; init; }

    /// <summary>Total number of pages.</summary>
    public int TotalPages { get; init; }

    /// <summary>Places displayed on this page.</summary>
    public IReadOnlyList<ManagedPlaceViewModel> Items { get; init; } = [];

    /// <summary>Optional action feedback.</summary>
    public string? Notice { get; set; }
}

/// <summary>Requested publication state for one place.</summary>
public sealed class PlacePublicationFormViewModel
{
    /// <summary>Place identifier.</summary>
    [Required]
    public Guid PlaceId { get; set; }

    /// <summary>Whether to make the place publicly visible.</summary>
    public bool IsPublished { get; set; }
}

public sealed class AdminPlaceFormViewModel
{
    public Guid PlaceId { get; set; }
    [Required, Range(1, int.MaxValue)] public int GovernorateId { get; set; }
    [Required, Range(1, int.MaxValue)] public int CategoryId { get; set; }
    [Required, StringLength(200, MinimumLength = 1)] public string Name { get; set; } = string.Empty;
    [StringLength(4000)] public string Description { get; set; } = string.Empty;
    [StringLength(500)] public string Address { get; set; } = string.Empty;
    [Range(typeof(decimal), "-90", "90")] public decimal Latitude { get; set; }
    [Range(typeof(decimal), "-180", "180")] public decimal Longitude { get; set; }
    public bool IsHiddenGem { get; set; }
    public bool IsPublished { get; set; }
    [Url, StringLength(2048)] public string? ImageUrl { get; set; }
    [StringLength(500)] public string ImageAltText { get; set; } = string.Empty;
    public Guid? PrimaryImageId { get; set; }
    public IReadOnlyList<AdminPlaceImageViewModel> Images { get; set; } = [];
    [Url, StringLength(2048)] public string? AdditionalImageUrl { get; set; }
    [StringLength(500)] public string AdditionalImageAltText { get; set; } = string.Empty;
    public IReadOnlyList<CatalogFilterOptionViewModel> Governorates { get; set; } = [];
    public IReadOnlyList<CatalogFilterOptionViewModel> Categories { get; set; } = [];
    public string? Notice { get; set; }
}

/// <summary>An image attached to a place in the administrator gallery.</summary>
public sealed class AdminPlaceImageViewModel
{
    public Guid PlaceImageId { get; init; }
    public string ImageUrl { get; init; } = string.Empty;
    public string AltText { get; init; } = string.Empty;
    public bool IsPrimary { get; init; }
    public int DisplayOrder { get; init; }
}

/// <summary>Company application and its uploaded documents for administrator review.</summary>
public sealed class AdminCompanyApplicationViewModel
{
    /// <summary>Company identifier entered by the administrator.</summary>
    public Guid CompanyId { get; set; }

    /// <summary>Company details, if the identifier was found.</summary>
    public CompanyDetailsViewModel? Company { get; set; }

    /// <summary>Company documents available for review.</summary>
    public IReadOnlyList<AdminCompanyDocumentViewModel> Documents { get; set; } = [];

    /// <summary>Optional action feedback.</summary>
    public string? Notice { get; set; }
}

/// <summary>Registration document available to an administrator.</summary>
public sealed class AdminCompanyDocumentViewModel
{
    /// <summary>Document identifier.</summary>
    public Guid CompanyDocumentId { get; init; }

    /// <summary>Company identifier.</summary>
    public Guid CompanyId { get; init; }

    /// <summary>Document type represented as a string or enum number.</summary>
    public JsonElement DocumentType { get; init; }

    /// <summary>Original file name.</summary>
    public string OriginalFileName { get; init; } = string.Empty;

    /// <summary>File content type.</summary>
    public string ContentType { get; init; } = "application/octet-stream";

    /// <summary>File size in bytes.</summary>
    public long FileSizeBytes { get; init; }

    /// <summary>When the document was uploaded.</summary>
    public DateTime UploadedAt { get; init; }

    /// <summary>Readable document type.</summary>
    public string DocumentTypeLabel => DocumentType.ValueKind switch
    {
        JsonValueKind.String => DocumentType.GetString() ?? "Company document",
        JsonValueKind.Number when DocumentType.TryGetInt32(out var type) => type switch
        {
            1 => "Tourism license",
            2 => "Commercial registration",
            _ => "Company document"
        },
        _ => "Company document"
    };
}

/// <summary>Company row displayed in administrator lists and summaries.</summary>
public sealed class AdminCompanyViewModel
{
    /// <summary>Company identifier.</summary>
    public Guid CompanyId { get; init; }
    /// <summary>Registered name.</summary>
    public string Name { get; init; } = string.Empty;
    /// <summary>Company license number.</summary>
    public string LicenseNumber { get; init; } = string.Empty;
    /// <summary>Review status represented as a string or enum number.</summary>
    public JsonElement VerificationStatus { get; init; }
    /// <summary>Registration date.</summary>
    public DateTime CreatedAt { get; init; }
    /// <summary>Member count.</summary>
    public int MemberCount { get; init; }
    /// <summary>Tour count.</summary>
    public int TourCount { get; init; }
    /// <summary>Readable verification status.</summary>
    public string StatusLabel => VerificationStatus.ValueKind switch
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

/// <summary>Tour row displayed in administrator lists and summaries.</summary>
public sealed class AdminTourViewModel
{
    /// <summary>Tour identifier.</summary>
    public Guid TourId { get; init; }
    /// <summary>Owner company identifier.</summary>
    public Guid CompanyId { get; init; }
    /// <summary>Owner company name.</summary>
    public string CompanyName { get; init; } = string.Empty;
    /// <summary>Tour title.</summary>
    public string Title { get; init; } = string.Empty;
    /// <summary>Price per traveler.</summary>
    public decimal PricePerPerson { get; init; }
    /// <summary>Currency code.</summary>
    public string Currency { get; init; } = string.Empty;
    /// <summary>Tour duration in days.</summary>
    public int DurationDays { get; init; }
    /// <summary>Whether the tour is public.</summary>
    public bool IsPublished { get; init; }
    /// <summary>Number of itinerary stops.</summary>
    public int StopCount { get; init; }
    /// <summary>Number of departure records.</summary>
    public int DepartureCount { get; init; }
}

/// <summary>Generic page returned by administrator management endpoints.</summary>
public sealed class AdminManagementPageViewModel<TItem>
{
    /// <summary>Items on the current page.</summary>
    public IReadOnlyList<TItem> Items { get; init; } = [];
    /// <summary>Current page number.</summary>
    public int Page { get; init; }
    /// <summary>Total matching records.</summary>
    public int TotalCount { get; init; }
    /// <summary>Total pages.</summary>
    public int TotalPages { get; init; }
}

/// <summary>Administrator company list with status filter.</summary>
public sealed class AdminCompaniesPageViewModel
{
    /// <summary>Status filter.</summary>
    public string Status { get; set; } = "all";
    /// <summary>Current page.</summary>
    public int Page { get; set; } = 1;
    /// <summary>Total matching companies.</summary>
    public int TotalCount { get; init; }
    /// <summary>Total pages.</summary>
    public int TotalPages { get; init; }
    /// <summary>Companies on the current page.</summary>
    public IReadOnlyList<AdminCompanyViewModel> Items { get; init; } = [];
    /// <summary>Optional action feedback.</summary>
    public string? Notice { get; set; }
}

/// <summary>Administrator tour list with publication filter.</summary>
public sealed class AdminToursPageViewModel
{
    /// <summary>Publication filter.</summary>
    public string Publication { get; set; } = "all";
    /// <summary>Current page.</summary>
    public int Page { get; set; } = 1;
    /// <summary>Total matching tours.</summary>
    public int TotalCount { get; init; }
    /// <summary>Total pages.</summary>
    public int TotalPages { get; init; }
    /// <summary>Tours on the current page.</summary>
    public IReadOnlyList<AdminTourViewModel> Items { get; init; } = [];
}

/// <summary>Counts and recent records displayed on the administrator dashboard.</summary>
public sealed class AdminOverviewViewModel
{
    /// <summary>Total registered companies.</summary>
    public int CompanyCount { get; init; }
    /// <summary>Companies awaiting review.</summary>
    public int PendingCompanyCount { get; init; }
    /// <summary>Total tours.</summary>
    public int TourCount { get; init; }
    /// <summary>Published tours.</summary>
    public int PublishedTourCount { get; init; }
    /// <summary>Unpublished tours.</summary>
    public int UnpublishedTourCount { get; init; }
    /// <summary>Total published places.</summary>
    public int PublishedPlaceCount { get; init; }
    /// <summary>Total unpublished places.</summary>
    public int UnpublishedPlaceCount { get; init; }
    /// <summary>Users with the Traveler role.</summary>
    public int TravelerCount { get; init; }
    /// <summary>Recently registered companies.</summary>
    public IReadOnlyList<AdminCompanyViewModel> RecentCompanies { get; init; } = [];
    /// <summary>Recent tours.</summary>
    public IReadOnlyList<AdminTourViewModel> RecentTours { get; init; } = [];
    /// <summary>Recently published places with tracked publication dates.</summary>
    public IReadOnlyList<ManagedPlaceViewModel> RecentlyPublishedPlaces { get; init; } = [];
}
