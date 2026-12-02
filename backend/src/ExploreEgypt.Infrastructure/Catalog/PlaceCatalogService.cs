using ExploreEgypt.Application.Features.Places.DTOs;
using ExploreEgypt.Application.Features.Places.Interfaces;
using ExploreEgypt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ExploreEgypt.Infrastructure.Catalog;

public sealed class PlaceCatalogService : IPlaceCatalogService
{
    private readonly ExploreEgyptDbContext _dbContext;

    public PlaceCatalogService(ExploreEgyptDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<GovernorateLookupResponse>>
        GetGovernoratesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Governorates
            .AsNoTracking()
            .OrderBy(governorate => governorate.Name)
            .ThenBy(governorate => governorate.GovernorateId)
            .Select(governorate => new GovernorateLookupResponse
            {
                GovernorateId = governorate.GovernorateId,
                Name = governorate.Name
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CategoryLookupResponse>>
        GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Categories
            .AsNoTracking()
            .OrderBy(category => category.Name)
            .ThenBy(category => category.CategoryId)
            .Select(category => new CategoryLookupResponse
            {
                CategoryId = category.CategoryId,
                ParentCategoryId = category.ParentCategoryId,
                Name = category.Name
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<PlaceSearchPageResponse> SearchPublishedPlacesAsync(
        string? search,
        int? governorateId,
        int? categoryId,
        bool? isHiddenGem,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Places
            .AsNoTracking()
            .Where(place => place.IsPublished);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchTerm = search.Trim();
            query = query.Where(place =>
                place.Name.Contains(searchTerm) ||
                place.Description.Contains(searchTerm) ||
                place.Address.Contains(searchTerm));
        }

        if (governorateId.HasValue)
        {
            query = query.Where(place =>
                place.GovernorateId == governorateId.Value);
        }

        if (categoryId.HasValue)
        {
            query = query.Where(place =>
                place.CategoryId == categoryId.Value);
        }

        if (isHiddenGem.HasValue)
        {
            query = query.Where(place =>
                place.IsHiddenGem == isHiddenGem.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(place => place.Name)
            .ThenBy(place => place.PlaceId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(place => new PlaceListItemResponse
            {
                PlaceId = place.PlaceId,
                Name = place.Name,
                Description = place.Description,
                Address = place.Address,
                GovernorateName = place.Governorate.Name,
                CategoryName = place.Category.Name,
                IsHiddenGem = place.IsHiddenGem,
                PrimaryImageUrl = place.Images
                    .Where(image => image.IsPrimary)
                    .Select(image => image.ImageUrl)
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        return new PlaceSearchPageResponse
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public Task<PlaceDetailsResponse?> GetPublishedPlaceByIdAsync(
        Guid placeId,
        CancellationToken cancellationToken = default)
    {
        var today = DateTime.UtcNow.Date;

        return _dbContext.Places
            .AsNoTracking()
            .Where(place => place.PlaceId == placeId && place.IsPublished)
            .Select(place => new PlaceDetailsResponse
            {
                PlaceId = place.PlaceId,
                Name = place.Name,
                Description = place.Description,
                Address = place.Address,
                Latitude = place.Latitude,
                Longitude = place.Longitude,
                GovernorateName = place.Governorate.Name,
                CategoryName = place.Category.Name,
                IsHiddenGem = place.IsHiddenGem,
                Images = place.Images
                    .OrderBy(image => image.DisplayOrder)
                    .Select(image => new PlaceImageResponse
                    {
                        ImageUrl = image.ImageUrl,
                        AltText = image.AltText,
                        IsPrimary = image.IsPrimary,
                        DisplayOrder = image.DisplayOrder
                    })
                    .ToList(),
                Fees = place.Fees
                    .Where(fee => fee.IsActive &&
                        (!fee.ValidFrom.HasValue || fee.ValidFrom.Value <= today) &&
                        (!fee.ValidTo.HasValue || fee.ValidTo.Value >= today))
                    .Select(fee => new PlaceFeeResponse
                    {
                        FeeName = fee.FeeName,
                        Amount = fee.Amount,
                        Currency = fee.Currency,
                        ValidFrom = fee.ValidFrom,
                        ValidTo = fee.ValidTo
                    })
                    .ToList(),
                NearbyFacilities = place.PlaceFacilities
                    .Select(placeFacility => new NearbyFacilityResponse
                    {
                        Name = placeFacility.Facility.Name,
                        FacilityType = placeFacility.Facility.FacilityType.Name,
                        DistanceKm = placeFacility.DistanceKm
                    })
                    .ToList()
            })
            .SingleOrDefaultAsync(cancellationToken);
    }
}
