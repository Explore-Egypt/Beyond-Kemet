# Beyond-Kemet — API Reference

Endpoint reference for the Explore Egypt Web API (`ExploreEgypt.Api`), the backend of Beyond-Kemet.

- **Generated from the code**: every route, verb, access rule and request body below was read from the controllers in `backend/src/ExploreEgypt.Api/Controllers` on `develop` at commit `38825f4` (12 December 2026). 112 endpoints across the API controllers in that folder.
- **Live specification**: in Development the API serves Swagger UI at `/swagger` and the OpenAPI document at `/swagger/v1/swagger.json`. Run the API (see the README) and open `/swagger` for the machine-readable version with full schemas.
- **Base address**: `https://localhost:7064` (or `http://localhost:5081`) with the `https` launch profile. `UseHttpsRedirection` is enabled.

## Authentication

| Item | Value |
| --- | --- |
| Scheme | JWT Bearer (`Authorization: Bearer <token>`) |
| Token source | `POST /api/auth/login` returns `AuthResponse` with the token |
| Token lifetime | 60 minutes by default |
| Revocation | The user's `SecurityStamp` is compared on every authenticated request, so rotating it invalidates existing tokens |
| Default policy | Fallback policy requires an authenticated user on every endpoint that is not marked `[AllowAnonymous]` |
| Role policies | `AdminOnly`, `CompanyOnly`, `TravelerOnly` (roles: `Traveler`, `Company`, `Admin`) |

Access column values in the tables below:

- **Anonymous** — `[AllowAnonymous]`, no token needed.
- **Authenticated** — a valid bearer token, any role.
- **Policy: AdminOnly** — an admin token (`[Authorize(Policy = "AdminOnly")]`).
- **Roles: Admin** — `[Authorize(Roles = "Admin")]`.
- **Authenticated (fallback policy)** — no attribute on the controller; the global fallback policy still requires a token.

## Response shape

All endpoints that return an application result use one shared `Result<T>` object:

```json
{
  "succeeded": true,
  "message": "Operation completed successfully.",
  "data": {},
  "errors": [],
  "errorCode": 0
}
```

`ApiControllerBase.HandleResult` maps `ResultErrorCode` to the HTTP status:

| `errorCode` | HTTP status |
| --- | --- |
| `None` (success) | 200 OK |
| `Validation` | 400 Bad Request |
| `Forbidden` | 403 Forbidden |
| `NotFound` | 404 Not Found |
| `Conflict` | 409 Conflict |

Unhandled exceptions are converted by `ExceptionHandlingMiddleware` into a single error response instead of a stack trace. Authentication endpoints (`/api/auth/*`) return their own `AuthResponse` shape rather than `Result<T>`.

## Conventions

- Route constraints are part of the route: `{id:guid}`, `{placeId:guid}`, `{id:int}`.
- List endpoints that support paging take `page` and `pageSize` query parameters.
- Writes require a bearer token; public reads (catalogue, published tours, public tour details) are anonymous.
- Company document upload and company registration use `multipart/form-data` (`RegisterCompanyForm` + `IFormFile`), not JSON.

## Endpoints
### AuthController

Base route `api/auth` · default access for this controller: Authenticated (fallback policy)

| Method | Endpoint | Access | Body | Purpose |
| --- | --- | --- | --- | --- |
| POST | `/api/auth/register` | Anonymous | `RegisterRequest` | Registers a new traveler account. |
| POST | `/api/auth/login` | Anonymous | `LoginRequest` | Authenticates a user and returns an access token. |
| GET | `/api/auth/me` | Authenticated | — | Gets the profile for the authenticated user. |

### BookingsController

Base route `api` · default access for this controller: Authenticated

