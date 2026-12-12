# Beyond-Kemet — Data Model and Database

The database is SQL Server, created and versioned by EF Core 10 migrations. This page documents the current model as built: 20 domain entities plus the ASP.NET Core Identity tables.

Source of truth: `backend/src/ExploreEgypt.Domain/Entities` and the EF Core configurations in `backend/src/ExploreEgypt.Infrastructure/Persistence/Configurations`, read on `develop` at commit `38825f4` (12 December 2026). The diagram below is a Mermaid entity-relationship diagram, which GitHub renders directly.

## Entity-relationship diagram

```mermaid

erDiagram
    ApplicationUser {
        Guid Id PK
        string Email
        string UserName
    }
    Booking {
        Guid BookingId PK
        Guid DepartureId FK
        Guid TravelerId FK
        int ParticipantCount
        decimal UnitPriceSnapshot
        decimal TotalPriceSnapshot
        string Currency
        DateTime CreatedAt
    }
    Category {
        int CategoryId PK
        int ParentCategoryId FK
        string Name UK
        string Description
    }
    Company {
        Guid CompanyId PK
        string Name
        string LicenseNumber
        Guid ReviewedByUserId FK
        DateTime ReviewedAt
        DateTime CreatedAt
    }
    CompanyDocument {
        Guid CompanyDocumentId PK
        Guid CompanyId FK
        string OriginalFileName
        string StoredFileName
        string ContentType
        long FileSizeBytes
        DateTime UploadedAt
    }
    CompanyMember {
        Guid CompanyMemberId PK
        Guid CompanyId FK
        Guid UserId FK
        bool IsPrimaryContact
        DateTime JoinedAt
    }
    CompanyReview {
        Guid ReviewId PK
        Guid CompanyId FK
        Guid UserId FK
        int Rating
        string Comment
        string Status
        DateTime CreatedAt
    }
    Departure {
        Guid DepartureId PK
        Guid TourId FK
        DateTime StartAt
        DateTime EndAt
        int Capacity
    }
    Facility {
        Guid FacilityId PK
        int FacilityTypeId FK
        string Name
        string Address
        decimal Latitude
        decimal Longitude
    }
    FacilityType {
        int FacilityTypeId PK
        string Name UK
        string Description
    }
    Favorite {
        Guid UserId PK
        Guid PlaceId PK
        DateTime CreatedAt
    }
    Governorate {
        int GovernorateId PK
        string Name UK
        string Description
    }
    Itinerary {
        Guid ItineraryId PK
        Guid UserId FK
        string Title
        int DurationDays
        string AreaPreference
        decimal Budget
        DateTime CreatedAt
    }
    ItineraryItem {
        Guid ItineraryItemId PK
        Guid ItineraryId FK
        Guid PlaceId FK
        int DayNumber
        int ItemOrder
        string Notes
    }
    Place {
        Guid PlaceId PK
        int GovernorateId FK
        int CategoryId FK
        string Name
        string Description
        string Address
        decimal Latitude
        decimal Longitude
    }
    PlaceFacility {
        Guid PlaceFacilityId PK
        Guid PlaceId FK
        Guid FacilityId FK
        decimal DistanceKm
    }
    PlaceFee {
        Guid PlaceFeeId PK
        Guid PlaceId FK
        string FeeName
        decimal Amount
        string Currency
        DateTime ValidFrom
        DateTime ValidTo
    }
    PlaceImage {
        Guid PlaceImageId PK
        Guid PlaceId FK
        string ImageUrl
        string AltText
        bool IsPrimary
        int DisplayOrder
    }
    PlaceReview {
        Guid ReviewId PK
        Guid PlaceId FK
        Guid UserId FK
        int Rating
        string Comment
        string Status
        DateTime CreatedAt
    }
    Tour {
        Guid TourId PK
        Guid CompanyId FK
        string Title
        string Description
        decimal PricePerPerson
        string Currency
        int DurationDays
    }
    TourStop {
        Guid TourStopId PK
        Guid TourId FK
        Guid PlaceId FK
        int StopOrder
    }

    ApplicationUser ||--o{ Booking : "traveler"
    ApplicationUser ||--o{ Itinerary : "owns"
    ApplicationUser ||--o{ PlaceReview : "writes"
    ApplicationUser ||--o{ CompanyReview : "writes"
    ApplicationUser ||--o{ Favorite : "saves"
    ApplicationUser ||--o{ CompanyMember : "member"
    ApplicationUser ||--o{ Company : "reviews"
    Governorate ||--o{ Place : "contains"
    Category ||--o{ Place : "classifies"
    Category ||--o{ Category : "parent"
    Place ||--o{ PlaceImage : "photos"
    Place ||--o{ PlaceFee : "fees"
    Place ||--o{ PlaceFacility : "facilities"
    Facility ||--o{ PlaceFacility : "listed at"
    FacilityType ||--o{ Facility : "types"
    Place ||--o{ PlaceReview : "reviews"
    Place ||--o{ Favorite : "favorited"
    Place ||--o{ TourStop : "visited at"
    Place ||--o{ ItineraryItem : "planned in"
    Company ||--o{ CompanyMember : "members"
    Company ||--o{ CompanyDocument : "documents"
    Company ||--o{ Tour : "tours"
    Company ||--o{ CompanyReview : "reviews"
    Tour ||--o{ TourStop : "stops"
    Tour ||--o{ Departure : "departures"
    Departure ||--o{ Booking : "bookings"
    Itinerary ||--o{ ItineraryItem : "items"
```

