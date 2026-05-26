# Authentication And Admin

The backend uses ASP.NET Core Identity with bearer-token authentication. Users and roles are stored in PostgreSQL.

## Auth Endpoints

| Method | Endpoint | Access | Purpose |
| --- | --- | --- | --- |
| `POST` | `/auth/register` | Public | Create a regular user |
| `POST` | `/auth/login` | Public | Return an Identity bearer token payload |
| `GET` | `/auth/me` | Authenticated | Return the current user |

## Registration

Request:

```json
{
  "email": "user@example.com",
  "password": "ExamplePassword1",
  "display_name": "Example User",
  "invite_code": "optional-mvp-code"
}
```

Rules:

- `email` is required and must be a valid email address.
- `password` is required.
- `display_name` is required, non-whitespace, and at most 100 characters.
- `invite_code` is optional in the request, but deployment config may require it.
- Registered users are regular users by default.
- There is no client-supplied role field.

For deployed MVP environments, registration should require an invite code through:

```bash
Registration__Enabled=true
Registration__RequireInviteCode=true
Registration__InviteCode=replace-with-secret-code
```

Registration failures use a generic response so attackers cannot use registration to reliably confirm whether an email exists.

The MVP invite code is one shared secret for all invited users. If it leaks, rotate it in deployment secrets. Private one-time invite links require a separate invite table and are intentionally deferred.

## Login

Request:

```json
{
  "email": "user@example.com",
  "password": "ExamplePassword1"
}
```

Failed login returns a generic `401` response:

```json
{
  "error": "Invalid email or password."
}
```

Repeated failed password attempts lock the account temporarily. The configured MVP defaults are 5 failed attempts and a 15 minute lockout. Locked login attempts still return the same generic `401` response.

Successful login uses ASP.NET Core Identity bearer tokens. Use the returned access token as:

```http
Authorization: Bearer YOUR_ACCESS_TOKEN
```

## Frontend Session Strategy

Users should not need to log in every time they start a browser extension, desktop app, or website. The frontend should persist session data securely and reuse it until the token state expires or the user logs out.

At a high level:

- The access token is used on protected API calls with `Authorization: Bearer ...`.
- The access token is short-lived, currently configured for 1 hour.
- The refresh token is longer-lived, currently configured for 14 days.
- A client can use refresh behavior to get a new access token without forcing the user through login again.
- If refresh fails, the client should clear stored token state and show login.

The exact refresh request shape is provided by ASP.NET Core Identity bearer-token authentication. Confirm the final frontend implementation against the running API/Swagger before shipping.

Recommended storage depends on client type:

| Client | Storage guidance |
| --- | --- |
| Browser extension | Store tokens in extension storage such as `chrome.storage.local`; never expose tokens to normal page scripts |
| Desktop app | Store tokens in OS credential storage such as macOS Keychain, Windows Credential Manager, or Linux Secret Service/libsecret |
| Website | For a production public website, evaluate HTTP-only secure cookies instead of normal page `localStorage` |

On logout, the frontend should clear stored tokens and local user state. The user can still log in again with their normal password because Identity stores the password hash in PostgreSQL.

## Protected Endpoints

The AI endpoints require authentication:

- `/translate`
- `/api/v1/translate`
- `/chat`
- `/voice`
- `/api/v1/voice`

Unauthenticated requests return `401`.

## Admin Access

Admin usage endpoints require the `AdminOnly` authorization policy. That policy requires the Identity role `Admin`.

There is no public endpoint that can create an admin or grant admin rights. Admin access is created only through server-side seed configuration or manual database/Identity administration.

## Admin Seed

Admin seed configuration is controlled by `AdminSeed`:

```json
{
  "AdminSeed": {
    "Enabled": true,
    "Email": "admin@example.com",
    "Password": "replace-with-local-or-deployment-secret",
    "DisplayName": "Admin"
  }
}
```

Startup behavior:

- If `AdminSeed:Enabled` is not `true`, no admin seed runs.
- The app ensures the `Admin` role exists.
- If the configured admin user does not exist, the app creates it and assigns `Admin`.
- If the configured user already exists, the app does not reset the password.
- If the configured user already exists but is missing `Admin`, the app assigns the role.

For production, provide admin seed values through deployment secrets or environment variables:

```bash
AdminSeed__Enabled=true
AdminSeed__Email=admin@example.com
AdminSeed__Password=replace-with-one-time-secret
AdminSeed__DisplayName=Admin
```

After the first successful admin login in production, remove `AdminSeed__Password` from deployment secrets. You may keep `AdminSeed__Enabled=true` and `AdminSeed__Email=admin@example.com` if you want startup to keep ensuring that account has the `Admin` role.

## Secret Handling

- Do not commit `appsettings.Local.json`.
- Do not commit real passwords, API keys, or connection strings.
- Store local secrets in ignored local config.
- Store deployment secrets in the deployment platform secret manager or environment variables.
- Identity stores passwords as password hashes, not plaintext.
