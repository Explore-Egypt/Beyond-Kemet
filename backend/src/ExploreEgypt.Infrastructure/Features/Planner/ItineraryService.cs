using ExploreEgypt.Application.Common.Results;
using ExploreEgypt.Application.Features.Planner.DTOs;
using ExploreEgypt.Application.Features.Planner.Interfaces;
using ExploreEgypt.Domain.Entities.Planner;
using ExploreEgypt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ExploreEgypt.Infrastructure.Features.Planner;

/// <summary>Stores traveler itineraries and generates plans from published places.</summary>
public class ItineraryService : IItineraryService
{
    private const int MaxDurationDays = 365;
    private const int MaxPlacesPerDayLimit = 10;
    private const int MaxNoteLength = 1000;

    private readonly ExploreEgyptDbContext _context;
    private readonly IAiTravelPlannerProvider _plannerProvider;

    /// <summary>Creates the service with the database context and the configured planner.</summary>
    /// <param name="context">Database context used for itineraries and places.</param>
    /// <param name="plannerProvider">Planner that turns candidate places into a day-by-day plan.</param>
    public ItineraryService(
        ExploreEgyptDbContext context,
        IAiTravelPlannerProvider plannerProvider)
    {
        _context = context;
        _plannerProvider = plannerProvider;
    }

    // =========================
    // Itineraries
    // =========================

    /// <inheritdoc />
    public async Task<Result<ItineraryDetailsDto>> CreateAsync(
        Guid userId,
        CreateItineraryRequest request,
        CancellationToken cancellationToken = default)
    {
        var items = request.Items ?? new List<CreateItineraryItemRequest>();

        var error = await ValidateItemsAsync(
            request.DurationDays, items, cancellationToken);

        if (error is not null)
        {
            return Result<ItineraryDetailsDto>.Failure(
                error, errorCode: ResultErrorCode.Validation);
        }

        var itinerary = new Itinerary
        {
            ItineraryId = Guid.NewGuid(),
            UserId = userId,
            Title = Trim(request.Title, 200),
            DurationDays = request.DurationDays,
            AreaPreference = Trim(request.AreaPreference, 200),
            Budget = request.Budget,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var item in items)
        {
            itinerary.Items.Add(new ItineraryItem
            {
                ItineraryItemId = Guid.NewGuid(),
                ItineraryId = itinerary.ItineraryId,
                PlaceId = item.PlaceId,
                DayNumber = item.DayNumber,
                ItemOrder = item.ItemOrder,
                Notes = Trim(item.Notes, MaxNoteLength)
            });
        }

        _context.Itineraries.Add(itinerary);
        await _context.SaveChangesAsync(cancellationToken);

        var details = await LoadDetailsAsync(
            itinerary.ItineraryId, cancellationToken);

        if (details is null)
        {
            return Result<ItineraryDetailsDto>.Failure(
                "The itinerary was saved but could not be loaded.");
        }

        return Result<ItineraryDetailsDto>.Success(
            details, "Itinerary created successfully.");
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<ItinerarySummaryDto>>> GetMyItinerariesAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        var itineraries = await _context.Itineraries
            .AsNoTracking()
            .Where(i => i.UserId == userId)
            .OrderByDescending(i => i.CreatedAt)
            .ThenBy(i => i.Title)
            .Select(i => new ItinerarySummaryDto
            {
                ItineraryId = i.ItineraryId,
                Title = i.Title,
                DurationDays = i.DurationDays,
                AreaPreference = i.AreaPreference,
                Budget = i.Budget,
                CreatedAt = i.CreatedAt,
                ItemCount = i.Items.Count,
                EstimatedEntryCost = i.Items
                    .SelectMany(item => item.Place.Fees)
                    .Where(fee => fee.IsActive &&
                        (fee.ValidFrom == null || fee.ValidFrom <= now) &&
                        (fee.ValidTo == null || fee.ValidTo >= now))
                    .Sum(fee => (decimal?)fee.Amount) ?? 0m
            })
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<ItinerarySummaryDto>>.Success(itineraries);
    }

