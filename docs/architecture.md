# Architecture

The backend is organized around controllers, services, prompt resolution, OpenAI access, Identity persistence, validation, rate limiting, and usage telemetry.

## Request Flow

For AI endpoints, the normal flow is:

```text
HTTP request
-> controller
-> request validation
-> service
-> prompt resolver
-> OpenAI service
-> response DTO
-> HTTP response
```

Controllers are thin. They validate request binding, enrich usage telemetry with safe metadata, and call the relevant service. Business behavior lives in services.

## Frontend Boundary

The backend owns:

- Authentication validation.
- Authorization policies.
- Rate limiting.
- Request validation as the security boundary.
- Prompt resolution.
- OpenAI calls.
- Privacy-safe usage telemetry.
- Admin usage aggregates.

Frontend clients own:

- Secure token storage.
- Login/logout UI state.
- Silent refresh behavior where supported.
- Prompt menu rendering from `/capabilities`.
- Selecting the user input to process.
- Client-side validation for faster feedback.
- Debouncing and request cancellation.
- User-facing loading, error, and retry states.
- Avoiding unnecessary background work.

## Main Modules

| Module | Responsibility |
| --- | --- |
| `Controllers` | HTTP routes and response shaping |
| `Services/Translation` | Translation request orchestration |
| `Services/Chat` | Chat request orchestration |
| `Services/Voice` | Audio transcription plus translation flow |
| `Services/OpenAI` | OpenAI client calls and model configuration |
| `Services/Prompts` | Prompt key validation and prompt templates |
| `Validation` | Shared request validation attributes/constants |
| `Data` | EF Core DbContext, migrations, design-time factory |
| `Models/Auth` | Identity user model |
| `Models/Telemetry` | Usage telemetry entity |
| `Telemetry` | Per-request telemetry context and persistence |
| `RateLimiting` | Rate-limit policy names and partition keys |
| `Middleware` | Error handling and usage telemetry recording |

## Middleware Order

The application configures the request pipeline in this order:

```text
HTTPS redirection
Routing
CORS
Authentication
Usage telemetry middleware
Error handling middleware
Swagger
Swagger UI
Rate limiter
Authorization
Controllers
```

Usage telemetry wraps the later request execution and persists a `UsageEvent` after the response completes. Telemetry persistence failures are logged but do not fail the user request.

## PostgreSQL And Identity

PostgreSQL is used for:

- ASP.NET Core Identity users, roles, claims, logins, and tokens.
- Application users through `ApplicationUser`.
- Privacy-safe usage telemetry through `UsageEvent`.

`ApplicationUser` extends the standard Identity user with:

- `DisplayName`
- `CreatedAtUtc`
- `UpdatedAtUtc`
- `LastLoginAtUtc`

OAuth is not implemented yet, but the standard Identity schema keeps the future path open through external login tables.

## Configuration Model

The main configuration sections are:

| Section | Purpose |
| --- | --- |
| `ConnectionStrings:DefaultConnection` | PostgreSQL connection string |
| `OpenAI:ApiKey` | OpenAI API key |
| `OpenAI:Model` | Chat and translation model, default `gpt-4.1-mini` |
| `OpenAI:AudioModel` | Audio transcription model, default `whisper-1` |
| `RateLimiting` | AI, auth, and public endpoint limits |
| `AdminSeed` | Local/deployment-only admin bootstrap |
| `Registration` | Public registration and invite-code controls |
| `Swagger` | Production Swagger exposure switch |
| `AllowedOrigins` | Additional CORS origins |

The app also reads optional `appsettings.Local.json`. That file is for local secrets and must remain ignored by git.
