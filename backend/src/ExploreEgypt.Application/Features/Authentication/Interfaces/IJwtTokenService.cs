using ExploreEgypt.Application.Features.Authentication.DTOs;

namespace ExploreEgypt.Application.Features.Authentication.Interfaces;

/// <summary>Defines generation of signed access tokens for authenticated users.</summary>
public interface IJwtTokenService
{
    /// <summary>Creates a signed JWT containing the user's identity and roles.</summary>
    /// <param name="userId">Unique identifier of the user.</param>
    /// <param name="email">User's email address.</param>
    /// <param name="fullName">User's display name.</param>
    /// <param name="roles">Roles to include in the token.</param>
    /// <param name="securityStamp">Current security stamp used to validate token freshness.</param>
    /// <returns>The signed token and its expiration time.</returns>
    JwtTokenResult GenerateToken(
        Guid userId,
        string email,
        string fullName,
        IList<string> roles,
        string securityStamp);
}
