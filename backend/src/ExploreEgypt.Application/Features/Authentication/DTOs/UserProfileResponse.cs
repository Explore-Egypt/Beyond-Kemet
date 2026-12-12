namespace ExploreEgypt.Application.Features.Authentication.DTOs;

/// <summary>Public profile information returned for a user.</summary>
public class UserProfileResponse
{
    /// <summary>Unique user identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>User's display name.</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>User's email address.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Roles currently assigned to the user.</summary>
    public IList<string> Roles { get; set; } = new List<string>();
}
