using ExploreEgypt.Mvc.Models.Places;
using ExploreEgypt.Mvc.Models.Tours;
using ExploreEgypt.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Mvc.Controllers;

/// <summary>Accepts traveler reviews for places.</summary>
[Authorize(Roles = "Traveler")]
public sealed class ReviewsController : Controller
{
    private readonly IPlaceReviewsApiClient _placeReviewsApiClient;
    private readonly ICompanyReviewsApiClient _companyReviewsApiClient;

    /// <summary>Creates the controller.</summary>
    public ReviewsController(IPlaceReviewsApiClient placeReviewsApiClient, ICompanyReviewsApiClient companyReviewsApiClient)
    {
        _placeReviewsApiClient = placeReviewsApiClient;
        _companyReviewsApiClient = companyReviewsApiClient;
    }

    /// <summary>Creates a review for a place.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePlaceReview(PlaceReviewFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["PlaceReviewError"] = "Choose a rating from one to five before submitting.";
            return RedirectToPlace(model.PlaceId);
        }

        try
        {
            TempData["PlaceReviewNotice"] = await _placeReviewsApiClient.CreateAsync(model, cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            TempData["PlaceReviewError"] = exception.Message;
        }

        return RedirectToPlace(model.PlaceId);
    }

    /// <summary>Creates a review for a company.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCompanyReview(CompanyReviewFormViewModel model, Guid tourId, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["CompanyReviewError"] = ModelState.Values
                .SelectMany(entry => entry.Errors)
                .Select(error => error.ErrorMessage)
                .FirstOrDefault(message => !string.IsNullOrWhiteSpace(message))
                ?? "Choose a rating from one to five before submitting.";
            return RedirectToAction("Details", "Tours", new { id = tourId });
        }

        try
        {
            TempData["CompanyReviewNotice"] = await _companyReviewsApiClient.CreateAsync(model, cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            TempData["CompanyReviewError"] = exception.Message;
        }

        return RedirectToAction("Details", "Tours", new { id = tourId });
    }

    private IActionResult RedirectToPlace(Guid placeId) =>
        RedirectToAction("Details", "Home", new { id = placeId }) ?? RedirectToAction("Index", "Home");
}
