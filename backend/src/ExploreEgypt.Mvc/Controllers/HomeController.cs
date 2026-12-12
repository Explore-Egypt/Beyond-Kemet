using System.Diagnostics;
using System.Security.Claims;
using ExploreEgypt.Mvc.Models.Places;
using ExploreEgypt.Mvc.Services;
using Microsoft.AspNetCore.Mvc;
using ExploreEgypt.Mvc.Models;

namespace ExploreEgypt.Mvc.Controllers;

public class HomeController : Controller
{
    private readonly IPlacesApiClient _placesApiClient;
    private readonly IPlaceReviewsApiClient _placeReviewsApiClient;

    public HomeController(IPlacesApiClient placesApiClient, IPlaceReviewsApiClient placeReviewsApiClient)
    {
        _placesApiClient = placesApiClient;
        _placeReviewsApiClient = placeReviewsApiClient;
    }

    public async Task<IActionResult> Index(
        string? search,
        int? governorateId,
        int? categoryId,
        bool? isHiddenGem,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var placesTask = _placesApiClient.GetPublishedPlacesAsync(
                search,
                governorateId,
                categoryId,
                isHiddenGem,
                Math.Max(1, page),
                cancellationToken);
            var filtersTask = _placesApiClient.GetCatalogFiltersAsync(cancellationToken);
            await Task.WhenAll(placesTask, filtersTask);
            var places = await placesTask;
            var filters = await filtersTask;
            return View(new PlaceSearchPageViewModel
            {
                Items = places.Items,
                Page = places.Page,
                PageSize = places.PageSize,
                TotalCount = places.TotalCount,
                TotalPages = places.TotalPages,
                Search = places.Search,
                GovernorateId = places.GovernorateId,
                CategoryId = places.CategoryId,
                IsHiddenGem = places.IsHiddenGem,
                Governorates = filters.Governorates,
                Categories = filters.Categories
            });
        }
        catch (HttpRequestException)
        {
            return View(new PlaceSearchPageViewModel
            {
                Search = search?.Trim() ?? string.Empty,
                GovernorateId = governorateId,
                CategoryId = categoryId,
                IsHiddenGem = isHiddenGem,
                IsApiUnavailable = true
            });
        }
    }

    public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var place = await _placesApiClient.GetPublishedPlaceAsync(id, cancellationToken);
            if (place is null)
            {
                return NotFound();
            }

            try
            {
                place.AvailableTours = await _placesApiClient.GetAvailableToursAsync(id, cancellationToken);
            }
            catch (HttpRequestException)
            {
                place.AreToursUnavailable = true;
            }

            try
            {
                place.Reviews = await _placeReviewsApiClient.GetByPlaceAsync(id, cancellationToken);
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                place.HasReviewed = Guid.TryParse(userId, out var currentUserId)
                    && place.Reviews.Any(review => review.UserId == currentUserId);
            }
            catch (HttpRequestException)
            {
                place.AreReviewsUnavailable = true;
            }

            return View(place);
        }
        catch (HttpRequestException)
        {
            return View(PlaceDetailsViewModel.ApiUnavailable());
        }
    }

    public IActionResult PhotoCredits()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
