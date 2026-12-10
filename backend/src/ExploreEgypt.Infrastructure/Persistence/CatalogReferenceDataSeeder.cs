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

    private static readonly (string Governorate, string Category, string Name, string Description, string Address, decimal Latitude, decimal Longitude, bool IsHiddenGem)[] SamplePlaces =
    [
        ("Giza", "Historical Sites", "Great Pyramid of Giza", "The pyramid of Khufu on the Giza Plateau, one of Egypt's best-known ancient monuments.", "Giza Plateau, Giza", 29.9792m, 31.1342m, false),
        ("Giza", "Museums", "Grand Egyptian Museum", "A museum dedicated to ancient Egyptian civilization, located near the Giza Pyramids at El Remayah Square.", "El Remayah Square, Cairo-Alexandria Desert Road, Giza", 29.9950m, 31.1193m, false),
        ("Luxor", "Historical Sites", "Karnak Temple Complex", "A vast temple complex on the east bank of the Nile, built and expanded over many centuries.", "El-Karnak, Luxor", 25.7188m, 32.6573m, false),
        ("Alexandria", "Museums", "Bibliotheca Alexandrina", "A major library and cultural center on Alexandria's Mediterranean waterfront.", "El Shatby, Alexandria", 31.2089m, 29.9092m, false),
        ("Cairo", "Museums", "Egyptian Museum (Tahrir)", "The historic Egyptian Museum located at Tahrir Square in downtown Cairo.", "Tahrir Square, Downtown Cairo", 30.0478m, 31.2333m, false),
        ("Damietta", "Beaches", "Ras El Bar", "A coastal resort city in Damietta at the meeting point of the Nile and the Mediterranean Sea.", "Ras El Bar, Damietta", 31.5125m, 31.8256m, false),
        ("Faiyum", "Nature and Wildlife", "Wadi Al-Hitan (Whale Valley)", "A protected fossil site in Wadi El-Rayan where whale fossils document the evolution of whales.", "Wadi El-Rayan Protected Area, Faiyum", 29.3333m, 30.1833m, true)
    ];

    private static readonly (string PlaceName, string ImageUrl, string AltText)[] SamplePlaceImages =
    [
        ("Great Pyramid of Giza", "https://thumb.wikimedia.org/wikipedia/commons/thumb/1/10/The_Great_Pyramid_%26_The_Pyramid_of_Khafre_with_the_Great_Sphinx_in_the_foreground.jpg/1280px-The_Great_Pyramid_%26_The_Pyramid_of_Khafre_with_the_Great_Sphinx_in_the_foreground.jpg", "The Great Pyramid and Pyramid of Khafre with the Great Sphinx in the foreground. Photo by Slyronit, CC BY-SA 4.0."),
        ("Grand Egyptian Museum", "https://upload.wikimedia.org/wikipedia/commons/6/60/Grand_Egyptian_Museum.jpg", "The Grand Egyptian Museum. Photo by Mohamed abdelzaher, CC BY-SA 4.0."),
        ("Karnak Temple Complex", "https://upload.wikimedia.org/wikipedia/commons/5/50/Karnak_Temple_%2C_Luxor_%2C_Egypt.jpg", "Karnak Temple in Luxor. Photo by Ashrafkhfagh, CC BY-SA 4.0."),
        ("Bibliotheca Alexandrina", "https://upload.wikimedia.org/wikipedia/commons/3/37/Egypt%2C_Alexandria%2C_Bibliotheca_Alexandrina.jpg", "Bibliotheca Alexandrina exterior. Photo by Vyacheslav Argenberg, CC BY 4.0."),
        ("Egyptian Museum (Tahrir)", "https://upload.wikimedia.org/wikipedia/commons/d/d1/Facade_of_the_Egyptian_Museum%2C_Tahrir_Square%2C_Cairo%2C_Egypt1.jpg", "Egyptian Museum façade in Tahrir Square. Photo by Diego Delso, CC BY-SA 3.0."),
        ("Ras El Bar", "https://upload.wikimedia.org/wikipedia/commons/6/62/Red_lighthouse.jpg", "Ras El Bar lighthouse on the Mediterranean coast. Photo by Myousry6666, CC BY-SA 4.0."),
        ("Wadi Al-Hitan (Whale Valley)", "https://upload.wikimedia.org/wikipedia/commons/b/ba/Wadi_al_hitan.jpg", "Fossil landscape at Wadi Al-Hitan. Photo by Omar awaad, CC BY-SA 4.0.")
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
                IsHiddenGem = sample.IsHiddenGem,
                IsPublished = false
            });
        }

        await dbContext.SaveChangesAsync();

        var samplePlaceNames = SamplePlaceImages.Select(image => image.PlaceName).ToArray();
        var seededPlaces = await dbContext.Places
            .Include(place => place.Images)
            .Where(place => samplePlaceNames.Contains(place.Name))
            .ToListAsync();

        var placesByName = seededPlaces.ToDictionary(
            place => place.Name,
            StringComparer.OrdinalIgnoreCase);

        foreach (var image in SamplePlaceImages)
        {
            if (!placesByName.TryGetValue(image.PlaceName, out var place))
            {
                continue;
            }

            if (string.Equals(image.PlaceName, "Great Pyramid of Giza", StringComparison.OrdinalIgnoreCase))
            {
                var primaryImage = place.Images.FirstOrDefault(existing => existing.IsPrimary)
                    ?? place.Images.FirstOrDefault();
                if (primaryImage is not null)
                {
                    primaryImage.ImageUrl = image.ImageUrl;
                    primaryImage.AltText = image.AltText;
                    primaryImage.IsPrimary = true;
                    continue;
                }
            }

            if (place.Images.Count > 0)
            {
                continue;
            }

            dbContext.PlaceImages.Add(new PlaceImage
            {
                PlaceImageId = Guid.NewGuid(),
                PlaceId = place.PlaceId,
                ImageUrl = image.ImageUrl,
                AltText = image.AltText,
                IsPrimary = true,
                DisplayOrder = 0
            });
        }

        await dbContext.SaveChangesAsync();
    }
}
