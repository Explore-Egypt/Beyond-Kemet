using System.ComponentModel.DataAnnotations;
using ExploreEgypt.Mvc.Models.Admin;
using ExploreEgypt.Mvc.Models.Companies;
using ExploreEgypt.Mvc.Models.Bookings;

namespace ExploreEgypt.Mvc.Models.Account;

/// <summary>Information shown on the signed-in account overview.</summary>
public sealed class AccountDashboardViewModel
{
    /// <summary>Current user's display name.</summary>
    public string FullName { get; init; } = string.Empty;

    /// <summary>Current user's email address.</summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>Roles returned by the authentication API.</summary>
    public IReadOnlyList<string> Roles { get; init; } = [];

    /// <summary>Whether the signed-in user has the Company role.</summary>
    public bool IsCompany => Roles.Contains("Company", StringComparer.OrdinalIgnoreCase);

    /// <summary>Whether the signed-in user has the Admin role.</summary>
    public bool IsAdmin => Roles.Contains("Admin", StringComparer.OrdinalIgnoreCase);

    /// <summary>Whether the signed-in user has the Traveler role.</summary>
    public bool IsTraveler => Roles.Contains("Traveler", StringComparer.OrdinalIgnoreCase);

    /// <summary>Returns the account's main role without depending on claim order.</summary>
    public string PrimaryRoleName => IsAdmin ? "Admin" : IsCompany ? "Company" : IsTraveler ? "Traveler" : "Member";

    /// <summary>Number of places saved by the traveler.</summary>
    public int SavedPlaceCount { get; init; }

    /// <summary>Recent bookings shown on the traveler's account dashboard.</summary>
    public IReadOnlyList<BookingViewModel> Bookings { get; init; } = [];

    /// <summary>Administrator system overview shown on the account dashboard.</summary>
    public AdminOverviewViewModel? AdminOverview { get; init; }

    /// <summary>Business overview shown to approved company members.</summary>
    public CompanyAccountSummaryViewModel? CompanyOverview { get; init; }
}

/// <summary>Key tour, departure, and reputation totals for a company account.</summary>
public sealed class CompanyAccountSummaryViewModel
{
    /// <summary>Number of published tours.</summary>
    public int PublishedTourCount { get; init; }
    /// <summary>Number of unpublished draft tours.</summary>
    public int DraftTourCount { get; init; }
    /// <summary>Upcoming departure dates.</summary>
    public int UpcomingDepartureCount { get; init; }
    /// <summary>Completed departure dates.</summary>
    public int CompletedDepartureCount { get; init; }
    /// <summary>Cancelled departure dates.</summary>
    public int CancelledDepartureCount { get; init; }
    /// <summary>Average approved company review rating.</summary>
    public double? AverageRating { get; init; }
    /// <summary>Number of approved company reviews.</summary>
    public int ReviewCount { get; init; }
}

/// <summary>Account information and password fields for account settings.</summary>
public sealed class AccountSettingsViewModel
{
    /// <summary>Current user's display name.</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>Current user's email address.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Roles returned by the authentication API.</summary>
    public IReadOnlyList<string> Roles { get; set; } = [];

    /// <summary>Whether the signed-in user has the Company role.</summary>
    public bool IsCompany => Roles.Contains("Company", StringComparer.OrdinalIgnoreCase);

    /// <summary>Whether the signed-in user has the Admin role.</summary>
    public bool IsAdmin => Roles.Contains("Admin", StringComparer.OrdinalIgnoreCase);

    /// <summary>Whether the signed-in user has the Traveler role.</summary>
    public bool IsTraveler => Roles.Contains("Traveler", StringComparer.OrdinalIgnoreCase);

    /// <summary>The current password used to authorize the change.</summary>
    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Current password")]
    public string CurrentPassword { get; set; } = string.Empty;

    /// <summary>The replacement password.</summary>
    [Required]
    [StringLength(100, MinimumLength = 8)]
    [DataType(DataType.Password)]
    [Display(Name = "New password")]
    public string NewPassword { get; set; } = string.Empty;

    /// <summary>Confirmation of the replacement password.</summary>
    [Required]
    [Compare(nameof(NewPassword), ErrorMessage = "The passwords do not match.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm new password")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}
