using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.Users.DTOs;

/// <summary>Contains the complete set of roles to assign to a user.</summary>
public class UpdateUserRolesRequest
{
    /// <summary>Requested role names; at least one role is required.</summary>
    [Required]
    [MinLength(1)]
    public List<string> Roles { get; set; } = new();
}
