using ExploreEgypt.Mvc.Models.Tours;
using ExploreEgypt.Mvc.Models.Traveler;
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
    private readonly IToursApiClient _toursApiClient;

    /// <summary>Creates the traveler controller.</summary>
    public TravelerController(
        ITravelerApiClient travelerApiClient,
        IPlacesApiClient placesApiClient,
        IToursApiClient toursApiClient)
    {
        _travelerApiClient = travelerApiClient;
        _placesApiClient = placesApiClient;
        _toursApiClient = toursApiClient;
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

    /// <summary>Lists the signed-in traveler's booking requests.</summary>
    public async Task<IActionResult> MyBookings(CancellationToken cancellationToken)
    {
        try
        {
            return View(new MyBookingsPageViewModel
            {
                Items = await _travelerApiClient.GetMyBookingsAsync(cancellationToken)
            });
        }
        catch (HttpRequestException)
        {
            return View(new MyBookingsPageViewModel { IsApiUnavailable = true });
        }
    }

    /// <summary>Displays a seat request form for an upcoming departure.</summary>
    [HttpGet]
    public async Task<IActionResult> CreateBooking(Guid departureId, CancellationToken cancellationToken)
    {
        try
        {
            var departure = await _travelerApiClient.GetDepartureAsync(departureId, cancellationToken);
            if (departure is null || departure.AvailableSeats < 1)
            {
                return NotFound();
            }

            var tour = await _toursApiClient.GetPublishedTourAsync(departure.TourId, cancellationToken);
            if (tour is null)
            {
                return NotFound();
            }

            return View(new CreateBookingPageViewModel
            {
                DepartureId = departure.DepartureId,
                TourId = departure.TourId,
                TourTitle = tour.Title,
                StartAt = departure.StartAt,
                EndAt = departure.EndAt,
                PricePerPerson = tour.PricePerPerson,
                Currency = tour.Currency
            });
        }
        catch (HttpRequestException)
        {
            TempData["TravelerError"] = "Booking information is temporarily unavailable.";
            return RedirectToAction("Index", "Tours");
        }
    }

    /// <summary>Submits a booking request for the selected departure.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBooking(
        CreateBookingPageViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var departure = await _travelerApiClient.GetDepartureAsync(
                model.DepartureId,
                cancellationToken);
            if (departure is null || model.ParticipantCount > departure.AvailableSeats)
            {
                ModelState.AddModelError(nameof(model.ParticipantCount),
                    "There are not enough seats available for this request.");
                return View(model);
            }

            TempData["TravelerNotice"] = await _travelerApiClient.CreateBookingAsync(
                model.DepartureId,
                model.ParticipantCount,
                cancellationToken);
            return RedirectToAction(nameof(MyBookings));
        }
        catch (HttpRequestException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(model);
        }
    }

    /// <summary>Cancels a booking owned by the current traveler.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelBooking(Guid bookingId, CancellationToken cancellationToken)
    {
        try
        {
            TempData["TravelerNotice"] = await _travelerApiClient.CancelBookingAsync(
                bookingId,
                cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            TempData["TravelerError"] = exception.Message;
        }

        return RedirectToAction(nameof(MyBookings));
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction(nameof(Favorites));
    }
}
