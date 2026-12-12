using ExploreEgypt.Mvc.Models.Tours;
using ExploreEgypt.Mvc.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Mvc.Controllers;

/// <summary>Displays the public tour catalog and tour details.</summary>
public sealed class ToursController : Controller
{
    private readonly IToursApiClient _toursApiClient;
    private readonly ICompanyReviewsApiClient _companyReviewsApiClient;
    private readonly IPlacesApiClient _placesApiClient;

    /// <summary>Creates the tours controller.</summary>
    /// <param name="toursApiClient">Client for public tour API endpoints.</param>
    public ToursController(IToursApiClient toursApiClient, ICompanyReviewsApiClient companyReviewsApiClient, IPlacesApiClient placesApiClient)
    {
        _toursApiClient = toursApiClient;
        _companyReviewsApiClient = companyReviewsApiClient;
        _placesApiClient = placesApiClient;
    }

    /// <summary>Displays published tours.</summary>
    /// <param name="cancellationToken">Token used to cancel outgoing requests.</param>
    /// <returns>The tour catalog.</returns>
    public async Task<IActionResult> Index(
        [FromQuery] TourSearchFilters filters,
        CancellationToken cancellationToken)
    {
        if (filters.MinPrice < 0 || filters.MaxPrice < 0
            || (filters.MinPrice.HasValue && filters.MaxPrice.HasValue && filters.MinPrice > filters.MaxPrice)
            || (filters.DepartureFrom.HasValue && filters.DepartureTo.HasValue && filters.DepartureFrom > filters.DepartureTo))
        {
            IReadOnlyList<ExploreEgypt.Mvc.Models.Places.CatalogFilterOptionViewModel> governorates = [];
            try
            {
                governorates = (await _placesApiClient.GetCatalogFiltersAsync(cancellationToken)).Governorates;
            }
            catch (HttpRequestException)
            {
                // Keep the input values visible even if destination options are unavailable.
            }

            return View(new ToursCatalogViewModel
            {
                Filters = filters,
                Governorates = governorates,
                ValidationMessage = "Check the price range and dates, then search again."
            });
        }

        try
        {
            var filterOptionsTask = _placesApiClient.GetCatalogFiltersAsync(cancellationToken);
            var offersTask = _toursApiClient.SearchPublicTourOffersAsync(filters, cancellationToken);
            await Task.WhenAll(filterOptionsTask, offersTask);
            var filterOptions = await filterOptionsTask;
            return View(new ToursCatalogViewModel
            {
                Items = await offersTask,
                Filters = filters,
                Governorates = filterOptions.Governorates
            });
        }
        catch (HttpRequestException)
        {
            return View(new ToursCatalogViewModel { IsApiUnavailable = true, Filters = filters });
        }
    }

    /// <summary>Displays itinerary and departure information for a published tour.</summary>
    /// <param name="id">Unique tour identifier.</param>
    /// <param name="cancellationToken">Token used to cancel outgoing requests.</param>
    /// <returns>Tour details or a not-found response.</returns>
    public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var tour = await _toursApiClient.GetPublishedTourAsync(id, cancellationToken);
            if (tour is null)
            {
                return NotFound();
            }

            try
            {
                tour.CompanyReviews = await _companyReviewsApiClient.GetByCompanyAsync(tour.CompanyId, cancellationToken);
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                tour.HasReviewedCompany = Guid.TryParse(userId, out var currentUserId)
                    && tour.CompanyReviews.Any(review => review.UserId == currentUserId);
            }
            catch (HttpRequestException)
            {
                tour.AreCompanyReviewsUnavailable = true;
            }

            return View(tour);
        }
        catch (HttpRequestException)
        {
            return View("Unavailable");
        }
    }
}
