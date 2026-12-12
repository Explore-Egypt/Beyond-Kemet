using System.Security.Claims;
using ExploreEgypt.Mvc.Models.Account;
using ExploreEgypt.Mvc.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Mvc.Controllers;

/// <summary>Handles traveler sign-in, registration, and sign-out.</summary>
public sealed class AccountController : Controller
{
    private readonly IAuthenticationApiClient _authenticationApiClient;
    private readonly IAccountSettingsApiClient _accountSettingsApiClient;
    private readonly ITravelerApiClient _travelerApiClient;
    private readonly IBookingsApiClient _bookingsApiClient;
    private readonly IAdminApiClient _adminApiClient;
    private readonly ICompanyApiClient _companyApiClient;
    private readonly ICompanyReviewsApiClient _companyReviewsApiClient;

    /// <summary>Creates the account controller.</summary>
    /// <param name="authenticationApiClient">Client for the Explore Egypt authentication API.</param>
    public AccountController(
        IAuthenticationApiClient authenticationApiClient,
        IAccountSettingsApiClient accountSettingsApiClient,
        ITravelerApiClient travelerApiClient,
        IBookingsApiClient bookingsApiClient,
        IAdminApiClient adminApiClient,
        ICompanyApiClient companyApiClient,
        ICompanyReviewsApiClient companyReviewsApiClient)
    {
        _authenticationApiClient = authenticationApiClient;
        _accountSettingsApiClient = accountSettingsApiClient;
        _travelerApiClient = travelerApiClient;
        _bookingsApiClient = bookingsApiClient;
        _adminApiClient = adminApiClient;
        _companyApiClient = companyApiClient;
        _companyReviewsApiClient = companyReviewsApiClient;
    }

