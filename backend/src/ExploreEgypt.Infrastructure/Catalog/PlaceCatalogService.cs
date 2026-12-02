using ExploreEgypt.Application.Features.Places.DTOs;
using ExploreEgypt.Application.Features.Places.Interfaces;
using ExploreEgypt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ExploreEgypt.Infrastructure.Catalog;

/// <summary>Queries the catalog entities used by public place endpoints.</summary>
public sealed class PlaceCatalogService : IPlaceCatalogService
{
    private readonly ExploreEgyptDbContext _dbContext;

    /// <summary>Creates the service with the application database context.</summary>
    /// <param name="dbContext">Database context used for catalog queries.</param>
    public PlaceCatalogService(ExploreEgyptDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>Returns governorates ordered by name and identifier.</summary>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>A read-only list of governorate lookup values.</returns>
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

    /// <summary>Returns categories ordered by name and identifier.</summary>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>A read-only list of category lookup values.</returns>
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

    /// <summary>Searches only published places and applies optional filters.</summary>
    /// <param name="search">Text to match against place names, descriptions, or addresses.</param>
    /// <param name="governorateId">Optional governorate identifier.</param>
    /// <param name="categoryId">Optional category identifier.</param>
    /// <param name="isHiddenGem">Optional hidden-gem filter.</param>
    /// <param name="page">One-based page number.</param>
    /// <param name="pageSize">Number of results requested for the page.</param>
    /// <param name="cancellationToken">Token used to cancel database queries.</param>
    /// <returns>A page of matching places and pagination metadata.</returns>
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

    /// <summary>Gets a published place with its images, current fees, and nearby facilities.</summary>
    /// <param name="placeId">Unique identifier of the place.</param>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>The place details, or <see langword="null"/> when not found or unpublished.</returns>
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

    /// <summary>Creates a place draft after validating its governorate and category.</summary>
    /// <param name="request">The place information to save.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The new place identifier, or <see langword="null"/> if a lookup is missing.</returns>
    public async Task<CreatePlaceResponse?> CreatePlaceAsync(
        CreatePlaceRequest request,
        CancellationToken cancellationToken = default)
    {
        var governorateExists = await _dbContext.Governorates
            .AnyAsync(x => x.GovernorateId == request.GovernorateId, cancellationToken);
        var categoryExists = await _dbContext.Categories
            .AnyAsync(x => x.CategoryId == request.CategoryId, cancellationToken);

        if (!governorateExists || !categoryExists)
        {
            return null;
        }

        var place = new ExploreEgypt.Domain.Entities.Catalog.Place
        {
            PlaceId = Guid.NewGuid(),
            GovernorateId = request.GovernorateId,
            CategoryId = request.CategoryId,
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            Address = request.Address.Trim(),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            IsHiddenGem = request.IsHiddenGem,
            IsPublished = false
        };

        _dbContext.Places.Add(place);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new CreatePlaceResponse
        {
            PlaceId = place.PlaceId,
            IsPublished = place.IsPublished
        };
    }
}
