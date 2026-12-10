using ExploreEgypt.Application.Features.PlaceFees.DTOs;

namespace ExploreEgypt.Application.Features.PlaceFees.Interfaces;

public interface IPlaceFeeService
{
    Task<IReadOnlyList<PlaceFeeDto>> GetByPlaceAsync(Guid placeId, CancellationToken cancellationToken = default);

    Task<PlaceFeeDto?> GetByIdAsync(Guid placeFeeId, CancellationToken cancellationToken = default);

    Task<PlaceFeeResult> CreateAsync(CreatePlaceFeeRequest request, CancellationToken cancellationToken = default);

    Task<PlaceFeeResult> UpdateAsync(Guid placeFeeId, UpdatePlaceFeeRequest request, CancellationToken cancellationToken = default);

    Task<PlaceFeeResult> DeleteAsync(Guid placeFeeId, CancellationToken cancellationToken = default);
}