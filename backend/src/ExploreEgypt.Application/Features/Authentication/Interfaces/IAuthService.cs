using ExploreEgypt.Application.Features.Authentication.DTOs;

namespace ExploreEgypt.Application.Features.Authentication.Interfaces;

/// <summary>Defines account registration, sign-in, and current-user operations.</summary>
public interface IAuthService
{
    /// <summary>Registers a new traveler account.</summary>
    /// <param name="request">Registration details.</param>
    /// <returns>The registration result and created user's profile.</returns>
    Task<AuthResponse> RegisterAsync(RegisterRequest request);

    /// <summary>Authenticates a user and issues an access token on success.</summary>
    /// <param name="request">Email and password credentials.</param>
    /// <returns>The sign-in result and access token when successful.</returns>
    Task<AuthResponse> LoginAsync(LoginRequest request);

    /// <summary>Gets the profile for a user identifier.</summary>
    /// <param name="userId">Unique identifier of the user.</param>
    /// <returns>The profile, or <see langword="null"/> when the user does not exist.</returns>
    Task<UserProfileResponse?> GetCurrentUserAsync(Guid userId);
}
