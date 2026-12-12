using ExploreEgypt.Application.Features.Authentication.DTOs;
using ExploreEgypt.Application.Features.Users.DTOs;

namespace ExploreEgypt.Application.Features.Users.Interfaces;

/// <summary>Defines profile and administrative user-management operations.</summary>
public interface IUserManagementService
{
    /// <summary>Gets the current user's profile.</summary>
    /// <param name="userId">Identifier of the current user.</param>
    /// <returns>The profile, or <see langword="null"/> if the user does not exist.</returns>
    Task<UserProfileResponse?> GetMyProfileAsync(Guid userId);

    /// <summary>Updates the current user's profile.</summary>
    /// <param name="userId">Identifier of the current user.</param>
    /// <param name="request">Profile fields to update.</param>
    /// <returns>The result of the update.</returns>
    Task<UserManagementResult> UpdateMyProfileAsync(
        Guid userId,
        UpdateMyProfileRequest request);

    /// <summary>Changes the current user's password.</summary>
    /// <param name="userId">Identifier of the current user.</param>
    /// <param name="request">Current and replacement passwords.</param>
    /// <returns>The result of the password change.</returns>
    Task<UserManagementResult> ChangeMyPasswordAsync(
        Guid userId,
        ChangeMyPasswordRequest request);

    /// <summary>Searches users and returns one page of results.</summary>
    /// <param name="search">Optional text filter.</param>
    /// <param name="page">One-based page number.</param>
    /// <param name="pageSize">Number of users per page.</param>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>A page of user records and pagination metadata.</returns>
    Task<UserManagementPageResponse> GetUsersAsync(
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>Counts users assigned to the requested role.</summary>
    Task<int> CountUsersInRoleAsync(string roleName, CancellationToken cancellationToken = default);

    /// <summary>Gets a user by identifier.</summary>
    /// <param name="userId">Identifier of the target user.</param>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>The user, or <see langword="null"/> if not found.</returns>
    Task<UserManagementResponse?> GetUserByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>Enables or disables a user's account.</summary>
    /// <param name="targetUserId">Identifier of the account to update.</param>
    /// <param name="adminUserId">Identifier of the administrator making the change.</param>
    /// <param name="isActive">Whether the account should be enabled.</param>
    /// <returns>The result of the status update.</returns>
    Task<UserManagementResult> UpdateUserStatusAsync(
        Guid targetUserId,
        Guid adminUserId,
        bool isActive);

    /// <summary>Replaces a user's assigned roles.</summary>
    /// <param name="targetUserId">Identifier of the user to update.</param>
    /// <param name="requestedRoles">Complete set of requested role names.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>The result of the role update.</returns>
    Task<UserManagementResult> UpdateUserRolesAsync(
        Guid targetUserId,
        IReadOnlyCollection<string> requestedRoles,
        CancellationToken cancellationToken = default);
}
