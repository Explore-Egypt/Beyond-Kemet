using ExploreEgypt.Application.Features.Authentication.DTOs;

namespace ExploreEgypt.Application.Features.Users.DTOs;

/// <summary>Represents the result of a user-management operation.</summary>
public class UserManagementResult
{
    /// <summary>Indicates whether the operation succeeded.</summary>
    public bool Succeeded { get; set; }

    /// <summary>Human-readable result message.</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>Validation or operation errors.</summary>
    public IList<string> Errors { get; set; } = new List<string>();

    /// <summary>Updated profile, when the operation returns one.</summary>
    public UserProfileResponse? Profile { get; set; }

    /// <summary>Updated user record, when the operation returns one.</summary>
    public UserManagementResponse? User { get; set; }
}