## Tables

| Entity | Table | Primary key | Purpose |
| --- | --- | --- | --- |
| `Governorate` | `Governorates` | `GovernorateId` (int) | Egyptian governorates; a place belongs to one. |
| `Category` | `Categories` | `CategoryId` (int) | Place categories, with an optional parent category (self-reference). |
| `Place` | `Places` | `PlaceId` | A tourist place: description, address, coordinates, hidden-gem flag, publication state and `PublishedAt`. |
| `PlaceImage` | `PlaceImages` | `PlaceImageId` | Photos of a place; at most one primary image per place. |
| `PlaceFee` | `PlaceFees` | `PlaceFeeId` | Entry fees for a place, with an amount, currency and validity window. |
| `FacilityType` | `FacilityTypes` | `FacilityTypeId` | Parking, visitor services, public transport, and so on. |
| `Facility` | `Facilities` | `FacilityId` | A concrete facility near a place, with optional coordinates. |
| `PlaceFacility` | `PlaceFacilities` | `PlaceFacilityId` | Join of a place and a facility, with an optional distance in km. |
| `Favorite` | `Favorites` | (`UserId`, `PlaceId`) | A traveler's saved place (composite key). |
| `PlaceReview` | `PlaceReviews` | `ReviewId` | A traveler's 1-5 rating and comment for a place, with moderation status. |
| `Company` | `Companies` | `CompanyId` | A tour company: licence number, verification status, reviewer and review time. |
| `CompanyMember` | `CompanyMembers` | `CompanyMemberId` | A user's membership in a company; one member is the primary contact. |
| `CompanyDocument` | `CompanyDocuments` | `CompanyDocumentId` | An uploaded registration document (tourism licence or commercial registration). |
| `CompanyReview` | `CompanyReviews` | `ReviewId` | A traveler's 1-5 rating and comment for a company. |
| `Tour` | `Tours` | `TourId` | A company's tour: price per person, duration in days, publication state. |
| `TourStop` | `TourStops` | `TourStopId` | An ordered visit to a catalog place inside a tour. |
| `Departure` | `Departures` | `DepartureId` | A dated, bookable run of a tour with capacity and status. |
| `Booking` | `Bookings` | `BookingId` | A traveler's request for seats on a departure, with price snapshots. |
| `Itinerary` | `Itineraries` | `ItineraryId` | A traveler's generated trip plan: duration in days, optional budget. |
| `ItineraryItem` | `ItineraryItems` | `ItineraryItemId` | A place placed on a specific day and position of an itinerary. |
| `ApplicationUser` | `AspNetUsers` | `Id` | ASP.NET Core Identity user; also the account behind traveler, company and admin roles. |

Identity also creates `AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims`, `AspNetUserLogins`, `AspNetUserTokens` and `AspNetRoleClaims`.

## Relationships

