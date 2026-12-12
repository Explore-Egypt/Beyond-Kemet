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

    /// <summary>Creates the administrator controller.</summary>
    public AdminController(IAdminApiClient adminApiClient) => _adminApiClient = adminApiClient;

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