| Method | Endpoint | Access | Body | Purpose |
| --- | --- | --- | --- | --- |
| POST | `/api/bookings` | Authenticated | `CreateBookingRequest` | Creates a booking request for the authenticated traveler. |
| GET | `/api/bookings/my` | Authenticated | — | Retrieves all bookings belonging to the authenticated traveler. |
| GET | `/api/company/bookings` | Authenticated | — | Retrieves bookings for tours owned by the signed-in company. |
| PATCH | `/api/company/bookings/{bookingId:guid}/decision` | Authenticated | `BookingDecisionRequest` | Accepts or rejects a booking request on behalf of a company member. |
| PATCH | `/api/bookings/{bookingId:guid}/cancel` | Authenticated | — | Cancels a booking owned by the authenticated traveler. |

### CategoriesController

Base route `api/categories` · default access for this controller: Authenticated (fallback policy)

| Method | Endpoint | Access | Body | Purpose |
| --- | --- | --- | --- | --- |
| GET | `/api/categories` | Anonymous | — | Gets all categories ordered by name. |
| POST | `/api/categories` | Policy: AdminOnly | `CategoryRequest` | Creates a category. Administrator access is required. |
| PUT | `/api/categories/{categoryId:int}` | Policy: AdminOnly | `CategoryRequest` | Updates a category. Administrator access is required. |
| DELETE | `/api/categories/{categoryId:int}` | Policy: AdminOnly | — | Deletes an unused category. Administrator access is required. |

### CompaniesController

Base route `api/companies` · default access for this controller: Authenticated

| Method | Endpoint | Access | Body | Purpose |
| --- | --- | --- | --- | --- |
| POST | `/api/companies/register` | Authenticated | — | Registers a company and uploads its required registration documents. |
| GET | `/api/companies/me` | Authenticated | — | Retrieves the company associated with the current user. |
| GET | `/api/companies/{companyId:guid}` | Authenticated | — | Retrieves a company by its identifier. |
| GET | `/api/companies/management` | Policy: AdminOnly | — | Lists registered companies for administrator review. |
| GET | `/api/companies/management/tours` | Policy: AdminOnly | — | Lists published and unpublished tours for administrator oversight. |
| PUT | `/api/companies/me` | Authenticated | `UpdateCompanyRequest` | Updates company. |
| GET | `/api/companies/me/members` | Authenticated | — | Retrieves the members of the current user’s company. |
| POST | `/api/companies/me/members` | Authenticated | `AddCompanyMemberRequest` | Adds a member to the current user’s company. |
| DELETE | `/api/companies/me/members/{memberId:guid}` | Authenticated | — | Removes member. |
| GET | `/api/companies/{companyId:guid}/documents` | Roles: Admin | — | Retrieves a company’s registration documents for review. |
| GET | `/api/companies/{companyId:guid}/documents/{documentId:guid}/download` | Roles: Admin | — | Downloads a company registration document. |
| PATCH | `/api/companies/{companyId:guid}/review` | Roles: Admin | `ReviewCompanyRequest` | Records an administrator’s company verification decision. |
| POST | `/api/companies/me/tours` | Authenticated | `CreateTourRequest` | Creates tour. |
| GET | `/api/companies/me/tours` | Authenticated | — | Retrieves tours owned by the current user’s company. |
| GET | `/api/companies/tours/published` | Anonymous | — | Retrieves published tours available to users. |
| GET | `/api/companies/tours/{tourId:guid}` | Anonymous | — | Retrieves a tour by its identifier. |
| PUT | `/api/companies/me/tours/{tourId:guid}` | Authenticated | `UpdateTourRequest` | Updates tour. |
| DELETE | `/api/companies/me/tours/{tourId:guid}` | Authenticated | — | Deletes tour. |
| PATCH | `/api/companies/me/tours/{tourId:guid}/publish` | Authenticated | — | Publishes tour. |
| PATCH | `/api/companies/me/tours/{tourId:guid}/unpublish` | Authenticated | — | Unpublishes tour. |
| GET | `/api/companies/tours/{tourId:guid}/stops` | Authenticated | — | Retrieves the places included in a tour. |
| POST | `/api/companies/me/tours/{tourId:guid}/stops` | Authenticated | `AddTourStopRequest` | Adds a place as a stop on a tour. |
| PUT | `/api/companies/me/tours/{tourId:guid}/stops/{stopId:guid}` | Authenticated | `UpdateTourStopRequest` | Updates tour stop. |
| DELETE | `/api/companies/me/tours/{tourId:guid}/stops/{stopId:guid}` | Authenticated | — | Removes tour stop. |
| PUT | `/api/companies/me/tours/{tourId:guid}/stops/reorder` | Authenticated | `ReorderTourStopsRequest` | Changes the order of a tour’s stops. |
| POST | `/api/companies/me/tours/{tourId:guid}/departures` | Authenticated | `CreateDepartureRequest` | Creates departure. |
| GET | `/api/companies/tours/{tourId:guid}/departures` | Authenticated | — | Retrieves departures scheduled for a tour. |
| GET | `/api/companies/departures/{departureId:guid}` | Authenticated | — | Retrieves a departure by its identifier. |
| PUT | `/api/companies/me/departures/{departureId:guid}` | Authenticated | `UpdateDepartureRequest` | Updates departure. |
| PATCH | `/api/companies/me/departures/{departureId:guid}/cancel` | Authenticated | — | Cancels departure. |