    /// <inheritdoc />
    public async Task<Result<ItineraryDetailsDto>> GetByIdAsync(
        Guid userId,
        bool isAdmin,
        Guid itineraryId,
        CancellationToken cancellationToken = default)
    {
        var ownerId = await _context.Itineraries
            .AsNoTracking()
            .Where(i => i.ItineraryId == itineraryId)
            .Select(i => (Guid?)i.UserId)
            .FirstOrDefaultAsync(cancellationToken);

        if (ownerId is null)
        {
            return Result<ItineraryDetailsDto>.Failure(
                "Itinerary not found.", errorCode: ResultErrorCode.NotFound);
        }

        if (!isAdmin && ownerId.Value != userId)
        {
            return Result<ItineraryDetailsDto>.Failure(
                "This itinerary belongs to another traveler.",
                errorCode: ResultErrorCode.Forbidden);
        }

        var details = await LoadDetailsAsync(itineraryId, cancellationToken);

        if (details is null)
        {
            return Result<ItineraryDetailsDto>.Failure(
                "Itinerary not found.", errorCode: ResultErrorCode.NotFound);
        }

        return Result<ItineraryDetailsDto>.Success(details);
    }

    /// <inheritdoc />
    public async Task<Result<ItineraryDetailsDto>> UpdateAsync(
        Guid userId,
        Guid itineraryId,
        UpdateItineraryRequest request,
        CancellationToken cancellationToken = default)
    {
        var itinerary = await _context.Itineraries
            .Include(i => i.Items)
            .FirstOrDefaultAsync(i => i.ItineraryId == itineraryId,
                cancellationToken);

        if (itinerary is null)
        {
            return Result<ItineraryDetailsDto>.Failure(
                "Itinerary not found.", errorCode: ResultErrorCode.NotFound);
        }

        if (itinerary.UserId != userId)
        {
            return Result<ItineraryDetailsDto>.Failure(
                "You are not allowed to change this itinerary.",
                errorCode: ResultErrorCode.Forbidden);
        }

        var items = request.Items ?? new List<CreateItineraryItemRequest>();

        var error = await ValidateItemsAsync(
            request.DurationDays, items, cancellationToken);

        if (error is not null)
        {
            return Result<ItineraryDetailsDto>.Failure(
                error, errorCode: ResultErrorCode.Validation);
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        // Remove first and save, so the unique index on
        // (ItineraryId, DayNumber, ItemOrder) never sees a duplicate.
        _context.ItineraryItems.RemoveRange(itinerary.Items);
        await _context.SaveChangesAsync(cancellationToken);

        itinerary.Title = Trim(request.Title, 200);
        itinerary.DurationDays = request.DurationDays;
        itinerary.AreaPreference = Trim(request.AreaPreference, 200);
        itinerary.Budget = request.Budget;

        foreach (var item in items)
        {
            _context.ItineraryItems.Add(new ItineraryItem
            {
                ItineraryItemId = Guid.NewGuid(),
                ItineraryId = itinerary.ItineraryId,
                PlaceId = item.PlaceId,
                DayNumber = item.DayNumber,
                ItemOrder = item.ItemOrder,
                Notes = Trim(item.Notes, MaxNoteLength)
            });
        }

        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var details = await LoadDetailsAsync(itineraryId, cancellationToken);

        if (details is null)
        {
            return Result<ItineraryDetailsDto>.Failure(
                "The itinerary was saved but could not be loaded.");
        }

        return Result<ItineraryDetailsDto>.Success(
            details, "Itinerary updated successfully.");
    }

    /// <inheritdoc />
    public async Task<Result<Guid>> DeleteAsync(
        Guid userId,
        Guid itineraryId,
        CancellationToken cancellationToken = default)
    {
        var itinerary = await _context.Itineraries
            .Include(i => i.Items)
            .FirstOrDefaultAsync(i => i.ItineraryId == itineraryId,
                cancellationToken);

        if (itinerary is null)
        {
            return Result<Guid>.Failure(
                "Itinerary not found.", errorCode: ResultErrorCode.NotFound);
        }

        if (itinerary.UserId != userId)
        {
            return Result<Guid>.Failure(
                "You are not allowed to delete this itinerary.",
                errorCode: ResultErrorCode.Forbidden);
        }

        _context.Itineraries.Remove(itinerary);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(
            itineraryId, "Itinerary deleted successfully.");
    }

    // =========================
    // AI generation
    // =========================

    /// <inheritdoc />
    public async Task<Result<GeneratedItineraryDto>> GenerateAsync(
        Guid userId,
        GenerateItineraryRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.DurationDays < 1 || request.DurationDays > MaxDurationDays)
        {
            return Result<GeneratedItineraryDto>.Failure(
                $"Duration must be between 1 and {MaxDurationDays} days.");
        }

        if (request.MaxPlacesPerDay < 1 ||
            request.MaxPlacesPerDay > MaxPlacesPerDayLimit)
        {
            return Result<GeneratedItineraryDto>.Failure(
                $"Places per day must be between 1 and {MaxPlacesPerDayLimit}.");
        }

        if (request.Budget is < 0m)
        {
            return Result<GeneratedItineraryDto>.Failure(
                "Budget cannot be negative.");
        }

        var areaPreference = Trim(request.AreaPreference, 200);

        if (request.GovernorateId is int governorateId)
        {
            var governorateName = await _context.Governorates
                .Where(g => g.GovernorateId == governorateId)
                .Select(g => g.Name)
                .FirstOrDefaultAsync(cancellationToken);

            if (governorateName is null)
            {
                return Result<GeneratedItineraryDto>.Failure(
                    "Governorate not found.");
            }

            if (areaPreference.Length == 0)
                areaPreference = governorateName;
        }

        if (request.CategoryId is int categoryId)
        {
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.CategoryId == categoryId, cancellationToken);

            if (!categoryExists)
            {
                return Result<GeneratedItineraryDto>.Failure(
                    "Category not found.");
            }
        }

