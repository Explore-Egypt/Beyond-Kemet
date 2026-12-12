using ExploreEgypt.Mvc.Models.Account;

namespace ExploreEgypt.Mvc.Services;

/// <summary>Creates traveler accounts and authenticates users through the API.</summary>
public interface IAuthenticationApiClient
{
    /// <summary>Authenticates an existing user.</summary>
    /// <param name="email">Account email.</param>
    /// <param name="password">Account password.</param>
    /// <param name="cancellationToken">Token used to cancel the request.</param>
    /// <returns>Authentication outcome.</returns>
    Task<AuthenticationResultViewModel> LoginAsync(
        string email,
        string password,
        CancellationToken cancellationToken);

    /// <summary>Registers a traveler account.</summary>
    /// <param name="model">New account form.</param>
    /// <param name="cancellationToken">Token used to cancel the request.</param>
    /// <returns>Registration and token outcome.</returns>
    Task<AuthenticationResultViewModel> RegisterAsync(
        RegisterPageViewModel model,
        CancellationToken cancellationToken);
}
