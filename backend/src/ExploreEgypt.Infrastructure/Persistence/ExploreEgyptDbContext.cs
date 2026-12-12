using ExploreEgypt.Domain.Common;
using ExploreEgypt.Domain.Entities.Catalog;
using ExploreEgypt.Domain.Entities.Engagement;
using ExploreEgypt.Domain.Entities.Marketplace;
using ExploreEgypt.Domain.Entities.Planner;
using ExploreEgypt.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

using BookingEntity = ExploreEgypt.Domain.Entities.Booking.Booking;

namespace ExploreEgypt.Infrastructure.Persistence;

public class ExploreEgyptDbContext
    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    public ExploreEgyptDbContext(
        DbContextOptions<ExploreEgyptDbContext> options)
        : base(options)
    {
    }

    // Catalog
    public DbSet<Governorate> Governorates => Set<Governorate>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Place> Places => Set<Place>();
    public DbSet<PlaceImage> PlaceImages => Set<PlaceImage>();
    public DbSet<PlaceFee> PlaceFees => Set<PlaceFee>();
    public DbSet<FacilityType> FacilityTypes => Set<FacilityType>();
    public DbSet<Facility> Facilities => Set<Facility>();
    public DbSet<PlaceFacility> PlaceFacilities => Set<PlaceFacility>();

    // Marketplace
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<CompanyMember> CompanyMembers => Set<CompanyMember>();
    public DbSet<CompanyDocument> CompanyDocuments => Set<CompanyDocument>();
    public DbSet<Tour> Tours => Set<Tour>();
    public DbSet<TourStop> TourStops => Set<TourStop>();
    public DbSet<Departure> Departures => Set<Departure>();

    // Booking
    public DbSet<BookingEntity> Bookings => Set<BookingEntity>();

    // Engagement
    public DbSet<PlaceReview> PlaceReviews => Set<PlaceReview>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<CompanyReview> CompanyReviews => Set<CompanyReview>();

    // Planner
    public DbSet<Itinerary> Itineraries => Set<Itinerary>();
    public DbSet<ItineraryItem> ItineraryItems => Set<ItineraryItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Preserve ASP.NET Identity mappings.
        base.OnModelCreating(modelBuilder);

        // Apply all IEntityTypeConfiguration classes in Infrastructure.
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ExploreEgyptDbContext).Assembly);

        // Global Soft Delete Query Filters.
        modelBuilder.Entity<Place>()
            .HasQueryFilter(x => !x.IsDeleted);

        modelBuilder.Entity<Company>()
            .HasQueryFilter(x => !x.IsDeleted);

        modelBuilder.Entity<Tour>()
            .HasQueryFilter(x => !x.IsDeleted);

        modelBuilder.Entity<PlaceReview>()
            .HasQueryFilter(x => !x.IsDeleted);

        modelBuilder.Entity<CompanyReview>()
            .HasQueryFilter(x => !x.IsDeleted);
    }

    public override int SaveChanges()
    {
        ApplySoftDelete();
        return base.SaveChanges();
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplySoftDelete();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        ApplySoftDelete();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        ApplySoftDelete();
        return base.SaveChangesAsync(
            acceptAllChangesOnSuccess,
            cancellationToken);
    }

    private void ApplySoftDelete()
    {
        var deletedEntries = ChangeTracker
            .Entries()
            .Where(entry =>
                entry.State == EntityState.Deleted &&
                entry.Entity is ISoftDeletable)
            .ToList();

        foreach (var entry in deletedEntries)
        {
            var entity = (ISoftDeletable)entry.Entity;

            if (!entity.IsDeleted)
            {
                entity.IsDeleted = true;
                entity.DeletedAt = DateTime.UtcNow;
            }

            

            entry.State = EntityState.Modified;
        }
    }
}