using System.Net.Http.Json;

namespace ExploreEgypt.Mvc.Services;

/// <summary>HTTP client for the authenticated account settings endpoints.</summary>
public sealed class AccountSettingsApiClient : IAccountSettingsApiClient
{
    private readonly HttpClient _httpClient;

    /// <summary>Creates the account settings client.</summary>
    public AccountSettingsApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <inheritdoc />
    public async Task<string> ChangePasswordAsync(
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            "api/users/me/change-password",
            new { CurrentPassword = currentPassword, NewPassword = newPassword },
            cancellationToken);
        var result = await response.Content.ReadFromJsonAsync<OperationResult>(
            cancellationToken: cancellationToken);

        if (!response.IsSuccessStatusCode || result?.Succeeded != true)
        {
            var message = result?.Errors.FirstOrDefault() ?? result?.Message;
            throw new HttpRequestException(
                string.IsNullOrWhiteSpace(message)
                    ? "The password could not be changed. Please check your current password and try again."
                    : message,
                inner: null,
                statusCode: response.StatusCode);
        }

        return result.Message;
    }

    private sealed class OperationResult
    {
        public bool Succeeded { get; init; }
        public string Message { get; init; } = string.Empty;
        public IReadOnlyList<string> Errors { get; init; } = [];
    }
}
