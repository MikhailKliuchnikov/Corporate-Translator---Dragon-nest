# Deployed API Verification

Use `verify-deployed-api.sh` to verify the deployed backend without a frontend.

Target deployment:

```text
https://corporate-translator-api-78jch.ondigitalocean.app
```

## Apply Migrations First

Run migrations before testing auth, admin, or telemetry. If DigitalOcean blocks your local machine, temporarily add your current IP to the database trusted sources.

From the API project:

```bash
cd corporate_translator/CorporateTranslator.Api
export ConnectionStrings__DefaultConnection='Host=mishas-dbs-do-user-35635535-0.k.db.ondigitalocean.com;Port=25060;Database=defaultdb;Username=doadmin;Password=YOUR_DB_PASSWORD;SSL Mode=Require;Trust Server Certificate=true'
dotnet ef database update
```

After migrations, remove your IP from trusted sources unless you still need direct DB access.

## Run Cheap Checks

From the repository root:

```bash
export TEST_EMAIL='deploy-test@example.com'
export TEST_PASSWORD='ExamplePassword1'
export INVITE_CODE='YOUR_INVITE_CODE'
./scripts/verify-deployed-api.sh
```

This verifies `/health`, `/capabilities`, token protection, registration, login, and `/auth/me`.

## Run Minimal AI Checks

This performs real OpenAI-backed calls, so keep inputs short:

```bash
export RUN_AI_CHECKS=true
./scripts/verify-deployed-api.sh
```

## Run Voice Check

Use one very short supported audio file:

```bash
export RUN_AI_CHECKS=true
export RUN_VOICE_CHECK=true
export VOICE_FILE='/path/to/short-audio.m4a'
./scripts/verify-deployed-api.sh
```

## Run Admin/Telemetry Checks

After the admin seed account exists:

```bash
export ADMIN_EMAIL='translator_admin@admin.com'
export ADMIN_PASSWORD='YOUR_ADMIN_PASSWORD'
./scripts/verify-deployed-api.sh
```

After admin login is confirmed, remove `AdminSeed__Password` from DigitalOcean App Platform or set `AdminSeed__Enabled=false`.
