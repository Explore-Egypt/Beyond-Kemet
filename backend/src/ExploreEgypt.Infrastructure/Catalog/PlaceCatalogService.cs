using ExploreEgypt.Application.Features.Places.DTOs;
using ExploreEgypt.Application.Features.Places.Interfaces;
using ExploreEgypt.Domain.Entities.Catalog;
using ExploreEgypt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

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
    /// <returns>The created governorate, or <see langword="null"/> if the name exists.</returns>
    public async Task<GovernorateResponse?> CreateGovernorateAsync(
        GovernorateRequest request,
        CancellationToken cancellationToken = default)
    {
        var name = request.Name.Trim();
        var nameExists = await _dbContext.Governorates
            .AnyAsync(governorate => governorate.Name == name, cancellationToken);

        if (nameExists)
        {
            return null;
        }

        var governorate = new Governorate
        {
            Name = name,
            Description = request.Description.Trim()
        };

        _dbContext.Governorates.Add(governorate);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new GovernorateResponse
        {
            GovernorateId = governorate.GovernorateId,
            Name = governorate.Name,
            Description = governorate.Description
        };
    }

    /// <summary>Updates a governorate's name and description.</summary>
    /// <param name="governorateId">Identifier of the governorate to update.</param>
    /// <param name="request">Replacement governorate name and description.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    public async Task<GovernorateUpdateStatus> UpdateGovernorateAsync(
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
            return GovernorateUpdateStatus.NotFound;
        }

        var name = request.Name.Trim();
        var duplicateNameExists = await _dbContext.Governorates
            .AnyAsync(item => item.GovernorateId != governorateId && item.Name == name,
                cancellationToken);

        if (duplicateNameExists)
        {
            return GovernorateUpdateStatus.NameAlreadyExists;
        }

        governorate.Name = name;
        governorate.Description = request.Description.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);

        return GovernorateUpdateStatus.Updated;
    }

    /// <summary>Deletes a governorate that is not referenced by places.</summary>
    /// <param name="governorateId">Identifier of the governorate to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the delete operation.</returns>
    public async Task<GovernorateDeleteStatus> DeleteGovernorateAsync(
        int governorateId,
        CancellationToken cancellationToken = default)
    {
        var governorate = await _dbContext.Governorates
            .SingleOrDefaultAsync(
                item => item.GovernorateId == governorateId,
                cancellationToken);

        if (governorate is null)
        {
            return GovernorateDeleteStatus.NotFound;
        }

        var hasPlaces = await _dbContext.Places
            .AnyAsync(place => place.GovernorateId == governorateId, cancellationToken);

        if (hasPlaces)
        {
            return GovernorateDeleteStatus.HasPlaces;
        }

        _dbContext.Governorates.Remove(governorate);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return GovernorateDeleteStatus.Deleted;
    }

    /// <summary>Gets facility types ordered by name and identifier.</summary>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>The available facility types.</returns>
    public async Task<IReadOnlyList<FacilityTypeResponse>> GetFacilityTypesAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.FacilityTypes
            .AsNoTracking()
            .OrderBy(type => type.Name)
            .ThenBy(type => type.FacilityTypeId)
            .Select(type => new FacilityTypeResponse
            {
                FacilityTypeId = type.FacilityTypeId,
                Name = type.Name,
                Description = type.Description
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>Creates a facility type unless its name is already in use.</summary>
    /// <param name="request">The facility type name and description.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created facility type, or <see langword="null"/> if its name exists.</returns>
    public async Task<FacilityTypeResponse?> CreateFacilityTypeAsync(
        FacilityTypeRequest request,
        CancellationToken cancellationToken = default)
    {
        var name = request.Name.Trim();
        var nameExists = await _dbContext.FacilityTypes
            .AnyAsync(type => type.Name == name, cancellationToken);

        if (nameExists)
        {
            return null;
        }

        var facilityType = new FacilityType
        {
            Name = name,
            Description = request.Description.Trim()
        };

        _dbContext.FacilityTypes.Add(facilityType);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new FacilityTypeResponse
        {
            FacilityTypeId = facilityType.FacilityTypeId,
            Name = facilityType.Name,
            Description = facilityType.Description
        };
    }

    /// <summary>Updates a facility type's name and description.</summary>
    /// <param name="facilityTypeId">Identifier of the facility type to update.</param>
    /// <param name="request">Replacement facility type name and description.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    public async Task<FacilityTypeUpdateStatus> UpdateFacilityTypeAsync(
        int facilityTypeId,
        FacilityTypeRequest request,
        CancellationToken cancellationToken = default)
    {
        var facilityType = await _dbContext.FacilityTypes
            .SingleOrDefaultAsync(type => type.FacilityTypeId == facilityTypeId,
                cancellationToken);

        if (facilityType is null)
        {
            return FacilityTypeUpdateStatus.NotFound;
        }

        var name = request.Name.Trim();
        var duplicateNameExists = await _dbContext.FacilityTypes
            .AnyAsync(type => type.FacilityTypeId != facilityTypeId && type.Name == name,
                cancellationToken);

        if (duplicateNameExists)
        {
            return FacilityTypeUpdateStatus.NameAlreadyExists;
        }

        facilityType.Name = name;
        facilityType.Description = request.Description.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);

        return FacilityTypeUpdateStatus.Updated;
    }

    /// <summary>Deletes a facility type that no facilities use.</summary>
    /// <param name="facilityTypeId">Identifier of the facility type to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the delete operation.</returns>
    public async Task<FacilityTypeDeleteStatus> DeleteFacilityTypeAsync(
        int facilityTypeId,
        CancellationToken cancellationToken = default)
    {
        var facilityType = await _dbContext.FacilityTypes
            .SingleOrDefaultAsync(type => type.FacilityTypeId == facilityTypeId,
                cancellationToken);

        if (facilityType is null)
        {
            return FacilityTypeDeleteStatus.NotFound;
        }

        var hasFacilities = await _dbContext.Facilities
            .AnyAsync(facility => facility.FacilityTypeId == facilityTypeId,
                cancellationToken);

        if (hasFacilities)
        {
            return FacilityTypeDeleteStatus.InUse;
        }

        _dbContext.FacilityTypes.Remove(facilityType);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return FacilityTypeDeleteStatus.Deleted;
    }

    /// <summary>Gets facilities, optionally filtered by facility type.</summary>
    /// <param name="facilityTypeId">Optional facility type filter.</param>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>The matching facilities ordered by name and identifier.</returns>
    public async Task<IReadOnlyList<FacilityResponse>> GetFacilitiesAsync(
        int? facilityTypeId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Facilities.AsNoTracking();

        if (facilityTypeId.HasValue)
        {
            query = query.Where(facility =>
                facility.FacilityTypeId == facilityTypeId.Value);
        }

        return await query
            .OrderBy(facility => facility.Name)
            .ThenBy(facility => facility.FacilityId)
            .Select(facility => new FacilityResponse
            {
                FacilityId = facility.FacilityId,
                FacilityTypeId = facility.FacilityTypeId,
                Name = facility.Name,
                Address = facility.Address,
                Latitude = facility.Latitude,
                Longitude = facility.Longitude
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>Creates a facility after validating its facility type.</summary>
    /// <param name="request">The facility name, type, address, and coordinates.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created facility, or <see langword="null"/> if its type is missing.</returns>
    public async Task<FacilityResponse?> CreateFacilityAsync(
        FacilityRequest request,
        CancellationToken cancellationToken = default)
    {
        var facilityTypeExists = await _dbContext.FacilityTypes
            .AnyAsync(type => type.FacilityTypeId == request.FacilityTypeId,
                cancellationToken);

        if (!facilityTypeExists)
        {
            return null;
        }

        var facility = new Facility
        {
            FacilityId = Guid.NewGuid(),
            FacilityTypeId = request.FacilityTypeId,
            Name = request.Name.Trim(),
            Address = request.Address.Trim(),
            Latitude = request.Latitude,
            Longitude = request.Longitude
        };

        _dbContext.Facilities.Add(facility);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new FacilityResponse
        {
            FacilityId = facility.FacilityId,
            FacilityTypeId = facility.FacilityTypeId,
            Name = facility.Name,
            Address = facility.Address,
            Latitude = facility.Latitude,
            Longitude = facility.Longitude
        };
    }

    /// <summary>Updates a facility after validating its facility type.</summary>
    /// <param name="facilityId">Identifier of the facility to update.</param>
    /// <param name="request">Replacement facility information.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    public async Task<FacilityUpdateStatus> UpdateFacilityAsync(
        Guid facilityId,
        FacilityRequest request,
        CancellationToken cancellationToken = default)
    {
        var facility = await _dbContext.Facilities
            .SingleOrDefaultAsync(item => item.FacilityId == facilityId,
                cancellationToken);

        if (facility is null)
        {
            return FacilityUpdateStatus.NotFound;
        }

        var facilityTypeExists = await _dbContext.FacilityTypes
            .AnyAsync(type => type.FacilityTypeId == request.FacilityTypeId,
                cancellationToken);

        if (!facilityTypeExists)
        {
            return FacilityUpdateStatus.InvalidFacilityType;
        }

        facility.FacilityTypeId = request.FacilityTypeId;
        facility.Name = request.Name.Trim();
        facility.Address = request.Address.Trim();
        facility.Latitude = request.Latitude;
        facility.Longitude = request.Longitude;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return FacilityUpdateStatus.Updated;
    }

    /// <summary>Deletes a facility that is not linked to any places.</summary>
    /// <param name="facilityId">Identifier of the facility to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the delete operation.</returns>
    public async Task<FacilityDeleteStatus> DeleteFacilityAsync(
        Guid facilityId,
        CancellationToken cancellationToken = default)
    {
        var facility = await _dbContext.Facilities
            .SingleOrDefaultAsync(item => item.FacilityId == facilityId,
                cancellationToken);

        if (facility is null)
        {
            return FacilityDeleteStatus.NotFound;
        }

        var isLinkedToPlaces = await _dbContext.PlaceFacilities
            .AnyAsync(link => link.FacilityId == facilityId, cancellationToken);

        if (isLinkedToPlaces)
        {
            return FacilityDeleteStatus.InUse;
        }

        _dbContext.Facilities.Remove(facility);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return FacilityDeleteStatus.Deleted;
    }

    /// <summary>Gets facilities linked to a place.</summary>
    /// <param name="placeId">Identifier of the place.</param>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>The links, or <see langword="null"/> if the place does not exist.</returns>
    public async Task<IReadOnlyList<PlaceFacilityResponse>?> GetPlaceFacilitiesAsync(
        Guid placeId,
        CancellationToken cancellationToken = default)
    {
        var placeExists = await _dbContext.Places
            .AnyAsync(place => place.PlaceId == placeId, cancellationToken);

        if (!placeExists)
        {
            return null;
        }

        return await _dbContext.PlaceFacilities
            .AsNoTracking()
            .Where(link => link.PlaceId == placeId)
            .OrderBy(link => link.Facility.Name)
            .ThenBy(link => link.FacilityId)
            .Select(link => new PlaceFacilityResponse
            {
                PlaceFacilityId = link.PlaceFacilityId,
                PlaceId = link.PlaceId,
                FacilityId = link.FacilityId,
                FacilityName = link.Facility.Name,
                FacilityTypeName = link.Facility.FacilityType.Name,
                DistanceKm = link.DistanceKm
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>Links a facility to a place with an optional distance.</summary>
    /// <param name="placeId">Identifier of the place.</param>
    /// <param name="request">The facility identifier and optional distance.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The result and created link, if successful.</returns>
    public async Task<AddPlaceFacilityResult> AddPlaceFacilityAsync(
        Guid placeId,
        PlaceFacilityRequest request,
        CancellationToken cancellationToken = default)
    {
        var placeExists = await _dbContext.Places
            .AnyAsync(place => place.PlaceId == placeId, cancellationToken);

        if (!placeExists)
        {
            return new AddPlaceFacilityResult
            {
                Status = AddPlaceFacilityStatus.PlaceNotFound
            };
        }

        var facilityExists = await _dbContext.Facilities
            .AnyAsync(facility => facility.FacilityId == request.FacilityId,
                cancellationToken);

        if (!facilityExists)
        {
            return new AddPlaceFacilityResult
            {
                Status = AddPlaceFacilityStatus.FacilityNotFound
            };
        }

        var alreadyLinked = await _dbContext.PlaceFacilities
            .AnyAsync(link =>
                link.PlaceId == placeId && link.FacilityId == request.FacilityId,
                cancellationToken);

        if (alreadyLinked)
        {
            return new AddPlaceFacilityResult
            {
                Status = AddPlaceFacilityStatus.AlreadyLinked
            };
        }

        var link = new PlaceFacility
        {
            PlaceFacilityId = Guid.NewGuid(),
            PlaceId = placeId,
            FacilityId = request.FacilityId,
            DistanceKm = request.DistanceKm
        };

        _dbContext.PlaceFacilities.Add(link);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var response = await _dbContext.PlaceFacilities
            .AsNoTracking()
            .Where(item => item.PlaceFacilityId == link.PlaceFacilityId)
            .Select(item => new PlaceFacilityResponse
            {
                PlaceFacilityId = item.PlaceFacilityId,
                PlaceId = item.PlaceId,
                FacilityId = item.FacilityId,
                FacilityName = item.Facility.Name,
                FacilityTypeName = item.Facility.FacilityType.Name,
                DistanceKm = item.DistanceKm
            })
            .SingleAsync(cancellationToken);

        return new AddPlaceFacilityResult
        {
            Status = AddPlaceFacilityStatus.Added,
            Link = response
        };
    }

    /// <summary>Updates the distance for an existing place-facility link.</summary>
    /// <param name="placeId">Identifier of the place.</param>
    /// <param name="facilityId">Identifier of the linked facility.</param>
    /// <param name="distanceKm">Replacement distance, or <see langword="null"/> if unknown.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    public async Task<PlaceFacilityUpdateStatus> UpdatePlaceFacilityAsync(
        Guid placeId,
        Guid facilityId,
        decimal? distanceKm,
        CancellationToken cancellationToken = default)
    {
        var placeExists = await _dbContext.Places
            .AnyAsync(place => place.PlaceId == placeId, cancellationToken);

        if (!placeExists)
        {
            return PlaceFacilityUpdateStatus.PlaceNotFound;
        }

        var link = await _dbContext.PlaceFacilities
            .SingleOrDefaultAsync(
                item => item.PlaceId == placeId && item.FacilityId == facilityId,
                cancellationToken);

        if (link is null)
        {
            return PlaceFacilityUpdateStatus.LinkNotFound;
        }

        link.DistanceKm = distanceKm;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return PlaceFacilityUpdateStatus.Updated;
    }

    /// <summary>Removes a facility link from a place.</summary>
    /// <param name="placeId">Identifier of the place.</param>
    /// <param name="facilityId">Identifier of the linked facility.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns><see langword="true"/> if the link was removed; otherwise, <see langword="false"/>.</returns>
    public async Task<bool> DeletePlaceFacilityAsync(
        Guid placeId,
        Guid facilityId,
        CancellationToken cancellationToken = default)
    {
        var link = await _dbContext.PlaceFacilities
            .SingleOrDefaultAsync(
                item => item.PlaceId == placeId && item.FacilityId == facilityId,
                cancellationToken);

        if (link is null)
        {
            return false;
        }

        _dbContext.PlaceFacilities.Remove(link);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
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
    /// <returns>The created category, or <see langword="null"/> if the parent is invalid.</returns>
    public async Task<CategoryManagementResponse?> CreateCategoryAsync(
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
                return null;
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

        return new CategoryManagementResponse
        {
            CategoryId = category.CategoryId,
            ParentCategoryId = category.ParentCategoryId,
            Name = category.Name,
            Description = category.Description
        };
    }

    /// <summary>Updates a category and prevents invalid or cyclic parent relationships.</summary>
    /// <param name="categoryId">Identifier of the category to update.</param>
    /// <param name="request">Replacement category name, description, and parent identifier.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    public async Task<CategoryUpdateStatus> UpdateCategoryAsync(
        int categoryId,
        CategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        var category = await _dbContext.Categories
            .SingleOrDefaultAsync(item => item.CategoryId == categoryId, cancellationToken);

        if (category is null)
        {
            return CategoryUpdateStatus.NotFound;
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
                    return CategoryUpdateStatus.InvalidParent;
                }

                ancestorId = nextAncestorId;
            }
        }

        category.ParentCategoryId = request.ParentCategoryId;
        category.Name = request.Name.Trim();
        category.Description = request.Description.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);

        return CategoryUpdateStatus.Updated;
    }

    /// <summary>Deletes a category that has no places or child categories.</summary>
    /// <param name="categoryId">Identifier of the category to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the delete operation.</returns>
    public async Task<CategoryDeleteStatus> DeleteCategoryAsync(
        int categoryId,
        CancellationToken cancellationToken = default)
    {
        var category = await _dbContext.Categories
            .SingleOrDefaultAsync(item => item.CategoryId == categoryId, cancellationToken);

        if (category is null)
        {
            return CategoryDeleteStatus.NotFound;
        }

        var isInUse = await _dbContext.Places
            .AnyAsync(place => place.CategoryId == categoryId, cancellationToken) ||
            await _dbContext.Categories
                .AnyAsync(child => child.ParentCategoryId == categoryId, cancellationToken);

        if (isInUse)
        {
            return CategoryDeleteStatus.InUse;
        }

        _dbContext.Categories.Remove(category);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return CategoryDeleteStatus.Deleted;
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

    /// <summary>Updates a place without changing its publication state.</summary>
    /// <param name="placeId">Identifier of the place to update.</param>
    /// <param name="request">The replacement values for editable place fields.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    public async Task<UpdatePlaceStatus> UpdatePlaceAsync(
        Guid placeId,
        UpdatePlaceRequest request,
        CancellationToken cancellationToken = default)
    {
        var place = await _dbContext.Places
            .SingleOrDefaultAsync(x => x.PlaceId == placeId, cancellationToken);

        if (place is null)
        {
            return UpdatePlaceStatus.PlaceNotFound;
        }

        var governorateExists = await _dbContext.Governorates
            .AnyAsync(x => x.GovernorateId == request.GovernorateId, cancellationToken);
        var categoryExists = await _dbContext.Categories
            .AnyAsync(x => x.CategoryId == request.CategoryId, cancellationToken);

        if (!governorateExists || !categoryExists)
        {
            return UpdatePlaceStatus.InvalidReferences;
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

        return UpdatePlaceStatus.Updated;
    }

    /// <summary>Sets whether a place is visible in the public catalog.</summary>
    /// <param name="placeId">Identifier of the place.</param>
    /// <param name="isPublished">Whether the place should be published.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the publication-state operation.</returns>
    public async Task<PlacePublicationStatus> SetPlacePublishedAsync(
        Guid placeId,
        bool isPublished,
        CancellationToken cancellationToken = default)
    {
        var place = await _dbContext.Places
            .SingleOrDefaultAsync(item => item.PlaceId == placeId, cancellationToken);

        if (place is null)
        {
            return PlacePublicationStatus.NotFound;
        }

        if (place.IsPublished != isPublished)
        {
            place.IsPublished = isPublished;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return PlacePublicationStatus.Updated;
    }

    /// <summary>Deletes a place only when no external records reference it.</summary>
    /// <param name="placeId">Identifier of the place to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the delete operation.</returns>
    public async Task<PlaceDeleteStatus> DeletePlaceAsync(
        Guid placeId,
        CancellationToken cancellationToken = default)
    {
        var place = await _dbContext.Places
            .SingleOrDefaultAsync(item => item.PlaceId == placeId, cancellationToken);

        if (place is null)
        {
            return PlaceDeleteStatus.NotFound;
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
            return PlaceDeleteStatus.HasExternalReferences;
        }

        _dbContext.Places.Remove(place);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return PlaceDeleteStatus.Deleted;
    }

    /// <summary>Attaches an image URL to a place and maintains its primary-image rule.</summary>
    /// <param name="placeId">Identifier of the place receiving the image.</param>
    /// <param name="request">Image URL, accessibility text, and display settings.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created image, or <see langword="null"/> if the place does not exist.</returns>
    public async Task<AddPlaceImageResponse?> AddPlaceImageAsync(
        Guid placeId,
        AddPlaceImageRequest request,
        CancellationToken cancellationToken = default)
    {
        var placeExists = await _dbContext.Places
            .AnyAsync(place => place.PlaceId == placeId, cancellationToken);

        if (!placeExists)
        {
            return null;
        }

        await using var transaction = await _dbContext.Database
            .BeginTransactionAsync(cancellationToken);

        if (request.IsPrimary)
        {
            await _dbContext.PlaceImages
                .Where(image => image.PlaceId == placeId && image.IsPrimary)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(image => image.IsPrimary, false),
                    cancellationToken);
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

        _dbContext.PlaceImages.Add(image);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new AddPlaceImageResponse
        {
            PlaceImageId = image.PlaceImageId,
            PlaceId = image.PlaceId,
            ImageUrl = image.ImageUrl,
            AltText = image.AltText,
            IsPrimary = image.IsPrimary,
            DisplayOrder = image.DisplayOrder
        };
    }

    /// <summary>Updates an image and maintains the place's single-primary-image rule.</summary>
    /// <param name="placeId">Identifier of the place that owns the image.</param>
    /// <param name="placeImageId">Identifier of the image to update.</param>
    /// <param name="request">Replacement image URL and display settings.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    public async Task<UpdatePlaceImageStatus> UpdatePlaceImageAsync(
        Guid placeId,
        Guid placeImageId,
        UpdatePlaceImageRequest request,
        CancellationToken cancellationToken = default)
    {
        var placeExists = await _dbContext.Places
            .AnyAsync(place => place.PlaceId == placeId, cancellationToken);

        if (!placeExists)
        {
            return UpdatePlaceImageStatus.PlaceNotFound;
        }

        var image = await _dbContext.PlaceImages
            .SingleOrDefaultAsync(
                item => item.PlaceImageId == placeImageId && item.PlaceId == placeId,
                cancellationToken);

        if (image is null)
        {
            return UpdatePlaceImageStatus.ImageNotFound;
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
                    setters => setters.SetProperty(item => item.IsPrimary, false),
                    cancellationToken);
        }

        image.ImageUrl = request.ImageUrl.Trim();
        image.AltText = request.AltText.Trim();
        image.IsPrimary = request.IsPrimary;
        image.DisplayOrder = request.DisplayOrder;

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return UpdatePlaceImageStatus.Updated;
    }

    /// <summary>Deletes an image and promotes the next image if the primary was removed.</summary>
    /// <param name="placeId">Identifier of the place that owns the image.</param>
    /// <param name="placeImageId">Identifier of the image to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns><see langword="true"/> if the image was deleted; otherwise, <see langword="false"/>.</returns>
    public async Task<bool> DeletePlaceImageAsync(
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
            return false;
        }

        var replacementPrimary = image.IsPrimary
            ? await _dbContext.PlaceImages
                .Where(item => item.PlaceId == placeId &&
                    item.PlaceImageId != placeImageId)
                .OrderBy(item => item.DisplayOrder)
                .ThenBy(item => item.PlaceImageId)
                .FirstOrDefaultAsync(cancellationToken)
            : null;

        await using var transaction = await _dbContext.Database
            .BeginTransactionAsync(cancellationToken);

        _dbContext.PlaceImages.Remove(image);
        await _dbContext.SaveChangesAsync(cancellationToken);

        if (replacementPrimary is not null)
        {
            replacementPrimary.IsPrimary = true;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);

        return true;
    }

    /// <summary>Adds a fee to an existing place.</summary>
    /// <param name="placeId">Identifier of the place receiving the fee.</param>
    /// <param name="request">Fee name, amount, currency, dates, and active state.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created fee, or <see langword="null"/> if the place does not exist.</returns>
    public async Task<CreatePlaceFeeResponse?> AddPlaceFeeAsync(
        Guid placeId,
        PlaceFeeRequest request,
        CancellationToken cancellationToken = default)
    {
        var placeExists = await _dbContext.Places
            .AnyAsync(place => place.PlaceId == placeId, cancellationToken);

        if (!placeExists)
        {
            return null;
        }

        var fee = new PlaceFee
        {
            PlaceFeeId = Guid.NewGuid(),
            PlaceId = placeId,
            FeeName = request.FeeName.Trim(),
            Amount = request.Amount,
            Currency = request.Currency.Trim().ToUpperInvariant(),
            ValidFrom = request.ValidFrom?.Date,
            ValidTo = request.ValidTo?.Date,
            IsActive = request.IsActive
        };

        _dbContext.PlaceFees.Add(fee);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new CreatePlaceFeeResponse
        {
            PlaceFeeId = fee.PlaceFeeId,
            PlaceId = fee.PlaceId,
            FeeName = fee.FeeName,
            Amount = fee.Amount,
            Currency = fee.Currency,
            ValidFrom = fee.ValidFrom,
            ValidTo = fee.ValidTo,
            IsActive = fee.IsActive
        };
    }

    /// <summary>Replaces the editable values of a fee belonging to a place.</summary>
    /// <param name="placeId">Identifier of the place that owns the fee.</param>
    /// <param name="placeFeeId">Identifier of the fee to update.</param>
    /// <param name="request">Replacement fee name, amount, currency, dates, and state.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The outcome of the update operation.</returns>
    public async Task<UpdatePlaceFeeStatus> UpdatePlaceFeeAsync(
        Guid placeId,
        Guid placeFeeId,
        PlaceFeeRequest request,
        CancellationToken cancellationToken = default)
    {
        var fee = await _dbContext.PlaceFees
            .SingleOrDefaultAsync(
                item => item.PlaceFeeId == placeFeeId && item.PlaceId == placeId,
                cancellationToken);

        if (fee is null)
        {
            return UpdatePlaceFeeStatus.NotFound;
        }

        fee.FeeName = request.FeeName.Trim();
        fee.Amount = request.Amount;
        fee.Currency = request.Currency.Trim().ToUpperInvariant();
        fee.ValidFrom = request.ValidFrom?.Date;
        fee.ValidTo = request.ValidTo?.Date;
        fee.IsActive = request.IsActive;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return UpdatePlaceFeeStatus.Updated;
    }

    /// <summary>Deletes a fee belonging to a place.</summary>
    /// <param name="placeId">Identifier of the place that owns the fee.</param>
    /// <param name="placeFeeId">Identifier of the fee to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns><see langword="true"/> if the fee was deleted; otherwise, <see langword="false"/>.</returns>
    public async Task<bool> DeletePlaceFeeAsync(
        Guid placeId,
        Guid placeFeeId,
        CancellationToken cancellationToken = default)
    {
        var fee = await _dbContext.PlaceFees
            .SingleOrDefaultAsync(
                item => item.PlaceFeeId == placeFeeId && item.PlaceId == placeId,
                cancellationToken);

        if (fee is null)
        {
            return false;
        }

        _dbContext.PlaceFees.Remove(fee);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}
