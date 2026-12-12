using ExploreEgypt.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ExploreEgypt.Infrastructure.Persistence;

/// <summary>Seeds development catalog data and demo relationships for places.</summary>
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
        ("Faiyum", "Nature and Wildlife", "Wadi Al-Hitan (Whale Valley)", "A protected fossil site in Wadi El-Rayan where whale fossils document the evolution of whales.", "Wadi El-Rayan Protected Area, Faiyum", 29.3333m, 30.1833m, true),
        ("Cairo", "Religious Sites", "Hanging Church", "A historic Coptic church in Old Cairo, built above the gatehouse of the Roman Babylon Fortress.", "Mar Girgis, Old Cairo, Cairo", 30.0056m, 31.2303m, false),
        ("Cairo", "Parks and Gardens", "Al-Azhar Park", "A landscaped public park in historic Cairo with gardens and views across the city.", "Al-Darb Al-Ahmar, Cairo", 30.0406m, 31.2647m, false),
        ("Giza", "Entertainment", "Pharaonic Village", "A cultural attraction presenting scenes of ancient Egyptian life along a Nile island in Giza.", "3 Bahr El Aazam Street, Giza", 29.9972m, 31.2153m, false),
        ("Aswan", "Cultural Experiences", "Nubian Village", "A Nubian community on the west bank of the Nile near Aswan, known for its colorful homes and local culture.", "Gharb Suhail, Aswan", 24.0616m, 32.8643m, false),
        ("Matrouh", "Historical Sites", "Shali Fortress", "The historic mud-brick citadel at the heart of Siwa Oasis, built from kershef, a local mixture of salt and mud.", "Shali, Siwa Oasis, Matrouh", 29.2014m, 25.5192m, true),
        ("Faiyum", "Cultural Experiences", "Tunis Village", "A village overlooking Lake Qarun, known for its pottery workshops and rural arts community.", "Tunis Village, Youssef Al-Sediq, Faiyum", 29.3974m, 30.4921m, true)
    ];

    private static readonly (string PlaceName, string ImageUrl, string AltText)[] SamplePlaceImages =
    [
        ("Great Pyramid of Giza", "https://thumb.wikimedia.org/wikipedia/commons/thumb/1/10/The_Great_Pyramid_%26_The_Pyramid_of_Khafre_with_the_Great_Sphinx_in_the_foreground.jpg/1280px-The_Great_Pyramid_%26_The_Pyramid_of_Khafre_with_the_Great_Sphinx_in_the_foreground.jpg", "The Great Pyramid and Pyramid of Khafre with the Great Sphinx in the foreground."),
        ("Grand Egyptian Museum", "https://upload.wikimedia.org/wikipedia/commons/6/60/Grand_Egyptian_Museum.jpg", "The Grand Egyptian Museum."),
        ("Karnak Temple Complex", "https://upload.wikimedia.org/wikipedia/commons/5/50/Karnak_Temple_%2C_Luxor_%2C_Egypt.jpg", "Karnak Temple in Luxor."),
        ("Bibliotheca Alexandrina", "https://upload.wikimedia.org/wikipedia/commons/3/37/Egypt%2C_Alexandria%2C_Bibliotheca_Alexandrina.jpg", "Exterior of the Bibliotheca Alexandrina."),
        ("Egyptian Museum (Tahrir)", "https://upload.wikimedia.org/wikipedia/commons/d/d1/Facade_of_the_Egyptian_Museum%2C_Tahrir_Square%2C_Cairo%2C_Egypt1.jpg", "The Egyptian Museum façade in Tahrir Square."),
        ("Ras El Bar", "https://upload.wikimedia.org/wikipedia/commons/6/62/Red_lighthouse.jpg", "The lighthouse at Ras El Bar on the Mediterranean coast."),
        ("Wadi Al-Hitan (Whale Valley)", "https://upload.wikimedia.org/wikipedia/commons/b/ba/Wadi_al_hitan.jpg", "Fossil landscape at Wadi Al-Hitan."),
        ("Hanging Church", "https://commons.wikimedia.org/wiki/Special:FilePath/Hanging_Church-Cairo.jpg?width=1280", "The exterior of the Hanging Church in Old Cairo."),
        ("Al-Azhar Park", "https://commons.wikimedia.org/wiki/Special:FilePath/Azhar_Park_Cairo_View.jpg?width=1280", "A view across Al-Azhar Park toward Cairo."),
        ("Pharaonic Village", "https://commons.wikimedia.org/wiki/Special:FilePath/Pharaonic_Village.jpg?width=1280", "A scene from the Pharaonic Village cultural attraction."),
        ("Nubian Village", "https://commons.wikimedia.org/wiki/Special:FilePath/Nubian_village.jpg?width=1280", "Colorful homes in a Nubian village near Aswan."),
        ("Shali Fortress", "https://commons.wikimedia.org/wiki/Special:FilePath/Shali_Fortress.jpg?width=1280", "The ruins of Shali Fortress in Siwa Oasis."),
        ("Tunis Village", "https://commons.wikimedia.org/wiki/Special:FilePath/Tunis_village_-Fayoum_by_Hatem_Moushir_3.JPG?width=1280", "Traditional buildings in Tunis Village, Faiyum.")
    ];

    private static readonly (string Name, string Description)[] FacilityTypes =
    [
        ("Parking", "Parking facilities used by visitors."),
        ("Visitor Services", "General visitor services near a place."),
        ("Public Transport", "Nearby public transportation options.")
    ];

    private static readonly (string Name, string TypeName, string Address)[] SampleFacilities =
    [
        ("Giza Plateau Visitor Parking (Demo)", "Parking", "Giza Plateau, Giza"),
        ("Grand Egyptian Museum Visitor Services (Demo)", "Visitor Services", "El Remayah Square, Giza"),
        ("Karnak Visitor Services (Demo)", "Visitor Services", "El-Karnak, Luxor"),
        ("Bibliotheca Alexandrina Parking (Demo)", "Parking", "El Shatby, Alexandria"),
        ("Tahrir Metro Access (Demo)", "Public Transport", "Tahrir Square, Downtown Cairo"),
        ("Ras El Bar Visitor Services (Demo)", "Visitor Services", "Ras El Bar, Damietta"),
        ("Wadi Al-Hitan Visitor Services (Demo)", "Visitor Services", "Wadi El-Rayan Protected Area, Faiyum")
    ];

    private static readonly (string PlaceName, string FacilityName)[] SamplePlaceFacilities =
    [
        ("Great Pyramid of Giza", "Giza Plateau Visitor Parking (Demo)"),
        ("Grand Egyptian Museum", "Grand Egyptian Museum Visitor Services (Demo)"),
        ("Karnak Temple Complex", "Karnak Visitor Services (Demo)"),
        ("Bibliotheca Alexandrina", "Bibliotheca Alexandrina Parking (Demo)"),
        ("Egyptian Museum (Tahrir)", "Tahrir Metro Access (Demo)"),
        ("Ras El Bar", "Ras El Bar Visitor Services (Demo)"),
        ("Wadi Al-Hitan (Whale Valley)", "Wadi Al-Hitan Visitor Services (Demo)")
    ];

    private static readonly (string PlaceName, string FeeName, decimal Amount, string Currency)[] SamplePlaceFees =
    [
        ("Great Pyramid of Giza", "Demo admission fee", 100m, "EGP"),
        ("Grand Egyptian Museum", "Demo admission fee", 120m, "EGP"),
        ("Karnak Temple Complex", "Demo admission fee", 80m, "EGP"),
        ("Bibliotheca Alexandrina", "Demo visitor fee", 50m, "EGP"),
        ("Egyptian Museum (Tahrir)", "Demo admission fee", 60m, "EGP"),
        ("Ras El Bar", "Demo visitor fee", 25m, "EGP"),
        ("Wadi Al-Hitan (Whale Valley)", "Demo access fee", 40m, "EGP")
    ];

    /// <summary>Ensures development reference data, published sample places, fees, and facilities exist.</summary>
    /// <param name="services">Application services used to access the catalog database.</param>
    public static async Task SeedAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ExploreEgyptDbContext>();

        await SeedGovernoratesAndCategoriesAsync(dbContext);
        var placesByName = await SeedPlacesAsync(dbContext);
        await SeedPlaceImagesAsync(dbContext);
        await SeedFacilitiesAndFeesAsync(dbContext, placesByName);
    }

    private static async Task SeedGovernoratesAndCategoriesAsync(
        ExploreEgyptDbContext dbContext)
    {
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

        // Save lookup rows before querying their generated IDs for sample places.
        await dbContext.SaveChangesAsync();
    }

    private static async Task<Dictionary<string, Place>> SeedPlacesAsync(
        ExploreEgyptDbContext dbContext)
    {
        var samplePlaceNames = SamplePlaces.Select(place => place.Name).ToArray();
        var places = await dbContext.Places
            .Where(place => samplePlaceNames.Contains(place.Name))
            .ToListAsync();
        var placesByName = places.ToDictionary(
            place => place.Name,
            StringComparer.OrdinalIgnoreCase);

        var governorates = await dbContext.Governorates.ToListAsync();
        var governoratesByName = governorates.ToDictionary(
            item => item.Name,
            item => item.GovernorateId,
            StringComparer.OrdinalIgnoreCase);
        var categories = await dbContext.Categories.ToListAsync();
        var categoriesByName = categories.ToDictionary(
            item => item.Name,
            item => item.CategoryId,
            StringComparer.OrdinalIgnoreCase);

        foreach (var sample in SamplePlaces)
        {
            if (placesByName.TryGetValue(sample.Name, out var existingPlace))
            {
                existingPlace.IsPublished = true;
                existingPlace.PublishedAt ??= DateTime.UtcNow;
                continue;
            }

            if (!governoratesByName.TryGetValue(sample.Governorate, out var governorateId) ||
                !categoriesByName.TryGetValue(sample.Category, out var categoryId))
            {
                throw new InvalidOperationException(
                    $"Cannot seed place '{sample.Name}' because its governorate or category is missing.");
            }

            var newPlace = new Place
            {
                GovernorateId = governorateId,
                CategoryId = categoryId,
                Name = sample.Name,
                Description = sample.Description,
                Address = sample.Address,
                Latitude = sample.Latitude,
                Longitude = sample.Longitude,
                IsHiddenGem = sample.IsHiddenGem,
                IsPublished = true,
                PublishedAt = DateTime.UtcNow
            };

            dbContext.Places.Add(newPlace);
            placesByName.Add(sample.Name, newPlace);
        }

        await dbContext.SaveChangesAsync();

        return placesByName;
    }

    private static async Task SeedPlaceImagesAsync(ExploreEgyptDbContext dbContext)
    {
        var samplePlaceNames = SamplePlaceImages.Select(image => image.PlaceName).ToArray();
        var places = await dbContext.Places
            .Include(place => place.Images)
            .Where(place => samplePlaceNames.Contains(place.Name))
            .ToListAsync();

        var placesByName = places.ToDictionary(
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
                    primaryImage.IsPrimary = true;
                }
            }

            var existingPrimaryImage = place.Images.FirstOrDefault(existing => existing.IsPrimary)
                ?? place.Images.FirstOrDefault();
            if (existingPrimaryImage is not null &&
                (existingPrimaryImage.AltText.Contains("Photo by", StringComparison.OrdinalIgnoreCase) ||
                 existingPrimaryImage.AltText.Contains("CC BY", StringComparison.OrdinalIgnoreCase)))
            {
                // Keep legal image credits in PLACE_PHOTO_CREDITS.md, not in user-facing alt text.
                existingPrimaryImage.AltText = image.AltText;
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

    private static async Task SeedFacilitiesAndFeesAsync(
        ExploreEgyptDbContext dbContext,
        IReadOnlyDictionary<string, Place> placesByName)
    {
        var existingTypeNames = await dbContext.FacilityTypes
            .Select(item => item.Name)
            .ToListAsync();
        var typeNames = existingTypeNames.ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var (name, description) in FacilityTypes)
        {
            if (typeNames.Add(name))
            {
                dbContext.FacilityTypes.Add(new FacilityType
                {
                    Name = name,
                    Description = description
                });
            }
        }

        await dbContext.SaveChangesAsync();

        var facilityTypes = await dbContext.FacilityTypes.ToListAsync();
        var facilityTypesByName = facilityTypes.ToDictionary(
            item => item.Name,
            item => item.FacilityTypeId,
            StringComparer.OrdinalIgnoreCase);

        var sampleFacilityNames = SampleFacilities.Select(item => item.Name).ToArray();
        var existingFacilities = await dbContext.Facilities
            .Where(item => sampleFacilityNames.Contains(item.Name))
            .ToListAsync();
        var facilitiesByName = existingFacilities
            .GroupBy(item => item.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.OrdinalIgnoreCase);

        foreach (var sample in SampleFacilities)
        {
            if (facilitiesByName.ContainsKey(sample.Name))
            {
                continue;
            }

            if (!facilityTypesByName.TryGetValue(sample.TypeName, out var facilityTypeId))
            {
                throw new InvalidOperationException(
                    $"Cannot seed facility '{sample.Name}' because its facility type is missing.");
            }

            var facility = new Facility
            {
                FacilityId = Guid.NewGuid(),
                FacilityTypeId = facilityTypeId,
                Name = sample.Name,
                Address = sample.Address
            };

            dbContext.Facilities.Add(facility);
            facilitiesByName.Add(sample.Name, facility);
        }

        await dbContext.SaveChangesAsync();

        var placeIds = placesByName.Values.Select(place => place.PlaceId).ToArray();
        var existingPlaceFacilities = await dbContext.PlaceFacilities
            .Where(item => placeIds.Contains(item.PlaceId))
            .Select(item => new { item.PlaceId, item.FacilityId })
            .ToListAsync();
        var placeFacilityKeys = existingPlaceFacilities
            .Select(item => (item.PlaceId, item.FacilityId))
            .ToHashSet();

        foreach (var (placeName, facilityName) in SamplePlaceFacilities)
        {
            if (!placesByName.TryGetValue(placeName, out var place) ||
                !facilitiesByName.TryGetValue(facilityName, out var facility))
            {
                throw new InvalidOperationException(
                    $"Cannot link demo facility '{facilityName}' to place '{placeName}'.");
            }

            if (placeFacilityKeys.Add((place.PlaceId, facility.FacilityId)))
            {
                dbContext.PlaceFacilities.Add(new PlaceFacility
                {
                    PlaceFacilityId = Guid.NewGuid(),
                    PlaceId = place.PlaceId,
                    FacilityId = facility.FacilityId
                });
            }
        }

        var sampleFees = SamplePlaceFees
            .Select(item => (PlaceId: placesByName[item.PlaceName].PlaceId, item.FeeName))
            .ToArray();
        var sampleFeePlaceIds = sampleFees.Select(item => item.PlaceId).Distinct().ToArray();
        var sampleFeeNames = sampleFees.Select(item => item.FeeName).Distinct().ToArray();
        var existingFees = await dbContext.PlaceFees
            .Where(fee => sampleFeePlaceIds.Contains(fee.PlaceId) &&
                sampleFeeNames.Contains(fee.FeeName))
            .ToListAsync();
        var feesByPlaceAndName = existingFees
            .GroupBy(fee => (fee.PlaceId, fee.FeeName))
            .ToDictionary(group => group.Key, group => group.First());

        foreach (var sample in SamplePlaceFees)
        {
            var placeId = placesByName[sample.PlaceName].PlaceId;
            if (!feesByPlaceAndName.TryGetValue((placeId, sample.FeeName), out var fee))
            {
                fee = new PlaceFee
                {
                    PlaceFeeId = Guid.NewGuid(),
                    PlaceId = placeId,
                    FeeName = sample.FeeName
                };
                dbContext.PlaceFees.Add(fee);
                feesByPlaceAndName.Add((placeId, sample.FeeName), fee);
            }

            fee.Amount = sample.Amount;
            fee.Currency = sample.Currency;
            fee.ValidFrom = null;
            fee.ValidTo = null;
            fee.IsActive = true;
        }

        await dbContext.SaveChangesAsync();
    }
}
