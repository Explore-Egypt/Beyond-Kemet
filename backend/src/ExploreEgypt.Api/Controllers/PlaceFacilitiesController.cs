using ExploreEgypt.Application.Features.Facilities.DTOs;
using ExploreEgypt.Application.Features.Facilities.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

[ApiController]
[Route("api/place-facilities")]
[Authorize]
public class PlaceFacilitiesController : ControllerBase
{
    private readonly IPlaceFacilityService _placeFacilityService;

    public PlaceFacilitiesController(IPlaceFacilityService placeFacilityService)
    {
        _placeFacilityService = placeFacilityService;
    }

    [HttpGet("/api/places/{placeId:guid}/facilities")]
    public async Task<IActionResult> GetByPlace(Guid placeId, CancellationToken cancellationToken)
    {
        var facilities = await _placeFacilityService.GetByPlaceAsync(placeId, cancellationToken);

        return Ok(facilities);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var placeFacility = await _placeFacilityService.GetByIdAsync(id, cancellationToken);

        if (placeFacility is null)
        {
            return NotFound();
        }

        return Ok(placeFacility);
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Assign([FromBody] AssignFacilityToPlaceRequest request, CancellationToken cancellationToken)
    {
        var result = await _placeFacilityService.AssignAsync(request, cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePlaceFacilityRequest request, CancellationToken cancellationToken)
    {
        var result = await _placeFacilityService.UpdateAsync(id, request, cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Remove(Guid id, CancellationToken cancellationToken)
    {
        var result = await _placeFacilityService.RemoveAsync(id, cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }
}