using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.Users.DTOs;

/// <summary>Contains the current and replacement passwords for an account.</summary>
public class ChangeMyPasswordRequest
{
    /// <summary>The account's current password.</summary>
    [Required]
    public string CurrentPassword { get; set; } = string.Empty;

    /// <summary>The new password to set.</summary>
    [Required]
    [StringLength(100, MinimumLength = 8)]
    public string NewPassword { get; set; } = string.Empty;
}
