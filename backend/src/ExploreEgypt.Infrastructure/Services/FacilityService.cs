using ExploreEgypt.Application.Features.Facilities.DTOs;
using ExploreEgypt.Application.Features.Facilities.Interfaces;
using ExploreEgypt.Domain.Entities.Catalog;
using ExploreEgypt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ExploreEgypt.Infrastructure.Services;

public class FacilityService : IFacilityService
{
    private readonly ExploreEgyptDbContext _dbContext;

    public FacilityService(ExploreEgyptDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<FacilityDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var facilities = await _dbContext.Facilities
            .AsNoTracking()
            .Include(x => x.FacilityType)
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

        return facilities.Select(Map).ToList();
    }

    public async Task<FacilityDto?> GetByIdAsync(Guid facilityId, CancellationToken cancellationToken = default)
    {
        var facility = await _dbContext.Facilities
            .AsNoTracking()
            .Include(x => x.FacilityType)
            .FirstOrDefaultAsync(x => x.FacilityId == facilityId, cancellationToken);

        return facility is null ? null : Map(facility);
    }

    public async Task<FacilityResult> CreateAsync(CreateFacilityRequest request, CancellationToken cancellationToken = default)
    {
        if ((request.Latitude is null) != (request.Longitude is null))
        {
            return FacilityResult.Failure("Latitude and Longitude must be provided together.");
        }

        var facilityType = await _dbContext.FacilityTypes
            .FirstOrDefaultAsync(x => x.FacilityTypeId == request.FacilityTypeId, cancellationToken);

        if (facilityType is null)
        {
            return FacilityResult.Failure("Facility type not found.");
        }

        var facility = new Facility
        {
            FacilityType = facilityType,
            Name = request.Name.Trim(),
            Address = request.Address?.Trim() ?? string.Empty,
            Latitude = request.Latitude,
            Longitude = request.Longitude
        };

        _dbContext.Facilities.Add(facility);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return FacilityResult.Success(Map(facility), "Facility created successfully.");
    }

    public async Task<FacilityResult> UpdateAsync(Guid facilityId, UpdateFacilityRequest request, CancellationToken cancellationToken = default)
    {
        var facility = await _dbContext.Facilities
            .Include(x => x.FacilityType)
            .FirstOrDefaultAsync(x => x.FacilityId == facilityId, cancellationToken);

        if (facility is null)
        {
            return FacilityResult.Failure("Facility not found.");
        }

        if ((request.Latitude is null) != (request.Longitude is null))
        {
            return FacilityResult.Failure("Latitude and Longitude must be provided together.");
        }

        var facilityType = await _dbContext.FacilityTypes
            .FirstOrDefaultAsync(x => x.FacilityTypeId == request.FacilityTypeId, cancellationToken);

        if (facilityType is null)
        {
            return FacilityResult.Failure("Facility type not found.");
        }

        facility.FacilityType = facilityType;
        facility.Name = request.Name.Trim();
        facility.Address = request.Address?.Trim() ?? string.Empty;
        facility.Latitude = request.Latitude;
        facility.Longitude = request.Longitude;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return FacilityResult.Success(Map(facility), "Facility updated successfully.");
    }

    public async Task<FacilityResult> DeleteAsync(Guid facilityId, CancellationToken cancellationToken = default)
    {
        var facility = await _dbContext.Facilities
            .Include(x => x.FacilityType)
            .FirstOrDefaultAsync(x => x.FacilityId == facilityId, cancellationToken);

        if (facility is null)
        {
            return FacilityResult.Failure("Facility not found.");
        }

        var isUsed = await _dbContext.PlaceFacilities
            .AnyAsync(x => x.FacilityId == facilityId, cancellationToken);

        if (isUsed)
        {
            return FacilityResult.Failure("Cannot delete this facility because it is assigned to one or more places.");
        }

        var dto = Map(facility);

        _dbContext.Facilities.Remove(facility);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return FacilityResult.Success(dto, "Facility deleted successfully.");
    }

    private static FacilityDto Map(Facility facility)
    {
        return new FacilityDto
        {
            FacilityId = facility.FacilityId,
            FacilityTypeId = facility.FacilityTypeId,
            FacilityTypeName = facility.FacilityType != null ? facility.FacilityType.Name : null,
            Name = facility.Name,
            Address = facility.Address,
            Latitude = facility.Latitude,
            Longitude = facility.Longitude
        };
    }
}