        var candidates = await LoadCandidatesAsync(request, cancellationToken);

        if (candidates.Count == 0)
        {
            return Result<GeneratedItineraryDto>.Failure(
                "No published places match these filters yet. Add published " +
                "places for this governorate or category first.");
        }

        var planResult = await _plannerProvider.BuildPlanAsync(
            new AiItineraryPlanRequest
            {
                Title = Trim(request.Title, 200),
                DurationDays = request.DurationDays,
                MaxPlacesPerDay = request.MaxPlacesPerDay,
                AreaPreference = areaPreference,
                Budget = request.Budget,
                Candidates = candidates
            },
            cancellationToken);

        if (!planResult.Succeeded || planResult.Data is null)
        {
            return Result<GeneratedItineraryDto>.Failure(planResult.Message);
        }

        var plan = planResult.Data;

        var planTitle = Trim(plan.Title, 200);

        var itinerary = new Itinerary
        {
            ItineraryId = Guid.NewGuid(),
            UserId = userId,
            Title = planTitle.Length > 0
                ? planTitle
                : $"Trip plan - {request.DurationDays} days",
            DurationDays = request.DurationDays,
            AreaPreference = areaPreference.Length > 0
                ? Trim(areaPreference, 200)
                : "Anywhere in Egypt",
            Budget = request.Budget,
            CreatedAt = DateTime.UtcNow
        };

        var allowedPlaceIds = candidates
            .Select(c => c.PlaceId)
            .ToHashSet();

        itinerary.Items = BuildItemsFromPlan(
            plan, itinerary.ItineraryId, allowedPlaceIds, request.DurationDays);

        if (itinerary.Items.Count == 0)
        {
            return Result<GeneratedItineraryDto>.Failure(
                "The planner could not build a plan from the available places.");
        }

        _context.Itineraries.Add(itinerary);
        await _context.SaveChangesAsync(cancellationToken);

        var details = await LoadDetailsAsync(
            itinerary.ItineraryId, cancellationToken);

        if (details is null)
        {
            return Result<GeneratedItineraryDto>.Failure(
                "The itinerary was saved but could not be loaded.");
        }

