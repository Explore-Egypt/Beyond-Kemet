using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Mvc.Models.Account;

/// <summary>Form data submitted by a traveler signing in to Beyond Kemet.</summary>
public sealed class LoginPageViewModel
{
    /// <summary>Email address used for the account.</summary>
    [Required]
    [EmailAddress]
    [Display(Name = "Email address")]
    public string Email { get; set; } = string.Empty;

    /// <summary>Account password.</summary>
    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    /// <summary>Whether the browser should keep the signed-in session.</summary>
    [Display(Name = "Keep me signed in")]
    public bool RememberMe { get; set; }

    /// <summary>Safe local page to open after sign-in.</summary>
    public string? ReturnUrl { get; set; }
}

/// <summary>Form data used to create a traveler account.</summary>
public sealed class RegisterPageViewModel
{
    /// <summary>Traveler's display name.</summary>
    [Required]
    [StringLength(100, MinimumLength = 3)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    /// <summary>Email address for the new account.</summary>
    [Required]
    [EmailAddress]
    [StringLength(256)]
    [Display(Name = "Email address")]
    public string Email { get; set; } = string.Empty;

    /// <summary>Password for the new account.</summary>
    [Required]
    [StringLength(100, MinimumLength = 8)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    /// <summary>Confirmation of the new password.</summary>
    [Required]
    [Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
