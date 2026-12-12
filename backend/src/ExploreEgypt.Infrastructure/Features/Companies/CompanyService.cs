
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
using ExploreEgypt.Application.Common.Results;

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

    public async Task<Result<Guid>> RegisterCompanyAsync(
    Guid userId,
    CreateCompanyRequest request,
    CompanyDocumentUpload tourismLicense,
    CompanyDocumentUpload commercialRegistration,
    CancellationToken cancellationToken = default)
    {
        var userExists = await _context.Users
            .AnyAsync(u => u.Id == userId, cancellationToken);

        if (!userExists)
            return Result<Guid>.Failure("User not found.", errorCode: ResultErrorCode.NotFound);

        var licenseExists = await _context.Companies
            .AnyAsync(c => c.LicenseNumber == request.LicenseNumber.Trim(),
                cancellationToken);

        if (licenseExists)
            return Result<Guid>.Failure("This license number is already registered.", errorCode: ResultErrorCode.Conflict);

        var alreadyHasCompany = await _context.CompanyMembers
            .AnyAsync(cm => cm.UserId == userId && cm.IsPrimaryContact,
                cancellationToken);

        if (alreadyHasCompany)
            return Result<Guid>.Failure("You already own a company.", errorCode: ResultErrorCode.Conflict);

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

            return Result<Guid>.Success(company.CompanyId, "Company registered successfully with documents and is pending approval.");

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

            return Result<Guid>.Failure(
                "Company registration failed while saving documents. Please try again.",
                errorCode: ResultErrorCode.Validation);

        }

    }

    public async Task<Result<CompanyDetailsDto>> GetMyCompanyAsync(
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
            return Result<CompanyDetailsDto>.Failure(
                "You are not a member of any company.",
                errorCode: ResultErrorCode.NotFound);

        return Result<CompanyDetailsDto>.Success(
            MapCompany(membership.Company, membership.IsPrimaryContact));
    }
    public async Task<Result<CompanyDetailsDto>> GetCompanyByIdAsync(
    Guid companyId,
    CancellationToken cancellationToken = default)
    {
        var company = await _context.Companies
            .FirstOrDefaultAsync(c => c.CompanyId == companyId,
                cancellationToken);

        if (company is null)
            return Result<CompanyDetailsDto>.Failure(
                "Company not found.",
                errorCode: ResultErrorCode.NotFound);

        return Result<CompanyDetailsDto>.Success(MapCompany(company, false));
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

    public async Task<Result<bool>> UpdateCompanyAsync(
        Guid userId,
        UpdateCompanyRequest request,
        CancellationToken cancellationToken = default)
    {
        var company = await GetPrimaryCompanyAsync(userId, cancellationToken);

        if (company is null)
            return Result<bool>.Failure(
                "You are not authorized to update a company.",
                errorCode: ResultErrorCode.Forbidden);

        company.Name = request.Name.Trim();

        await _context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true, "Company updated successfully.");
    }

    // =========================
    // Company Members
    // =========================

    public async Task<Result<List<CompanyMemberDto>>> GetMembersAsync(
    Guid userId,
    CancellationToken cancellationToken = default)
    {
        var companyId = await GetMemberCompanyIdAsync(userId, cancellationToken);

        if (companyId is null)
            return Result<List<CompanyMemberDto>>.Failure(
                "You are not a member of any company.",
                errorCode: ResultErrorCode.NotFound);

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

        return Result<List<CompanyMemberDto>>.Success(members);
    }

    

    public async Task<Result<bool>> AddMemberAsync(
     Guid userId,
     AddCompanyMemberRequest request,
     CancellationToken cancellationToken = default)
    {
        var company = await GetPrimaryCompanyAsync(userId, cancellationToken);

        if (company is null)
            return Result<bool>.Failure(
                "Only the primary contact can add company members.",
                errorCode: ResultErrorCode.Forbidden);

        var userExists = await _context.Users
            .AnyAsync(u => u.Id == request.UserId, cancellationToken);

        if (!userExists)
            return Result<bool>.Failure(
                "User not found.",
                errorCode: ResultErrorCode.NotFound);

        var alreadyMember = await _context.CompanyMembers
            .AnyAsync(cm =>
                cm.CompanyId == company.CompanyId &&
                cm.UserId == request.UserId,
                cancellationToken);

        if (alreadyMember)
            return Result<bool>.Failure(
                "This user is already a company member.",
                errorCode: ResultErrorCode.Conflict);

        _context.CompanyMembers.Add(new CompanyMember
        {
            CompanyMemberId = Guid.NewGuid(),
            CompanyId = company.CompanyId,
            UserId = request.UserId,
            IsPrimaryContact = false,
            JoinedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true, "Member added successfully.");
    }



    public async Task<Result<bool>> RemoveMemberAsync(
    Guid userId,
    Guid memberId,
    CancellationToken cancellationToken = default)
    {
        var company = await GetPrimaryCompanyAsync(userId, cancellationToken);

        if (company is null)
            return Result<bool>.Failure(
                "Only the primary contact can remove members.",
                errorCode: ResultErrorCode.Forbidden);

        var member = await _context.CompanyMembers
            .FirstOrDefaultAsync(cm =>
                cm.CompanyMemberId == memberId &&
                cm.CompanyId == company.CompanyId,
                cancellationToken);

        if (member is null)
            return Result<bool>.Failure(
                "Company member not found.",
                errorCode: ResultErrorCode.NotFound);

        if (member.IsPrimaryContact)
            return Result<bool>.Failure(
                "The primary contact cannot be removed.",
                errorCode: ResultErrorCode.Conflict);

        _context.CompanyMembers.Remove(member);

        await _context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true, "Member removed successfully.");
    }
    // =========================
    // Company Verification
    // =========================

    public async Task<Result<List<CompanyDocumentDto>>> GetCompanyDocumentsAsync(
    Guid companyId,
    CancellationToken cancellationToken = default)
    {
        var companyExists = await _context.Companies
            .AnyAsync(c => c.CompanyId == companyId, cancellationToken);

        if (!companyExists)
            return Result<List<CompanyDocumentDto>>.Failure(
                "Company not found.",
                errorCode: ResultErrorCode.NotFound);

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

        return Result<List<CompanyDocumentDto>>.Success(documents);
    }

    public async Task<Result<CompanyDocumentDownloadDto>> DownloadCompanyDocumentAsync(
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
            return Result<CompanyDocumentDownloadDto>.Failure(
                "Company document not found.",
                errorCode: ResultErrorCode.NotFound);

        var stream = await _documentStorage.OpenReadAsync(
            companyId,
            document.StoredFileName,
            cancellationToken);

        if (stream is null)
            return Result<CompanyDocumentDownloadDto>.Failure(
                "The document file could not be found in storage.",
                errorCode: ResultErrorCode.NotFound);

        return Result<CompanyDocumentDownloadDto>.Success(
            new CompanyDocumentDownloadDto
            {
                Content = stream,
                FileName = document.OriginalFileName,
                ContentType = document.ContentType
            });
    }

    public async Task<Result<bool>> ReviewCompanyAsync(
      Guid adminId,
      Guid companyId,
      ReviewCompanyRequest request,
      CancellationToken cancellationToken = default)
    {
        if (request.Status is not CompanyVerificationStatus.Approved
            and not CompanyVerificationStatus.Rejected)
        {
            return Result<bool>.Failure(
                "The review status must be Approved or Rejected.",
                errorCode: ResultErrorCode.Validation);
        }

        var company = await _context.Companies
            .FirstOrDefaultAsync(
                c => c.CompanyId == companyId,
                cancellationToken);

        if (company is null)
            return Result<bool>.Failure(
                "Company not found.",
                errorCode: ResultErrorCode.NotFound);

        if (company.VerificationStatus != CompanyVerificationStatus.Pending)
            return Result<bool>.Failure(
                "This company has already been reviewed.",
                errorCode: ResultErrorCode.Conflict);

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
                return Result<bool>.Failure(
                    "Company cannot be approved without both required documents.",
                    errorCode: ResultErrorCode.Conflict);
            }

            var ownerUserId = await _context.CompanyMembers
                .Where(cm => cm.CompanyId == companyId && cm.IsPrimaryContact)
                .Select(cm => cm.UserId)
                .FirstOrDefaultAsync(cancellationToken);

            if (ownerUserId == Guid.Empty)
            {
                return Result<bool>.Failure(
                    "Company cannot be approved without a primary contact.",
                    errorCode: ResultErrorCode.Conflict);
            }

            var owner = await _userManager.FindByIdAsync(
                ownerUserId.ToString());

            if (owner is null)
            {
                return Result<bool>.Failure(
                    "The company owner account was not found.",
                    errorCode: ResultErrorCode.NotFound);
            }

            var roleResult = await _userManager.AddToRoleAsync(owner, "Company");

            if (!roleResult.Succeeded)
            {
                return Result<bool>.Failure(
                    "The Company role could not be assigned to the owner.",
                    errorCode: ResultErrorCode.Validation);
            }

            var stampResult = await _userManager.UpdateSecurityStampAsync(owner);

            if (!stampResult.Succeeded)
            {
                return Result<bool>.Failure(
                    "The owner's existing tokens could not be invalidated.",
                    errorCode: ResultErrorCode.Validation);
            }
        }

        company.VerificationStatus = request.Status;

        company.ReviewedByUserId = adminId;

        company.ReviewedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true,
            $"Company {request.Status.ToString().ToLowerInvariant()} successfully.");
    }

    // =========================
    // Tours
    // =========================

    public async Task<Result<Guid>> CreateTourAsync(
    Guid userId,
    CreateTourRequest request,
    CancellationToken cancellationToken = default)
    {
        var company = await GetPrimaryCompanyAsync(userId, cancellationToken);

        if (company is null)
            return Result<Guid>.Failure(
                "Only the primary contact can create tours.",
                errorCode: ResultErrorCode.Forbidden);

        if (company.VerificationStatus != CompanyVerificationStatus.Approved)
            return Result<Guid>.Failure(
                "Your company must be approved before creating tours.",
                errorCode: ResultErrorCode.Conflict);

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

        return Result<Guid>.Success(
            tour.TourId, "Tour created successfully.");
    }

    public async Task<Result<List<TourDto>>> GetMyToursAsync(
    Guid userId,
    CancellationToken cancellationToken = default)
    {
        var companyId = await GetMemberCompanyIdAsync(userId, cancellationToken);

        if (companyId is null)
            return Result<List<TourDto>>.Failure(
                "You are not a member of any company.",
                errorCode: ResultErrorCode.NotFound);

        var tours = await _context.Tours
            .Where(t => t.CompanyId == companyId.Value)
            .OrderByDescending(t => t.TourId)
            .Select(TourProjection)
            .ToListAsync(cancellationToken);

        return Result<List<TourDto>>.Success(tours);
    }

    public async Task<Result<List<TourDto>>> GetPublishedToursAsync(
     CancellationToken cancellationToken = default)
    {
        var tours = await _context.Tours
            .Where(t => t.IsPublished &&
                t.Company.VerificationStatus == CompanyVerificationStatus.Approved)
            .OrderBy(t => t.Title)
            .Select(TourProjection)
            .ToListAsync(cancellationToken);

        return Result<List<TourDto>>.Success(tours);
    }

    public async Task<IReadOnlyList<PublicTourOfferDto>> SearchPublicTourOffersAsync(
        decimal? minPrice,
        decimal? maxPrice,
        string? currency,
        DateOnly? departureFrom,
        DateOnly? departureTo,
        int? governorateId,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var fromUtc = departureFrom?.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toExclusiveUtc = departureTo?.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

        var tours = _context.Tours.Where(tour =>
            tour.IsPublished &&
            tour.Company.VerificationStatus == CompanyVerificationStatus.Approved);

        if (minPrice.HasValue) tours = tours.Where(tour => tour.PricePerPerson >= minPrice.Value);
        if (maxPrice.HasValue) tours = tours.Where(tour => tour.PricePerPerson <= maxPrice.Value);
        if ((minPrice.HasValue || maxPrice.HasValue) && !string.IsNullOrWhiteSpace(currency))
        {
            var selectedCurrency = currency.Trim().ToUpperInvariant();
            tours = tours.Where(tour => tour.Currency == selectedCurrency);
        }
        if (governorateId.HasValue)
        {
            tours = tours.Where(tour => tour.Stops.Any(stop => stop.Place.GovernorateId == governorateId.Value));
        }

        var offers = await tours
            .SelectMany(tour => tour.Departures
                .Where(departure => departure.Status == DepartureStatus.Open
                    && departure.StartAt > now
                    && (!fromUtc.HasValue || departure.StartAt >= fromUtc.Value)
                    && (!toExclusiveUtc.HasValue || departure.StartAt < toExclusiveUtc.Value))
                .Select(departure => new PublicTourOfferDto
                {
                    TourId = tour.TourId,
                    DepartureId = departure.DepartureId,
                    CompanyId = tour.CompanyId,
                    CompanyName = tour.Company.Name,
                    Title = tour.Title,
                    Description = tour.Description,
                    PricePerPerson = tour.PricePerPerson,
                    Currency = tour.Currency,
                    DurationDays = tour.DurationDays,
                    StartAt = departure.StartAt,
                    EndAt = departure.EndAt,
                    AvailableSeats = departure.Capacity -
                        (departure.Bookings
                            .Where(booking => booking.Status == BookingStatus.Confirmed)
                            .Sum(booking => (int?)booking.ParticipantCount) ?? 0),
                    GovernorateId = governorateId ?? tour.Stops.OrderBy(stop => stop.StopOrder)
                        .Select(stop => (int?)stop.Place.GovernorateId).FirstOrDefault(),
                    GovernorateName = governorateId.HasValue
                        ? _context.Governorates.Where(governorate => governorate.GovernorateId == governorateId.Value)
                            .Select(governorate => governorate.Name).FirstOrDefault() ?? string.Empty
                        : tour.Stops.OrderBy(stop => stop.StopOrder)
                            .Select(stop => stop.Place.Governorate.Name).FirstOrDefault() ?? string.Empty
                }))
            .Where(offer => offer.AvailableSeats > 0)
            .OrderBy(offer => offer.PricePerPerson)
            .ThenBy(offer => offer.StartAt)
            .ToListAsync(cancellationToken);

        return offers;
    }

    public async Task<Result<List<PlaceTourDto>>> GetAvailableToursForPlaceAsync(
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

        return Result<List<PlaceTourDto>>.Success(departures);
    }

    public async Task<Result<TourDto>> GetTourByIdAsync(
        Guid tourId,
        CancellationToken cancellationToken = default)
    {
        var tour = await _context.Tours
            .Where(t => t.TourId == tourId && t.IsPublished &&
                t.Company.VerificationStatus == CompanyVerificationStatus.Approved)
            .Select(TourProjection)
            .FirstOrDefaultAsync(cancellationToken);

        if (tour is null)
            return Result<TourDto>.Failure(
                "Published tour not found.",
                errorCode: ResultErrorCode.NotFound);

        return Result<TourDto>.Success(tour);
    }

    public async Task<Result<bool>> UpdateTourAsync(
    Guid userId,
    Guid tourId,
    UpdateTourRequest request,
    CancellationToken cancellationToken = default)
    {
        var tour = await GetOwnedTourAsync(userId, tourId, cancellationToken);

        if (tour is null)
            return Result<bool>.Failure(
                "Tour not found or access denied.",
                errorCode: ResultErrorCode.NotFound);

        tour.Title = request.Title.Trim();
        tour.Description = request.Description.Trim();
        tour.PricePerPerson = request.PricePerPerson;
        tour.Currency = request.Currency.Trim().ToUpperInvariant();
        tour.DurationDays = request.DurationDays;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true, "Tour updated successfully.");
    }
    public async Task<Result<bool>> DeleteTourAsync(
    Guid userId,
    Guid tourId,
    CancellationToken cancellationToken = default)
    {
        var tour = await GetOwnedTourAsync(userId, tourId, cancellationToken);

        if (tour is null)
            return Result<bool>.Failure(
                "Tour not found or access denied.",
                errorCode: ResultErrorCode.NotFound);

        var hasDepartures = await _context.Departures
            .AnyAsync(d => d.TourId == tourId, cancellationToken);

        if (hasDepartures)
            return Result<bool>.Failure(
                "A tour with departures cannot be deleted. Unpublish it instead.",
                errorCode: ResultErrorCode.Conflict);

        _context.Tours.Remove(tour);

        await _context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true, "Tour deleted successfully.");
    }
    public async Task<Result<bool>> SetTourPublishedAsync(
     Guid userId,
     Guid tourId,
     bool isPublished,
     CancellationToken cancellationToken = default)
    {
        var tour = await GetOwnedTourAsync(userId, tourId, cancellationToken);

        if (tour is null)
            return Result<bool>.Failure(
                "Tour not found or access denied.",
                errorCode: ResultErrorCode.NotFound);

        if (isPublished)
        {
            var companyApproved = await _context.Companies
                .AnyAsync(c =>
                    c.CompanyId == tour.CompanyId &&
                    c.VerificationStatus == CompanyVerificationStatus.Approved,
                    cancellationToken);

            if (!companyApproved)
                return Result<bool>.Failure(
                    "Your company must be approved before publishing tours.",
                    errorCode: ResultErrorCode.Conflict);
        }

        tour.IsPublished = isPublished;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true,
            isPublished ? "Tour published successfully."
                        : "Tour unpublished successfully.");
    }

    // =========================
    // Tour Stops
    // =========================

    public async Task<Result<List<TourStopDto>>> GetTourStopsAsync(
    Guid tourId,
    CancellationToken cancellationToken = default)
    {
        var exists = await _context.Tours
            .AnyAsync(t => t.TourId == tourId, cancellationToken);

        if (!exists)
            return Result<List<TourStopDto>>.Failure(
                "Tour not found.",
                errorCode: ResultErrorCode.NotFound);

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

        return Result<List<TourStopDto>>.Success(stops);
    }

    public async Task<Result<bool>> AddTourStopAsync(
     Guid userId,
     Guid tourId,
     AddTourStopRequest request,
     CancellationToken cancellationToken = default)
    {
        var tour = await GetOwnedTourAsync(userId, tourId, cancellationToken);

        if (tour is null)
            return Result<bool>.Failure(
                "Tour not found or access denied.",
                errorCode: ResultErrorCode.NotFound);

        var placeExists = await _context.Places
            .AnyAsync(p => p.PlaceId == request.PlaceId, cancellationToken);

        if (!placeExists)
            return Result<bool>.Failure(
                "Place not found.",
                errorCode: ResultErrorCode.NotFound);

        var orderExists = await _context.TourStops
            .AnyAsync(s =>
                s.TourId == tourId && s.StopOrder == request.StopOrder,
                cancellationToken);

        if (orderExists)
            return Result<bool>.Failure(
                "This stop order is already used by another stop.",
                errorCode: ResultErrorCode.Conflict);

        _context.TourStops.Add(new TourStop
        {
            TourStopId = Guid.NewGuid(),
            TourId = tourId,
            PlaceId = request.PlaceId,
            StopOrder = request.StopOrder
        });

        await _context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true, "Tour stop added successfully.");
    }

    public async Task<Result<bool>> UpdateTourStopAsync(
     Guid userId,
     Guid tourId,
     Guid stopId,
     UpdateTourStopRequest request,
     CancellationToken cancellationToken = default)
    {
        var tour = await GetOwnedTourAsync(userId, tourId, cancellationToken);

        if (tour is null)
            return Result<bool>.Failure(
                "Tour not found or access denied.",
                errorCode: ResultErrorCode.NotFound);

        var stop = await _context.TourStops
            .FirstOrDefaultAsync(s =>
                s.TourStopId == stopId && s.TourId == tourId,
                cancellationToken);

        if (stop is null)
            return Result<bool>.Failure(
                "Tour stop not found.",
                errorCode: ResultErrorCode.NotFound);

        var placeExists = await _context.Places
            .AnyAsync(p => p.PlaceId == request.PlaceId, cancellationToken);

        if (!placeExists)
            return Result<bool>.Failure(
                "Place not found.",
                errorCode: ResultErrorCode.NotFound);

        var orderExists = await _context.TourStops
            .AnyAsync(s =>
                s.TourId == tourId &&
                s.TourStopId != stopId &&
                s.StopOrder == request.StopOrder,
                cancellationToken);

        if (orderExists)
            return Result<bool>.Failure(
                "This stop order is already used by another stop.",
                errorCode: ResultErrorCode.Conflict);

        stop.PlaceId = request.PlaceId;
        stop.StopOrder = request.StopOrder;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true, "Tour stop updated successfully.");
    }
    public async Task<Result<bool>> RemoveTourStopAsync(
     Guid userId,
     Guid tourId,
     Guid stopId,
     CancellationToken cancellationToken = default)
    {
        var tour = await GetOwnedTourAsync(userId, tourId, cancellationToken);

        if (tour is null)
            return Result<bool>.Failure(
                "Tour not found or access denied.",
                errorCode: ResultErrorCode.NotFound);

        var stop = await _context.TourStops
            .FirstOrDefaultAsync(ts =>
                ts.TourStopId == stopId && ts.TourId == tourId,
                cancellationToken);

        if (stop is null)
            return Result<bool>.Failure(
                "Tour stop not found.",
                errorCode: ResultErrorCode.NotFound);

        _context.TourStops.Remove(stop);

        await _context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true, "Tour stop removed successfully.");
    }

    public async Task<Result<bool>> ReorderTourStopsAsync(
     Guid userId,
     Guid tourId,
     ReorderTourStopsRequest request,
     CancellationToken cancellationToken = default)
    {
        var tour = await GetOwnedTourAsync(userId, tourId, cancellationToken);

        if (tour is null)
            return Result<bool>.Failure(
                "Tour not found or access denied.",
                errorCode: ResultErrorCode.NotFound);

        var stops = await _context.TourStops
            .Where(s => s.TourId == tourId)
            .ToListAsync(cancellationToken);

        if (request.TourStopIds.Count != stops.Count ||
            request.TourStopIds.Distinct().Count() != stops.Count ||
            !request.TourStopIds.All(id => stops.Any(s => s.TourStopId == id)))
        {
            return Result<bool>.Failure(
                "The supplied IDs must contain every tour stop exactly once.",
                errorCode: ResultErrorCode.Validation);
        }

        if (stops.Count == 0)
            return Result<bool>.Success(true, "There are no stops to reorder.");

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

        return Result<bool>.Success(true, "Tour stops reordered successfully.");
    }
    // =========================
    // Departures
    // =========================

    public async Task<Result<Guid>> CreateDepartureAsync(
     Guid userId,
     Guid tourId,
     CreateDepartureRequest request,
     CancellationToken cancellationToken = default)
    {
        var tour = await GetOwnedTourAsync(userId, tourId, cancellationToken);

        if (tour is null)
            return Result<Guid>.Failure(
                "Tour not found or access denied.",
                errorCode: ResultErrorCode.NotFound);

        if (request.StartAt <= DateTime.UtcNow ||
            request.EndAt <= request.StartAt ||
            request.Capacity <= 0)
        {
            return Result<Guid>.Failure(
                "Start date must be in the future, end date must be after start date, and capacity must be positive.",
                errorCode: ResultErrorCode.Validation);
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

        return Result<Guid>.Success(
            departure.DepartureId, "Departure created successfully.");
    }

    public async Task<Result<List<DepartureDto>>> GetDeparturesAsync(
     Guid tourId,
     CancellationToken cancellationToken = default)
    {
        var tourExists = await _context.Tours
            .AnyAsync(t => t.TourId == tourId, cancellationToken);

        if (!tourExists)
            return Result<List<DepartureDto>>.Failure(
                "Tour not found.",
                errorCode: ResultErrorCode.NotFound);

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

        return Result<List<DepartureDto>>.Success(departures);
    }

    public async Task<Result<DepartureDto>> GetDepartureByIdAsync(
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
            return Result<DepartureDto>.Failure(
                "Departure not found.",
                errorCode: ResultErrorCode.NotFound);

        return Result<DepartureDto>.Success(departure);
    }
    public async Task<Result<bool>> UpdateDepartureAsync(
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
            return Result<bool>.Failure(
                "Departure not found.",
                errorCode: ResultErrorCode.NotFound);

        var tour = await GetOwnedTourAsync(
            userId, departure.TourId, cancellationToken);

        if (tour is null)
            return Result<bool>.Failure(
                "Access denied.",
                errorCode: ResultErrorCode.Forbidden);

        if (departure.Status != DepartureStatus.Open)
            return Result<bool>.Failure(
                "Only open departures can be updated.",
                errorCode: ResultErrorCode.Conflict);

        if (request.StartAt <= DateTime.UtcNow ||
            request.EndAt <= request.StartAt ||
            request.Capacity <= 0)
        {
            return Result<bool>.Failure(
                "Invalid dates or capacity.",
                errorCode: ResultErrorCode.Validation);
        }

        var confirmedParticipants = await _context.Bookings
            .Where(booking => booking.DepartureId == departureId
                && booking.Status == BookingStatus.Confirmed)
            .SumAsync(booking => (int?)booking.ParticipantCount, cancellationToken) ?? 0;

        if (request.Capacity < confirmedParticipants)
        {
            return Result<bool>.Failure(
                $"Capacity cannot be lower than the {confirmedParticipants} already confirmed traveler(s).",
                errorCode: ResultErrorCode.Conflict);
        }

        departure.StartAt = request.StartAt;
        departure.EndAt = request.EndAt;
        departure.Capacity = request.Capacity;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true, "Departure updated successfully.");
    }
    public async Task<Result<bool>> CancelDepartureAsync(
     Guid userId,
     Guid departureId,
     CancellationToken cancellationToken = default)
    {
        var departure = await _context.Departures
            .FirstOrDefaultAsync(d => d.DepartureId == departureId,
                cancellationToken);

        if (departure is null)
            return Result<bool>.Failure(
                "Departure not found.",
                errorCode: ResultErrorCode.NotFound);

        var tour = await GetOwnedTourAsync(
            userId, departure.TourId, cancellationToken);

        if (tour is null)
            return Result<bool>.Failure(
                "Access denied.",
                errorCode: ResultErrorCode.Forbidden);

        if (departure.Status != DepartureStatus.Open)
            return Result<bool>.Failure(
                "Only open departures can be cancelled.",
                errorCode: ResultErrorCode.Conflict);

        departure.Status = DepartureStatus.Cancelled;

        var activeBookings = await _context.Bookings
            .Where(booking => booking.DepartureId == departureId
                && (booking.Status == BookingStatus.Pending || booking.Status == BookingStatus.Confirmed))
            .ToListAsync(cancellationToken);
        foreach (var booking in activeBookings)
        {
            booking.Status = BookingStatus.Cancelled;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true, "Departure and its pending or confirmed bookings were cancelled successfully.");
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

    
}
