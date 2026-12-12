using ExploreEgypt.Application.Features.Facilities.DTOs;
using ExploreEgypt.Application.Common.Results;
namespace ExploreEgypt.Application.Features.Facilities.Interfaces;

public interface IFacilityTypeService
{
    Task<IReadOnlyList<FacilityTypeDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<FacilityTypeDto?> GetByIdAsync(int facilityTypeId, CancellationToken cancellationToken = default);

    Task<Result<FacilityTypeDto>> CreateAsync(CreateFacilityTypeRequest request, CancellationToken cancellationToken = default);
    Task<Result<FacilityTypeDto>> UpdateAsync(int facilityTypeId, UpdateFacilityTypeRequest request, CancellationToken cancellationToken = default);
    Task<Result<FacilityTypeDto>> DeleteAsync(int facilityTypeId, CancellationToken cancellationToken = default);
}