using ExploreEgypt.Application.Features.Places.DTOs;
using ExploreEgypt.Application.Features.Places.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

/// <summary>Provides public category lookups and administrator management operations.</summary>
[ApiController]
[Route("api/categories")]
public sealed class CategoriesController : ControllerBase
{
    private readonly IPlaceCatalogService _placeCatalogService;

    /// <summary>Creates the controller with the place catalog service.</summary>
    /// <param name="placeCatalogService">Service used to query and manage categories.</param>
    public CategoriesController(IPlaceCatalogService placeCatalogService)
    {
        _placeCatalogService = placeCatalogService;
    }

    /// <summary>Gets all categories ordered by name.</summary>
    /// <param name="cancellationToken">Token used to cancel the database query.</param>
    /// <returns>The available categories, including their parent identifiers.</returns>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var categories = await _placeCatalogService.GetCategoriesAsync(
            cancellationToken);

        return Ok(categories);
    }

    /// <summary>Creates a category. Administrator access is required.</summary>
    /// <param name="request">The category name, description, and optional parent identifier.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created category, or 400 if its parent does not exist.</returns>
    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create(
        [FromBody] CategoryRequest request,
        CancellationToken cancellationToken)
    {
        var category = await _placeCatalogService.CreateCategoryAsync(
            request,
            cancellationToken);

        return category is null
            ? BadRequest("ParentCategoryId does not refer to an existing category.")
            : StatusCode(StatusCodes.Status201Created, category);
    }

    /// <summary>Updates a category. Administrator access is required.</summary>
    /// <param name="categoryId">Identifier of the category to update.</param>
    /// <param name="request">Replacement category information.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>204 when updated, 404 when missing, or 400 for an invalid parent.</returns>
    [HttpPut("{categoryId:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Update(
        int categoryId,
        [FromBody] CategoryRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _placeCatalogService.UpdateCategoryAsync(
            categoryId,
            request,
            cancellationToken);

        return result switch
        {
            CategoryUpdateStatus.Updated => NoContent(),
            CategoryUpdateStatus.NotFound => NotFound(),
            CategoryUpdateStatus.InvalidParent =>
                BadRequest("ParentCategoryId is missing or creates a category cycle."),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    /// <summary>Deletes an unused category. Administrator access is required.</summary>
    /// <param name="categoryId">Identifier of the category to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>204 when deleted, 404 when missing, or 409 while it is in use.</returns>
    [HttpDelete("{categoryId:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(
        int categoryId,
        CancellationToken cancellationToken)
    {
        var result = await _placeCatalogService.DeleteCategoryAsync(
            categoryId,
            cancellationToken);

        return result switch
        {
            CategoryDeleteStatus.Deleted => NoContent(),
            CategoryDeleteStatus.NotFound => NotFound(),
            CategoryDeleteStatus.InUse =>
                Conflict("The category cannot be deleted while places or child categories use it."),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}
