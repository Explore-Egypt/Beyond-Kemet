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

    /// <summary>Creates the tours controller.</summary>
    /// <param name="toursApiClient">Client for public tour API endpoints.</param>
    public ToursController(IToursApiClient toursApiClient, ICompanyReviewsApiClient companyReviewsApiClient)
    {
        _toursApiClient = toursApiClient;
        _companyReviewsApiClient = companyReviewsApiClient;
    }

    /// <summary>Displays published tours.</summary>
    /// <param name="cancellationToken">Token used to cancel outgoing requests.</param>
    /// <returns>The tour catalog.</returns>
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        try
        {
            return View(new ToursCatalogViewModel
            {
                Items = await _toursApiClient.GetPublishedToursAsync(cancellationToken)
            });
        }
        catch (HttpRequestException)
        {
            return View(new ToursCatalogViewModel { IsApiUnavailable = true });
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
