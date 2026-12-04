using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.Users.DTOs;

/// <summary>Contains editable profile information for the current user.</summary>
public class UpdateMyProfileRequest
{
    /// <summary>The user's new display name.</summary>
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string FullName { get; set; } = string.Empty;
}
