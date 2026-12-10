namespace ExploreEgypt.Application.Features.Users.DTOs;

/// <summary>A paginated result of user-management records.</summary>
public class UserManagementPageResponse
{
    /// <summary>Users on the current page.</summary>
    public IReadOnlyList<UserManagementResponse> Items { get; set; }
        = Array.Empty<UserManagementResponse>();

    /// <summary>One-based current page number.</summary>
    public int Page { get; set; }

    /// <summary>Maximum number of users requested per page.</summary>
    public int PageSize { get; set; }

    /// <summary>Total number of matching users.</summary>
    public int TotalCount { get; set; }

    /// <summary>Total number of available pages.</summary>
    public int TotalPages { get; set; }
}
