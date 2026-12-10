using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.Users.DTOs;

/// <summary>Contains the active status to apply to a user account.</summary>
public class UpdateUserStatusRequest
{
    /// <summary>Whether the account should be active.</summary>
    [Required]
    public bool? IsActive { get; set; }
}
