using System.Security.Claims;

using ExploreEgypt.Application.Common.Results;

using Microsoft.AspNetCore.Mvc;

namespace ExploreEgypt.Api.Controllers;

/// <summary>
/// Base class for API controllers: one shared Result mapping
/// and one shared current-user resolution for the whole project.
/// </summary>
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>
    /// Converts an application result into the appropriate HTTP response.
    /// </summary>
    protected IActionResult HandleResult<T>(Result<T> result)
    {
        if (result.Succeeded)
        {
            return Ok(result);
        }

        return result.ErrorCode switch
        {
            ResultErrorCode.Validation => BadRequest(result),
            ResultErrorCode.NotFound => NotFound(result),
            ResultErrorCode.Forbidden => StatusCode(
                StatusCodes.Status403Forbidden,
                result),
            ResultErrorCode.Conflict => Conflict(result),
            _ => BadRequest(result)
        };
    }

    /// <summary>
    /// Attempts to retrieve the authenticated user's identifier.
    /// </summary>
    protected bool TryGetCurrentUserId(out Guid userId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(value, out userId);
    }
}