        return Result<GeneratedItineraryDto>.Success(
            new GeneratedItineraryDto
            {
                Itinerary = details,
                Provider = _plannerProvider.ProviderName,
                PlanNotes = plan.Notes
            },
            "Itinerary generated successfully.");
    }

    // =========================
    // Private Helpers
    // =========================

    private async Task<string?> ValidateItemsAsync(
        int durationDays,
        List<CreateItineraryItemRequest> items,
        CancellationToken cancellationToken)
    {
        if (durationDays < 1 || durationDays > MaxDurationDays)
            return $"Duration must be between 1 and {MaxDurationDays} days.";

        foreach (var item in items)
        {
            if (item.DayNumber < 1 || item.DayNumber > durationDays)
            {
                return $"Day {item.DayNumber} is outside the itinerary " +
                       $"duration of {durationDays} day(s).";
            }

            if (item.ItemOrder < 1)
                return "Item order must start at 1.";
        }

        if (items.GroupBy(i => new { i.DayNumber, i.ItemOrder })
                 .Any(group => group.Count() > 1))
        {
            return "Two items cannot share the same day and order.";
        }

        if (items.GroupBy(i => i.PlaceId).Any(group => group.Count() > 1))
            return "The same place cannot appear twice in one itinerary.";

        var placeIds = items
            .Select(i => i.PlaceId)
            .Distinct()
            .ToList();

        if (placeIds.Count == 0)
            return null;

        var availablePlaceIds = await _context.Places
            .Where(p => p.IsPublished && placeIds.Contains(p.PlaceId))
            .Select(p => p.PlaceId)
            .ToListAsync(cancellationToken);

        var missing = placeIds.Except(availablePlaceIds).ToList();

        if (missing.Count > 0)
        {
            return "These places are not published or do not exist: " +
                   string.Join(", ", missing);
        }

        return null;
    }

    private async Task<List<AiPlaceCandidate>> LoadCandidatesAsync(
        GenerateItineraryRequest request,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        var query = _context.Places
            .AsNoTracking()
            .Where(p => p.IsPublished);

        if (request.GovernorateId is int governorateId)
            query = query.Where(p => p.GovernorateId == governorateId);

        if (request.CategoryId is int categoryId)
            query = query.Where(p => p.CategoryId == categoryId);

        if (!request.IncludeHiddenGems)
            query = query.Where(p => !p.IsHiddenGem);

        return await query
            .OrderBy(p => p.Name)
            .Select(p => new AiPlaceCandidate
            {
                PlaceId = p.PlaceId,
                Name = p.Name,
                Description = p.Description,
                GovernorateName = p.Governorate.Name,
                CategoryName = p.Category.Name,
                IsHiddenGem = p.IsHiddenGem,
                Latitude = p.Latitude,
                Longitude = p.Longitude,
                EntryCost = p.Fees
                    .Where(fee => fee.IsActive &&
                        (fee.ValidFrom == null || fee.ValidFrom <= now) &&
                        (fee.ValidTo == null || fee.ValidTo >= now))
                    .Sum(fee => (decimal?)fee.Amount) ?? 0m
            })
            .ToListAsync(cancellationToken);
    }

    private async Task<ItineraryDetailsDto?> LoadDetailsAsync(
        Guid itineraryId,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        var itinerary = await _context.Itineraries
            .AsNoTracking()
            .Where(i => i.ItineraryId == itineraryId)
            .Select(i => new ItineraryDetailsDto
            {
                ItineraryId = i.ItineraryId,
                UserId = i.UserId,
                Title = i.Title,
                DurationDays = i.DurationDays,
                AreaPreference = i.AreaPreference,
                Budget = i.Budget,
                CreatedAt = i.CreatedAt,
                Items = i.Items
                    .OrderBy(item => item.DayNumber)
                    .ThenBy(item => item.ItemOrder)
                    .Select(item => new ItineraryItemDto
                    {
                        ItineraryItemId = item.ItineraryItemId,
                        PlaceId = item.PlaceId,
                        PlaceName = item.Place.Name,
                        GovernorateName = item.Place.Governorate.Name,
                        CategoryName = item.Place.Category.Name,
                        DayNumber = item.DayNumber,
                        ItemOrder = item.ItemOrder,
                        Notes = item.Notes,
                        EntryCost = item.Place.Fees
                            .Where(fee => fee.IsActive &&
                                (fee.ValidFrom == null || fee.ValidFrom <= now) &&
                                (fee.ValidTo == null || fee.ValidTo >= now))
                            .Sum(fee => (decimal?)fee.Amount) ?? 0m
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (itinerary is null)
            return null;

        var includedPlaceIds = itinerary.Items.Select(item => item.PlaceId).ToHashSet();
        var nearbyCandidates = await _context.Places
            .AsNoTracking()
            .Where(place => place.IsPublished && !includedPlaceIds.Contains(place.PlaceId))
            .Select(place => new
            {
                place.PlaceId,
                place.Name,
                GovernorateName = place.Governorate.Name,
                CategoryName = place.Category.Name,
                place.Latitude,
                place.Longitude,
                EntryCost = place.Fees
                    .Where(fee => fee.IsActive &&
                        (fee.ValidFrom == null || fee.ValidFrom <= now) &&
                        (fee.ValidTo == null || fee.ValidTo >= now))
                    .Sum(fee => (decimal?)fee.Amount) ?? 0m
            })
            .ToListAsync(cancellationToken);

        var itineraryCoordinates = await _context.Places.AsNoTracking()
            .Where(place => includedPlaceIds.Contains(place.PlaceId))
            .Select(place => new { place.PlaceId, place.Latitude, place.Longitude })
            .ToDictionaryAsync(place => place.PlaceId, cancellationToken);

        foreach (var item in itinerary.Items)
        {
            if (!itineraryCoordinates.TryGetValue(item.PlaceId, out var currentCoordinates)) continue;

            item.NearbyPlaces = nearbyCandidates
                .Select(place => new NearbyItineraryPlaceDto
                {
                    PlaceId = place.PlaceId,
                    PlaceName = place.Name,
                    GovernorateName = place.GovernorateName,
                    CategoryName = place.CategoryName,
                    DistanceKm = (decimal)DistanceKm(
                        (double)currentCoordinates.Latitude,
                        (double)currentCoordinates.Longitude,
                        (double)place.Latitude,
                        (double)place.Longitude),
                    EntryCost = place.EntryCost
                })
                .Where(place => place.DistanceKm <= 50m)
                .OrderBy(place => place.DistanceKm)
                .Take(3)
                .ToList();
        }

        itinerary.EstimatedEntryCost =
            itinerary.Items.Sum(item => item.EntryCost);

        return itinerary;
    }

    private static double DistanceKm(double latitude1, double longitude1, double latitude2, double longitude2)
    {
        const double earthRadiusKm = 6371d;
        var latitudeDelta = DegreesToRadians(latitude2 - latitude1);
        var longitudeDelta = DegreesToRadians(longitude2 - longitude1);
        var a = Math.Pow(Math.Sin(latitudeDelta / 2), 2) +
                Math.Cos(DegreesToRadians(latitude1)) * Math.Cos(DegreesToRadians(latitude2)) *
                Math.Pow(Math.Sin(longitudeDelta / 2), 2);
        return earthRadiusKm * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }

    private static double DegreesToRadians(double degrees) => degrees * Math.PI / 180d;

    // Re-checks a plan before it is saved: an AI provider may return places
    // that were not offered, duplicate places, or out-of-range days.
    private static List<ItineraryItem> BuildItemsFromPlan(
        AiItineraryPlan plan,
        Guid itineraryId,
        HashSet<Guid> allowedPlaceIds,
        int durationDays)
    {
        var items = new List<ItineraryItem>();
        var usedPlaceIds = new HashSet<Guid>();
        var lastOrderPerDay = new Dictionary<int, int>();

        foreach (var planItem in plan.Items)
        {
            if (!allowedPlaceIds.Contains(planItem.PlaceId))
                continue;

            if (!usedPlaceIds.Add(planItem.PlaceId))
                continue;

            var dayNumber = Math.Clamp(planItem.DayNumber, 1, durationDays);

            lastOrderPerDay.TryGetValue(dayNumber, out var lastOrder);
            lastOrder++;

            items.Add(new ItineraryItem
            {
                ItineraryItemId = Guid.NewGuid(),
                ItineraryId = itineraryId,
                PlaceId = planItem.PlaceId,
                DayNumber = dayNumber,
                ItemOrder = lastOrder,
                Notes = Trim(planItem.Notes, MaxNoteLength)
            });

            lastOrderPerDay[dayNumber] = lastOrder;
        }

        return items;
    }

    private static string Trim(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        var trimmed = value.Trim();

        return trimmed.Length > maxLength
            ? trimmed[..maxLength]
            : trimmed;
    }
}
