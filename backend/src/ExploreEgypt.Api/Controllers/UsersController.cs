using System.Security.Claims;
using ExploreEgypt.Application.Features.Users.DTOs;
using ExploreEgypt.Application.Features.Users.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

/// <summary>Handles profile operations and administrator user management.</summary>
[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserManagementService _userManagementService;

    /// <summary>Creates the controller with the user-management service.</summary>
    /// <param name="userManagementService">Service used to manage user accounts.</param>
    public UsersController(IUserManagementService userManagementService)
    {
        _userManagementService = userManagementService;
    }

    /// <summary>Gets the authenticated user's profile.</summary>
    /// <returns>The current user's profile.</returns>
    [HttpGet("me")]
    public async Task<IActionResult> GetMyProfile()
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var profile = await _userManagementService.GetMyProfileAsync(userId);

        if (profile is null)
        {
            return NotFound();
        }

        return Ok(profile);
    }

    /// <summary>Updates the authenticated user's profile.</summary>
    /// <param name="request">Profile fields to update.</param>
    /// <returns>The result of the profile update.</returns>
    [HttpPut("me")]
    public async Task<IActionResult> UpdateMyProfile(
        [FromBody] UpdateMyProfileRequest request)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _userManagementService.UpdateMyProfileAsync(
            userId,
            request);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    /// <summary>Changes the authenticated user's password.</summary>
    /// <param name="request">Current and replacement passwords.</param>
    /// <returns>The result of the password change.</returns>
    [HttpPost("me/change-password")]
    public async Task<IActionResult> ChangeMyPassword(
        [FromBody] ChangeMyPasswordRequest request)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _userManagementService.ChangeMyPasswordAsync(
            userId,
            request);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    /// <summary>Searches users and returns a page of results. Admin only.</summary>
    /// <param name="search">Optional text filter.</param>
    /// <param name="page">One-based page number.</param>
    /// <param name="pageSize">Number of users per page.</param>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>A page of user records.</returns>
    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetUsers(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await _userManagementService.GetUsersAsync(
            search,
            page,
            pageSize,
            cancellationToken);

        return Ok(result);
    }

    /// <summary>Counts accounts assigned the Traveler role. Admin only.</summary>
    [HttpGet("management/traveler-count")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetTravelerCount(CancellationToken cancellationToken)
    {
        var count = await _userManagementService.CountUsersInRoleAsync("Traveler", cancellationToken);
        return Ok(new { Count = count });
    }

    /// <summary>Gets a user by identifier. Admin only.</summary>
    /// <param name="userId">Identifier of the user to retrieve.</param>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>The requested user, or 404 if not found.</returns>
    [HttpGet("{userId:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetUserById(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var user = await _userManagementService.GetUserByIdAsync(
            userId,
            cancellationToken);

        if (user is null)
        {
            return NotFound();
        }

        return Ok(user);
    }

    /// <summary>Enables or disables a user account. Admin only.</summary>
    /// <param name="userId">Identifier of the user to update.</param>
    /// <param name="request">Requested account status.</param>
    /// <returns>The result of the status update.</returns>
    [HttpPatch("{userId:guid}/status")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> UpdateUserStatus(
        Guid userId,
        [FromBody] UpdateUserStatusRequest request)
    {
        if (!TryGetCurrentUserId(out var adminUserId))
        {
            return Unauthorized();
        }

        if (request.IsActive is not bool isActive)
        {
            return BadRequest(new { Message = "IsActive is required." });
        }

        var result = await _userManagementService.UpdateUserStatusAsync(
            userId,
            adminUserId,
            isActive);

        return result.Succeeded ? Ok(result) : Conflict(result);
    }

    /// <summary>Replaces the roles assigned to a user. Admin only.</summary>
    /// <param name="userId">Identifier of the user to update.</param>
    /// <param name="request">Requested role names.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>The result of the role update.</returns>
    [HttpPut("{userId:guid}/roles")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> UpdateUserRoles(
        Guid userId,
        [FromBody] UpdateUserRolesRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _userManagementService.UpdateUserRolesAsync(
            userId,
            request.Roles,
            cancellationToken);

        return result.Succeeded ? Ok(result) : Conflict(result);
    }

    private bool TryGetCurrentUserId(out Guid userId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out userId);
    }
}
