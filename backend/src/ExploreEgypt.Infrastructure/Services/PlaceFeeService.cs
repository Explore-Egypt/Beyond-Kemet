using ExploreEgypt.Application.Features.PlaceFees.DTOs;
using ExploreEgypt.Application.Features.PlaceFees.Interfaces;
using ExploreEgypt.Domain.Entities.Catalog;
using ExploreEgypt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using ExploreEgypt.Application.Common.Results;

namespace ExploreEgypt.Infrastructure.Services;

public class PlaceFeeService : IPlaceFeeService
{
    private readonly ExploreEgyptDbContext _dbContext;

    public PlaceFeeService(ExploreEgyptDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<PlaceFeeDto>> GetByPlaceAsync(Guid placeId, CancellationToken cancellationToken = default)
    {
        var fees = await _dbContext.PlaceFees
            .AsNoTracking()
            .Include(x => x.Place)
            .Where(x => x.PlaceId == placeId)
            .OrderBy(x => x.FeeName)
            .ToListAsync(cancellationToken);

        return fees.Select(Map).ToList();
    }

    public async Task<PlaceFeeDto?> GetByIdAsync(Guid placeFeeId, CancellationToken cancellationToken = default)
    {
        var fee = await _dbContext.PlaceFees
            .AsNoTracking()
            .Include(x => x.Place)
            .FirstOrDefaultAsync(x => x.PlaceFeeId == placeFeeId, cancellationToken);

        return fee is null ? null : Map(fee);
    }

    public async Task<Result<PlaceFeeDto>> CreateAsync(CreatePlaceFeeRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Amount < 0)
        {
            return Result<PlaceFeeDto>.Failure(
                "Amount cannot be negative.",
                errorCode: ResultErrorCode.Validation);
        }

        if (request.ValidFrom.HasValue && request.ValidTo.HasValue && request.ValidTo.Value < request.ValidFrom.Value)
        {
            return Result<PlaceFeeDto>.Failure(
                "ValidTo must be on or after ValidFrom.",
                errorCode: ResultErrorCode.Validation);
        }

        var place = await _dbContext.Places
            .FirstOrDefaultAsync(x => x.PlaceId == request.PlaceId, cancellationToken);

        if (place is null)
        {
            return Result<PlaceFeeDto>.Failure(
                "Place not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        var fee = new PlaceFee
        {
            Place = place,
            FeeName = request.FeeName.Trim(),
            Amount = request.Amount,
            Currency = request.Currency.Trim().ToUpperInvariant(),
            ValidFrom = request.ValidFrom,
            ValidTo = request.ValidTo,
            IsActive = request.IsActive
        };

        _dbContext.PlaceFees.Add(fee);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<PlaceFeeDto>.Success(Map(fee), "Place fee created successfully.");
    }

    public async Task<Result<PlaceFeeDto>> UpdateAsync(Guid placeFeeId, UpdatePlaceFeeRequest request, CancellationToken cancellationToken = default)
    {
        var fee = await _dbContext.PlaceFees
            .Include(x => x.Place)
            .FirstOrDefaultAsync(x => x.PlaceFeeId == placeFeeId, cancellationToken);

        if (fee is null)
        {
            return Result<PlaceFeeDto>.Failure(
                "Place fee not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        if (request.Amount < 0)
        {
            return Result<PlaceFeeDto>.Failure(
                "Amount cannot be negative.",
                errorCode: ResultErrorCode.Validation);
        }

        if (request.ValidFrom.HasValue && request.ValidTo.HasValue && request.ValidTo.Value < request.ValidFrom.Value)
        {
            return Result<PlaceFeeDto>.Failure(
                "ValidTo must be on or after ValidFrom.",
                errorCode: ResultErrorCode.Validation);
        }

        fee.FeeName = request.FeeName.Trim();
        fee.Amount = request.Amount;
        fee.Currency = request.Currency.Trim().ToUpperInvariant();
        fee.ValidFrom = request.ValidFrom;
        fee.ValidTo = request.ValidTo;
        fee.IsActive = request.IsActive;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<PlaceFeeDto>.Success(Map(fee), "Place fee updated successfully.");
    }
    public async Task<Result<PlaceFeeDto>> DeleteAsync(Guid placeFeeId, CancellationToken cancellationToken = default)
    {
        var fee = await _dbContext.PlaceFees
            .Include(x => x.Place)
            .FirstOrDefaultAsync(x => x.PlaceFeeId == placeFeeId, cancellationToken);

        if (fee is null)
        {
            return Result<PlaceFeeDto>.Failure(
                "Place fee not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        var dto = Map(fee);

        _dbContext.PlaceFees.Remove(fee);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<PlaceFeeDto>.Success(dto, "Place fee deleted successfully.");
    }
    private static PlaceFeeDto Map(PlaceFee fee)
    {
        return new PlaceFeeDto
        {
            PlaceFeeId = fee.PlaceFeeId,
            PlaceId = fee.PlaceId,
            PlaceName = fee.Place != null ? fee.Place.Name : null,
            FeeName = fee.FeeName,
            Amount = fee.Amount,
            Currency = fee.Currency,
            ValidFrom = fee.ValidFrom,
            ValidTo = fee.ValidTo,
            IsActive = fee.IsActive
        };
    }
}