using ExploreEgypt.Application.Features.Facilities.DTOs;
using ExploreEgypt.Application.Common.Results;

namespace ExploreEgypt.Application.Features.Facilities.Interfaces;

public interface IFacilityService
{
    Task<IReadOnlyList<FacilityDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<FacilityDto?> GetByIdAsync(Guid facilityId, CancellationToken cancellationToken = default);

    Task<Result<FacilityDto>> CreateAsync(CreateFacilityRequest request, CancellationToken cancellationToken = default);
    Task<Result<FacilityDto>> UpdateAsync(Guid facilityId, UpdateFacilityRequest request, CancellationToken cancellationToken = default);
    Task<Result<FacilityDto>> DeleteAsync(Guid facilityId, CancellationToken cancellationToken = default);
}