namespace ExploreEgypt.Application.Features.Authentication.DTOs;

/// <summary>Represents the outcome and returned data of an authentication operation.</summary>
public class AuthResponse
{
    /// <summary>Indicates whether the authentication operation succeeded.</summary>
    public bool Succeeded { get; set; }

    /// <summary>Human-readable result message.</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>Access token returned after successful authentication.</summary>
    public string? Token { get; set; }

    /// <summary>UTC expiration time of the access token.</summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>Profile of the authenticated user, when available.</summary>
    public UserProfileResponse? User { get; set; }

    /// <summary>Validation or authentication errors.</summary>
    public IList<string> Errors { get; set; } = new List<string>();
}