### CompanyReviewsController

Base route `api/company-reviews` · default access for this controller: Authenticated

| Method | Endpoint | Access | Body | Purpose |
| --- | --- | --- | --- | --- |
| GET | `/api/company-reviews/api/companies/{companyId:guid}/reviews` | Anonymous | — | — |
| GET | `/api/company-reviews/{id:guid}` | Authenticated | — | — |
| POST | `/api/company-reviews` | Authenticated | `CreateCompanyReviewRequest` | — |
| PUT | `/api/company-reviews/{id:guid}` | Authenticated | `UpdateCompanyReviewRequest` | — |
| DELETE | `/api/company-reviews/{id:guid}` | Authenticated | — | — |
| PATCH | `/api/company-reviews/{id:guid}/status` | Policy: AdminOnly | `UpdateCompanyReviewStatusRequest` | — |

### FacilitiesController

Base route `api/facilities` · default access for this controller: Authenticated

| Method | Endpoint | Access | Body | Purpose |
| --- | --- | --- | --- | --- |
| GET | `/api/facilities` | Authenticated | — | — |
| GET | `/api/facilities/{id:guid}` | Authenticated | — | — |
| POST | `/api/facilities` | Policy: AdminOnly | `CreateFacilityRequest` | — |
| PUT | `/api/facilities/{id:guid}` | Policy: AdminOnly | `UpdateFacilityRequest` | — |
| DELETE | `/api/facilities/{id:guid}` | Policy: AdminOnly | — | — |

### FacilityTypesController

Base route `api/facility-types` · default access for this controller: Authenticated

| Method | Endpoint | Access | Body | Purpose |
| --- | --- | --- | --- | --- |
| GET | `/api/facility-types` | Authenticated | — | — |
| GET | `/api/facility-types/{id:int}` | Authenticated | — | — |
| POST | `/api/facility-types` | Policy: AdminOnly | `CreateFacilityTypeRequest` | — |
| PUT | `/api/facility-types/{id:int}` | Policy: AdminOnly | `UpdateFacilityTypeRequest` | — |
| DELETE | `/api/facility-types/{id:int}` | Policy: AdminOnly | — | — |

### FavoritesController

Base route `api/favorites` · default access for this controller: Authenticated

| Method | Endpoint | Access | Body | Purpose |
| --- | --- | --- | --- | --- |
| GET | `/api/favorites` | Authenticated | — | — |
| POST | `/api/favorites` | Authenticated | `AddFavoriteRequest` | — |
| DELETE | `/api/favorites/{placeId:guid}` | Authenticated | — | — |

### GovernoratesController

Base route `api/governorates` · default access for this controller: Authenticated (fallback policy)

