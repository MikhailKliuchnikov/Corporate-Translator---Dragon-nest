# Production Checklist

Use this checklist before pushing or deploying the backend.

## Repository

- Confirm generated publish output is not tracked:

```bash
git ls-files | rg published
```

The command should return no files.

- Confirm local secret files are not tracked:

```bash
git ls-files | rg 'appsettings.Local|\\.env|local.env'
```

The command should return no real secret files.

## Required Secrets And Configuration

Set these in the deployment platform secret/environment manager:

```bash
ConnectionStrings__DefaultConnection=Host=HOST;Port=5432;Database=DB;Username=USER;Password=PASSWORD
OpenAI__ApiKey=OPENAI_API_KEY
OpenAI__Model=gpt-4.1-mini
OpenAI__AudioModel=whisper-1
OpenAI__RequestTimeoutSeconds=60
OpenAI__AudioRequestTimeoutSeconds=120
Registration__Enabled=true
Registration__RequireInviteCode=true
Registration__InviteCode=strong-shared-secret
Swagger__Enabled=false
AllowedHosts=your-backend-domain
AllowedOrigins__0=https://your-frontend-domain
```

Do not put real values in tracked config files.

## Invite-Code Registration

MVP registration uses one shared invite code:

```text
https://your-frontend/register?invite=strong-shared-secret
```

The frontend sends the invite value as `invite_code` in `/auth/register`.

If the shared code leaks, rotate it by changing `Registration__InviteCode`. Per-user one-time invite links are not implemented yet.

## First Admin

For the first deploy only:

```bash
AdminSeed__Enabled=true
AdminSeed__Email=admin@example.com
AdminSeed__Password=replace-with-one-time-secret
AdminSeed__DisplayName=Admin
```

After the first successful admin login, remove `AdminSeed__Password` from deployment secrets.

## Database

Apply migrations before or during deployment:

```bash
cd corporate_translator/CorporateTranslator.Api
dotnet ef database update
```

The PostgreSQL database and role must already exist.

## Proxy And HTTPS

- Ensure the platform sends `X-Forwarded-For` and `X-Forwarded-Proto`.
- Verify rate limiting sees the real client IP in staging.
- If the platform has stable proxy IPs or networks, configure trusted proxies/networks before relying on forwarded headers.
- Production traffic should use HTTPS.

## Smoke Tests

After deploy:

- `GET /health` returns `200`.
- `GET /capabilities` returns prompt keys.
- `GET /swagger/index.html` returns `404` when `Swagger__Enabled=false`.
- Registration without invite code fails.
- Registration with invite code succeeds.
- Login returns an access token.
- Authenticated `/translate` succeeds.
- Authenticated `/chat` succeeds.
- Authenticated `/voice` succeeds with a small supported audio file.
- Admin can call `/admin/usage/summary`.
- An unexpected browser origin does not receive CORS allow headers.

## Final Safety Check

- No real OpenAI key in git.
- No real database password in git.
- No real admin password in git.
- No tracked `published/` output.
- Invite code is stored as a secret.
- Swagger is disabled in production.
