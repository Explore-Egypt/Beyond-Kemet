namespace ExploreEgypt.Application.Features.Users.DTOs;

/// <summary>Administrative view of a user account.</summary>
public class UserManagementResponse
{
    /// <summary>Unique user identifier.</summary>
    public Guid UserId { get; set; }

    /// <summary>User's display name.</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>User's email address.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Whether the account is enabled.</summary>
    public bool IsActive { get; set; }

    /// <summary>UTC time when the account was created.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Roles currently assigned to the user.</summary>
    public IReadOnlyList<string> Roles { get; set; } = Array.Empty<string>();
}
