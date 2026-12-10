using ExploreEgypt.Application.Features.Facilities.DTOs;

namespace ExploreEgypt.Application.Features.Facilities.Interfaces;

public interface IFacilityService
{
    Task<IReadOnlyList<FacilityDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<FacilityDto?> GetByIdAsync(Guid facilityId, CancellationToken cancellationToken = default);

    Task<FacilityResult> CreateAsync(CreateFacilityRequest request, CancellationToken cancellationToken = default);

    Task<FacilityResult> UpdateAsync(Guid facilityId, UpdateFacilityRequest request, CancellationToken cancellationToken = default);

    Task<FacilityResult> DeleteAsync(Guid facilityId, CancellationToken cancellationToken = default);
}