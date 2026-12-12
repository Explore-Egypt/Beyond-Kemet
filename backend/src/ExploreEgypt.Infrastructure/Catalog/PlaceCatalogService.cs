using ExploreEgypt.Application.Features.Places.DTOs;
using ExploreEgypt.Application.Features.Places.Interfaces;
using ExploreEgypt.Domain.Entities.Catalog;
using ExploreEgypt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using ExploreEgypt.Application.Common.Results;

namespace ExploreEgypt.Infrastructure.Catalog;

/// <summary>Queries and updates the catalog entities used by place endpoints.</summary>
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

    /// <summary>Creates a governorate unless its name is already in use.</summary>
    /// <param name="request">The governorate name and description.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created governorate, or a failure result if the name exists.</returns>
    public async Task<Result<GovernorateResponse>> CreateGovernorateAsync(
        GovernorateRequest request,
        CancellationToken cancellationToken = default)
    {
        var name = request.Name.Trim();

        var nameExists = await _dbContext.Governorates
            .AnyAsync(governorate => governorate.Name == name, cancellationToken);

        if (nameExists)
        {
            return Result<GovernorateResponse>.Failure(
                "A governorate with this name already exists.",
                errorCode: ResultErrorCode.Conflict);
        }

        var governorate = new Governorate
        {
            Name = name,
            Description = request.Description.Trim()
        };

        _dbContext.Governorates.Add(governorate);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<GovernorateResponse>.Success(
            new GovernorateResponse
            {
                GovernorateId = governorate.GovernorateId,
                Name = governorate.Name,
                Description = governorate.Description
            },
            "Governorate created successfully.");
    }

    /// <summary>Updates a governorate's name and description.</summary>
    /// <param name="governorateId">Identifier of the governorate to update.</param>
    /// <param name="request">Replacement governorate name and description.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    public async Task<Result<bool>> UpdateGovernorateAsync(
        int governorateId,
        GovernorateRequest request,
        CancellationToken cancellationToken = default)
    {
        var governorate = await _dbContext.Governorates
            .SingleOrDefaultAsync(
                item => item.GovernorateId == governorateId,
                cancellationToken);

        if (governorate is null)
        {
            return Result<bool>.Failure(
                "Governorate not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        var name = request.Name.Trim();

        var duplicateNameExists = await _dbContext.Governorates
            .AnyAsync(item => item.GovernorateId != governorateId && item.Name == name,
                cancellationToken);

        if (duplicateNameExists)
        {
            return Result<bool>.Failure(
                "A governorate with this name already exists.",
                errorCode: ResultErrorCode.Conflict);
        }

        governorate.Name = name;
        governorate.Description = request.Description.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true, "Governorate updated successfully.");
    }

    /// <summary>Deletes a governorate that is not referenced by places.</summary>
    /// <param name="governorateId">Identifier of the governorate to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the delete operation.</returns>
    public async Task<Result<bool>> DeleteGovernorateAsync(
        int governorateId,
        CancellationToken cancellationToken = default)
    {
        var governorate = await _dbContext.Governorates
            .SingleOrDefaultAsync(
                item => item.GovernorateId == governorateId,
                cancellationToken);

        if (governorate is null)
        {
            return Result<bool>.Failure(
                "Governorate not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        var hasPlaces = await _dbContext.Places
            .AnyAsync(place => place.GovernorateId == governorateId, cancellationToken);

        if (hasPlaces)
        {
            return Result<bool>.Failure(
                "The governorate cannot be deleted while places use it.",
                errorCode: ResultErrorCode.Conflict);
        }

        _dbContext.Governorates.Remove(governorate);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true, "Governorate deleted successfully.");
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

    /// <summary>Creates a category and validates its optional parent category.</summary>
    /// <param name="request">The category name, description, and optional parent identifier.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created category, or a failure result if the parent is invalid.</returns>
    public async Task<Result<CategoryManagementResponse>> CreateCategoryAsync(
        CategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.ParentCategoryId.HasValue)
        {
            var parentExists = await _dbContext.Categories
                .AnyAsync(
                    category => category.CategoryId == request.ParentCategoryId.Value,
                    cancellationToken);

            if (!parentExists)
            {
                return Result<CategoryManagementResponse>.Failure(
                    "ParentCategoryId does not refer to an existing category.",
                    errorCode: ResultErrorCode.NotFound);
            }
        }

        var category = new Category
        {
            ParentCategoryId = request.ParentCategoryId,
            Name = request.Name.Trim(),
            Description = request.Description.Trim()
        };

        _dbContext.Categories.Add(category);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<CategoryManagementResponse>.Success(
            new CategoryManagementResponse
            {
                CategoryId = category.CategoryId,
                ParentCategoryId = category.ParentCategoryId,
                Name = category.Name,
                Description = category.Description
            },
            "Category created successfully.");
    }

    /// <summary>Updates a category and prevents invalid or cyclic parent relationships.</summary>
    /// <param name="categoryId">Identifier of the category to update.</param>
    /// <param name="request">Replacement category name, description, and parent identifier.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    public async Task<Result<bool>> UpdateCategoryAsync(
        int categoryId,
        CategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        var category = await _dbContext.Categories
            .SingleOrDefaultAsync(item => item.CategoryId == categoryId, cancellationToken);

        if (category is null)
        {
            return Result<bool>.Failure(
                "Category not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        if (request.ParentCategoryId.HasValue)
        {
            var parentCategories = await _dbContext.Categories
                .AsNoTracking()
                .ToDictionaryAsync(
                    item => item.CategoryId,
                    item => item.ParentCategoryId,
                    cancellationToken);

            var ancestorId = request.ParentCategoryId;

            var visitedAncestorIds = new HashSet<int>();

            while (ancestorId.HasValue)
            {
                if (ancestorId.Value == categoryId ||
                    !visitedAncestorIds.Add(ancestorId.Value) ||
                    !parentCategories.TryGetValue(ancestorId.Value, out var nextAncestorId))
                {
                    return Result<bool>.Failure(
                        "ParentCategoryId is missing or creates a category cycle.",
                        errorCode: ResultErrorCode.Validation);
                }

                ancestorId = nextAncestorId;
            }
        }

        category.ParentCategoryId = request.ParentCategoryId;

        category.Name = request.Name.Trim();

        category.Description = request.Description.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true, "Category updated successfully.");
    }

    /// <summary>Deletes a category that has no places or child categories.</summary>
    /// <param name="categoryId">Identifier of the category to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the delete operation.</returns>
    public async Task<Result<bool>> DeleteCategoryAsync(
        int categoryId,
        CancellationToken cancellationToken = default)
    {
        var category = await _dbContext.Categories
            .SingleOrDefaultAsync(item => item.CategoryId == categoryId, cancellationToken);

        if (category is null)
        {
            return Result<bool>.Failure(
                "Category not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        var isInUse = await _dbContext.Places
            .AnyAsync(place => place.CategoryId == categoryId, cancellationToken) ||
            await _dbContext.Categories
                .AnyAsync(child => child.ParentCategoryId == categoryId, cancellationToken);

        if (isInUse)
        {
            return Result<bool>.Failure(
                "The category cannot be deleted while places or child categories use it.",
                errorCode: ResultErrorCode.Conflict);
        }

        _dbContext.Categories.Remove(category);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true, "Category deleted successfully.");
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

    /// <summary>Searches all places for administrator management, including drafts.</summary>
    /// <param name="search">Optional text filter for place names, descriptions, and addresses.</param>
    /// <param name="governorateId">Optional governorate filter.</param>
    /// <param name="categoryId">Optional category filter.</param>
    /// <param name="isPublished">Optional publication-state filter.</param>
    /// <param name="page">One-based page number.</param>
    /// <param name="pageSize">Number of results requested per page.</param>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>A page of administrator place results.</returns>
    public async Task<PlaceManagementPageResponse> SearchPlacesForManagementAsync(
        string? search,
        int? governorateId,
        int? categoryId,
        bool? isPublished,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Places.AsNoTracking();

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

        if (isPublished.HasValue)
        {
            query = query.Where(place =>
                place.IsPublished == isPublished.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(place => place.Name)
            .ThenBy(place => place.PlaceId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(place => new PlaceManagementListItemResponse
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
                IsPublished = place.IsPublished,
                PublishedAt = place.PublishedAt,
                PrimaryImageUrl = place.Images
                    .Where(image => image.IsPrimary)
                    .Select(image => image.ImageUrl)
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        return new PlaceManagementPageResponse
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<PlaceManagementDetailsResponse?> GetPlaceForManagementAsync(
        Guid placeId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Places
            .AsNoTracking()
            .Where(place => place.PlaceId == placeId)
            .Select(place => new PlaceManagementDetailsResponse
            {
                PlaceId = place.PlaceId,
                GovernorateId = place.GovernorateId,
                CategoryId = place.CategoryId,
                Name = place.Name,
                Description = place.Description,
                Address = place.Address,
                Latitude = place.Latitude,
                Longitude = place.Longitude,
                IsHiddenGem = place.IsHiddenGem,
                IsPublished = place.IsPublished,
                Images = place.Images.OrderBy(image => image.DisplayOrder)
                    .Select(image => new PlaceManagementImageResponse
                    {
                        PlaceImageId = image.PlaceImageId,
                        ImageUrl = image.ImageUrl,
                        AltText = image.AltText,
                        IsPrimary = image.IsPrimary,
                        DisplayOrder = image.DisplayOrder
                    }).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>Gets recently published places with a known publication timestamp.</summary>
    public async Task<IReadOnlyList<PlaceManagementListItemResponse>> GetRecentlyPublishedPlacesAsync(
        int take,
        CancellationToken cancellationToken = default)
    {
        take = Math.Clamp(take, 1, 20);

        return await _dbContext.Places
            .AsNoTracking()
            .Where(place => place.IsPublished && place.PublishedAt != null)
            .OrderByDescending(place => place.PublishedAt)
            .ThenBy(place => place.Name)
            .Take(take)
            .Select(place => new PlaceManagementListItemResponse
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
                IsPublished = place.IsPublished,
                PublishedAt = place.PublishedAt,
                PrimaryImageUrl = place.Images
                    .Where(image => image.IsPrimary)
                    .Select(image => image.ImageUrl)
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);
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
    /// <returns>The new place identifier, or a failure result if a lookup is missing.</returns>
    public async Task<Result<CreatePlaceResponse>> CreatePlaceAsync(
        CreatePlaceRequest request,
        CancellationToken cancellationToken = default)
    {
        var governorateExists = await _dbContext.Governorates
            .AnyAsync(x => x.GovernorateId == request.GovernorateId, cancellationToken);

        var categoryExists = await _dbContext.Categories
            .AnyAsync(x => x.CategoryId == request.CategoryId, cancellationToken);

        if (!governorateExists || !categoryExists)
        {
            return Result<CreatePlaceResponse>.Failure(
                "GovernorateId or CategoryId is invalid.",
                errorCode: ResultErrorCode.NotFound);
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

        return Result<CreatePlaceResponse>.Success(
            new CreatePlaceResponse
            {
                PlaceId = place.PlaceId,
                IsPublished = place.IsPublished
            },
            "Place created successfully.");
    }

    /// <summary>Updates a place without changing its publication state.</summary>
    /// <param name="placeId">Identifier of the place to update.</param>
    /// <param name="request">The replacement values for editable place fields.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    public async Task<Result<bool>> UpdatePlaceAsync(
        Guid placeId,
        UpdatePlaceRequest request,
        CancellationToken cancellationToken = default)
    {
        var place = await _dbContext.Places
            .SingleOrDefaultAsync(x => x.PlaceId == placeId, cancellationToken);

        if (place is null)
        {
            return Result<bool>.Failure(
                "Place not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        var governorateExists = await _dbContext.Governorates
            .AnyAsync(x => x.GovernorateId == request.GovernorateId, cancellationToken);

        var categoryExists = await _dbContext.Categories
            .AnyAsync(x => x.CategoryId == request.CategoryId, cancellationToken);

        if (!governorateExists || !categoryExists)
        {
            return Result<bool>.Failure(
                "GovernorateId or CategoryId is invalid.",
                errorCode: ResultErrorCode.NotFound);
        }

        place.GovernorateId = request.GovernorateId;
        place.CategoryId = request.CategoryId;
        place.Name = request.Name.Trim();
        place.Description = request.Description.Trim();
        place.Address = request.Address.Trim();
        place.Latitude = request.Latitude;
        place.Longitude = request.Longitude;
        place.IsHiddenGem = request.IsHiddenGem;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true, "Place updated successfully.");
    }

    /// <summary>Sets whether a place is visible in the public catalog.</summary>
    /// <param name="placeId">Identifier of the place.</param>
    /// <param name="isPublished">Whether the place should be published.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the publication-state operation.</returns>
    public async Task<Result<bool>> SetPlacePublishedAsync(
        Guid placeId,
        bool isPublished,
        CancellationToken cancellationToken = default)
    {
        var place = await _dbContext.Places
            .SingleOrDefaultAsync(item => item.PlaceId == placeId, cancellationToken);

        if (place is null)
        {
            return Result<bool>.Failure(
                "Place not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        if (place.IsPublished != isPublished || (isPublished && place.PublishedAt is null))
        {
            place.IsPublished = isPublished;
            place.PublishedAt = isPublished
                ? place.PublishedAt ?? DateTime.UtcNow
                : null;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return Result<bool>.Success(
            true,
            isPublished ? "Place published successfully." : "Place hidden successfully.");
    }

    /// <summary>Deletes a place only when no external records reference it.</summary>
    /// <param name="placeId">Identifier of the place to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the delete operation.</returns>
    public async Task<Result<bool>> DeletePlaceAsync(
        Guid placeId,
        CancellationToken cancellationToken = default)
    {
        var place = await _dbContext.Places
            .SingleOrDefaultAsync(item => item.PlaceId == placeId, cancellationToken);

        if (place is null)
        {
            return Result<bool>.Failure(
                "Place not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        var hasTourStops = await _dbContext.TourStops
            .AnyAsync(item => item.PlaceId == placeId, cancellationToken);

        var hasReviews = await _dbContext.PlaceReviews
            .AnyAsync(item => item.PlaceId == placeId, cancellationToken);

        var hasFavorites = await _dbContext.Favorites
            .AnyAsync(item => item.PlaceId == placeId, cancellationToken);

        var hasItineraryItems = await _dbContext.ItineraryItems
            .AnyAsync(item => item.PlaceId == placeId, cancellationToken);

        if (hasTourStops || hasReviews || hasFavorites || hasItineraryItems)
        {
            return Result<bool>.Failure(
                "The place is referenced by tours, reviews, favorites, or itineraries.",
                errorCode: ResultErrorCode.Conflict);
        }

        _dbContext.Places.Remove(place);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true, "Place deleted successfully.");
    }

    /// <summary>Attaches an image URL to a place and maintains its primary-image rule.</summary>
    /// <param name="placeId">Identifier of the place that owns the image.</param>
    /// <param name="request">The image URL, alternative text, and display metadata.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created image, or a failure result if the place does not exist.</returns>
    public async Task<Result<AddPlaceImageResponse>> AddPlaceImageAsync(
        Guid placeId,
        AddPlaceImageRequest request,
        CancellationToken cancellationToken = default)
    {
        var placeExists = await _dbContext.Places
            .AnyAsync(item => item.PlaceId == placeId, cancellationToken);

        if (!placeExists)
        {
            return Result<AddPlaceImageResponse>.Failure(
                "Place not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        var image = new PlaceImage
        {
            PlaceImageId = Guid.NewGuid(),
            PlaceId = placeId,
            ImageUrl = request.ImageUrl.Trim(),
            AltText = request.AltText.Trim(),
            IsPrimary = request.IsPrimary,
            DisplayOrder = request.DisplayOrder
        };

        await using var transaction = await _dbContext.Database
            .BeginTransactionAsync(cancellationToken);

        if (request.IsPrimary)
        {
            await _dbContext.PlaceImages
                .Where(item => item.PlaceId == placeId && item.IsPrimary)
                .ExecuteUpdateAsync(
                    update => update.SetProperty(item => item.IsPrimary, false),
                    cancellationToken);
        }

        _dbContext.PlaceImages.Add(image);

        await _dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return Result<AddPlaceImageResponse>.Success(
            new AddPlaceImageResponse
            {
                PlaceImageId = image.PlaceImageId,
                PlaceId = image.PlaceId,
                ImageUrl = image.ImageUrl,
                AltText = image.AltText,
                IsPrimary = image.IsPrimary,
                DisplayOrder = image.DisplayOrder
            },
            "Place image added successfully.");
    }

    /// <summary>Updates an image attached to a place.</summary>
    /// <param name="placeId">Identifier of the place that owns the image.</param>
    /// <param name="placeImageId">Identifier of the image to update.</param>
    /// <param name="request">Replacement image URL, alternative text, and display metadata.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    public async Task<Result<bool>> UpdatePlaceImageAsync(
        Guid placeId,
        Guid placeImageId,
        UpdatePlaceImageRequest request,
        CancellationToken cancellationToken = default)
    {
        var placeExists = await _dbContext.Places
            .AnyAsync(item => item.PlaceId == placeId, cancellationToken);

        if (!placeExists)
        {
            return Result<bool>.Failure(
                "Place not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        var image = await _dbContext.PlaceImages
            .SingleOrDefaultAsync(
                item => item.PlaceImageId == placeImageId && item.PlaceId == placeId,
                cancellationToken);

        if (image is null)
        {
            return Result<bool>.Failure(
                "Place image not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        await using var transaction = await _dbContext.Database
            .BeginTransactionAsync(cancellationToken);

        if (request.IsPrimary)
        {
            await _dbContext.PlaceImages
                .Where(item => item.PlaceId == placeId &&
                    item.PlaceImageId != placeImageId &&
                    item.IsPrimary)
                .ExecuteUpdateAsync(
                    update => update.SetProperty(item => item.IsPrimary, false),
                    cancellationToken);
        }

        image.ImageUrl = request.ImageUrl.Trim();
        image.AltText = request.AltText.Trim();
        image.IsPrimary = request.IsPrimary;
        image.DisplayOrder = request.DisplayOrder;

        await _dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return Result<bool>.Success(true, "Place image updated successfully.");
    }

    /// <summary>Deletes an image attached to a place.</summary>
    /// <param name="placeId">Identifier of the place that owns the image.</param>
    /// <param name="placeImageId">Identifier of the image to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the delete operation.</returns>
    public async Task<Result<bool>> DeletePlaceImageAsync(
        Guid placeId,
        Guid placeImageId,
        CancellationToken cancellationToken = default)
    {
        var image = await _dbContext.PlaceImages
            .SingleOrDefaultAsync(
                item => item.PlaceImageId == placeImageId && item.PlaceId == placeId,
                cancellationToken);

        if (image is null)
        {
            return Result<bool>.Failure(
                "Place image not found.",
                errorCode: ResultErrorCode.NotFound);
        }

        var replacementPrimaryImage = image.IsPrimary
            ? await _dbContext.PlaceImages
                .Where(item => item.PlaceId == placeId && item.PlaceImageId != placeImageId)
                .OrderBy(item => item.DisplayOrder)
                .ThenBy(item => item.PlaceImageId)
                .FirstOrDefaultAsync(cancellationToken)
            : null;

        await using var transaction = await _dbContext.Database
            .BeginTransactionAsync(cancellationToken);

        _dbContext.PlaceImages.Remove(image);

        await _dbContext.SaveChangesAsync(cancellationToken);

        if (replacementPrimaryImage is not null)
        {
            replacementPrimaryImage.IsPrimary = true;

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);

        return Result<bool>.Success(true, "Place image deleted successfully.");
    }

}
