using ExploreEgypt.Mvc.Models.Companies;
using ExploreEgypt.Mvc.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Mvc.Controllers;

/// <summary>Provides MVC pages for company applications and the approved-company workspace.</summary>
[Authorize]
public sealed class CompanyController : Controller
{
    private readonly ICompanyApiClient _companyApiClient;
    private readonly IPlacesApiClient _placesApiClient;
    private readonly ICompanyReviewsApiClient _companyReviewsApiClient;
    private readonly IBookingsApiClient _bookingsApiClient;

    /// <summary>Creates the company controller.</summary>
    public CompanyController(ICompanyApiClient companyApiClient, IPlacesApiClient placesApiClient, ICompanyReviewsApiClient companyReviewsApiClient, IBookingsApiClient bookingsApiClient)
    {
        _companyApiClient = companyApiClient;
        _placesApiClient = placesApiClient;
        _companyReviewsApiClient = companyReviewsApiClient;
        _bookingsApiClient = bookingsApiClient;
    }

    /// <summary>Shows the application form or the existing application's review status.</summary>
    [HttpGet]
    public async Task<IActionResult> Apply(CancellationToken cancellationToken)
    {
        if (User.IsInRole("Admin"))
        {
            return Forbid();
        }

        try
        {
            var company = await _companyApiClient.GetMyCompanyAsync(cancellationToken);
            return company is null ? View(new CompanyApplicationViewModel()) : View("Status", company);
        }
        catch (HttpRequestException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(new CompanyApplicationViewModel());
        }
    }

