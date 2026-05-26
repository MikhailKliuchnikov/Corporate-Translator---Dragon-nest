# Deployment

This backend needs PostgreSQL, OpenAI configuration, CORS origins, and optional admin seed configuration.

## Required Runtime Configuration

| Key | Purpose | Example |
| --- | --- | --- |
| `ConnectionStrings__DefaultConnection` | PostgreSQL connection | `Host=HOST;Port=5432;Database=DB;Username=USER;Password=PASSWORD` |
| `OpenAI__ApiKey` | OpenAI API key | `OPENAI_API_KEY` |
| `OpenAI__Model` | Translation/chat model | `gpt-4.1-mini` |
| `OpenAI__AudioModel` | Audio transcription model | `whisper-1` |
| `OpenAI__RequestTimeoutSeconds` | Translation/chat timeout | `60` |
| `OpenAI__AudioRequestTimeoutSeconds` | Voice transcription timeout | `120` |
| `AllowedOrigins__0` | First extra CORS origin | `https://example-frontend.app` |
| `Registration__Enabled` | Allow public registration | `true` |
| `Registration__RequireInviteCode` | Require MVP invite code | `true` |
| `Registration__InviteCode` | Invite code for registration | `replace-with-secret-code` |
| `Swagger__Enabled` | Enable Swagger outside Development | `false` |
| `AdminSeed__Enabled` | Enable admin bootstrap | `true` |
| `AdminSeed__Email` | Admin account email | `admin@example.com` |
| `AdminSeed__Password` | First admin password | `replace-with-one-time-secret` |
| `AdminSeed__DisplayName` | Admin display name | `Admin` |

`OpenAI__Model` and `OpenAI__AudioModel` have defaults in code/config, but deployment should still set them explicitly so model changes are intentional.

`OpenAI__RequestTimeoutSeconds` and `OpenAI__AudioRequestTimeoutSeconds` stop slow upstream OpenAI calls from tying up backend requests forever.

## Local Configuration

Local secrets should be placed in ignored `appsettings.Local.json` or local environment variables.

Example local shape:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5433;Database=YOUR_DB;Username=YOUR_USER;Password=YOUR_PASSWORD"
  },
  "OpenAI": {
    "ApiKey": "YOUR_OPENAI_API_KEY",
    "Model": "gpt-4.1-mini",
    "AudioModel": "whisper-1",
    "RequestTimeoutSeconds": 60,
    "AudioRequestTimeoutSeconds": 120
  },
  "AdminSeed": {
    "Enabled": true,
    "Email": "admin@example.com",
    "Password": "replace-with-local-secret",
    "DisplayName": "Admin"
  },
  "Registration": {
    "Enabled": true,
    "RequireInviteCode": false,
    "InviteCode": ""
  },
  "Swagger": {
    "Enabled": true
  }
}
```

Do not commit this file.

## Database Migrations

From the API project folder:

```bash
cd corporate_translator/CorporateTranslator.Api
dotnet ef database update
```

This applies:

- Identity schema.
- Custom `ApplicationUser` fields.
- `UsageEvents` telemetry table.

The configured PostgreSQL role and database must already exist before running migrations.

## First Admin Setup

For the first production deployment:

1. Set `AdminSeed__Enabled=true`.
2. Set `AdminSeed__Email`.
3. Set `AdminSeed__Password` to a strong one-time password.
4. Set `AdminSeed__DisplayName`.
5. Deploy and let the app start.
6. Log in through `/auth/login`.
7. Confirm the account can access `/admin/usage/summary`.
8. Remove `AdminSeed__Password` from deployment secrets.

The app does not reset an existing admin user's password on restart.

## CORS

The backend has built-in defaults for local frontend development and the known frontend deployment. Additional origins can be configured through `AllowedOrigins`.

Origins are normalized by trimming whitespace and trailing slashes. Configure origins without paths:

```text
https://frontend.example.com
```

## Production Security Configuration

For deployed MVP environments:

- Set `Registration__RequireInviteCode=true` to prevent open account farming.
- Store `Registration__InviteCode` as a secret, not in tracked config.
- Treat the invite code as one shared MVP registration secret; rotate it if it leaks.
- Keep `Swagger__Enabled=false` unless Swagger must be exposed for a temporary reason.
- Set real hostnames in `AllowedHosts` instead of relying on `*`.
- Configure the deployment proxy to send `X-Forwarded-For` and `X-Forwarded-Proto`.
- If the host requires explicit proxy trust settings, configure known proxy/network values before relying on IP rate limits.

Current request-size defaults:

| Area | Limit |
| --- | --- |
| Translation text | `20000` characters |
| Custom prompt | `1000` characters |
| Chat messages | `20` messages |
| Chat total content | `12000` characters |
| Voice audio upload | `10 MB` |

Current rate-limit defaults:

| Area | Limit |
| --- | --- |
| Translate/chat | `60/minute`, `1000/day` per authenticated user |
| Voice | `10/minute`, `100/day` per authenticated user |
| Auth | `20/minute` per IP |
| Public reads | `120/minute` per IP |

## Deployment Safety Checklist

- Real OpenAI API key is configured as a secret.
- Real PostgreSQL credentials are configured as secrets.
- `appsettings.Local.json` is not committed.
- Admin seed password is removed after first successful admin login.
- EF migrations have been applied.
- Frontend origin is present in CORS configuration.
- Swagger is disabled in production unless explicitly needed.
- Public registration is invite-code protected for MVP deployments.
- [Production checklist](production-checklist.md) has been completed.
