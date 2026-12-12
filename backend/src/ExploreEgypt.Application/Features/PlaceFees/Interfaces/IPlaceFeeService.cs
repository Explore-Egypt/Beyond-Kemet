using ExploreEgypt.Application.Features.PlaceFees.DTOs;
using ExploreEgypt.Application.Common.Results;
namespace ExploreEgypt.Application.Features.PlaceFees.Interfaces;


public interface IPlaceFeeService
{
    Task<IReadOnlyList<PlaceFeeDto>> GetByPlaceAsync(Guid placeId, CancellationToken cancellationToken = default);

    Task<PlaceFeeDto?> GetByIdAsync(Guid placeFeeId, CancellationToken cancellationToken = default);

    Task<Result<PlaceFeeDto>> CreateAsync(CreatePlaceFeeRequest request, CancellationToken cancellationToken = default);
    Task<Result<PlaceFeeDto>> UpdateAsync(Guid placeFeeId, UpdatePlaceFeeRequest request, CancellationToken cancellationToken = default);
    Task<Result<PlaceFeeDto>> DeleteAsync(Guid placeFeeId, CancellationToken cancellationToken = default);
}