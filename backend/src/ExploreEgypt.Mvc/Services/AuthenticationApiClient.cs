using System.Net.Http.Json;
using ExploreEgypt.Mvc.Models.Account;

namespace ExploreEgypt.Mvc.Services;

/// <summary>HTTP client for the API's anonymous sign-in and traveler registration routes.</summary>
public sealed class AuthenticationApiClient : IAuthenticationApiClient
{
    private readonly HttpClient _httpClient;

    /// <summary>Creates the authentication client.</summary>
    /// <param name="httpClient">HTTP client configured for the Explore Egypt API.</param>
    public AuthenticationApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <inheritdoc />
    public async Task<AuthenticationResultViewModel> LoginAsync(
        string email,
        string password,
        CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            "api/auth/login",
            new LoginApiRequest(email, password),
            cancellationToken);

        return await ReadResultAsync(response, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AuthenticationResultViewModel> RegisterAsync(
        RegisterPageViewModel model,
        CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            "api/auth/register",
            new RegisterApiRequest(model.FullName, model.Email, model.Password, model.ConfirmPassword),
            cancellationToken);

        return await ReadResultAsync(response, cancellationToken);
    }

    private static async Task<AuthenticationResultViewModel> ReadResultAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        return await response.Content.ReadFromJsonAsync<AuthenticationResultViewModel>(
                   cancellationToken: cancellationToken)
               ?? new AuthenticationResultViewModel
               {
                   Message = $"Authentication request failed with status {(int)response.StatusCode}."
               };
    }

    private sealed record LoginApiRequest(string Email, string Password);

    private sealed record RegisterApiRequest(
        string FullName,
        string Email,
        string Password,
        string ConfirmPassword);
}
