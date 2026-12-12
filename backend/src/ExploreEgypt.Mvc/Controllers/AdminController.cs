using ExploreEgypt.Mvc.Models.Admin;
using ExploreEgypt.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Mvc.Controllers;

/// <summary>Provides administrator pages for reviewing place publication state.</summary>
[Authorize(Roles = "Admin")]
public sealed class AdminController : Controller
{
    private readonly IAdminApiClient _adminApiClient;
    private readonly IPlacesApiClient _placesApiClient;

    /// <summary>Creates the administrator controller.</summary>
    public AdminController(IAdminApiClient adminApiClient, IPlacesApiClient placesApiClient)
    {
        _adminApiClient = adminApiClient;
        _placesApiClient = placesApiClient;
    }

    /// <summary>Lists all registered companies and their review states.</summary>
    [HttpGet]
    public async Task<IActionResult> Companies(string? status = "all", int page = 1, CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _adminApiClient.GetCompaniesAsync(status, page, 20, cancellationToken);
            return View(new AdminCompaniesPageViewModel
            {
                Status = string.IsNullOrWhiteSpace(status) ? "all" : status,
                Page = result.Page,
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages,
                Items = result.Items,
                Notice = TempData["AdminNotice"] as string
            });
        }
        catch (HttpRequestException exception)
        {
            return View("ManagementUnavailable", exception.Message);
        }
    }

    /// <summary>Lists all tours and their publication states.</summary>
    [HttpGet]
    public async Task<IActionResult> Tours(string? publication = "all", int page = 1, CancellationToken cancellationToken = default)
    {
        bool? isPublished = publication switch
        {
            "published" => true,
            "unpublished" => false,
            _ => null
        };

        try
        {
            var result = await _adminApiClient.GetToursAsync(isPublished, page, 20, cancellationToken);
            return View(new AdminToursPageViewModel
            {
                Publication = string.IsNullOrWhiteSpace(publication) ? "all" : publication,
                Page = result.Page,
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages,
                Items = result.Items
            });
        }
        catch (HttpRequestException exception)
        {
            return View("ManagementUnavailable", exception.Message);
        }
    }

    /// <summary>Lists published and unpublished places for administration.</summary>
    [HttpGet]
    public async Task<IActionResult> Places(string? search, string? publication, int page = 1, CancellationToken cancellationToken = default)
    {
        bool? isPublished = publication switch
        {
            "published" => true,
            "unpublished" => false,
            _ => null
        };

        try
        {
            var model = await _adminApiClient.GetPlacesAsync(search, isPublished, page, cancellationToken);
            ViewData["Publication"] = publication ?? "all";
            model.Notice = TempData["AdminNotice"] as string;
            return View(model);
        }
        catch (HttpRequestException exception)
        {
            return View("PlacesUnavailable", exception.Message);
        }
    }

    [HttpGet]
    public async Task<IActionResult> CreatePlace(CancellationToken cancellationToken)
    {
        var model = new AdminPlaceFormViewModel();
        await LoadPlaceOptionsAsync(model, cancellationToken);
        return View("PlaceForm", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePlace(AdminPlaceFormViewModel model, CancellationToken cancellationToken)
    {
        await LoadPlaceOptionsAsync(model, cancellationToken);
        if (!ModelState.IsValid) return View("PlaceForm", model);
        try
        {
            var id = await _adminApiClient.CreatePlaceAsync(model, cancellationToken);
            TempData["AdminNotice"] = "Place created as a draft. Review it and publish when it is ready.";
            return RedirectToAction(nameof(EditPlace), new { id });
        }
        catch (HttpRequestException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View("PlaceForm", model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> EditPlace(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var model = await _adminApiClient.GetPlaceDetailsAsync(id, cancellationToken);
            if (model is null) return NotFound();
            await LoadPlaceOptionsAsync(model, cancellationToken);
            model.Notice = TempData["AdminNotice"] as string;
            return View("PlaceForm", model);
        }
        catch (HttpRequestException exception)
        {
            return View("PlacesUnavailable", exception.Message);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPlace(AdminPlaceFormViewModel model, CancellationToken cancellationToken)
    {
        await LoadPlaceOptionsAsync(model, cancellationToken);
        if (!ModelState.IsValid) return View("PlaceForm", model);
        try
        {
            await _adminApiClient.UpdatePlaceAsync(model, cancellationToken);
            TempData["AdminNotice"] = "Place details saved.";
            return RedirectToAction(nameof(EditPlace), new { id = model.PlaceId });
        }
        catch (HttpRequestException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View("PlaceForm", model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddPlaceImage(Guid placeId, string? imageUrl, string? altText, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(imageUrl) || !Uri.TryCreate(imageUrl, UriKind.Absolute, out var imageUri) ||
            (imageUri.Scheme != Uri.UriSchemeHttp && imageUri.Scheme != Uri.UriSchemeHttps))
        {
            TempData["AdminNotice"] = "Enter a valid public image URL (http or https).";
            return RedirectToAction(nameof(EditPlace), new { id = placeId });
        }

        try
        {
            await _adminApiClient.AddPlaceImageAsync(placeId, imageUrl, altText ?? string.Empty, cancellationToken);
            TempData["AdminNotice"] = "Additional image added to the place gallery.";
        }
        catch (HttpRequestException exception) { TempData["AdminNotice"] = exception.Message; }
        return RedirectToAction(nameof(EditPlace), new { id = placeId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetPrimaryPlaceImage(Guid placeId, Guid imageId, CancellationToken cancellationToken)
    {
        try
        {
            var place = await _adminApiClient.GetPlaceDetailsAsync(placeId, cancellationToken);
            var image = place?.Images.FirstOrDefault(item => item.PlaceImageId == imageId);
            if (image is null) return NotFound();
            await _adminApiClient.SetPrimaryPlaceImageAsync(placeId, image, cancellationToken);
            TempData["AdminNotice"] = "Primary image updated.";
        }
        catch (HttpRequestException exception) { TempData["AdminNotice"] = exception.Message; }
        return RedirectToAction(nameof(EditPlace), new { id = placeId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePlaceImage(Guid placeId, Guid imageId, CancellationToken cancellationToken)
    {
        try
        {
            await _adminApiClient.DeletePlaceImageAsync(placeId, imageId, cancellationToken);
            TempData["AdminNotice"] = "Image removed from the place gallery.";
        }
        catch (HttpRequestException exception) { TempData["AdminNotice"] = exception.Message; }
        return RedirectToAction(nameof(EditPlace), new { id = placeId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePlace(Guid placeId, CancellationToken cancellationToken)
    {
        try
        {
            await _adminApiClient.DeletePlaceAsync(placeId, cancellationToken);
            TempData["AdminNotice"] = "Place deleted.";
        }
        catch (HttpRequestException exception)
        {
            TempData["AdminNotice"] = exception.StatusCode == System.Net.HttpStatusCode.Conflict
                ? "This place is linked to a tour, review, favorite, or saved itinerary. It cannot be deleted; hide it from the public catalog instead."
                : exception.Message;
        }
        return RedirectToAction(nameof(Places));
    }

    private async Task LoadPlaceOptionsAsync(AdminPlaceFormViewModel model, CancellationToken cancellationToken)
    {
        try
        {
            var options = await _placesApiClient.GetCatalogFiltersAsync(cancellationToken);
            model.Governorates = options.Governorates;
            model.Categories = options.Categories;
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(string.Empty, "Governorate and category options could not be loaded. Start the API and try again.");
        }
    }

    /// <summary>Publishes or hides one place.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetPlacePublished(PlacePublicationFormViewModel model, string? search, string? publication, int page = 1, CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            TempData["AdminNotice"] = "The requested place update was invalid.";
            return RedirectToAction(nameof(Places), new { search, publication, page });
        }

        try
        {
            await _adminApiClient.SetPlacePublishedAsync(model.PlaceId, model.IsPublished, cancellationToken);
            TempData["AdminNotice"] = model.IsPublished ? "The place is now published." : "The place is now hidden from public browsing.";
        }
        catch (HttpRequestException exception)
        {
            TempData["AdminNotice"] = exception.Message;
        }

        return RedirectToAction(nameof(Places), new { search, publication, page });
    }

    /// <summary>Opens an application for review using the company identifier.</summary>
    [HttpGet]
    public async Task<IActionResult> CompanyApplications(Guid? companyId, CancellationToken cancellationToken)
    {
        var model = new AdminCompanyApplicationViewModel { CompanyId = companyId ?? Guid.Empty };
        if (companyId is null || companyId == Guid.Empty)
        {
            model.Notice = "Enter the application ID shown on the applicant's status page. The API does not yet provide a pending-applications list.";
            return View("CompanyApplications", model);
        }

        try
        {
            model.Company = await _adminApiClient.GetCompanyAsync(companyId.Value, cancellationToken);
            if (model.Company is not null)
            {
                model.Documents = await _adminApiClient.GetCompanyDocumentsAsync(companyId.Value, cancellationToken);
            }

            model.Notice = TempData["AdminNotice"] as string;
            return View("CompanyApplications", model);
        }
        catch (HttpRequestException exception)
        {
            model.Notice = exception.Message;
            return View("CompanyApplications", model);
        }
    }

    /// <summary>Approves or rejects a pending company application.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReviewCompany(Guid companyId, bool isApproved, CancellationToken cancellationToken)
    {
        try
        {
            await _adminApiClient.ReviewCompanyAsync(companyId, isApproved, cancellationToken);
            TempData["AdminNotice"] = isApproved
                ? "Company approved. The owner needs to sign out and sign in again to receive the Company role."
                : "Company application rejected.";
        }
        catch (HttpRequestException exception)
        {
            TempData["AdminNotice"] = exception.Message;
        }

        return RedirectToAction(nameof(CompanyApplications), new { companyId });
    }

    /// <summary>Downloads a company document for the signed-in administrator.</summary>
    [HttpGet]
    public async Task<IActionResult> DownloadCompanyDocument(Guid companyId, Guid documentId, CancellationToken cancellationToken)
    {
        try
        {
            var document = await _adminApiClient.DownloadCompanyDocumentAsync(companyId, documentId, cancellationToken);
            return File(document.Content, document.ContentType, document.FileName);
        }
        catch (HttpRequestException exception)
        {
            TempData["AdminNotice"] = exception.Message;
            return RedirectToAction(nameof(CompanyApplications), new { companyId });
        }
    }
}