    /// <summary>Submits company information and registration documents to the API.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(11 * 1024 * 1024)]
    public async Task<IActionResult> Apply(CompanyApplicationViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var existingCompany = await _companyApiClient.GetMyCompanyAsync(cancellationToken);
            if (existingCompany is not null)
            {
                return View("Status", existingCompany);
            }

            await _companyApiClient.RegisterCompanyAsync(model, cancellationToken);
            TempData["CompanyNotice"] = "Your company application was submitted for review.";
            return RedirectToAction(nameof(Apply));
        }
        catch (HttpRequestException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(model);
        }
    }

    /// <summary>Shows the approved company's tours and departure schedule.</summary>
    [Authorize(Roles = "Company")]
    [HttpGet]
    public async Task<IActionResult> Workspace(CancellationToken cancellationToken)
    {
        try
        {
            var company = await _companyApiClient.GetMyCompanyAsync(cancellationToken);
            if (company is null || company.VerificationStatusLabel != "Approved")
            {
                return View("Status", company ?? new CompanyDetailsViewModel());
            }

            var tours = await _companyApiClient.GetMyToursAsync(cancellationToken);
            IReadOnlyList<ExploreEgypt.Mvc.Models.Bookings.BookingViewModel> bookingRequests = [];
            var areBookingRequestsUnavailable = false;
            try
            {
                bookingRequests = await _bookingsApiClient.GetCompanyBookingsAsync(cancellationToken);
            }
            catch (HttpRequestException exception) when (exception.StatusCode != System.Net.HttpStatusCode.Unauthorized)
            {
                areBookingRequestsUnavailable = true;
            }
            var reviewsTask = _companyReviewsApiClient.GetByCompanyAsync(company.CompanyId, cancellationToken);
            var departureTasks = tours.Select(async tour =>
                (tour.TourId, Departures: await _companyApiClient.GetDeparturesAsync(tour.TourId, cancellationToken)));
            var stopTasks = tours.Select(async tour =>
                (tour.TourId, Stops: await _companyApiClient.GetTourStopsAsync(tour.TourId, cancellationToken)));
            var departures = await Task.WhenAll(departureTasks);
            var stops = await Task.WhenAll(stopTasks);
            await reviewsTask;
            var firstPlacePage = await _placesApiClient.GetPublishedPlacesAsync(null, null, null, null, 1, cancellationToken);
            var placePages = new List<ExploreEgypt.Mvc.Models.Places.PlaceCardViewModel>(firstPlacePage.Items);
            for (var page = 2; page <= firstPlacePage.TotalPages; page++)
            {
                var placePage = await _placesApiClient.GetPublishedPlacesAsync(null, null, null, null, page, cancellationToken);
                placePages.AddRange(placePage.Items);
            }
            var placeNames = placePages.ToDictionary(place => place.PlaceId, place => place.Name);
            var orderedStops = stops.ToDictionary(
                item => item.TourId,
                item => (IReadOnlyList<CompanyTourStopViewModel>)item.Stops.OrderBy(stop => stop.StopOrder)
                    .Select(stop => new CompanyTourStopViewModel
                    {
                        TourId = stop.TourId,
                        TourStopId = stop.TourStopId,
                        PlaceId = stop.PlaceId,
                        StopOrder = stop.StopOrder,
                        PlaceName = placeNames.GetValueOrDefault(stop.PlaceId, "Place")
                    }).ToArray());

            return View(new CompanyWorkspaceViewModel
            {
                Company = company,
                Tours = tours,
                Departures = departures.ToDictionary(item => item.TourId, item => item.Departures),
                Stops = orderedStops,
                CompanyReviews = await reviewsTask,
                BookingRequests = bookingRequests.OrderByDescending(item => item.CreatedAt).ToArray(),
                AreBookingRequestsUnavailable = areBookingRequestsUnavailable,
                AvailablePlaces = placePages.Select(place => new CompanyPlaceOptionViewModel
                {
                    PlaceId = place.PlaceId,
                    Name = place.Name,
                    GovernorateName = place.GovernorateName
                }).ToArray(),
                Notice = TempData["CompanyNotice"] as string
            });
        }
        catch (HttpRequestException exception) when (exception.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["AccountNotice"] = "Your session has expired. Sign in again to reopen your company workspace.";
            return RedirectToAction("Login", "Account", new
            {
                returnUrl = Url.Action(nameof(Workspace), "Company")
            });
        }
        catch (HttpRequestException exception)
        {
            return View("WorkspaceUnavailable", exception.Message);
        }
    }

    /// <summary>Accepts or rejects a pending booking belonging to one of the current company's tours.</summary>
    [Authorize(Roles = "Company")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DecideBooking(Guid bookingId, bool isAccepted, CancellationToken cancellationToken)
    {
        try
        {
            await _bookingsApiClient.DecideBookingAsync(bookingId, isAccepted, cancellationToken);
            TempData["CompanyNotice"] = isAccepted
                ? "The booking was confirmed. The API checked departure capacity before confirming it."
                : "The booking request was rejected.";
        }
        catch (HttpRequestException exception)
        {
            TempData["CompanyNotice"] = exception.Message;
        }

        return RedirectToAction(nameof(Workspace));
    }

    /// <summary>Creates a tour for the approved company.</summary>
    [Authorize(Roles = "Company")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTour(CompanyTourFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return await Workspace(cancellationToken);
        }

        try
        {
            await _companyApiClient.CreateTourAsync(model, cancellationToken);
            TempData["CompanyNotice"] = "The tour was created as a draft. Add its stops and departure dates before publishing.";
        }
        catch (HttpRequestException exception)
        {
            TempData["CompanyNotice"] = exception.Message;
        }

        return RedirectToAction(nameof(Workspace));
    }

    /// <summary>Creates a new departure for one tour owned by the company.</summary>
    [Authorize(Roles = "Company")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateDeparture(Guid tourId, CompanyDepartureFormViewModel model, CancellationToken cancellationToken)
    {
        if (model.StartAt <= DateTime.Now || model.EndAt <= model.StartAt || model.Capacity <= 0)
        {
            TempData["CompanyNotice"] = "Choose a future start time, a later end time, and a positive capacity.";
            return RedirectToAction(nameof(Workspace));
        }

        try
        {
            await _companyApiClient.CreateDepartureAsync(tourId, model, cancellationToken);
            TempData["CompanyNotice"] = "The departure was added.";
        }
        catch (HttpRequestException exception)
        {
            TempData["CompanyNotice"] = exception.Message;
        }

        return RedirectToAction(nameof(Workspace));
    }

    /// <summary>Updates an open departure without lowering capacity below confirmed travelers.</summary>
    [Authorize(Roles = "Company")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateDeparture(Guid departureId, CompanyDepartureFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || model.StartAt <= DateTime.Now || model.EndAt <= model.StartAt || model.Capacity <= 0)
        {
            TempData["CompanyNotice"] = "Choose a future start time, a later end time, and a positive capacity.";
            return RedirectToAction(nameof(Workspace));
        }

        try
        {
            await _companyApiClient.UpdateDepartureAsync(departureId, model, cancellationToken);
            TempData["CompanyNotice"] = "The departure was updated.";
        }
        catch (HttpRequestException exception)
        {
            TempData["CompanyNotice"] = exception.Message;
        }

        return RedirectToAction(nameof(Workspace));
    }

    /// <summary>Cancels an open departure and preserves its booking history.</summary>
    [Authorize(Roles = "Company")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelDeparture(Guid departureId, CancellationToken cancellationToken)
    {
        try
        {
            await _companyApiClient.CancelDepartureAsync(departureId, cancellationToken);
            TempData["CompanyNotice"] = "The departure and its pending or confirmed bookings were cancelled. Booking history is preserved.";
        }
        catch (HttpRequestException exception)
        {
            TempData["CompanyNotice"] = exception.Message;
        }

        return RedirectToAction(nameof(Workspace));
    }

    /// <summary>Updates tour information for a tour owned by the company.</summary>
    [Authorize(Roles = "Company")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateTour(Guid tourId, CompanyTourFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["CompanyNotice"] = "Check the tour details and try saving again.";
            return RedirectToAction(nameof(Workspace));
        }

        try
        {
            await _companyApiClient.UpdateTourAsync(tourId, model, cancellationToken);
            TempData["CompanyNotice"] = "Tour details were updated.";
        }
        catch (HttpRequestException exception)
        {
            TempData["CompanyNotice"] = exception.Message;
        }

        return RedirectToAction(nameof(Workspace));
    }

    /// <summary>Deletes a company tour when it has no scheduled departures.</summary>
    [Authorize(Roles = "Company")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteTour(Guid tourId, CancellationToken cancellationToken)
    {
        try
        {
            await _companyApiClient.DeleteTourAsync(tourId, cancellationToken);
            TempData["CompanyNotice"] = "The tour was deleted.";
        }
        catch (HttpRequestException exception)
        {
            TempData["CompanyNotice"] = exception.Message;
        }

        return RedirectToAction(nameof(Workspace));
    }

    /// <summary>Adds a published place to a tour itinerary.</summary>
    [Authorize(Roles = "Company")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddStop(Guid tourId, AddCompanyTourStopViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["CompanyNotice"] = "Select a place and a valid itinerary order.";
            return RedirectToAction(nameof(Workspace));
        }

        try
        {
            await _companyApiClient.AddTourStopAsync(tourId, model, cancellationToken);
            TempData["CompanyNotice"] = "The place was added to the itinerary.";
        }
        catch (HttpRequestException exception)
        {
            TempData["CompanyNotice"] = exception.Message;
        }

        return RedirectToAction(nameof(Workspace));
    }

    /// <summary>Moves a stop up or down in the tour itinerary.</summary>
    [Authorize(Roles = "Company")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MoveStop(Guid tourId, Guid stopId, int direction, CancellationToken cancellationToken)
    {
        try
        {
            var stops = (await _companyApiClient.GetTourStopsAsync(tourId, cancellationToken))
                .OrderBy(stop => stop.StopOrder)
                .ToList();
            var currentIndex = stops.FindIndex(stop => stop.TourStopId == stopId);
            var targetIndex = currentIndex + Math.Sign(direction);
            if (currentIndex < 0 || targetIndex < 0 || targetIndex >= stops.Count)
            {
                TempData["CompanyNotice"] = "That itinerary move is not available.";
                return RedirectToAction(nameof(Workspace));
            }

            (stops[currentIndex], stops[targetIndex]) = (stops[targetIndex], stops[currentIndex]);
            await _companyApiClient.ReorderTourStopsAsync(tourId, stops.Select(stop => stop.TourStopId).ToArray(), cancellationToken);
            TempData["CompanyNotice"] = "The itinerary order was updated.";
        }
        catch (HttpRequestException exception)
        {
            TempData["CompanyNotice"] = exception.Message;
        }

        return RedirectToAction(nameof(Workspace));
    }

    /// <summary>Removes a place from one company's tour itinerary.</summary>
    [Authorize(Roles = "Company")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveStop(Guid tourId, Guid stopId, CancellationToken cancellationToken)
    {
        try
        {
            await _companyApiClient.RemoveTourStopAsync(tourId, stopId, cancellationToken);
            TempData["CompanyNotice"] = "The place was removed from the itinerary.";
        }
        catch (HttpRequestException exception)
        {
            TempData["CompanyNotice"] = exception.Message;
        }

        return RedirectToAction(nameof(Workspace));
    }

    /// <summary>Publishes a tour owned by the company.</summary>
    [Authorize(Roles = "Company")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> PublishTour(Guid tourId, CancellationToken cancellationToken)
    {
        return SetTourPublishedAsync(tourId, true, cancellationToken);
    }

    /// <summary>Hides a tour owned by the company from the public catalog.</summary>
    [Authorize(Roles = "Company")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> UnpublishTour(Guid tourId, CancellationToken cancellationToken)
    {
        return SetTourPublishedAsync(tourId, false, cancellationToken);
    }

    private async Task<IActionResult> SetTourPublishedAsync(
        Guid tourId,
        bool isPublished,
        CancellationToken cancellationToken)
    {
        try
        {
            await _companyApiClient.SetTourPublishedAsync(tourId, isPublished, cancellationToken);
            TempData["CompanyNotice"] = isPublished
                ? "The tour is now published."
                : "The tour is now hidden from the public catalog.";
        }
        catch (HttpRequestException exception)
        {
            TempData["CompanyNotice"] = exception.Message;
        }

        return RedirectToAction(nameof(Workspace));
    }

}
