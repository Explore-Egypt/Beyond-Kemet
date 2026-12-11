
using ExploreEgypt.Application.Features.Companies.DTOs;
using ExploreEgypt.Application.Features.Companies.Interfaces;
using ExploreEgypt.Domain.Entities.Booking;
using ExploreEgypt.Domain.Entities.Marketplace;
using ExploreEgypt.Infrastructure.Identity;
using ExploreEgypt.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Linq.Expressions;

namespace ExploreEgypt.Infrastructure.Features.Companies;

public class CompanyService : ICompanyService
{
    private readonly ExploreEgyptDbContext _context;
    private readonly ICompanyDocumentStorage _documentStorage;
    private readonly UserManager<ApplicationUser> _userManager;

    public CompanyService(
        ExploreEgyptDbContext context,
        ICompanyDocumentStorage documentStorage,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _documentStorage = documentStorage;
        _userManager = userManager;
    }

    // =========================
    // Companies
    // =========================

    public async Task<CompanyResult> RegisterCompanyAsync(
        Guid userId,
        CreateCompanyRequest request,
        CompanyDocumentUpload tourismLicense,
        CompanyDocumentUpload commercialRegistration,
        CancellationToken cancellationToken = default)
    {
        var userExists = await _context.Users
            .AnyAsync(u => u.Id == userId, cancellationToken);

        if (!userExists)
            return CompanyFailure("User not found.");

        var licenseExists = await _context.Companies
            .AnyAsync(c => c.LicenseNumber == request.LicenseNumber.Trim(),
                cancellationToken);

        if (licenseExists)
            return CompanyFailure("This license number is already registered.");

        var alreadyHasCompany = await _context.CompanyMembers
            .AnyAsync(cm => cm.UserId == userId && cm.IsPrimaryContact,
                cancellationToken);

        if (alreadyHasCompany)
            return CompanyFailure("You already own a company.");

        var company = new Company
        {
            CompanyId = Guid.NewGuid(),
            Name = request.Name.Trim(),
            LicenseNumber = request.LicenseNumber.Trim(),
            VerificationStatus = CompanyVerificationStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        var member = new CompanyMember
        {
            CompanyMemberId = Guid.NewGuid(),
            CompanyId = company.CompanyId,
            UserId = userId,
            IsPrimaryContact = true,
            JoinedAt = DateTime.UtcNow
        };

        string? tourismStoredName = null;
        string? commercialStoredName = null;

        try
        {
            tourismStoredName = await _documentStorage.SaveAsync(
                company.CompanyId,
                tourismLicense,
                cancellationToken);

            commercialStoredName = await _documentStorage.SaveAsync(
                company.CompanyId,
                commercialRegistration,
                cancellationToken);

            var tourismDocument = new CompanyDocument
            {
                CompanyDocumentId = Guid.NewGuid(),
                CompanyId = company.CompanyId,
                DocumentType = CompanyDocumentType.TourismLicense,
                OriginalFileName = Path.GetFileName(tourismLicense.FileName),
                StoredFileName = tourismStoredName,
                ContentType = tourismLicense.ContentType,
                FileSizeBytes = tourismLicense.FileSizeBytes,
                UploadedAt = DateTime.UtcNow
            };

            var commercialDocument = new CompanyDocument
            {
                CompanyDocumentId = Guid.NewGuid(),
                CompanyId = company.CompanyId,
                DocumentType = CompanyDocumentType.CommercialRegistration,
                OriginalFileName = Path.GetFileName(commercialRegistration.FileName),
                StoredFileName = commercialStoredName,
                ContentType = commercialRegistration.ContentType,
                FileSizeBytes = commercialRegistration.FileSizeBytes,
                UploadedAt = DateTime.UtcNow
            };

            await using var transaction =
                await _context.Database.BeginTransactionAsync(cancellationToken);

            _context.Companies.Add(company);
            _context.CompanyMembers.Add(member);
            _context.CompanyDocuments.AddRange(
                tourismDocument,
                commercialDocument);

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return new CompanyResult
            {
                Succeeded = true,
                CompanyId = company.CompanyId,
                Message = "Company registered successfully with documents and is pending approval."
            };
        }
        catch
        {
            if (tourismStoredName is not null)
            {
                await _documentStorage.DeleteAsync(
                    company.CompanyId,
                    tourismStoredName,
                    CancellationToken.None);
            }

            if (commercialStoredName is not null)
            {
                await _documentStorage.DeleteAsync(
                    company.CompanyId,
                    commercialStoredName,
                    CancellationToken.None);
            }

            return CompanyFailure(
                "Company registration failed while saving documents. Please try again.");
        }
    }

    public async Task<DataResult<CompanyDetailsDto>> GetMyCompanyAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var membership = await _context.CompanyMembers
            .Include(cm => cm.Company)
            .Where(cm => cm.UserId == userId)
            .OrderByDescending(cm => cm.IsPrimaryContact)
            .ThenBy(cm => cm.JoinedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (membership is null)
            return DataResult<CompanyDetailsDto>.Failure(
                "You are not a member of any company.");

        return DataResult<CompanyDetailsDto>.Success(
            MapCompany(membership.Company, membership.IsPrimaryContact));
    }

    public async Task<DataResult<CompanyDetailsDto>> GetCompanyByIdAsync(
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var company = await _context.Companies
            .FirstOrDefaultAsync(c => c.CompanyId == companyId,
                cancellationToken);

        if (company is null)
            return DataResult<CompanyDetailsDto>.Failure("Company not found.");

        return DataResult<CompanyDetailsDto>.Success(MapCompany(company, false));
    }

    public async Task<AdminManagementPageDto<AdminCompanyManagementDto>> GetCompaniesForManagementAsync(
        CompanyVerificationStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _context.Companies.AsNoTracking();
        if (status.HasValue)
        {
            query = query.Where(company => company.VerificationStatus == status.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        var skip = (long)(page - 1) * pageSize;
        List<AdminCompanyManagementDto> items;
        if (skip >= totalCount)
        {
            items = [];
        }
        else
        {
            items = await query.OrderByDescending(company => company.CreatedAt)
                .ThenBy(company => company.Name)
                .Skip((int)skip)
                .Take(pageSize)
                .Select(company => new AdminCompanyManagementDto
                {
                    CompanyId = company.CompanyId,
                    Name = company.Name,
                    LicenseNumber = company.LicenseNumber,
                    VerificationStatus = company.VerificationStatus,
                    CreatedAt = company.CreatedAt,
                    MemberCount = company.Members.Count,
                    TourCount = company.Tours.Count
                })
                .ToListAsync(cancellationToken);
        }

        return new AdminManagementPageDto<AdminCompanyManagementDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task<AdminManagementPageDto<AdminTourManagementDto>> GetToursForManagementAsync(
        bool? isPublished,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _context.Tours.AsNoTracking();
        if (isPublished.HasValue)
        {
            query = query.Where(tour => tour.IsPublished == isPublished.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        var skip = (long)(page - 1) * pageSize;
        List<AdminTourManagementDto> items;
        if (skip >= totalCount)
        {
            items = [];
        }
        else
        {
            items = await query.OrderBy(tour => tour.Title)
                .ThenBy(tour => tour.TourId)
                .Skip((int)skip)
                .Take(pageSize)
                .Select(tour => new AdminTourManagementDto
                {
                    TourId = tour.TourId,
                    CompanyId = tour.CompanyId,
                    CompanyName = tour.Company.Name,
                    Title = tour.Title,
                    PricePerPerson = tour.PricePerPerson,
                    Currency = tour.Currency,
                    DurationDays = tour.DurationDays,
                    IsPublished = tour.IsPublished,
                    StopCount = tour.Stops.Count,
                    DepartureCount = tour.Departures.Count
                })
                .ToListAsync(cancellationToken);
        }

        return new AdminManagementPageDto<AdminTourManagementDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task<OperationResult> UpdateCompanyAsync(
        Guid userId,
        UpdateCompanyRequest request,
        CancellationToken cancellationToken = default)
    {
        var company = await GetPrimaryCompanyAsync(userId, cancellationToken);

        if (company is null)
            return OperationResult.Failure(
                "You are not authorized to update a company.");

        company.Name = request.Name.Trim();

        await _context.SaveChangesAsync(cancellationToken);

        return OperationResult.Success("Company updated successfully.");
    }

    // =========================
    // Company Members
    // =========================

    public async Task<DataResult<List<CompanyMemberDto>>> GetMembersAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var companyId = await GetMemberCompanyIdAsync(userId, cancellationToken);

        if (companyId is null)
            return DataResult<List<CompanyMemberDto>>.Failure(
                "You are not a member of any company.");

        var members = await _context.CompanyMembers
            .Where(cm => cm.CompanyId == companyId.Value)
            .OrderByDescending(cm => cm.IsPrimaryContact)
            .ThenBy(cm => cm.JoinedAt)
            .Select(cm => new CompanyMemberDto
            {
                CompanyMemberId = cm.CompanyMemberId,
                UserId = cm.UserId,
                IsPrimaryContact = cm.IsPrimaryContact,
                JoinedAt = cm.JoinedAt
            })
            .ToListAsync(cancellationToken);

        return DataResult<List<CompanyMemberDto>>.Success(members);
    }

    public async Task<OperationResult> AddMemberAsync(
        Guid userId,
        AddCompanyMemberRequest request,
        CancellationToken cancellationToken = default)
    {
        var company = await GetPrimaryCompanyAsync(userId, cancellationToken);

        if (company is null)
            return OperationResult.Failure(
                "Only the primary contact can add company members.");

        var userExists = await _context.Users
            .AnyAsync(u => u.Id == request.UserId, cancellationToken);

        if (!userExists)
            return OperationResult.Failure("User not found.");

        var alreadyMember = await _context.CompanyMembers
            .AnyAsync(cm =>
                cm.CompanyId == company.CompanyId &&
                cm.UserId == request.UserId,
                cancellationToken);

        if (alreadyMember)
            return OperationResult.Failure(
                "This user is already a company member.");

        _context.CompanyMembers.Add(new CompanyMember
        {
            CompanyMemberId = Guid.NewGuid(),
            CompanyId = company.CompanyId,
            UserId = request.UserId,
            IsPrimaryContact = false,
            JoinedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync(cancellationToken);

        return OperationResult.Success("Member added successfully.");
    }

    public async Task<OperationResult> RemoveMemberAsync(
        Guid userId,
        Guid memberId,
        CancellationToken cancellationToken = default)
    {
        var company = await GetPrimaryCompanyAsync(userId, cancellationToken);

        if (company is null)
            return OperationResult.Failure(
                "Only the primary contact can remove members.");

        var member = await _context.CompanyMembers
            .FirstOrDefaultAsync(cm =>
                cm.CompanyMemberId == memberId &&
                cm.CompanyId == company.CompanyId,
                cancellationToken);

        if (member is null)
            return OperationResult.Failure("Company member not found.");

        if (member.IsPrimaryContact)
            return OperationResult.Failure(
                "The primary contact cannot be removed.");

        _context.CompanyMembers.Remove(member);
        await _context.SaveChangesAsync(cancellationToken);

        return OperationResult.Success("Member removed successfully.");
    }

    // =========================
    // Company Verification
    // =========================

    public async Task<DataResult<List<CompanyDocumentDto>>> GetCompanyDocumentsAsync(
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var companyExists = await _context.Companies
            .AnyAsync(c => c.CompanyId == companyId, cancellationToken);

        if (!companyExists)
            return DataResult<List<CompanyDocumentDto>>.Failure(
                "Company not found.");

        var documents = await _context.CompanyDocuments
            .Where(d => d.CompanyId == companyId)
            .OrderBy(d => d.DocumentType)
            .Select(d => new CompanyDocumentDto
            {
                CompanyDocumentId = d.CompanyDocumentId,
                CompanyId = d.CompanyId,
                DocumentType = d.DocumentType,
                OriginalFileName = d.OriginalFileName,
                ContentType = d.ContentType,
                FileSizeBytes = d.FileSizeBytes,
                UploadedAt = d.UploadedAt
            })
            .ToListAsync(cancellationToken);

        return DataResult<List<CompanyDocumentDto>>.Success(documents);
    }

    public async Task<DataResult<CompanyDocumentDownloadDto>> DownloadCompanyDocumentAsync(
        Guid companyId,
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        var document = await _context.CompanyDocuments
            .FirstOrDefaultAsync(
                d => d.CompanyId == companyId &&
                     d.CompanyDocumentId == documentId,
                cancellationToken);

        if (document is null)
            return DataResult<CompanyDocumentDownloadDto>.Failure(
                "Company document not found.");

        var stream = await _documentStorage.OpenReadAsync(
            companyId,
            document.StoredFileName,
            cancellationToken);

        if (stream is null)
            return DataResult<CompanyDocumentDownloadDto>.Failure(
                "The document file could not be found in storage.");

        return DataResult<CompanyDocumentDownloadDto>.Success(
            new CompanyDocumentDownloadDto
            {
                Content = stream,
                FileName = document.OriginalFileName,
                ContentType = document.ContentType
            });
    }

    public async Task<OperationResult> ReviewCompanyAsync(
        Guid adminId,
        Guid companyId,
        ReviewCompanyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Status is not CompanyVerificationStatus.Approved
            and not CompanyVerificationStatus.Rejected)
        {
            return OperationResult.Failure(
                "The review status must be Approved or Rejected.");
        }

        var company = await _context.Companies
            .FirstOrDefaultAsync(
                c => c.CompanyId == companyId,
                cancellationToken);

        if (company is null)
            return OperationResult.Failure("Company not found.");

        if (company.VerificationStatus != CompanyVerificationStatus.Pending)
            return OperationResult.Failure(
                "This company has already been reviewed.");

        if (request.Status == CompanyVerificationStatus.Approved)
        {
            var hasTourismLicense = await _context.CompanyDocuments
                .AnyAsync(
                    d => d.CompanyId == companyId &&
                         d.DocumentType == CompanyDocumentType.TourismLicense,
                    cancellationToken);

            var hasCommercialRegistration = await _context.CompanyDocuments
                .AnyAsync(
                    d => d.CompanyId == companyId &&
                         d.DocumentType == CompanyDocumentType.CommercialRegistration,
                    cancellationToken);

            if (!hasTourismLicense || !hasCommercialRegistration)
            {
                return OperationResult.Failure(
                    "Company cannot be approved without both required documents.");
            }

            var ownerUserId = await _context.CompanyMembers
                .Where(cm => cm.CompanyId == companyId && cm.IsPrimaryContact)
                .Select(cm => cm.UserId)
                .FirstOrDefaultAsync(cancellationToken);

            if (ownerUserId == Guid.Empty)
            {
                return OperationResult.Failure(
                    "Company cannot be approved without a primary contact.");
            }

            var owner = await _userManager.FindByIdAsync(
                ownerUserId.ToString());

            if (owner is null)
            {
                return OperationResult.Failure(
                    "The company owner account was not found.");
            }

            var roleResult = await _userManager.AddToRoleAsync(owner, "Company");

            if (!roleResult.Succeeded)
            {
                return OperationResult.Failure(
                    "The Company role could not be assigned to the owner.");
            }

            var stampResult = await _userManager.UpdateSecurityStampAsync(owner);

            if (!stampResult.Succeeded)
            {
                return OperationResult.Failure(
                    "The owner's existing tokens could not be invalidated.");
            }
        }

        company.VerificationStatus = request.Status;
        company.ReviewedByUserId = adminId;
        company.ReviewedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return OperationResult.Success(
            $"Company {request.Status.ToString().ToLowerInvariant()} successfully.");
    }


    // =========================
    // Tours
    // =========================

    public async Task<DataResult<Guid>> CreateTourAsync(
        Guid userId,
        CreateTourRequest request,
        CancellationToken cancellationToken = default)
    {
        var company = await GetPrimaryCompanyAsync(userId, cancellationToken);

        if (company is null)
            return DataResult<Guid>.Failure(
                "Only the primary contact can create tours.");

        if (company.VerificationStatus != CompanyVerificationStatus.Approved)
            return DataResult<Guid>.Failure(
                "Your company must be approved before creating tours.");

        var tour = new Tour
        {
            TourId = Guid.NewGuid(),
            CompanyId = company.CompanyId,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            PricePerPerson = request.PricePerPerson,
            Currency = request.Currency.Trim().ToUpperInvariant(),
            DurationDays = request.DurationDays,
            IsPublished = false
        };

        _context.Tours.Add(tour);
        await _context.SaveChangesAsync(cancellationToken);

        return DataResult<Guid>.Success(
            tour.TourId, "Tour created successfully.");
    }

    public async Task<DataResult<List<TourDto>>> GetMyToursAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var companyId = await GetMemberCompanyIdAsync(userId, cancellationToken);

        if (companyId is null)
            return DataResult<List<TourDto>>.Failure(
                "You are not a member of any company.");

        var tours = await _context.Tours
            .Where(t => t.CompanyId == companyId.Value)
            .OrderByDescending(t => t.TourId)
            .Select(TourProjection)
            .ToListAsync(cancellationToken);

        return DataResult<List<TourDto>>.Success(tours);
    }

    public async Task<DataResult<List<TourDto>>> GetPublishedToursAsync(
        CancellationToken cancellationToken = default)
    {
        var tours = await _context.Tours
            .Where(t => t.IsPublished &&
                t.Company.VerificationStatus == CompanyVerificationStatus.Approved)
            .OrderBy(t => t.Title)
            .Select(TourProjection)
            .ToListAsync(cancellationToken);

        return DataResult<List<TourDto>>.Success(tours);
    }

    public async Task<DataResult<List<PlaceTourDto>>> GetAvailableToursForPlaceAsync(
        Guid placeId,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var departures = await _context.Tours
            .Where(tour => tour.IsPublished &&
                tour.Company.VerificationStatus == CompanyVerificationStatus.Approved &&
                tour.Stops.Any(stop => stop.PlaceId == placeId))
            .SelectMany(tour => tour.Departures
                .Where(departure => departure.Status == DepartureStatus.Open && departure.StartAt > now)
                .Select(departure => new PlaceTourDto
                {
                    TourId = tour.TourId,
                    DepartureId = departure.DepartureId,
                    Title = tour.Title,
                    Description = tour.Description,
                    CompanyName = tour.Company.Name,
                    StartAt = departure.StartAt,
                    EndAt = departure.EndAt,
                    DurationDays = tour.DurationDays,
                    PricePerPerson = tour.PricePerPerson,
                    Currency = tour.Currency,
                    AvailableSeats = departure.Capacity -
                        (departure.Bookings
                            .Where(booking => booking.Status == BookingStatus.Confirmed)
                            .Sum(booking => (int?)booking.ParticipantCount) ?? 0)
                }))
            .Where(departure => departure.AvailableSeats > 0)
            .OrderBy(departure => departure.StartAt)
            .ToListAsync(cancellationToken);

        return DataResult<List<PlaceTourDto>>.Success(departures);
    }

    public async Task<DataResult<TourDto>> GetTourByIdAsync(
        Guid tourId,
        CancellationToken cancellationToken = default)
    {
        var tour = await _context.Tours
            .Where(t => t.TourId == tourId && t.IsPublished &&
                t.Company.VerificationStatus == CompanyVerificationStatus.Approved)
            .Select(TourProjection)
            .FirstOrDefaultAsync(cancellationToken);

        if (tour is null)
            return DataResult<TourDto>.Failure("Published tour not found.");

        return DataResult<TourDto>.Success(tour);
    }

    public async Task<OperationResult> UpdateTourAsync(
        Guid userId,
        Guid tourId,
        UpdateTourRequest request,
        CancellationToken cancellationToken = default)
    {
        var tour = await GetOwnedTourAsync(userId, tourId, cancellationToken);

        if (tour is null)
            return OperationResult.Failure("Tour not found or access denied.");

        tour.Title = request.Title.Trim();
        tour.Description = request.Description.Trim();
        tour.PricePerPerson = request.PricePerPerson;
        tour.Currency = request.Currency.Trim().ToUpperInvariant();
        tour.DurationDays = request.DurationDays;

        await _context.SaveChangesAsync(cancellationToken);

        return OperationResult.Success("Tour updated successfully.");
    }

    public async Task<OperationResult> DeleteTourAsync(
        Guid userId,
        Guid tourId,
        CancellationToken cancellationToken = default)
    {
        var tour = await GetOwnedTourAsync(userId, tourId, cancellationToken);

        if (tour is null)
            return OperationResult.Failure("Tour not found or access denied.");

        var hasDepartures = await _context.Departures
            .AnyAsync(d => d.TourId == tourId, cancellationToken);

        if (hasDepartures)
            return OperationResult.Failure(
                "A tour with departures cannot be deleted. Unpublish it instead.");

        _context.Tours.Remove(tour);
        await _context.SaveChangesAsync(cancellationToken);

        return OperationResult.Success("Tour deleted successfully.");
    }

    public async Task<OperationResult> SetTourPublishedAsync(
        Guid userId,
        Guid tourId,
        bool isPublished,
        CancellationToken cancellationToken = default)
    {
        var tour = await GetOwnedTourAsync(userId, tourId, cancellationToken);

        if (tour is null)
            return OperationResult.Failure("Tour not found or access denied.");

        if (isPublished)
        {
            var companyApproved = await _context.Companies
                .AnyAsync(c =>
                    c.CompanyId == tour.CompanyId &&
                    c.VerificationStatus == CompanyVerificationStatus.Approved,
                    cancellationToken);

            if (!companyApproved)
                return OperationResult.Failure(
                    "Your company must be approved before publishing tours.");
        }

        tour.IsPublished = isPublished;
        await _context.SaveChangesAsync(cancellationToken);

        return OperationResult.Success(
            isPublished ? "Tour published successfully."
                        : "Tour unpublished successfully.");
    }

    // =========================
    // Tour Stops
    // =========================

    public async Task<DataResult<List<TourStopDto>>> GetTourStopsAsync(
        Guid tourId,
        CancellationToken cancellationToken = default)
    {
        var exists = await _context.Tours
            .AnyAsync(t => t.TourId == tourId, cancellationToken);

        if (!exists)
            return DataResult<List<TourStopDto>>.Failure("Tour not found.");

        var stops = await _context.TourStops
            .Where(s => s.TourId == tourId)
            .OrderBy(s => s.StopOrder)
            .Select(s => new TourStopDto
            {
                TourStopId = s.TourStopId,
                TourId = s.TourId,
                PlaceId = s.PlaceId,
                StopOrder = s.StopOrder
            })
            .ToListAsync(cancellationToken);

        return DataResult<List<TourStopDto>>.Success(stops);
    }

    public async Task<OperationResult> AddTourStopAsync(
        Guid userId,
        Guid tourId,
        AddTourStopRequest request,
        CancellationToken cancellationToken = default)
    {
        var tour = await GetOwnedTourAsync(userId, tourId, cancellationToken);

        if (tour is null)
            return OperationResult.Failure("Tour not found or access denied.");

        var placeExists = await _context.Places
            .AnyAsync(p => p.PlaceId == request.PlaceId, cancellationToken);

        if (!placeExists)
            return OperationResult.Failure("Place not found.");

        var orderExists = await _context.TourStops
            .AnyAsync(s =>
                s.TourId == tourId && s.StopOrder == request.StopOrder,
                cancellationToken);

        if (orderExists)
            return OperationResult.Failure(
                "This stop order is already used by another stop.");

        _context.TourStops.Add(new TourStop
        {
            TourStopId = Guid.NewGuid(),
            TourId = tourId,
            PlaceId = request.PlaceId,
            StopOrder = request.StopOrder
        });

        await _context.SaveChangesAsync(cancellationToken);

        return OperationResult.Success("Tour stop added successfully.");
    }

    public async Task<OperationResult> UpdateTourStopAsync(
        Guid userId,
        Guid tourId,
        Guid stopId,
        UpdateTourStopRequest request,
        CancellationToken cancellationToken = default)
    {
        var tour = await GetOwnedTourAsync(userId, tourId, cancellationToken);

        if (tour is null)
            return OperationResult.Failure("Tour not found or access denied.");

        var stop = await _context.TourStops
            .FirstOrDefaultAsync(s =>
                s.TourStopId == stopId && s.TourId == tourId,
                cancellationToken);

        if (stop is null)
            return OperationResult.Failure("Tour stop not found.");

        var placeExists = await _context.Places
            .AnyAsync(p => p.PlaceId == request.PlaceId, cancellationToken);

        if (!placeExists)
            return OperationResult.Failure("Place not found.");

        var orderExists = await _context.TourStops
            .AnyAsync(s =>
                s.TourId == tourId &&
                s.TourStopId != stopId &&
                s.StopOrder == request.StopOrder,
                cancellationToken);

        if (orderExists)
            return OperationResult.Failure(
                "This stop order is already used by another stop.");

        stop.PlaceId = request.PlaceId;
        stop.StopOrder = request.StopOrder;

        await _context.SaveChangesAsync(cancellationToken);

        return OperationResult.Success("Tour stop updated successfully.");
    }

    public async Task<OperationResult> RemoveTourStopAsync(
        Guid userId,
        Guid tourId,
        Guid stopId,
        CancellationToken cancellationToken = default)
    {
        var tour = await GetOwnedTourAsync(userId, tourId, cancellationToken);

        if (tour is null)
            return OperationResult.Failure("Tour not found or access denied.");

        var stop = await _context.TourStops
            .FirstOrDefaultAsync(s =>
                s.TourStopId == stopId && s.TourId == tourId,
                cancellationToken);

        if (stop is null)
            return OperationResult.Failure("Tour stop not found.");

        _context.TourStops.Remove(stop);
        await _context.SaveChangesAsync(cancellationToken);

        return OperationResult.Success("Tour stop removed successfully.");
    }

    public async Task<OperationResult> ReorderTourStopsAsync(
        Guid userId,
        Guid tourId,
        ReorderTourStopsRequest request,
        CancellationToken cancellationToken = default)
    {
        var tour = await GetOwnedTourAsync(userId, tourId, cancellationToken);

        if (tour is null)
            return OperationResult.Failure("Tour not found or access denied.");

        var stops = await _context.TourStops
            .Where(s => s.TourId == tourId)
            .ToListAsync(cancellationToken);

        if (request.TourStopIds.Count != stops.Count ||
            request.TourStopIds.Distinct().Count() != stops.Count ||
            !request.TourStopIds.All(id => stops.Any(s => s.TourStopId == id)))
        {
            return OperationResult.Failure(
                "The supplied IDs must contain every tour stop exactly once.");
        }

        if (stops.Count == 0)
            return OperationResult.Success("There are no stops to reorder.");

        await using var transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        var maxOrder = stops.Max(s => s.StopOrder);
        var offset = checked(maxOrder + stops.Count + 1);

        foreach (var stop in stops)
            stop.StopOrder = checked(stop.StopOrder + offset);

        await _context.SaveChangesAsync(cancellationToken);

        for (var i = 0; i < request.TourStopIds.Count; i++)
        {
            var stop = stops.First(s =>
                s.TourStopId == request.TourStopIds[i]);

            stop.StopOrder = i + 1;
        }

        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return OperationResult.Success("Tour stops reordered successfully.");
    }

    // =========================
    // Departures
    // =========================

    public async Task<DataResult<Guid>> CreateDepartureAsync(
        Guid userId,
        Guid tourId,
        CreateDepartureRequest request,
        CancellationToken cancellationToken = default)
    {
        var tour = await GetOwnedTourAsync(userId, tourId, cancellationToken);

        if (tour is null)
            return DataResult<Guid>.Failure("Tour not found or access denied.");

        if (request.StartAt <= DateTime.UtcNow ||
            request.EndAt <= request.StartAt ||
            request.Capacity <= 0)
        {
            return DataResult<Guid>.Failure(
                "Start date must be in the future, end date must be after start date, and capacity must be positive.");
        }

        var departure = new Departure
        {
            DepartureId = Guid.NewGuid(),
            TourId = tourId,
            StartAt = request.StartAt,
            EndAt = request.EndAt,
            Capacity = request.Capacity,
            Status = DepartureStatus.Open
        };

        _context.Departures.Add(departure);
        await _context.SaveChangesAsync(cancellationToken);

        return DataResult<Guid>.Success(
            departure.DepartureId, "Departure created successfully.");
    }

    public async Task<DataResult<List<DepartureDto>>> GetDeparturesAsync(
        Guid tourId,
        CancellationToken cancellationToken = default)
    {
        var tourExists = await _context.Tours
            .AnyAsync(t => t.TourId == tourId, cancellationToken);

        if (!tourExists)
            return DataResult<List<DepartureDto>>.Failure("Tour not found.");

        var departures = await _context.Departures
            .Where(d => d.TourId == tourId)
            .OrderBy(d => d.StartAt)
            .Select(d => new DepartureDto
            {
                DepartureId = d.DepartureId,
                TourId = d.TourId,
                StartAt = d.StartAt,
                EndAt = d.EndAt,
                Capacity = d.Capacity,
                AvailableSeats = d.Capacity -
                    (d.Bookings
                        .Where(booking => booking.Status == BookingStatus.Confirmed)
                        .Sum(booking => (int?)booking.ParticipantCount) ?? 0),
                Status = d.Status
            })
            .ToListAsync(cancellationToken);

        return DataResult<List<DepartureDto>>.Success(departures);
    }

    public async Task<DataResult<DepartureDto>> GetDepartureByIdAsync(
        Guid departureId,
        CancellationToken cancellationToken = default)
    {
        var departure = await _context.Departures
            .Where(d => d.DepartureId == departureId)
            .Select(d => new DepartureDto
            {
                DepartureId = d.DepartureId,
                TourId = d.TourId,
                StartAt = d.StartAt,
                EndAt = d.EndAt,
                Capacity = d.Capacity,
                AvailableSeats = d.Capacity -
                    (d.Bookings
                        .Where(booking => booking.Status == BookingStatus.Confirmed)
                        .Sum(booking => (int?)booking.ParticipantCount) ?? 0),
                Status = d.Status
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (departure is null)
            return DataResult<DepartureDto>.Failure("Departure not found.");

        return DataResult<DepartureDto>.Success(departure);
    }

    public async Task<OperationResult> UpdateDepartureAsync(
        Guid userId,
        Guid departureId,
        UpdateDepartureRequest request,
        CancellationToken cancellationToken = default)
    {
        var departure = await _context.Departures
            .Include(d => d.Tour)
            .FirstOrDefaultAsync(d => d.DepartureId == departureId,
                cancellationToken);

        if (departure is null)
            return OperationResult.Failure("Departure not found.");

        var tour = await GetOwnedTourAsync(
            userId, departure.TourId, cancellationToken);

        if (tour is null)
            return OperationResult.Failure("Access denied.");

        if (departure.Status != DepartureStatus.Open)
            return OperationResult.Failure(
                "Only open departures can be updated.");

        if (request.StartAt <= DateTime.UtcNow ||
            request.EndAt <= request.StartAt ||
            request.Capacity <= 0)
        {
            return OperationResult.Failure(
                "Invalid dates or capacity.");
        }

        departure.StartAt = request.StartAt;
        departure.EndAt = request.EndAt;
        departure.Capacity = request.Capacity;

        await _context.SaveChangesAsync(cancellationToken);

        return OperationResult.Success("Departure updated successfully.");
    }

    public async Task<OperationResult> CancelDepartureAsync(
        Guid userId,
        Guid departureId,
        CancellationToken cancellationToken = default)
    {
        var departure = await _context.Departures
            .FirstOrDefaultAsync(d => d.DepartureId == departureId,
                cancellationToken);

        if (departure is null)
            return OperationResult.Failure("Departure not found.");

        var tour = await GetOwnedTourAsync(
            userId, departure.TourId, cancellationToken);

        if (tour is null)
            return OperationResult.Failure("Access denied.");

        if (departure.Status != DepartureStatus.Open)
            return OperationResult.Failure(
                "Only open departures can be cancelled.");

        departure.Status = DepartureStatus.Cancelled;

        await _context.SaveChangesAsync(cancellationToken);

        return OperationResult.Success("Departure cancelled successfully.");
    }

    // =========================
    // Private Helpers
    // =========================

    private async Task<Company?> GetPrimaryCompanyAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await _context.CompanyMembers
            .Where(cm => cm.UserId == userId && cm.IsPrimaryContact)
            .Select(cm => cm.Company)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private async Task<Guid?> GetMemberCompanyIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await _context.CompanyMembers
            .Where(cm => cm.UserId == userId)
            .OrderByDescending(cm => cm.IsPrimaryContact)
            .Select(cm => (Guid?)cm.CompanyId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private async Task<Tour?> GetOwnedTourAsync(
        Guid userId,
        Guid tourId,
        CancellationToken cancellationToken)
    {
        return await _context.Tours
            .Where(t => t.TourId == tourId &&
                _context.CompanyMembers.Any(cm =>
                    cm.CompanyId == t.CompanyId &&
                    cm.UserId == userId &&
                    cm.IsPrimaryContact))
            .FirstOrDefaultAsync(cancellationToken);
    }

    private static CompanyDetailsDto MapCompany(
        Company company,
        bool isPrimaryContact)
    {
        return new CompanyDetailsDto
        {
            CompanyId = company.CompanyId,
            Name = company.Name,
            LicenseNumber = company.LicenseNumber,
            VerificationStatus = company.VerificationStatus,
            CreatedAt = company.CreatedAt,
            IsPrimaryContact = isPrimaryContact
        };
    }

    private static readonly Expression<Func<Tour, TourDto>> TourProjection =
    t => new TourDto
    {
        TourId = t.TourId,
        CompanyId = t.CompanyId,
        Title = t.Title,
        Description = t.Description,
        PricePerPerson = t.PricePerPerson,
        Currency = t.Currency,
        DurationDays = t.DurationDays,
        IsPublished = t.IsPublished
    };

    private static CompanyResult CompanyFailure(string message)
    {
        return new CompanyResult
        {
            Succeeded = false,
            Message = message,
            Errors = new List<string> { message }
        };
    }
}
