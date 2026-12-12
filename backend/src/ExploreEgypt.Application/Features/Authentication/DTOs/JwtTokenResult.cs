namespace ExploreEgypt.Application.Features.Authentication.DTOs;

/// <summary>Contains a generated JWT and its expiration time.</summary>
public class JwtTokenResult
{
    /// <summary>The signed access token.</summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>UTC time at which the token expires.</summary>
    public DateTime ExpiresAt { get; set; }
}