| Method | Endpoint | Access | Body | Purpose |
| --- | --- | --- | --- | --- |
| GET | `/api/governorates` | Anonymous | — | Gets all governorates ordered by name. |
| POST | `/api/governorates` | Policy: AdminOnly | `GovernorateRequest` | Creates a governorate. Administrator access is required. |
| PUT | `/api/governorates/{governorateId:int}` | Policy: AdminOnly | `GovernorateRequest` | Updates a governorate. Administrator access is required. |
| DELETE | `/api/governorates/{governorateId:int}` | Policy: AdminOnly | — | Deletes an unused governorate. Administrator access is required. |

### ItinerariesController

Base route `api/itineraries` · default access for this controller: Authenticated

| Method | Endpoint | Access | Body | Purpose |
| --- | --- | --- | --- | --- |
| POST | `/api/itineraries` | Authenticated | `CreateItineraryRequest` | Creates an itinerary for the authenticated traveler. |
| GET | `/api/itineraries/me` | Authenticated | — | Retrieves the itineraries belonging to the authenticated traveler. |
| GET | `/api/itineraries/{itineraryId:guid}` | Authenticated | — | Retrieves one itinerary for its owner or for an administrator. |
| PUT | `/api/itineraries/{itineraryId:guid}` | Authenticated | `UpdateItineraryRequest` | Replaces an itinerary owned by the authenticated traveler. |
| DELETE | `/api/itineraries/{itineraryId:guid}` | Authenticated | — | Deletes an itinerary owned by the authenticated traveler. |
| POST | `/api/itineraries/generate` | Authenticated | `GenerateItineraryRequest` | Builds a day-by-day plan from published places and saves it. |

### PlaceFacilitiesController

Base route `api/place-facilities` · default access for this controller: Authenticated

| Method | Endpoint | Access | Body | Purpose |
| --- | --- | --- | --- | --- |
| GET | `/api/place-facilities/api/places/{placeId:guid}/facilities` | Authenticated | — | — |
| GET | `/api/place-facilities/{id:guid}` | Authenticated | — | — |
| POST | `/api/place-facilities` | Policy: AdminOnly | `AssignFacilityToPlaceRequest` | — |
| PUT | `/api/place-facilities/{id:guid}` | Policy: AdminOnly | `UpdatePlaceFacilityRequest` | — |
| DELETE | `/api/place-facilities/{id:guid}` | Policy: AdminOnly | — | — |

### PlaceFeeController

Base route `api/place-fees` · default access for this controller: Authenticated

| Method | Endpoint | Access | Body | Purpose |
| --- | --- | --- | --- | --- |
| GET | `/api/place-fees/api/places/{placeId:guid}/fees` | Authenticated | — | — |
| GET | `/api/place-fees/{id:guid}` | Authenticated | — | — |
| POST | `/api/place-fees` | Policy: AdminOnly | `CreatePlaceFeeRequest` | — |
| PUT | `/api/place-fees/{id:guid}` | Policy: AdminOnly | `UpdatePlaceFeeRequest` | — |
| DELETE | `/api/place-fees/{id:guid}` | Policy: AdminOnly | — | — |

### PlaceReviewsController

Base route `api/place-reviews` · default access for this controller: Authenticated

| Method | Endpoint | Access | Body | Purpose |
| --- | --- | --- | --- | --- |
| GET | `/api/place-reviews/api/places/{placeId:guid}/reviews` | Anonymous | — | — |
| GET | `/api/place-reviews/{id:guid}` | Authenticated | — | — |
| POST | `/api/place-reviews` | Authenticated | `CreatePlaceReviewRequest` | — |
| PUT | `/api/place-reviews/{id:guid}` | Authenticated | `UpdatePlaceReviewRequest` | — |
| DELETE | `/api/place-reviews/{id:guid}` | Authenticated | — | — |
| PATCH | `/api/place-reviews/{id:guid}/status` | Policy: AdminOnly | `UpdatePlaceReviewStatusRequest` | — |

### PlaceToursController

Base route `api/places/{placeId:guid}/tours` · default access for this controller: Anonymous

| Method | Endpoint | Access | Body | Purpose |
| --- | --- | --- | --- | --- |
| GET | `/api/places/{placeId:guid}/tours` | Anonymous | — | Gets upcoming published tour departures that include a place and have seats available. |

