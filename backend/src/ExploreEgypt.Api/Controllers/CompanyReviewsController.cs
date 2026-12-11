using System.Security.Claims;
using ExploreEgypt.Application.Features.CompanyReviews.DTOs;
using ExploreEgypt.Application.Features.CompanyReviews.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

[ApiController]
[Route("api/company-reviews")]
[Authorize]
public class CompanyReviewsController : ControllerBase
{
    private readonly ICompanyReviewService _companyReviewService;

    public CompanyReviewsController(ICompanyReviewService companyReviewService)
    {
        _companyReviewService = companyReviewService;
    }

    [HttpGet("/api/companies/{companyId:guid}/reviews")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByCompany(Guid companyId, CancellationToken cancellationToken)
    {
        var reviews = await _companyReviewService.GetByCompanyAsync(companyId, cancellationToken);

        return Ok(reviews);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var review = await _companyReviewService.GetByIdAsync(id, User.IsInRole("Admin"), cancellationToken);

        if (review is null)
        {
            return NotFound();
        }

        return Ok(review);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCompanyReviewRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _companyReviewService.CreateAsync(userId, request, cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCompanyReviewRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _companyReviewService.UpdateAsync(userId, id, request, cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _companyReviewService.DeleteAsync(userId, id, cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("{id:guid}/status")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateCompanyReviewStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await _companyReviewService.UpdateStatusAsync(id, request, cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    private bool TryGetCurrentUserId(out Guid userId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(value, out userId);
    }
}
