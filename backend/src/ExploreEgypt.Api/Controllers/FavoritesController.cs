using System.Security.Claims;
using ExploreEgypt.Application.Features.Favorites.DTOs;
using ExploreEgypt.Application.Features.Favorites.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

[ApiController]
[Route("api/favorites")]
[Authorize]
public class FavoritesController : ControllerBase
{
    private readonly IFavoriteService _favoriteService;

    public FavoritesController(IFavoriteService favoriteService)
    {
        _favoriteService = favoriteService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMyFavorites(CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var favorites = await _favoriteService.GetMyFavoritesAsync(userId, cancellationToken);

        return Ok(favorites);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] AddFavoriteRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _favoriteService.AddAsync(userId, request, cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{placeId:guid}")]
    public async Task<IActionResult> Remove(Guid placeId, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _favoriteService.RemoveAsync(userId, placeId, cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    private bool TryGetCurrentUserId(out Guid userId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(value, out userId);
    }
}