| From | To | Cardinality | Foreign key | On delete |
| --- | --- | --- | --- | --- |
| `Category` | `Category` | one to many (subcategories) | `ParentCategoryId` | Restrict |
| `Governorate` | `Place` | one to many | `GovernorateId` | Restrict |
| `Category` | `Place` | one to many | `CategoryId` | Restrict |
| `Place` | `PlaceImage` | one to many | `PlaceId` | Cascade |
| `Place` | `PlaceFee` | one to many | `PlaceId` | Cascade |
| `Place` | `PlaceFacility` | one to many | `PlaceId` | Cascade |
| `Facility` | `PlaceFacility` | one to many | `FacilityId` | Cascade |
| `FacilityType` | `Facility` | one to many | `FacilityTypeId` | Restrict |
| `Place` | `PlaceReview` | one to many | `PlaceId` | Restrict |
| `ApplicationUser` | `PlaceReview` | one to many | `UserId` | Restrict |
| `Place` | `Favorite` | one to many | `PlaceId` | Cascade |
| `ApplicationUser` | `Favorite` | one to many | `UserId` | Cascade |
| `Company` | `CompanyMember` | one to many | `CompanyId` | Cascade |
| `ApplicationUser` | `CompanyMember` | one to many | `UserId` | Restrict |
| `Company` | `CompanyDocument` | one to many | `CompanyId` | Cascade |
| `Company` | `CompanyReview` | one to many | `CompanyId` | Restrict |
| `ApplicationUser` | `CompanyReview` | one to many | `UserId` | Restrict |
| `ApplicationUser` | `Company` | one to many (reviewer) | `ReviewedByUserId` | Restrict |
| `Company` | `Tour` | one to many | `CompanyId` | Restrict |
| `Tour` | `TourStop` | one to many | `TourId` | Cascade |
| `Place` | `TourStop` | one to many | `PlaceId` | Restrict |
| `Tour` | `Departure` | one to many | `TourId` | Cascade |
| `Departure` | `Booking` | one to many | `DepartureId` | Restrict |
| `ApplicationUser` | `Booking` | one to many (traveler) | `TravelerId` | Restrict |
| `ApplicationUser` | `Itinerary` | one to many | `UserId` | Restrict |
| `Itinerary` | `ItineraryItem` | one to many | `ItineraryId` | Cascade |
| `Place` | `ItineraryItem` | one to many | `PlaceId` | Restrict |

A place referenced by a tour stop, an itinerary item or a review cannot be deleted, because those foreign keys are `Restrict`; its images, fees and facilities are removed with it (`Cascade`).

## Unique constraints and indexes

| Table | Unique on | Notes |
| --- | --- | --- |
| `Governorates` | `Name` | |
| `Categories` | `Name` | |
| `FacilityTypes` | `Name` | |
| `PlaceImages` | `PlaceId` | Filtered unique index, `[IsPrimary] = 1`: at most one primary image per place. |
| `PlaceImages` | — | Index on (`PlaceId`, `DisplayOrder`). |
| `PlaceFacilities` | (`PlaceId`, `FacilityId`) | A facility is attached to a place once. |
| `PlaceReviews` | (`PlaceId`, `UserId`) | One active review per user per place. |
| `CompanyReviews` | (`CompanyId`, `UserId`) | One active review per user per company. |
| `CompanyMembers` | (`CompanyId`, `UserId`) | A user joins a company once; index on `UserId`. |
| `CompanyDocuments` | (`CompanyId`, `DocumentType`) | One document of each type per company. |
| `TourStops` | (`TourId`, `StopOrder`) | Stop order is unique inside a tour. |
| `Departures` | — | Index on (`TourId`, `StartAt`). |
| `Bookings` | — | Index on (`TravelerId`, `CreatedAt`) and (`DepartureId`, `Status`). |
| `ItineraryItems` | (`ItineraryId`, `DayNumber`, `ItemOrder`) | A position inside an itinerary is used once. |
| `Places` | — | Index on (`GovernorateId`, `CategoryId`) and on `IsPublished`. |

## Check constraints

