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

    /// <summary>Creates the traveler controller.</summary>
    public TravelerController(
        ITravelerApiClient travelerApiClient,
        IPlacesApiClient placesApiClient)
    {
        _travelerApiClient = travelerApiClient;
        _placesApiClient = placesApiClient;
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
