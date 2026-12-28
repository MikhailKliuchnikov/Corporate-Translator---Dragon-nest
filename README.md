# Corporate Translator: backend

The REST API behind Corporate Translator, a tool that rewrites text between corporate jargon and
plain language, with translation, voice input and chat. Built with ASP.NET Core 8, PostgreSQL and
the OpenAI API. The OpenAI key stays on the server and never reaches a client.

This is version 2. It serves three
[clients](https://github.com/MikhailKliuchnikov/corporate-translator-clients): a web app, a Chrome
extension and a desktop app.
Version 1 was a stateless API without accounts, used by
[corporate-translator-frontend](https://github.com/MikhailKliuchnikov/corporate-translator-frontend).
That frontend does not work with version 2: the request format changed and the AI endpoints now
require login.

## What it does

- **Rewriting:** simplify, make formal, clarify, translate to Swedish or English, dark humour, or a
  custom instruction.
- **Voice:** transcribes an audio file, then rewrites the text.
- **Chat:** multi-turn chat with the assistant.
- **Accounts:** ASP.NET Core Identity with JWTs, Google sign-in, lockout after 5 failed logins and
  optional invite codes.
- **Rate limits:** per user for AI calls, per IP address for login and public endpoints.
- **Usage statistics for admins:** endpoint, prompt, client, duration, errors, user and IP address.
  The text and audio themselves are not stored.

## Endpoints

| Method | Path | Access |
|---|---|---|
| POST | `/auth/register`, `/auth/login`, `/auth/google`, `/auth/logout` | Public |
| GET | `/auth/me` | Logged in |
| POST | `/translate`, `/voice`, `/chat` | Logged in |
| GET | `/admin/usage/summary`, `/prompts`, `/clients`, `/errors` (all under `/admin/usage`) | Admin |
| GET | `/health`, `/capabilities` | Public |

In development, Swagger UI at `/swagger` documents every request and response.

## Run it locally

Requires the .NET 8 SDK, PostgreSQL and an OpenAI API key.

```sh
cd corporate_translator/CorporateTranslator.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=corporate_translator;Username=<user>;Password=<password>"
dotnet user-secrets set "Jwt:Secret" "$(openssl rand -base64 48)"
dotnet user-secrets set "OpenAI:ApiKey" "<your key>"
dotnet run
```

The app creates and updates its database tables at startup. It refuses to start without a
`Jwt:Secret` of at least 32 bytes.

Optional settings:

| Setting | Purpose |
|---|---|
| `Google:ClientId` | Turns on Google sign-in. Only tokens issued to this client ID are accepted. |
| `Registration:RequireInviteCode`, `Registration:InviteCode` | Limits sign-up to people with the code |
| `AdminSeed:Enabled`, `AdminSeed:Email`, `AdminSeed:Password` | Creates the first admin at startup |
| `AllowedOrigins` | Extra browser origins allowed by CORS |

In a deployment, set the same values as environment variables, with `__` instead of `:`
(for example `Jwt__Secret`).

## Tests

```sh
dotnet test corporate_translator/CorporateTranslator.Api.Tests
```

The tests run the whole API in memory with a fake OpenAI service, so they need no database or key.

## Status

Built March–June 2026 and deployed to DigitalOcean App Platform. The deployment is shut down now;
the code is kept as a portfolio piece.
