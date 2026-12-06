
using System.Security.Claims;
using ExploreEgypt.Application.Features.Companies.DTOs;
using ExploreEgypt.Application.Features.Companies.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ExploreEgypt.Api.Models.Companies;
using ExploreEgypt.Domain.Entities.Marketplace;

namespace ExploreEgypt.Api.Controllers;

[ApiController]
[Route("api/companies")]
[Authorize]
public class CompaniesController : ControllerBase
{
    private readonly ICompanyService _companyService;

    public CompaniesController(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    private bool TryGetUserId(out Guid userId)
    {
        return Guid.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out userId);
    }

    private IActionResult HandleResult(OperationResult result)
    {
        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    // ==================== Companies ====================

    [HttpPost("register")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> RegisterCompany(
        [FromForm] RegisterCompanyForm request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var tourismError = await ValidateDocumentAsync(
            request.TourismLicense,
            cancellationToken);

        if (tourismError is not null)
            return BadRequest(new { message = $"Tourism License: {tourismError}" });

        var commercialError = await ValidateDocumentAsync(
            request.CommercialRegistration,
            cancellationToken);

        if (commercialError is not null)
            return BadRequest(new { message = $"Commercial Registration: {commercialError}" });

        await using var tourismStream =
            request.TourismLicense.OpenReadStream();

        await using var commercialStream =
            request.CommercialRegistration.OpenReadStream();

        var companyRequest = new CreateCompanyRequest
        {
            Name = request.Name,
            LicenseNumber = request.LicenseNumber
        };

        var tourismUpload = new CompanyDocumentUpload
        {
            DocumentType = CompanyDocumentType.TourismLicense,
            FileName = request.TourismLicense.FileName,
            ContentType = request.TourismLicense.ContentType,
            FileSizeBytes = request.TourismLicense.Length,
            Content = tourismStream
        };

        var commercialUpload = new CompanyDocumentUpload
        {
            DocumentType = CompanyDocumentType.CommercialRegistration,
            FileName = request.CommercialRegistration.FileName,
            ContentType = request.CommercialRegistration.ContentType,
            FileSizeBytes = request.CommercialRegistration.Length,
            Content = commercialStream
        };

        var result = await _companyService.RegisterCompanyAsync(
            userId,
            companyRequest,
            tourismUpload,
            commercialUpload,
            cancellationToken);

        if (!result.Succeeded)
            return BadRequest(result);

        return StatusCode(StatusCodes.Status201Created, result);
    }

    private static async Task<string?> ValidateDocumentAsync(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        const long maxFileSize = 5 * 1024 * 1024;

        if (file is null || file.Length == 0)
            return "File is required.";

        if (file.Length > maxFileSize)
            return "Maximum file size is 5 MB.";

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        var expectedContentType = extension switch
        {
            ".pdf" => "application/pdf",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            _ => null
        };

        if (expectedContentType is null)
            return "Only PDF, JPG, JPEG and PNG files are allowed.";

        if (!string.Equals(
            file.ContentType,
            expectedContentType,
            StringComparison.OrdinalIgnoreCase))
        {
            return "File content type does not match its extension.";
        }

        var header = new byte[8];

        await using var stream = file.OpenReadStream();

        var bytesRead = await stream.ReadAsync(
            header.AsMemory(0, header.Length),
            cancellationToken);

        var validSignature = extension switch
        {
            ".pdf" => bytesRead >= 4 &&
                      header[0] == 0x25 &&
                      header[1] == 0x50 &&
                      header[2] == 0x44 &&
                      header[3] == 0x46,

            ".jpg" or ".jpeg" => bytesRead >= 3 &&
                                 header[0] == 0xFF &&
                                 header[1] == 0xD8 &&
                                 header[2] == 0xFF,

            ".png" => bytesRead >= 8 &&
                      header[0] == 0x89 &&
                      header[1] == 0x50 &&
                      header[2] == 0x4E &&
                      header[3] == 0x47 &&
                      header[4] == 0x0D &&
                      header[5] == 0x0A &&
                      header[6] == 0x1A &&
                      header[7] == 0x0A,

            _ => false
        };

        return validSignature
            ? null
            : "File content is invalid or does not match the file extension.";
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMyCompany(
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var result = await _companyService.GetMyCompanyAsync(
            userId, cancellationToken);

        return result.Succeeded ? Ok(result.Data) : NotFound(result);
    }

    [HttpGet("{companyId:guid}")]
    public async Task<IActionResult> GetCompanyById(
        Guid companyId,
        CancellationToken cancellationToken)
    {
        var result = await _companyService.GetCompanyByIdAsync(
            companyId, cancellationToken);

        return result.Succeeded ? Ok(result.Data) : NotFound(result);
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateCompany(
        [FromBody] UpdateCompanyRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        return HandleResult(await _companyService.UpdateCompanyAsync(
            userId, request, cancellationToken));
    }

    // ==================== Company Members ====================

    [HttpGet("me/members")]
    public async Task<IActionResult> GetMembers(
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var result = await _companyService.GetMembersAsync(
            userId, cancellationToken);

        return result.Succeeded ? Ok(result.Data) : BadRequest(result);
    }

    [HttpPost("me/members")]
    public async Task<IActionResult> AddMember(
        [FromBody] AddCompanyMemberRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var result = await _companyService.AddMemberAsync(
            userId, request, cancellationToken);

        if (!result.Succeeded)
            return BadRequest(result);

        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpDelete("me/members/{memberId:guid}")]
    public async Task<IActionResult> RemoveMember(
        Guid memberId,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        return HandleResult(await _companyService.RemoveMemberAsync(
            userId, memberId, cancellationToken));
    }

    // ==================== Company Verification ====================

    // ==================== Admin Company Documents ====================

    [Authorize(Roles = "Admin")]
    [HttpGet("{companyId:guid}/documents")]
    public async Task<IActionResult> GetCompanyDocuments(
        Guid companyId,
        CancellationToken cancellationToken)
    {
        var result = await _companyService.GetCompanyDocumentsAsync(
            companyId,
            cancellationToken);

        return result.Succeeded
            ? Ok(result.Data)
            : NotFound(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("{companyId:guid}/documents/{documentId:guid}/download")]
    public async Task<IActionResult> DownloadCompanyDocument(
        Guid companyId,
        Guid documentId,
        CancellationToken cancellationToken)
    {
        var result = await _companyService.DownloadCompanyDocumentAsync(
            companyId,
            documentId,
            cancellationToken);

        if (!result.Succeeded || result.Data is null)
            return NotFound(result);

        return File(
            result.Data.Content,
            result.Data.ContentType,
            result.Data.FileName);
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{companyId:guid}/review")]
    public async Task<IActionResult> ReviewCompany(
        Guid companyId,
        [FromBody] ReviewCompanyRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var adminId))
            return Unauthorized();

        return HandleResult(await _companyService.ReviewCompanyAsync(
            adminId, companyId, request, cancellationToken));
    }

    // ==================== Tours ====================

    [HttpPost("me/tours")]
    public async Task<IActionResult> CreateTour(
        [FromBody] CreateTourRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var result = await _companyService.CreateTourAsync(
            userId, request, cancellationToken);

        if (!result.Succeeded)
            return BadRequest(result);

        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpGet("me/tours")]
    public async Task<IActionResult> GetMyTours(
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var result = await _companyService.GetMyToursAsync(
            userId, cancellationToken);

        return result.Succeeded ? Ok(result.Data) : BadRequest(result);
    }

    [AllowAnonymous]
    [HttpGet("tours/published")]
    public async Task<IActionResult> GetPublishedTours(
        CancellationToken cancellationToken)
    {
        var result = await _companyService.GetPublishedToursAsync(
            cancellationToken);

        return result.Succeeded ? Ok(result.Data) : BadRequest(result);
    }

    [AllowAnonymous]
    [HttpGet("tours/{tourId:guid}")]
    public async Task<IActionResult> GetTourById(
        Guid tourId,
        CancellationToken cancellationToken)
    {
        var result = await _companyService.GetTourByIdAsync(
            tourId, cancellationToken);

        return result.Succeeded ? Ok(result.Data) : NotFound(result);
    }

    [HttpPut("me/tours/{tourId:guid}")]
    public async Task<IActionResult> UpdateTour(
        Guid tourId,
        [FromBody] UpdateTourRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        return HandleResult(await _companyService.UpdateTourAsync(
            userId, tourId, request, cancellationToken));
    }

    [HttpDelete("me/tours/{tourId:guid}")]
    public async Task<IActionResult> DeleteTour(
        Guid tourId,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        return HandleResult(await _companyService.DeleteTourAsync(
            userId, tourId, cancellationToken));
    }

    [HttpPatch("me/tours/{tourId:guid}/publish")]
    public async Task<IActionResult> PublishTour(
        Guid tourId,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        return HandleResult(await _companyService.SetTourPublishedAsync(
            userId, tourId, true, cancellationToken));
    }

    [HttpPatch("me/tours/{tourId:guid}/unpublish")]
    public async Task<IActionResult> UnpublishTour(
        Guid tourId,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        return HandleResult(await _companyService.SetTourPublishedAsync(
            userId, tourId, false, cancellationToken));
    }

    // ==================== Tour Stops ====================

    [HttpGet("tours/{tourId:guid}/stops")]
    public async Task<IActionResult> GetTourStops(
        Guid tourId,
        CancellationToken cancellationToken)
    {
        var result = await _companyService.GetTourStopsAsync(
            tourId, cancellationToken);

        return result.Succeeded ? Ok(result.Data) : NotFound(result);
    }

    [HttpPost("me/tours/{tourId:guid}/stops")]
    public async Task<IActionResult> AddTourStop(
        Guid tourId,
        [FromBody] AddTourStopRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var result = await _companyService.AddTourStopAsync(
            userId, tourId, request, cancellationToken);

        if (!result.Succeeded)
            return BadRequest(result);

        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpPut("me/tours/{tourId:guid}/stops/{stopId:guid}")]
    public async Task<IActionResult> UpdateTourStop(
        Guid tourId,
        Guid stopId,
        [FromBody] UpdateTourStopRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        return HandleResult(await _companyService.UpdateTourStopAsync(
            userId, tourId, stopId, request, cancellationToken));
    }

    [HttpDelete("me/tours/{tourId:guid}/stops/{stopId:guid}")]
    public async Task<IActionResult> RemoveTourStop(
        Guid tourId,
        Guid stopId,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        return HandleResult(await _companyService.RemoveTourStopAsync(
            userId, tourId, stopId, cancellationToken));
    }

    [HttpPut("me/tours/{tourId:guid}/stops/reorder")]
    public async Task<IActionResult> ReorderTourStops(
        Guid tourId,
        [FromBody] ReorderTourStopsRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        return HandleResult(await _companyService.ReorderTourStopsAsync(
            userId, tourId, request, cancellationToken));
    }

    // ==================== Departures ====================

    [HttpPost("me/tours/{tourId:guid}/departures")]
    public async Task<IActionResult> CreateDeparture(
        Guid tourId,
        [FromBody] CreateDepartureRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var result = await _companyService.CreateDepartureAsync(
            userId, tourId, request, cancellationToken);

        if (!result.Succeeded)
            return BadRequest(result);

        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpGet("tours/{tourId:guid}/departures")]
    public async Task<IActionResult> GetDepartures(
        Guid tourId,
        CancellationToken cancellationToken)
    {
        var result = await _companyService.GetDeparturesAsync(
            tourId, cancellationToken);

        return result.Succeeded ? Ok(result.Data) : NotFound(result);
    }

    [HttpGet("departures/{departureId:guid}")]
    public async Task<IActionResult> GetDepartureById(
        Guid departureId,
        CancellationToken cancellationToken)
    {
        var result = await _companyService.GetDepartureByIdAsync(
            departureId, cancellationToken);

        return result.Succeeded ? Ok(result.Data) : NotFound(result);
    }

    [HttpPut("me/departures/{departureId:guid}")]
    public async Task<IActionResult> UpdateDeparture(
        Guid departureId,
        [FromBody] UpdateDepartureRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        return HandleResult(await _companyService.UpdateDepartureAsync(
            userId, departureId, request, cancellationToken));
    }

    [HttpPatch("me/departures/{departureId:guid}/cancel")]
    public async Task<IActionResult> CancelDeparture(
        Guid departureId,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        return HandleResult(await _companyService.CancelDepartureAsync(
            userId, departureId, cancellationToken));
    }
}
