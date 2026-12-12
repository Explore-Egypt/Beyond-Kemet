using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.Authentication.DTOs;

/// <summary>Information required to create a traveler account.</summary>
public class RegisterRequest
{
    /// <summary>Display name of the new user.</summary>
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string FullName { get; set; } = string.Empty;

    /// <summary>Email address that identifies the account.</summary>
    [Required]
    [EmailAddress]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    /// <summary>Password for the new account.</summary>
    [Required]
    [StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;

    /// <summary>Password confirmation; must match <see cref="Password"/>.</summary>
    [Required]
    [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
