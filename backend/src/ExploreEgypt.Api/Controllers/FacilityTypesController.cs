using ExploreEgypt.Application.Features.Facilities.DTOs;
using ExploreEgypt.Application.Features.Facilities.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

[ApiController]
[Route("api/facility-types")]
[Authorize]
public class FacilityTypesController : ControllerBase
{
    private readonly IFacilityTypeService _facilityTypeService;

    public FacilityTypesController(IFacilityTypeService facilityTypeService)
    {
        _facilityTypeService = facilityTypeService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var facilityTypes = await _facilityTypeService.GetAllAsync(cancellationToken);

        return Ok(facilityTypes);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var facilityType = await _facilityTypeService.GetByIdAsync(id, cancellationToken);

        if (facilityType is null)
        {
            return NotFound();
        }

        return Ok(facilityType);
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create([FromBody] CreateFacilityTypeRequest request, CancellationToken cancellationToken)
    {
        var result = await _facilityTypeService.CreateAsync(request, cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateFacilityTypeRequest request, CancellationToken cancellationToken)
    {
        var result = await _facilityTypeService.UpdateAsync(id, request, cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _facilityTypeService.DeleteAsync(id, cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }
}