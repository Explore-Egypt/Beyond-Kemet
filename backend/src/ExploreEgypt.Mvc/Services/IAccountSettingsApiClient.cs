namespace ExploreEgypt.Mvc.Services;

/// <summary>Provides authenticated account settings operations through the API.</summary>
public interface IAccountSettingsApiClient
{
    /// <summary>Changes the current user's password.</summary>
    Task<string> ChangePasswordAsync(
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken);
}
