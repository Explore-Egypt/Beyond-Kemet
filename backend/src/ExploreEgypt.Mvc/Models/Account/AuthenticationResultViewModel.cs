namespace ExploreEgypt.Mvc.Models.Account;

/// <summary>Authentication result received from the Explore Egypt API.</summary>
public sealed class AuthenticationResultViewModel
{
    /// <summary>Indicates whether the operation succeeded.</summary>
    public bool Succeeded { get; init; }

    /// <summary>Human-readable outcome message.</summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>Bearer token for authorized API requests.</summary>
    public string? Token { get; init; }

    /// <summary>Token expiration time in UTC.</summary>
    public DateTime? ExpiresAt { get; init; }

    /// <summary>Signed-in profile details.</summary>
    public AuthenticatedUserViewModel? User { get; init; }

    /// <summary>Validation errors returned by the API.</summary>
    public IList<string> Errors { get; init; } = [];
}

/// <summary>Identity and roles returned after authentication.</summary>
public sealed class AuthenticatedUserViewModel
{
    /// <summary>Unique user identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Display name.</summary>
    public string FullName { get; init; } = string.Empty;

    /// <summary>Email address.</summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>Roles assigned by the API.</summary>
    public IList<string> Roles { get; init; } = [];
}
