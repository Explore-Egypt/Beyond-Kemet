using ExploreEgypt.Application.Features.Facilities.DTOs;
using ExploreEgypt.Application.Common.Results;

namespace ExploreEgypt.Application.Features.Facilities.Interfaces;

public interface IPlaceFacilityService
{
    Task<IReadOnlyList<PlaceFacilityDto>> GetByPlaceAsync(Guid placeId, CancellationToken cancellationToken = default);

    Task<PlaceFacilityDto?> GetByIdAsync(Guid placeFacilityId, CancellationToken cancellationToken = default);

    Task<Result<PlaceFacilityDto>> AssignAsync(AssignFacilityToPlaceRequest request, CancellationToken cancellationToken = default);
    Task<Result<PlaceFacilityDto>> UpdateAsync(Guid placeFacilityId, UpdatePlaceFacilityRequest request, CancellationToken cancellationToken = default);
    Task<Result<PlaceFacilityDto>> RemoveAsync(Guid placeFacilityId, CancellationToken cancellationToken = default);
}
