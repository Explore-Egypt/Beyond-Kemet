# Beyond-Kemet — Explore Egypt

**Tourism Discovery and Trip Planning Platform**

Discover places across Egypt, browse tours from verified companies, book departures, plan itineraries, and engage with places and companies — favorites, reviews, fees, and facilities — through a Web API and an MVC frontend.

Repository: [Explore-Egypt/Beyond-Kemet](https://github.com/Explore-Egypt/Beyond-Kemet)

Default branch: `develop` — this is the branch the repository opens on, and the one to review and run.

## Features

- **Auth & Users** — ASP.NET Core Identity + JWT (60-minute default); roles Traveler, Company, and Admin; role policies (`AdminOnly` / `CompanyOnly` / `TravelerOnly`); user management.

- **Places (Catalog)** — Governorates, categories, place search and details, place images, publishing, and hidden gems.

- **Companies & Tours** — Company registration and verification, members, document upload, tours, tour stops, and departures.

- **Booking** — Book a departure with price snapshots; company approve / reject; traveler cancel.

- **Engagement & Place Details** — Facility types, facilities, place facilities, place fees, favorites, place reviews, and company reviews.

- **Planner** — Day-by-day itineraries built from published places. The default planner is rule-based and needs no key or network call; setting `Planner:Ai:ApiKey` registers the OpenRouter provider instead, at startup. If an OpenRouter request fails, there is no automatic switch back to the rule-based planner.

- **MVC Frontend** — Server-side MVC app (cookie authentication) that consumes the API through typed `HttpClient`s.

## Tech stack

| Area | Technology |
| --- | --- |
| Runtime | .NET 10 |
| Backend | ASP.NET Core Web API |
| Frontend | ASP.NET Core MVC |
| Data access | Entity Framework Core 10 |
| Database | SQL Server |
| Authentication | ASP.NET Core Identity · JWT Bearer |
| API documentation | Swagger / OpenAPI |

## Architecture

The solution contains five projects in a layered, feature-sliced design. Services work by feature and use `ExploreEgyptDbContext` directly with manual mapping.

Deliberate choices in this codebase:

- No Repository pattern, AutoMapper, MediatR, or FluentValidation — services use the DbContext directly by design.
- One shared `Result<T>` response shape across the API (see [API response shape](#api-response-shape)), with status codes mapped from the error code: 400 / 403 / 404 / 409.
- Global exception-handling middleware for consistent error responses.
- Slow-query interceptor with a 500 ms threshold.
- Public reads are anonymous where intended; writes require a Bearer token. Fallback authorization protects everything else.

## Project structure

```text
backend/
├── ExploreEgypt.sln
└── src/
    ├── ExploreEgypt.Api            # API controllers, Program.cs, appsettings
    ├── ExploreEgypt.Application    # DTOs, interfaces, feature contracts
    ├── ExploreEgypt.Domain         # Entities, enums
    ├── ExploreEgypt.Infrastructure # EF Core, Identity, services, seeders, migrations
    └── ExploreEgypt.Mvc            # MVC frontend (cookie auth, typed HttpClients)
docs/
├── Presentation/                   # Slide outline of the defense presentation
├── Infographic/                    # One-slide project roadmap (HTML)
├── API.md                          # API and endpoint reference
├── ERD.md                          # Data model, constraints and migrations
└── diagrams/                       # ERD logical model (SVG)
```

## Prerequisites

- .NET 10 SDK
- SQL Server (SQL Server Express works)
- EF Core CLI — only if `dotnet ef` is missing:

  ```powershell
  dotnet tool install --global dotnet-ef
  ```

## Getting started — API

> The API will not start without the required secrets. Keep real values in User Secrets only — never commit them to the repository.

```powershell
cd backend

# 1. Secrets (required)
dotnet user-secrets init --project src/ExploreEgypt.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.\SQLEXPRESS;Database=ExploreEgyptDb;Trusted_Connection=True;TrustServerCertificate=True;" --project src/ExploreEgypt.Api
dotnet user-secrets set "Jwt:Key" "<a long random key, at least 32 characters>" --project src/ExploreEgypt.Api

# Optional: create the first Admin (Development only)
dotnet user-secrets set "BootstrapAdmin:Email" "admin@example.com" --project src/ExploreEgypt.Api
dotnet user-secrets set "BootstrapAdmin:Password" "<password: min 8 chars, digit + upper + lower>" --project src/ExploreEgypt.Api

# 2. Create / update the database (5 migrations)
dotnet ef database update --project src/ExploreEgypt.Infrastructure --startup-project src/ExploreEgypt.Api

# 3. Run (or press F5 in Visual Studio with ExploreEgypt.Api as startup project)
dotnet run --project src/ExploreEgypt.Api
```

In **Development**, reference data (governorates, categories, and 13 published sample places with facilities and fees) is seeded automatically on startup, and Swagger UI is available at `/swagger` on the running address (see the `Now listening on` line in the console).

### Planner configuration

The planner is rule-based by default: no key, no network call, no cost. Setting `Planner:Ai:ApiKey` (User Secrets or an environment variable) switches the registered provider to OpenRouter at startup. If the key is set and an OpenRouter request fails, the request fails; the app does not fall back to the rule-based planner on its own. Configure the key in the API project's User Secrets — never commit a real API key.

## Getting started — MVC frontend

The MVC app is a server-side frontend for the API. It uses cookie authentication and calls the API through typed `HttpClient`s, so no CORS setup is needed for its server-side calls.

1. Start the API first (see above) and note its running address.
2. Point the MVC app's API base address setting to that address in its configuration.
3. Run the MVC project:

   ```powershell
   dotnet run --project src/ExploreEgypt.Mvc
   ```

## Try it

1. Register: `POST /api/auth/register` (Traveler by default).
2. Log in: `POST /api/auth/login` → copy the `token` from the response.
3. Call any protected endpoint with the header `Authorization: Bearer <token>`.
4. Explore the full API in Swagger UI at `/swagger`.

### API response shape

Successful and failed API responses use one shared `Result<T>` shape:

```json
{
  "succeeded": true,
  "message": "Operation completed successfully.",
  "data": {},
  "errors": [],
  "errorCode": 0
}
```

- `succeeded` — whether the operation succeeded.
- `message` — a human-readable message for the operation.
- `data` — the result payload on success.
- `errors` — validation or error messages on failure.
- `errorCode` — the error category (`None`, `Validation`, `NotFound`, `Forbidden`, `Conflict`), mapped to the HTTP status by `ApiControllerBase`: 400 / 404 / 403 / 409.

Authentication endpoints keep their own `AuthResponse` shape.

## Documentation

| Document | What it covers |
| --- | --- |
| [Project documentation (PDF)](https://drive.google.com/file/d/16FV4lxWzfAQ1JrF7bkQ6r_4G93aQG7RW/view) | The complete project documentation: idea and goals, technology choices, architecture, design patterns, domain model and database, API design, security, every feature, testing and setup. Hosted on Google Drive, opens without signing in; external link, not stored in this repository. |
| [`docs/API.md`](docs/API.md) | Endpoint reference for the 112 endpoints served by the API controllers, with routes, access rules and request bodies. |
| [`docs/ERD.md`](docs/ERD.md) | Entity-relationship diagram, relationships, unique constraints and the migration list. |
| [`docs/diagrams/erd-logical-model.svg`](docs/diagrams/erd-logical-model.svg) | ERD logical model diagram (design-time). |
| [`docs/Presentation/OUTLINE.md`](docs/Presentation/OUTLINE.md) | Slide-by-slide outline of the defense presentation (text only; the PowerPoint file is not stored in this repository). |
| [`docs/Infographic/`](docs/Infographic) | One-slide project roadmap infographic (open in a browser). |
| Swagger / OpenAPI | Available at runtime at `/swagger` in Development. |

## Database

- Schema is created by five EF Core migrations in `backend/src/ExploreEgypt.Infrastructure/Persistence/Migrations`.
- Apply them with `dotnet ef database update` (see above), or generate a SQL script with `dotnet ef migrations script`.
- The entity-relationship model, relationships and unique constraints are documented in [`docs/ERD.md`](docs/ERD.md).

## Team

| Member | Contribution |
| --- | --- |
| Ibrahim Saleh | Auth, architecture, team lead |
| Rawan Sheta | Places, MVC frontend |
| Eman Alghrabawy | Engagement & Place Details, API readiness |
| Jolly Ali | Companies & Tours |
| Nour | Booking, slow-query interceptor |

DEPI — Digital Egypt Pioneers Initiative · Track: Full Stack .NET
