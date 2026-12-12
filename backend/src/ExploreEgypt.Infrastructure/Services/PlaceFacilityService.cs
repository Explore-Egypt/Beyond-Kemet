using ExploreEgypt.Application.Features.Facilities.DTOs;
using ExploreEgypt.Application.Features.Facilities.Interfaces;
using ExploreEgypt.Domain.Entities.Catalog;
using ExploreEgypt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using ExploreEgypt.Application.Common.Results;

namespace ExploreEgypt.Infrastructure.Services;

public class PlaceFacilityService : IPlaceFacilityService
{
    private readonly ExploreEgyptDbContext _dbContext;

    public PlaceFacilityService(ExploreEgyptDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<PlaceFacilityDto>> GetByPlaceAsync(Guid placeId, CancellationToken cancellationToken = default)
    {
        var placeFacilities = await _dbContext.PlaceFacilities
            .AsNoTracking()
            .Include(x => x.Place)
            .Include(x => x.Facility)
            .Where(x => x.PlaceId == placeId)
            .OrderBy(x => x.Facility.Name)
            .ToListAsync(cancellationToken);

        return placeFacilities.Select(Map).ToList();
    }

    public async Task<PlaceFacilityDto?> GetByIdAsync(Guid placeFacilityId, CancellationToken cancellationToken = default)
    {
        var placeFacility = await _dbContext.PlaceFacilities
            .AsNoTracking()
            .Include(x => x.Place)
            .Include(x => x.Facility)
            .FirstOrDefaultAsync(x => x.PlaceFacilityId == placeFacilityId, cancellationToken);

        return placeFacility is null ? null : Map(placeFacility);
    }

    public async Task<Result<PlaceFacilityDto>> AssignAsync(AssignFacilityToPlaceRequest request, CancellationToken cancellationToken = default)
    {
        if (request.DistanceKm is < 0)
        {
            return Result<PlaceFacilityDto>.Failure(
                "Distance cannot be negative.",
                errorCode: ResultErrorCode.Validation);
        }

        var place = await _dbContext.Places
            .FirstOrDefaultAsync(x => x.PlaceId == request.PlaceId, cancellationToken);

        if (place is null)
        {
            return Result<PlaceFacilityDto>.Failure(
                "Place not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        var facility = await _dbContext.Facilities
            .FirstOrDefaultAsync(x => x.FacilityId == request.FacilityId, cancellationToken);

        if (facility is null)
        {
            return Result<PlaceFacilityDto>.Failure(
                "Facility not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        var alreadyAssigned = await _dbContext.PlaceFacilities
            .AnyAsync(x => x.PlaceId == request.PlaceId && x.FacilityId == request.FacilityId, cancellationToken);

        if (alreadyAssigned)
        {
            return Result<PlaceFacilityDto>.Failure(
                "This facility is already assigned to this place.",
                errorCode: ResultErrorCode.Conflict);
        }

        var placeFacility = new PlaceFacility
        {
            Place = place,
            Facility = facility,
            DistanceKm = request.DistanceKm
        };

        _dbContext.PlaceFacilities.Add(placeFacility);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<PlaceFacilityDto>.Success(Map(placeFacility), "Facility assigned to place successfully.");
    }

    public async Task<Result<PlaceFacilityDto>> UpdateAsync(Guid placeFacilityId, UpdatePlaceFacilityRequest request, CancellationToken cancellationToken = default)
    {
        var placeFacility = await _dbContext.PlaceFacilities
            .Include(x => x.Place)
            .Include(x => x.Facility)
            .FirstOrDefaultAsync(x => x.PlaceFacilityId == placeFacilityId, cancellationToken);

        if (placeFacility is null)
        {
            return Result<PlaceFacilityDto>.Failure(
                "Place facility not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        if (request.DistanceKm is < 0)
        {
            return Result<PlaceFacilityDto>.Failure(
                "Distance cannot be negative.",
                errorCode: ResultErrorCode.Validation);
        }

        placeFacility.DistanceKm = request.DistanceKm;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<PlaceFacilityDto>.Success(Map(placeFacility), "Place facility updated successfully.");
    }

    public async Task<Result<PlaceFacilityDto>> RemoveAsync(Guid placeFacilityId, CancellationToken cancellationToken = default)
    {
        var placeFacility = await _dbContext.PlaceFacilities
            .Include(x => x.Place)
            .Include(x => x.Facility)
            .FirstOrDefaultAsync(x => x.PlaceFacilityId == placeFacilityId, cancellationToken);

        if (placeFacility is null)
        {
            return Result<PlaceFacilityDto>.Failure(
                "Place facility not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        var dto = Map(placeFacility);

        _dbContext.PlaceFacilities.Remove(placeFacility);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<PlaceFacilityDto>.Success(dto, "Facility removed from place successfully.");
    }

    private static PlaceFacilityDto Map(PlaceFacility placeFacility)
    {
        return new PlaceFacilityDto
        {
            PlaceFacilityId = placeFacility.PlaceFacilityId,
            PlaceId = placeFacility.PlaceId,
            PlaceName = placeFacility.Place != null ? placeFacility.Place.Name : null,
            FacilityId = placeFacility.FacilityId,
            FacilityName = placeFacility.Facility != null ? placeFacility.Facility.Name : null,
            DistanceKm = placeFacility.DistanceKm
        };
    }
}