    /// <summary>Shows the signed-in user's account overview.</summary>
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
    {
        var roles = User.FindAll(ClaimTypes.Role).Select(claim => claim.Value).ToArray();
        var model = new AccountDashboardViewModel
        {
            FullName = User.Identity?.Name ?? "Traveler",
            Email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
            Roles = roles
        };

        if (model.IsTraveler && !model.IsCompany && !model.IsAdmin)
        {
            try
            {
                var favorites = await _travelerApiClient.GetFavoritesAsync(cancellationToken);
                model = new AccountDashboardViewModel
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    Roles = model.Roles,
                    SavedPlaceCount = favorites.Count
                };
            }
            catch (HttpRequestException)
            {
                ViewData["TravelerSummaryUnavailable"] = true;
            }

            try
            {
                var bookings = await _bookingsApiClient.GetMyBookingsAsync(cancellationToken);
                model = new AccountDashboardViewModel
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    Roles = model.Roles,
                    SavedPlaceCount = model.SavedPlaceCount,
                    Bookings = bookings
                };
            }
            catch (HttpRequestException)
            {
                ViewData["TravelerBookingsUnavailable"] = true;
            }
        }

        if (model.IsAdmin)
        {
            try
            {
                model = new AccountDashboardViewModel
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    Roles = model.Roles,
                    AdminOverview = await _adminApiClient.GetOverviewAsync(cancellationToken)
                };
            }
            catch (HttpRequestException)
            {
                ViewData["AdminSummaryUnavailable"] = true;
            }
        }

        if (model.IsCompany)
        {
            try
            {
                var company = await _companyApiClient.GetMyCompanyAsync(cancellationToken);
                if (company is not null && company.VerificationStatusLabel == "Approved")
                {
                    var toursTask = _companyApiClient.GetMyToursAsync(cancellationToken);
                    var reviewsTask = _companyReviewsApiClient.GetByCompanyAsync(company.CompanyId, cancellationToken);
                    await Task.WhenAll(toursTask, reviewsTask);
                    var tours = await toursTask;
                    var reviews = await reviewsTask;
                    var departureTasks = tours.Select(tour => _companyApiClient.GetDeparturesAsync(tour.TourId, cancellationToken));
                    var departures = (await Task.WhenAll(departureTasks)).SelectMany(items => items).ToArray();
                    var now = DateTime.UtcNow;
                    model = new AccountDashboardViewModel
                    {
                        FullName = model.FullName,
                        Email = model.Email,
                        Roles = model.Roles,
                        CompanyOverview = new CompanyAccountSummaryViewModel
                        {
                            PublishedTourCount = tours.Count(tour => tour.IsPublished),
                            DraftTourCount = tours.Count(tour => !tour.IsPublished),
                            UpcomingDepartureCount = departures.Count(item => item.StatusLabel == "Open" && item.StartAt > now),
                            CompletedDepartureCount = departures.Count(item => item.StatusLabel != "Cancelled" && item.EndAt <= now),
                            CancelledDepartureCount = departures.Count(item => item.StatusLabel == "Cancelled"),
                            AverageRating = reviews.Count == 0 ? null : reviews.Average(item => item.Rating),
                            ReviewCount = reviews.Count
                        }
                    };
                }
            }
            catch (HttpRequestException)
            {
                ViewData["CompanySummaryUnavailable"] = true;
            }
        }

        return View(model);
    }

    /// <summary>Shows account preferences and the password form.</summary>
    [Authorize]
    [HttpGet]
    public IActionResult Settings()
    {
        return View(new AccountSettingsViewModel
        {
            FullName = User.Identity?.Name ?? string.Empty,
            Email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
            Roles = User.FindAll(ClaimTypes.Role).Select(claim => claim.Value).ToArray()
        });
    }

    /// <summary>Changes the signed-in user's password through the API.</summary>
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(
        AccountSettingsViewModel model,
        CancellationToken cancellationToken)
    {
        model.FullName = User.Identity?.Name ?? string.Empty;
        model.Email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
        if (!ModelState.IsValid)
        {
            return View("Settings", model);
        }

        try
        {
            TempData["AccountNotice"] = await _accountSettingsApiClient.ChangePasswordAsync(
                model.CurrentPassword,
                model.NewPassword,
                cancellationToken);
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }
        catch (HttpRequestException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View("Settings", model);
        }
    }

    /// <summary>Displays the sign-in form.</summary>
    /// <param name="returnUrl">Optional local destination after a successful sign-in.</param>
    /// <returns>The sign-in page.</returns>
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToLocal(returnUrl);
        }

        return View(new LoginPageViewModel { ReturnUrl = returnUrl });
    }

    /// <summary>Authenticates the submitted credentials and starts a protected MVC session.</summary>
    /// <param name="model">Sign-in form values.</param>
    /// <param name="cancellationToken">Token used to cancel the API request.</param>
    /// <returns>The next local page or the sign-in form with validation feedback.</returns>
    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        LoginPageViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var result = await _authenticationApiClient.LoginAsync(
                model.Email,
                model.Password,
                cancellationToken);
            if (!await SignInAsync(result, model.RememberMe))
            {
                AddAuthenticationErrors(result);
                return View(model);
            }

            return RedirectToLocal(model.ReturnUrl);
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(string.Empty, "Sign-in is temporarily unavailable. Please try again.");
            return View(model);
        }
    }

    /// <summary>Displays the traveler registration form.</summary>
    /// <returns>The registration page.</returns>
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register() => View(new RegisterPageViewModel());

    /// <summary>Creates a traveler account and signs the traveler in.</summary>
    /// <param name="model">Registration form values.</param>
    /// <param name="cancellationToken">Token used to cancel the API request.</param>
    /// <returns>The destination page or the registration form with validation feedback.</returns>
    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(
        RegisterPageViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var result = await _authenticationApiClient.RegisterAsync(model, cancellationToken);
            if (!await SignInAsync(result, isPersistent: false))
            {
                AddAuthenticationErrors(result);
                return View(model);
            }

            return RedirectToAction(nameof(HomeController.Index), "Home");
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(string.Empty, "Registration is temporarily unavailable. Please try again.");
            return View(model);
        }
    }

    /// <summary>Ends the authenticated MVC session.</summary>
    /// <returns>The public place catalog.</returns>
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(HomeController.Index), "Home");
    }

    /// <summary>Shows a friendly authorization error.</summary>
    /// <returns>The access denied page.</returns>
    public IActionResult AccessDenied() => View();

    private async Task<bool> SignInAsync(
        AuthenticationResultViewModel result,
        bool isPersistent)
    {
        if (!result.Succeeded || string.IsNullOrWhiteSpace(result.Token) || result.User is null)
        {
            return false;
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, result.User.Id.ToString()),
            new(ClaimTypes.Name, result.User.FullName),
            new(ClaimTypes.Email, result.User.Email)
        };
        claims.AddRange(result.User.Roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var expiresAt = result.ExpiresAt is { } expires
            ? new DateTimeOffset(DateTime.SpecifyKind(expires, DateTimeKind.Utc))
            : DateTimeOffset.UtcNow.AddHours(1);
        var properties = new AuthenticationProperties
        {
            IsPersistent = isPersistent,
            ExpiresUtc = expiresAt,
            AllowRefresh = true
        };
        properties.StoreTokens(
        [
            new AuthenticationToken { Name = "access_token", Value = result.Token },
            new AuthenticationToken { Name = "expires_at", Value = expiresAt.ToString("O") }
        ]);

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            properties);
        return true;
    }

    private void AddAuthenticationErrors(AuthenticationResultViewModel result)
    {
        if (result.Errors.Count > 0)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            return;
        }

        ModelState.AddModelError(string.Empty,
            string.IsNullOrWhiteSpace(result.Message) ? "The account could not be authenticated." : result.Message);
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction(nameof(HomeController.Index), "Home");
    }
}
