using ExploreEgypt.Application.Features.PlaceFees.DTOs;
using ExploreEgypt.Application.Features.PlaceFees.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

[ApiController]
[Route("api/place-fees")]
[Authorize]
public class PlaceFeesController : ControllerBase
{
    private readonly IPlaceFeeService _placeFeeService;

    public PlaceFeesController(IPlaceFeeService placeFeeService)
    {
        _placeFeeService = placeFeeService;
    }

    [HttpGet("/api/places/{placeId:guid}/fees")]
    public async Task<IActionResult> GetByPlace(Guid placeId, CancellationToken cancellationToken)
    {
        var fees = await _placeFeeService.GetByPlaceAsync(placeId, cancellationToken);

        return Ok(fees);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var fee = await _placeFeeService.GetByIdAsync(id, cancellationToken);

        if (fee is null)
        {
            return NotFound();
        }

        return Ok(fee);
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create([FromBody] CreatePlaceFeeRequest request, CancellationToken cancellationToken)
    {
        var result = await _placeFeeService.CreateAsync(request, cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePlaceFeeRequest request, CancellationToken cancellationToken)
    {
        var result = await _placeFeeService.UpdateAsync(id, request, cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _placeFeeService.DeleteAsync(id, cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }
}