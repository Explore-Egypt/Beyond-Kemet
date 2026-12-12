using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.Authentication.DTOs;

/// <summary>Credentials submitted to sign in to an existing account.</summary>
public class LoginRequest
{
    /// <summary>Email address associated with the account.</summary>
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    /// <summary>Account password.</summary>
    [Required]
    public string Password { get; set; } = string.Empty;
}
