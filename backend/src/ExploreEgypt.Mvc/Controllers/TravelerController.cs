using ExploreEgypt.Mvc.Models.Traveler;
using ExploreEgypt.Mvc.Models.Bookings;
using ExploreEgypt.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Mvc.Controllers;

/// <summary>Provides signed-in traveler pages for saved places and trip requests.</summary>
[Authorize]
public sealed class TravelerController : Controller
{
    private readonly ITravelerApiClient _travelerApiClient;
    private readonly IPlacesApiClient _placesApiClient;
    private readonly IBookingsApiClient _bookingsApiClient;

    /// <summary>Creates the traveler controller.</summary>
    public TravelerController(
        ITravelerApiClient travelerApiClient,
        IPlacesApiClient placesApiClient,
        IBookingsApiClient bookingsApiClient)
    {
        _travelerApiClient = travelerApiClient;
        _placesApiClient = placesApiClient;
        _bookingsApiClient = bookingsApiClient;
    }

    /// <summary>Lists bookings and their current company decision for the signed-in traveler.</summary>
    [Authorize(Roles = "Traveler")]
    [HttpGet]
    public async Task<IActionResult> MyBookings(CancellationToken cancellationToken)
    {
        try
        {
            return View(new MyBookingsPageViewModel
            {
                Items = await _bookingsApiClient.GetMyBookingsAsync(cancellationToken)
            });
        }
        catch (HttpRequestException)
        {
            return View(new MyBookingsPageViewModel { IsApiUnavailable = true });
        }
    }

    /// <summary>Requests seats on a public tour departure.</summary>
    [Authorize(Roles = "Traveler")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBooking(
        CreateBookingViewModel model,
        string? returnUrl,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["BookingError"] = "Choose a valid departure and traveler count.";
        }
        else
        {
            try
            {
                await _bookingsApiClient.CreateBookingAsync(model, cancellationToken);
                TempData["BookingNotice"] = "Your request was sent to the tour company. It is pending until the company confirms it.";
                return RedirectToAction(nameof(MyBookings));
            }
            catch (HttpRequestException exception)
            {
                TempData["BookingError"] = exception.Message;
            }
        }

        return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction(nameof(MyBookings));
    }

    /// <summary>Cancels a pending or confirmed booking belonging to the signed-in traveler.</summary>
    [Authorize(Roles = "Traveler")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelBooking(Guid bookingId, CancellationToken cancellationToken)
    {
        try
        {
            await _bookingsApiClient.CancelBookingAsync(bookingId, cancellationToken);
            TempData["BookingNotice"] = "The booking was cancelled.";
        }
        catch (HttpRequestException exception)
        {
            TempData["BookingError"] = exception.Message;
        }

        return RedirectToAction(nameof(MyBookings));
    }

    /// <summary>Lists saved places for the current traveler.</summary>
    public async Task<IActionResult> Favorites(CancellationToken cancellationToken)
    {
        try
        {
            var favorites = await _travelerApiClient.GetFavoritesAsync(cancellationToken);
            var detailTasks = favorites.Select(async favorite =>
            {
                var place = await _placesApiClient.GetPublishedPlaceAsync(
                    favorite.PlaceId,
                    cancellationToken);
                return new FavoritePlaceViewModel
                {
                    PlaceId = favorite.PlaceId,
                    PlaceName = place?.Name ?? favorite.PlaceName,
                    CreatedAt = favorite.CreatedAt,
                    PrimaryImageUrl = place?.Images.FirstOrDefault(image => image.IsPrimary)?.ImageUrl
                        ?? place?.Images.FirstOrDefault()?.ImageUrl,
                    GovernorateName = place?.GovernorateName ?? string.Empty
                };
            });

            return View(new FavoritesPageViewModel
            {
                Items = await Task.WhenAll(detailTasks)
            });
        }
        catch (HttpRequestException)
        {
            return View(new FavoritesPageViewModel { IsApiUnavailable = true });
        }
    }

    /// <summary>Adds a place to the current traveler's saved places.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddFavorite(
        Guid placeId,
        string? returnUrl,
        CancellationToken cancellationToken)
    {
        try
        {
            TempData["TravelerNotice"] = await _travelerApiClient.AddFavoriteAsync(
                placeId,
                cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            TempData["TravelerError"] = exception.Message;
        }

        return RedirectToLocal(returnUrl);
    }

    /// <summary>Removes a place from the current traveler's saved places.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveFavorite(
        Guid placeId,
        CancellationToken cancellationToken)
    {
        try
        {
            TempData["TravelerNotice"] = await _travelerApiClient.RemoveFavoriteAsync(
                placeId,
                cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            TempData["TravelerError"] = exception.Message;
        }

        return RedirectToAction(nameof(Favorites));
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction(nameof(Favorites));
    }
}
