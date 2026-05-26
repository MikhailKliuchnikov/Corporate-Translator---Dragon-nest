# API Reference

Examples in this document use local relative paths and placeholder tokens.

## Frontend Calling Rules

- Use `/capabilities` to build prompt menus instead of hardcoding prompt labels permanently.
- Send `Authorization: Bearer YOUR_ACCESS_TOKEN` on every protected request.
- Send the correct `client` value on `/translate`: `website`, `browser_extension`, or `desktop`.
- Validate input client-side before sending, but still handle backend validation errors.
- Treat `401` as an auth/session problem, `403` as a permission problem, and `429` as a wait-and-try-later state.
- Do not retry `400`, `403`, or `429` responses in a tight loop.
- Never expose the OpenAI API key in frontend code.

## Access Overview

| Access | Endpoints |
| --- | --- |
| Public | `/health`, `/api/v1/health`, `/capabilities`, `/api/v1/capabilities` |
| Conditionally public | `/swagger` when enabled by environment/config |
| Public auth | `/auth/register`, `/auth/login` |
| Authenticated | `/auth/me`, `/translate`, `/api/v1/translate`, `/chat`, `/voice`, `/api/v1/voice` |
| Admin | `/admin/usage/summary`, `/admin/usage/prompts`, `/admin/usage/clients`, `/admin/usage/errors` |

## Authentication

### Register

```http
POST /auth/register
Content-Type: application/json
```

```json
{
  "email": "user@example.com",
  "password": "ExamplePassword1",
  "display_name": "Example User",
  "invite_code": "optional-mvp-code"
}
```

`invite_code` is optional by request shape, but deployments may require it through `Registration:RequireInviteCode`.

For MVP, the invite is one shared secret code. A frontend may place it in a link such as:

```text
https://your-frontend/register?invite=strong-shared-secret
```

The frontend should read the `invite` value and send it as `invite_code`. Per-user one-time invite links are not implemented yet.

Successful response: `201 Created`

```json
{
  "id": "USER_ID",
  "email": "user@example.com",
  "display_name": "Example User"
}
```

### Login

```http
POST /auth/login
Content-Type: application/json
```

```json
{
  "email": "user@example.com",
  "password": "ExamplePassword1"
}
```

Successful response: `200 OK`

The response is produced by ASP.NET Core Identity bearer tokens and includes an access token. Use it in later requests:

```http
Authorization: Bearer YOUR_ACCESS_TOKEN
```

### Current User

```http
GET /auth/me
Authorization: Bearer YOUR_ACCESS_TOKEN
```

```json
{
  "id": "USER_ID",
  "email": "user@example.com",
  "display_name": "Example User"
}
```

## Capabilities

```http
GET /capabilities
```

Returns the supported prompt capabilities. Current prompt keys include:

- `simplify`
- `formal`
- `clarify`
- `translate_sv`
- `translate_en`
- `dark_humour`
- `custom_prompt`

## Translate

```http
POST /translate
Authorization: Bearer YOUR_ACCESS_TOKEN
Content-Type: application/json
```

```json
{
  "text_input": "We need to leverage cross-functional synergies.",
  "prompt": "simplify",
  "custom_prompt": "",
  "client": "website"
}
```

Allowed `client` values:

- `website`
- `browser_extension`
- `desktop`

Example by frontend type:

```json
{ "client": "website" }
```

```json
{ "client": "browser_extension" }
```

```json
{ "client": "desktop" }
```

For custom prompts:

```json
{
  "text_input": "We need to leverage cross-functional synergies.",
  "prompt": "custom_prompt",
  "custom_prompt": "Make this warmer and easier to understand.",
  "client": "website"
}
```

When a prepared prompt other than `custom_prompt` is selected, the backend ignores and clears `custom_prompt`.

Example response:

```json
{
  "given_input": "We need to leverage cross-functional synergies.",
  "prompt": "simplify",
  "custom_prompt": "",
  "output": "We need teams to work together better.",
  "error": null,
  "warnings": [],
  "confidence": "high"
}
```

Validation limits:

- `text_input` is required, non-whitespace, and at most 20000 characters.
- `prompt` is required and non-whitespace.
- `custom_prompt` is at most 1000 characters.
- `custom_prompt` is required when `prompt` is `custom_prompt`.
- `client` is optional, but if supplied it must be non-whitespace and one of the allowed values.

`20000` characters is the MVP limit for long emails and letters. Larger documents should later be handled by chunking instead of a single request.

## Chat

```http
POST /chat
Authorization: Bearer YOUR_ACCESS_TOKEN
Content-Type: application/json
```

```json
{
  "messages": [
    {
      "role": "user",
      "content": "Make this sentence easier to understand."
    }
  ]
}
```

Rules:

- `messages` is required and must contain at least one message.
- `messages` must contain at most 20 messages.
- Total message content must be at most 12000 characters.
- Each message `role` is required and non-whitespace.
- Each message `content` is required and non-whitespace.

## Voice

```http
POST /voice
Authorization: Bearer YOUR_ACCESS_TOKEN
Content-Type: multipart/form-data
```

Form fields:

| Field | Required | Description |
| --- | --- | --- |
| `audioFile` | Yes | Uploaded audio file |
| `prompt` | Yes | Prompt key |
| `custom_prompt` | Only for `custom_prompt` | Custom instruction |

Voice upload rules:

- `audioFile` must be at most 10 MB.
- Supported audio types/extensions include MP3, WAV, MP4/M4A, WEBM, and OGG.

Example response:

```json
{
  "transcript": "Original transcript text.",
  "prompt": "simplify",
  "custom_prompt": "",
  "translatedText": "Simplified output text.",
  "error": null,
  "warnings": [],
  "confidence": "high"
}
```

## Admin Usage

Admin usage endpoints require an admin bearer token.

```http
GET /admin/usage/summary
Authorization: Bearer YOUR_ADMIN_ACCESS_TOKEN
```

Example response:

```json
{
  "from": "2026-05-16T00:00:00Z",
  "to": "2026-05-23T00:00:00Z",
  "items": [
    {
      "endpoint": "translate",
      "total": 10,
      "succeeded": 9,
      "failed": 1,
      "average_duration_ms": 1200
    }
  ]
}
```

Other aggregate endpoints:

- `/admin/usage/prompts`
- `/admin/usage/clients`
- `/admin/usage/errors`

Each accepts optional `from` and `to` query parameters. The default range is the last 7 days. The maximum range is 90 days.

## Error Shapes

### Validation `400`

```json
{
  "error": "Validation failed.",
  "errors": {
    "text_input": ["text_input is required."]
  }
}
```

### Business `400`

```json
{
  "error": "Unsupported prompt: unknown_prompt"
}
```

### Unauthenticated `401`

Returned when a protected endpoint is called without a valid bearer token.

### Forbidden `403`

Returned when an authenticated non-admin user calls an admin endpoint.

### Rate Limit `429`

```json
{
  "error": "Rate limit exceeded."
}
```

Frontend behavior:

- Show a wait message.
- Avoid automatic retry loops.
- Let the user retry manually after a short delay.

### Backend Or OpenAI Failure

Backend or upstream OpenAI failures may appear as `5xx` responses or generic error messages depending on where the failure occurred.

Frontend behavior:

- Show a temporary failure state.
- Keep the user's input available so they can retry.
- Allow manual retry.
- Avoid logging full user text, audio, transcripts, custom prompt text, or AI output.
