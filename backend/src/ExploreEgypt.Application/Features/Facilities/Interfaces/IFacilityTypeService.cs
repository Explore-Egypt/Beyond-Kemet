using ExploreEgypt.Application.Features.Facilities.DTOs;

namespace ExploreEgypt.Application.Features.Facilities.Interfaces;

public interface IFacilityTypeService
{
    Task<IReadOnlyList<FacilityTypeDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<FacilityTypeDto?> GetByIdAsync(int facilityTypeId, CancellationToken cancellationToken = default);

    Task<FacilityTypeResult> CreateAsync(CreateFacilityTypeRequest request, CancellationToken cancellationToken = default);

    Task<FacilityTypeResult> UpdateAsync(int facilityTypeId, UpdateFacilityTypeRequest request, CancellationToken cancellationToken = default);

    Task<FacilityTypeResult> DeleteAsync(int facilityTypeId, CancellationToken cancellationToken = default);
}