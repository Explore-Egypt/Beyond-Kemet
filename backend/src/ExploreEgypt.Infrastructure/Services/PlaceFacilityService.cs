using ExploreEgypt.Application.Features.Facilities.DTOs;
using ExploreEgypt.Application.Features.Facilities.Interfaces;
using ExploreEgypt.Domain.Entities.Catalog;
using ExploreEgypt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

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

    public async Task<PlaceFacilityResult> AssignAsync(AssignFacilityToPlaceRequest request, CancellationToken cancellationToken = default)
    {
        if (request.DistanceKm is < 0)
        {
            return PlaceFacilityResult.Failure("Distance cannot be negative.");
        }

        var place = await _dbContext.Places
            .FirstOrDefaultAsync(x => x.PlaceId == request.PlaceId, cancellationToken);

        if (place is null)
        {
            return PlaceFacilityResult.Failure("Place not found.");
        }

        var facility = await _dbContext.Facilities
            .FirstOrDefaultAsync(x => x.FacilityId == request.FacilityId, cancellationToken);

        if (facility is null)
        {
            return PlaceFacilityResult.Failure("Facility not found.");
        }

        var alreadyAssigned = await _dbContext.PlaceFacilities
            .AnyAsync(x => x.PlaceId == request.PlaceId && x.FacilityId == request.FacilityId, cancellationToken);

        if (alreadyAssigned)
        {
            return PlaceFacilityResult.Failure("This facility is already assigned to this place.");
        }

        var placeFacility = new PlaceFacility
        {
            Place = place,
            Facility = facility,
            DistanceKm = request.DistanceKm
        };

        _dbContext.PlaceFacilities.Add(placeFacility);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return PlaceFacilityResult.Success(Map(placeFacility), "Facility assigned to place successfully.");
    }

    public async Task<PlaceFacilityResult> UpdateAsync(Guid placeFacilityId, UpdatePlaceFacilityRequest request, CancellationToken cancellationToken = default)
    {
        var placeFacility = await _dbContext.PlaceFacilities
            .Include(x => x.Place)
            .Include(x => x.Facility)
            .FirstOrDefaultAsync(x => x.PlaceFacilityId == placeFacilityId, cancellationToken);

        if (placeFacility is null)
        {
            return PlaceFacilityResult.Failure("Place facility not found.");
        }

        if (request.DistanceKm is < 0)
        {
            return PlaceFacilityResult.Failure("Distance cannot be negative.");
        }

        placeFacility.DistanceKm = request.DistanceKm;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return PlaceFacilityResult.Success(Map(placeFacility), "Place facility updated successfully.");
    }

    public async Task<PlaceFacilityResult> RemoveAsync(Guid placeFacilityId, CancellationToken cancellationToken = default)
    {
        var placeFacility = await _dbContext.PlaceFacilities
            .Include(x => x.Place)
            .Include(x => x.Facility)
            .FirstOrDefaultAsync(x => x.PlaceFacilityId == placeFacilityId, cancellationToken);

        if (placeFacility is null)
        {
            return PlaceFacilityResult.Failure("Place facility not found.");
        }

        var dto = Map(placeFacility);

        _dbContext.PlaceFacilities.Remove(placeFacility);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return PlaceFacilityResult.Success(dto, "Facility removed from place successfully.");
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