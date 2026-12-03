using ExploreEgypt.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ExploreEgypt.Infrastructure.Persistence;

/// <summary>Seeds the reference data required to browse the Egyptian place catalog.</summary>
public static class CatalogReferenceDataSeeder
{
    private static readonly string[] GovernorateNames =
    [
        "Alexandria", "Aswan", "Asyut", "Beheira", "Beni Suef",
        "Cairo", "Dakahlia", "Damietta", "Faiyum", "Gharbia",
        "Giza", "Ismailia", "Kafr El Sheikh", "Luxor", "Matrouh",
        "Minya", "Monufia", "New Valley", "North Sinai", "Port Said",
        "Qalyubia", "Qena", "Red Sea", "Sharqia", "South Sinai",
        "Sohag", "Suez"
    ];

    private static readonly (string Name, string Description)[] Categories =
    [
        ("Historical Sites", "Ancient monuments, archaeological sites, and heritage landmarks."),
        ("Museums", "Museums, galleries, and cultural collections."),
        ("Religious Sites", "Mosques, churches, monasteries, and other religious landmarks."),
        ("Beaches", "Beaches and coastal destinations."),
        ("Nature and Wildlife", "Natural reserves, landscapes, and wildlife destinations."),
        ("Parks and Gardens", "Public parks, gardens, and outdoor recreation spaces."),
        ("Entertainment", "Family attractions and entertainment destinations."),
        ("Cultural Experiences", "Local culture, crafts, and community experiences.")
    ];

    private static readonly (string Governorate, string Category, string Name, string Description, string Address, decimal Latitude, decimal Longitude)[] SamplePlaces =
    [
        ("Giza", "Historical Sites", "Great Pyramid of Giza", "The pyramid of Khufu on the Giza Plateau, one of Egypt's best-known ancient monuments.", "Giza Plateau, Giza", 29.9792m, 31.1342m),
        ("Luxor", "Historical Sites", "Karnak Temple Complex", "A vast temple complex on the east bank of the Nile, built and expanded over many centuries.", "El-Karnak, Luxor", 25.7188m, 32.6573m),
        ("Alexandria", "Museums", "Bibliotheca Alexandrina", "A major library and cultural center on Alexandria's Mediterranean waterfront.", "El Shatby, Alexandria", 31.2089m, 29.9092m),
        ("Cairo", "Museums", "Egyptian Museum (Tahrir)", "The historic Egyptian Museum located at Tahrir Square in downtown Cairo.", "Tahrir Square, Downtown Cairo", 30.0478m, 31.2333m),
        ("Damietta", "Beaches", "Ras El Bar", "A coastal resort city in Damietta at the meeting point of the Nile and the Mediterranean Sea.", "Ras El Bar, Damietta", 31.5125m, 31.8256m)
    ];

    /// <summary>Adds missing governorates and top-level place categories.</summary>
    /// <param name="services">Application services used to access the catalog database.</param>
    public static async Task SeedAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ExploreEgyptDbContext>();

        var existingGovernorates = await dbContext.Governorates
            .Select(item => item.Name)
            .ToListAsync();
        var governorateNames = existingGovernorates.ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var name in GovernorateNames)
        {
            if (governorateNames.Add(name))
            {
                dbContext.Governorates.Add(new Governorate
                {
                    Name = name,
                    Description = $"Governorate of {name}, Egypt."
                });
            }
        }

        var existingCategories = await dbContext.Categories
            .Select(item => item.Name)
            .ToListAsync();
        var categoryNames = existingCategories.ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var (name, description) in Categories)
        {
            if (categoryNames.Add(name))
            {
                dbContext.Categories.Add(new Category
                {
                    Name = name,
                    Description = description
                });
            }
        }

        var existingPlaceNames = await dbContext.Places
            .Select(item => item.Name)
            .ToListAsync();
        var placeNames = existingPlaceNames.ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var sample in SamplePlaces)
        {
            if (!placeNames.Add(sample.Name))
            {
                continue;
            }

            var governorateId = await dbContext.Governorates
                .Where(item => item.Name == sample.Governorate)
                .Select(item => (int?)item.GovernorateId)
                .SingleOrDefaultAsync();
            var categoryId = await dbContext.Categories
                .Where(item => item.Name == sample.Category)
                .Select(item => (int?)item.CategoryId)
                .SingleOrDefaultAsync();

            if (governorateId is null || categoryId is null)
            {
                throw new InvalidOperationException(
                    $"Cannot seed place '{sample.Name}' because its governorate or category is missing.");
            }

            dbContext.Places.Add(new Place
            {
                GovernorateId = governorateId.Value,
                CategoryId = categoryId.Value,
                Name = sample.Name,
                Description = sample.Description,
                Address = sample.Address,
                Latitude = sample.Latitude,
                Longitude = sample.Longitude,
                IsHiddenGem = false,
                IsPublished = false
            });
        }

        await dbContext.SaveChangesAsync();
    }
}
