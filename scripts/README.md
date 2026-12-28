# Deployed API Verification

Use `verify-deployed-api.sh` to verify the deployed backend without a frontend.

Set `BASE_URL` to the deployment. It defaults to `http://localhost:5025`. The API applies database
migrations itself at startup.

```bash
export BASE_URL='https://your-deployment.example.com'
```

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
export ADMIN_EMAIL='YOUR_ADMIN_EMAIL'
export ADMIN_PASSWORD='YOUR_ADMIN_PASSWORD'
./scripts/verify-deployed-api.sh
```

After admin login is confirmed, remove `AdminSeed__Password` from DigitalOcean App Platform or set `AdminSeed__Enabled=false`.