### PlacesController

Base route `api/places` · default access for this controller: Authenticated (fallback policy)

| Method | Endpoint | Access | Body | Purpose |
| --- | --- | --- | --- | --- |
| GET | `/api/places` | Anonymous | — | Searches published places with optional filters and pagination. |
| GET | `/api/places/management` | Policy: AdminOnly | — | Searches all places for administrators, including unpublished drafts. |
| GET | `/api/places/management/{placeId:guid}` | Policy: AdminOnly | — | Gets editable details for a place, including drafts. |
| GET | `/api/places/management/recently-published` | Policy: AdminOnly | — | Gets the most recently published places for the administrator dashboard. |
| GET | `/api/places/{placeId:guid}` | Anonymous | — | Gets the public details for one published place. |
| POST | `/api/places` | Policy: AdminOnly | `CreatePlaceRequest` | Creates a place draft. Administrator access is required. |
| PUT | `/api/places/{placeId:guid}` | Policy: AdminOnly | `UpdatePlaceRequest` | Updates an existing place without changing its publication state. |
| PATCH | `/api/places/{placeId:guid}/publish` | Policy: AdminOnly | — | Publishes a place so it appears in public catalog queries. |
| PATCH | `/api/places/{placeId:guid}/hide` | Policy: AdminOnly | — | Hides a place from public catalog queries. |
| DELETE | `/api/places/{placeId:guid}` | Policy: AdminOnly | — | Deletes a place that has no dependent user or tour records. |
| POST | `/api/places/{placeId:guid}/images` | Policy: AdminOnly | `AddPlaceImageRequest` | Adds an image URL to an existing place. |
| PUT | `/api/places/{placeId:guid}/images/{placeImageId:guid}` | Policy: AdminOnly | `UpdatePlaceImageRequest` | Updates an image attached to a place. |
| DELETE | `/api/places/{placeId:guid}/images/{placeImageId:guid}` | Policy: AdminOnly | — | Deletes an image attached to a place. |

### PublicTourDetailsController

Base route `api/public/tours/{tourId:guid}` · default access for this controller: Anonymous

| Method | Endpoint | Access | Body | Purpose |
| --- | --- | --- | --- | --- |
| GET | `/api/public/tours/{tourId:guid}/stops` | Anonymous | — | Gets the ordered stops of a published tour. |
| GET | `/api/public/tours/{tourId:guid}/departures` | Anonymous | — | Gets the departure schedule of a published tour. |

### PublicTourSearchController

Base route `api/public/tours` · default access for this controller: Anonymous

| Method | Endpoint | Access | Body | Purpose |
| --- | --- | --- | --- | --- |
| GET | `/api/public/tours/search` | Anonymous | — | Searches future departures by person price, date range, and a governorate on the itinerary. |

### UsersController

Base route `api/users` · default access for this controller: Authenticated

| Method | Endpoint | Access | Body | Purpose |
| --- | --- | --- | --- | --- |
| GET | `/api/users/me` | Authenticated | — | Gets the authenticated user's profile. |
| PUT | `/api/users/me` | Authenticated | `UpdateMyProfileRequest` | Updates the authenticated user's profile. |
| POST | `/api/users/me/change-password` | Authenticated | `ChangeMyPasswordRequest` | Changes the authenticated user's password. |
| GET | `/api/users` | Policy: AdminOnly | — | Searches users and returns a page of results. Admin only. |
| GET | `/api/users/management/traveler-count` | Policy: AdminOnly | — | Counts accounts assigned the Traveler role. Admin only. |
| GET | `/api/users/{userId:guid}` | Policy: AdminOnly | — | Gets a user by identifier. Admin only. |
| PATCH | `/api/users/{userId:guid}/status` | Policy: AdminOnly | `UpdateUserStatusRequest` | Enables or disables a user account. Admin only. |
| PUT | `/api/users/{userId:guid}/roles` | Policy: AdminOnly | `UpdateUserRolesRequest` | Replaces the roles assigned to a user. Admin only. |
