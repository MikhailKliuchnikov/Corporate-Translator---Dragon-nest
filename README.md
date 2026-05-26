# Corporate Translator Backend

Corporate Translator is an ASP.NET Core 8 backend for translating, simplifying, chatting with, and voice-processing corporate text through OpenAI. It exposes a REST API, protects AI endpoints with ASP.NET Core Identity bearer authentication, stores users and usage telemetry in PostgreSQL, and provides admin-only aggregate usage views.

This repository documents the backend only. The frontend is a separate client that consumes this API.

## Quickstart

From the repository root:

```bash
cd corporate_translator/CorporateTranslator.Api
dotnet restore
dotnet build
dotnet ef database update
dotnet run
```

Local secrets belong in the ignored `appsettings.Local.json` file or in environment variables. Do not commit API keys, admin passwords, or real database credentials.

## Documentation

- [Current state](docs/current-state.md)
- [Architecture](docs/architecture.md)
- [Authentication and admin](docs/auth.md)
- [Deployment](docs/deployment.md)
- [Observability](docs/observability.md)
- [API reference](docs/api.md)
- [Frontend integration](docs/frontend-integration.md)
- [Production checklist](docs/production-checklist.md)

## Main Capabilities

- Text translation and prompt-based rewriting.
- Chat endpoint backed by the configured OpenAI model.
- Voice endpoint with audio transcription and simplification flow.
- Prompt capabilities endpoint, including `dark_humour`.
- ASP.NET Core Identity registration/login with bearer tokens.
- Admin-only usage aggregate endpoints.
- Privacy-safe usage telemetry stored in PostgreSQL.
- Rate limits for AI, auth, and public read endpoints.
