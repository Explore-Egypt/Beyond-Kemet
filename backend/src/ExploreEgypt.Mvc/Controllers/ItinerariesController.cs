using ExploreEgypt.Mvc.Models.Itineraries;
using ExploreEgypt.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Mvc.Controllers;

[Authorize(Roles = "Traveler")]
public sealed class ItinerariesController(
    IItinerariesApiClient itinerariesApiClient,
    IPlacesApiClient placesApiClient) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        try
        {
            return View(new ItineraryCatalogViewModel
            {
                Items = await itinerariesApiClient.GetMineAsync(cancellationToken)
            });
        }
        catch (HttpRequestException)
        {
            return View(new ItineraryCatalogViewModel { IsApiUnavailable = true });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Generate(CancellationToken cancellationToken)
    {
        var model = new GenerateItineraryFormViewModel();
        await LoadFiltersAsync(model, cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Generate(GenerateItineraryFormViewModel model, CancellationToken cancellationToken)
    {
        await LoadFiltersAsync(model, cancellationToken);
        if (!ModelState.IsValid) return View(model);

        try
        {
            var itinerary = await itinerariesApiClient.GenerateAsync(model, cancellationToken);
            await LoadToursForPlacesAsync(itinerary, cancellationToken);
            TempData["ItineraryNotice"] = "Your trip plan was generated and saved.";
            return View("Details", itinerary);
        }
        catch (HttpRequestException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var itinerary = await itinerariesApiClient.GetByIdAsync(id, cancellationToken);
            await LoadToursForPlacesAsync(itinerary, cancellationToken);
            return View(itinerary);
        }
        catch (HttpRequestException exception) when (exception.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return NotFound();
        }
        catch (HttpRequestException exception)
        {
            return View("Unavailable", exception.Message);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var itinerary = await itinerariesApiClient.GetByIdAsync(id, cancellationToken);
            return View(new UpdateItineraryFormViewModel
            {
                ItineraryId = itinerary.ItineraryId,
                Title = itinerary.Title,
                DurationDays = itinerary.DurationDays,
                AreaPreference = itinerary.AreaPreference,
                Budget = itinerary.Budget,
                Items = itinerary.Items.Select(item => new UpdateItineraryItemFormViewModel
                {
                    PlaceId = item.PlaceId,
                    DayNumber = item.DayNumber,
                    ItemOrder = item.ItemOrder,
                    Notes = item.Notes
                }).ToList()
            });
        }
        catch (HttpRequestException exception) when (exception.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdateItineraryFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            await itinerariesApiClient.UpdateAsync(model, cancellationToken);
            TempData["ItineraryNotice"] = "Your trip plan was updated.";
            return RedirectToAction(nameof(Details), new { id = model.ItineraryId });
        }
        catch (HttpRequestException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await itinerariesApiClient.DeleteAsync(id, cancellationToken);
            TempData["ItineraryNotice"] = "The trip plan was deleted.";
        }
        catch (HttpRequestException exception)
        {
            TempData["ItineraryError"] = exception.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddNearby(Guid itineraryId, Guid placeId, int dayNumber, CancellationToken cancellationToken)
    {
        try
        {
            var itinerary = await itinerariesApiClient.GetByIdAsync(itineraryId, cancellationToken);
            if (itinerary.Items.Any(item => item.PlaceId == placeId))
            {
                TempData["ItineraryNotice"] = "This place is already part of your plan.";
                return RedirectToAction(nameof(Details), new { id = itineraryId });
            }

            var itemOrder = itinerary.Items.Where(item => item.DayNumber == dayNumber)
                .Select(item => item.ItemOrder).DefaultIfEmpty(0).Max() + 1;
            await itinerariesApiClient.UpdateAsync(new UpdateItineraryFormViewModel
            {
                ItineraryId = itinerary.ItineraryId,
                Title = itinerary.Title,
                DurationDays = itinerary.DurationDays,
                AreaPreference = itinerary.AreaPreference,
                Budget = itinerary.Budget,
                Items = itinerary.Items.Select(item => new UpdateItineraryItemFormViewModel
                {
                    PlaceId = item.PlaceId,
                    DayNumber = item.DayNumber,
                    ItemOrder = item.ItemOrder,
                    Notes = item.Notes
                }).Append(new UpdateItineraryItemFormViewModel
                {
                    PlaceId = placeId,
                    DayNumber = dayNumber,
                    ItemOrder = itemOrder,
                    Notes = "Added from nearby recommendations."
                }).ToList()
            }, cancellationToken);
            TempData["ItineraryNotice"] = "Nearby place added to your plan.";
        }
        catch (HttpRequestException exception)
        {
            TempData["ItineraryError"] = exception.Message;
        }
        return RedirectToAction(nameof(Details), new { id = itineraryId });
    }

    private async Task LoadFiltersAsync(GenerateItineraryFormViewModel model, CancellationToken cancellationToken)
    {
        try
        {
            var filters = await placesApiClient.GetCatalogFiltersAsync(cancellationToken);
            model.Governorates = filters.Governorates;
            model.Categories = filters.Categories;
        }
        catch (HttpRequestException)
        {
            ViewData["PlannerFilterWarning"] = "Place filters are temporarily unavailable. You can still generate a plan without choosing them.";
        }
    }

    private async Task LoadToursForPlacesAsync(ItineraryDetailsViewModel itinerary, CancellationToken cancellationToken)
    {
        await Task.WhenAll(itinerary.Items.Select(async item =>
        {
            try
            {
                item.AvailableTours = await placesApiClient.GetAvailableToursAsync(item.PlaceId, cancellationToken);
            }
            catch (HttpRequestException)
            {
                item.AreAvailableToursUnavailable = true;
            }
        }));
    }
}
