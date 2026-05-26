# Current State

This document describes the current backend state for Corporate Translator.

## Implemented

- ASP.NET Core 8 REST API.
- OpenAI-backed text translation, chat, and voice processing.
- Prompt resolver with prepared prompt keys:
  - `simplify`
  - `formal`
  - `clarify`
  - `translate_sv`
  - `translate_en`
  - `dark_humour`
  - `custom_prompt`
- Request validation for translation, voice, chat, register, and login requests.
- Standard model validation response:

```json
{
  "error": "Validation failed.",
  "errors": {
    "text_input": ["text_input is required."]
  }
}
```

- ASP.NET Core Identity with PostgreSQL storage.
- Bearer-token authentication for AI endpoints.
- Admin role policy named `AdminOnly`.
- Local/deployment-only admin bootstrap through `AdminSeed`.
- PostgreSQL migrations for Identity and usage telemetry.
- Rate limiting for AI, auth, and public read endpoints.
- Stricter voice rate limiting and request-size validation.
- Optional invite-code protection for public registration.
- Swagger is enabled in Development and configurable outside Development.
- Privacy-safe usage telemetry stored in `UsageEvents`.
- Admin-only usage aggregate endpoints.
- Swagger with bearer authentication metadata.

## Endpoint Access

| Area | Endpoints | Access |
| --- | --- | --- |
| Health | `/health`, `/api/v1/health` | Public |
| Capabilities | `/capabilities`, `/api/v1/capabilities` | Public |
| Swagger | `/swagger` | Public only when enabled |
| Auth | `/auth/register`, `/auth/login` | Public |
| Current user | `/auth/me` | Authenticated |
| Translation | `/translate`, `/api/v1/translate` | Authenticated |
| Chat | `/chat` | Authenticated |
| Voice | `/voice`, `/api/v1/voice` | Authenticated |
| Admin usage | `/admin/usage/*` | Admin role |

## Local Setup Expectations

- PostgreSQL is available locally.
- The configured database user and database already exist.
- EF migrations are applied with `dotnet ef database update`.
- OpenAI settings are configured locally through ignored local config or environment variables.
- Admin seed values are configured only locally or in deployment secrets.

## Not Implemented Yet

- OAuth login.
- API key authentication.
- Anonymous demo quota for OpenAI-backed endpoints.
- OpenTelemetry traces/metrics/logs.
- Translation history storage.
- Storage of full user text, transcripts, outputs, custom prompts, or raw OpenAI responses in telemetry.
