using ExploreEgypt.Application.Features.Facilities.DTOs;
using ExploreEgypt.Application.Features.Facilities.Interfaces;
using ExploreEgypt.Domain.Entities.Catalog;
using ExploreEgypt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using ExploreEgypt.Application.Common.Results;

namespace ExploreEgypt.Infrastructure.Services;

public class FacilityTypeService : IFacilityTypeService
{
    private readonly ExploreEgyptDbContext _dbContext;

    public FacilityTypeService(ExploreEgyptDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<FacilityTypeDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var facilityTypes = await _dbContext.FacilityTypes
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

        return facilityTypes.Select(Map).ToList();
    }

    public async Task<FacilityTypeDto?> GetByIdAsync(int facilityTypeId, CancellationToken cancellationToken = default)
    {
        var facilityType = await _dbContext.FacilityTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.FacilityTypeId == facilityTypeId, cancellationToken);

        return facilityType is null ? null : Map(facilityType);
    }

    public async Task<Result<FacilityTypeDto>> CreateAsync(CreateFacilityTypeRequest request, CancellationToken cancellationToken = default)
    {
        var name = request.Name.Trim();

        var nameExists = await _dbContext.FacilityTypes
            .AnyAsync(x => x.Name == name, cancellationToken);

        if (nameExists)
        {
            return Result<FacilityTypeDto>.Failure(
                "A facility type with the same name already exists.",
                errorCode: ResultErrorCode.Conflict);
        }

        var facilityType = new FacilityType
        {
            Name = name,
            Description = request.Description?.Trim() ?? string.Empty
        };

        _dbContext.FacilityTypes.Add(facilityType);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<FacilityTypeDto>.Success(Map(facilityType), "Facility type created successfully.");
    }

    public async Task<Result<FacilityTypeDto>> UpdateAsync(int facilityTypeId, UpdateFacilityTypeRequest request, CancellationToken cancellationToken = default)
    {
        var facilityType = await _dbContext.FacilityTypes
            .FirstOrDefaultAsync(x => x.FacilityTypeId == facilityTypeId, cancellationToken);

        if (facilityType is null)
        {
            return Result<FacilityTypeDto>.Failure(
                "Facility type not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        var name = request.Name.Trim();

        var nameExists = await _dbContext.FacilityTypes
            .AnyAsync(x => x.FacilityTypeId != facilityTypeId && x.Name == name, cancellationToken);

        if (nameExists)
        {
            return Result<FacilityTypeDto>.Failure(
                "A facility type with the same name already exists.",
                errorCode: ResultErrorCode.Conflict);
        }

        facilityType.Name = name;

        facilityType.Description = request.Description?.Trim() ?? string.Empty;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<FacilityTypeDto>.Success(Map(facilityType), "Facility type updated successfully.");
    }

    public async Task<Result<FacilityTypeDto>> DeleteAsync(int facilityTypeId, CancellationToken cancellationToken = default)
    {
        var facilityType = await _dbContext.FacilityTypes
            .FirstOrDefaultAsync(x => x.FacilityTypeId == facilityTypeId, cancellationToken);

        if (facilityType is null)
        {
            return Result<FacilityTypeDto>.Failure(
                "Facility type not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        var isUsed = await _dbContext.Facilities
            .AnyAsync(x => x.FacilityTypeId == facilityTypeId, cancellationToken);

        if (isUsed)
        {
            return Result<FacilityTypeDto>.Failure(
                "Cannot delete this facility type because it is used by one or more facilities.",
                errorCode: ResultErrorCode.Conflict);
        }

        var dto = Map(facilityType);

        _dbContext.FacilityTypes.Remove(facilityType);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<FacilityTypeDto>.Success(dto, "Facility type deleted successfully.");
    }
    private static FacilityTypeDto Map(FacilityType facilityType)
    {
        return new FacilityTypeDto
        {
            FacilityTypeId = facilityType.FacilityTypeId,
            Name = facilityType.Name,
            Description = facilityType.Description
        };
    }
}