| Constraint | Rule |
| --- | --- |
| `CK_Bookings_PositiveParticipantCount` | `[ParticipantCount] > 0` |
| `CK_Bookings_NonNegativePrices` | `[UnitPriceSnapshot] >= 0 AND [TotalPriceSnapshot] >= 0` |
| `CK_Bookings_TotalPriceSnapshot` | `[TotalPriceSnapshot] = [UnitPriceSnapshot] * [ParticipantCount]` |
| `CK_Bookings_ValidStatus` | `[Status] IN ('Pending', 'Confirmed', 'Rejected', 'Cancelled')` |
| `CK_Categories_NoSelfParent` | `[ParentCategoryId] IS NULL OR [ParentCategoryId] <> [CategoryId]` |
| `CK_Places_CoordinateRange` | `[Latitude] BETWEEN -90 AND 90 AND [Longitude] BETWEEN -180 AND 180` |
| `CK_PlaceFees_NonNegativeAmount` | `[Amount] >= 0` |
| `CK_PlaceFees_ValidDateRange` | `[ValidFrom] IS NULL OR [ValidTo] IS NULL OR [ValidTo] >= [ValidFrom]` |
| `CK_Facilities_CoordinateRange` | Latitude and longitude are both null or both valid |
| `CK_PlaceFacilities_NonNegativeDistance` | `[DistanceKm] IS NULL OR [DistanceKm] >= 0` |
| `CK_PlaceReviews_RatingRange` | `[Rating] BETWEEN 1 AND 5` |
| `CK_CompanyReviews_RatingRange` | `[Rating] BETWEEN 1 AND 5` |
| `CK_Companies_ValidVerificationStatus` | `[VerificationStatus] IN ('Pending', 'Approved', 'Rejected')` |
| `CK_CompanyDocuments_PositiveFileSize` | `[FileSizeBytes] > 0` |
| `CK_CompanyDocuments_ValidDocumentType` | `[DocumentType] IN ('TourismLicense', 'CommercialRegistration')` |
| `CK_Tours_NonNegativePrice` | `[PricePerPerson] >= 0` |
| `CK_Tours_PositiveDurationDays` | `[DurationDays] > 0` |
| `CK_TourStops_PositiveStopOrder` | `[StopOrder] > 0` |
| `CK_Departures_EndAfterStart` | `[EndAt] > [StartAt]` |
| `CK_Departures_PositiveCapacity` | `[Capacity] > 0` |
| `CK_Departures_ValidStatus` | `[Status] IN ('Open', 'Closed', 'Cancelled', 'Completed')` |
| `CK_Itineraries_PositiveDurationDays` | `[DurationDays] > 0` |
| `CK_Itineraries_NonNegativeBudget` | `[Budget] IS NULL OR [Budget] >= 0` |
| `CK_ItineraryItems_PositiveDayAndOrder` | `[DayNumber] > 0 AND [ItemOrder] > 0` |

## Migrations

The schema is created by five EF Core migrations in `backend/src/ExploreEgypt.Infrastructure/Persistence/Migrations`:

| Order | Migration | What it adds |
| --- | --- | --- |
| 1 | `20261121094338_InitialIdentitySchema` | Identity tables and the user model. |
| 2 | `20261122120955_DomainModelAndUserAuditFields` | Catalog, marketplace, booking and engagement tables, plus user audit fields. |
| 3 | `20261203215224_AddCompanyReviews` | Company reviews. |
| 4 | `20261206133923_AddCompanyDocuments` | Company registration documents. |
| 5 | `20261211193912_TrackPlacePublicationTime` | `Places.PublishedAt`, set when a place is published. |

Apply them with:

```powershell
dotnet ef database update --project src/ExploreEgypt.Infrastructure --startup-project src/ExploreEgypt.Api
```

To hand in a plain SQL script instead, run `dotnet ef migrations script --project src/ExploreEgypt.Infrastructure --startup-project src/ExploreEgypt.Api --output schema.sql`.

## Seeding

In Development the API seeds reference data on startup (`CatalogReferenceDataSeeder`): governorates, categories, facility types, 13 published sample places with images, facilities and demo entry fees, and the Identity roles. Production does not seed sample data.

## Additional diagram

`docs/diagrams/erd-logical-model.svg` (and its PNG preview) is the logical-model diagram produced during system analysis. It was drawn before `CompanyReviews` and `CompanyDocuments` were added, so it covers 19 of the 20 domain entities; the Mermaid diagram above is the current model.
