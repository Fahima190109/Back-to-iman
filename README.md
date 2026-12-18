# Return to Iman — Web API (.NET 10, Clean Architecture)

Backend for the *Return to Iman* site: people share stories of returning to faith, browse videos and categories.

## Solution layout

```
ReturnToIman.slnx
src/
  ReturnToIman.Domain          Entities (User, Category, Story, Video), business rules. No dependencies.
  ReturnToIman.Application     Use cases (services), DTOs, FluentValidation validators,
                               repository / unit-of-work interfaces. Depends on Domain only.
  ReturnToIman.Infrastructure  EF Core 10 + PostgreSQL (Npgsql), repositories, migrations, seeding.
  ReturnToIman.Api             ASP.NET Core controllers, ProblemDetails error handling,
                               OpenAPI + Scalar UI, CORS, health checks.
tests/
  ReturnToIman.UnitTests       Domain rule tests + service tests on the EF in-memory provider.
```

Dependencies point inward: `Api → Application ← Infrastructure`, `Application → Domain`.

## Run

1. Set your PostgreSQL password in `src/ReturnToIman.Api/appsettings.Development.json`
   (or with user secrets: `dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<conn>" --project src/ReturnToIman.Api`).
2. `dotnet run --project src/ReturnToIman.Api`
   Migrations are applied and default categories are seeded on startup.
3. Open http://localhost:5255/scalar/v1 for interactive API docs.

No database at hand? Use the `in-memory` launch profile:
`dotnet run --project src/ReturnToIman.Api --launch-profile in-memory`

The Angular client from the original repo (`apiUrl: http://localhost:5255/api`) works unchanged; CORS allows `http://localhost:4200`.

## Endpoints

| Area | Endpoints |
|---|---|
| Ping / health | `GET /api/ping`, `GET /health` |
| Categories | `GET /api/categories`, `GET /api/categories/{id}`, `GET /api/categories/slug/{slug}`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| Stories (public) | `GET /api/stories?page&pageSize&categoryId&search`, `GET /api/stories/slug/{slug}` (counts a view), `POST /api/stories` (share your story → Pending) |
| Stories (moderation) | `GET /api/stories/manage?status=Pending`, `GET/PUT/DELETE /api/stories/{id}`, `POST /api/stories/{id}/publish`, `POST /api/stories/{id}/reject` |
| Videos | `GET /api/videos`, `POST /api/videos/{id}/watch`, `GET /api/videos/manage`, `GET/POST/PUT/DELETE /api/videos/{id}` |
| Users | `GET /api/users`, `GET/PUT/DELETE /api/users/{id}`, `POST /api/users` |
| Stats | `GET /api/stats` (numbers for the home page stats bar) |

Errors are RFC 7807 ProblemDetails: 400 (validation / business rule), 404, 409 (duplicate / in use).

## Migrations

```
dotnet tool restore
dotnet ef migrations add <Name> -p src/ReturnToIman.Infrastructure -s src/ReturnToIman.Api -o Persistence/Migrations
```

## Next steps

Authentication/authorization is not wired yet: the `manage`, publish/reject and admin write endpoints are open.
Add ASP.NET Core Identity or JWT and protect them with `[Authorize(Roles = "Admin")]`.
