# Frontend Integration Guide

This guide is for future website, browser extension, and desktop clients that call the Corporate Translator backend.

The backend remains responsible for authentication checks, rate limits, prompt resolution, OpenAI calls, validation, and usage telemetry. Frontends are responsible for secure token storage, efficient user interactions, request cancellation, and user-facing error states.

## Supported Client Types

Use one of these `client` values on `/translate`:

| Client | Use for |
| --- | --- |
| `website` | Web frontend |
| `browser_extension` | Browser extension or add-on |
| `desktop` | Desktop application |

The `client` value helps usage analytics show which products are active. Do not invent new values without updating backend validation first.

## Recommended API Flow

1. Load `/capabilities` and build prompt menus from the backend response.
2. Register or log in the user.
3. Store the returned token data securely for the client type.
4. Send protected requests with `Authorization: Bearer YOUR_ACCESS_TOKEN`.
5. When an access token expires, refresh silently if the client has a valid refresh token flow available.
6. If refresh fails, clear local token state and show the login screen.
7. On logout, clear stored tokens and local user state.

The current backend config uses a 1 hour bearer token lifetime and a 14 day refresh token lifetime. The exact refresh request shape is produced by ASP.NET Core Identity bearer-token authentication; confirm the final client implementation against the running API/Swagger before shipping.

For MVP invite-only registration, the frontend may receive a link like:

```text
https://your-frontend/register?invite=strong-shared-secret
```

Read the `invite` query value and send it as `invite_code` to `/auth/register`.

## Secure Token Storage

| Client | Recommended storage |
| --- | --- |
| Browser extension | Extension storage such as `chrome.storage.local` or the equivalent browser API |
| Desktop app | OS credential storage: macOS Keychain, Windows Credential Manager, Linux Secret Service/libsecret |
| Website | Prefer HTTP-only secure cookies for a production public website if the backend is adapted for cookie auth |

Avoid storing bearer tokens in normal page `localStorage` for production websites. Never expose backend tokens to arbitrary web pages from a browser extension.

## API Calls

### Authenticated Fetch Helper

```js
async function apiFetch(path, options = {}) {
  const token = await tokenStore.getAccessToken();

  const response = await fetch(`${API_BASE_URL}${path}`, {
    ...options,
    headers: {
      ...options.headers,
      Authorization: `Bearer ${token}`
    }
  });

  if (response.status === 401) {
    // Try a silent refresh if implemented. If refresh fails, show login.
    await session.handleUnauthorized();
  }

  return response;
}
```

### Translate

```js
const response = await apiFetch("/translate", {
  method: "POST",
  headers: {
    "Content-Type": "application/json"
  },
  body: JSON.stringify({
    text_input: selectedText,
    prompt: "simplify",
    custom_prompt: "",
    client: "browser_extension"
  })
});
```

### Voice

```js
const form = new FormData();
form.append("audioFile", audioFile);
form.append("prompt", "simplify");
form.append("custom_prompt", "");

const response = await apiFetch("/voice", {
  method: "POST",
  body: form
});
```

Do not manually set `Content-Type` for `FormData`; the browser will set the multipart boundary.

### Capabilities

```js
const response = await fetch(`${API_BASE_URL}/capabilities`);
const capabilities = await response.json();
```

Use `/capabilities` to build prompt menus instead of hardcoding prompt labels forever. It is safe to cache capabilities for a short period because prompt definitions change rarely.

## Client-Side Validation

Validate before sending requests so users get immediate feedback and avoid unnecessary backend/OpenAI calls.

| Field | Rule |
| --- | --- |
| `text_input` | Required, non-whitespace, max 20000 characters |
| `prompt` | Required, non-whitespace, must be a supported prompt key |
| `custom_prompt` | Max 1000 characters |
| `custom_prompt` with `prompt=custom_prompt` | Required and non-whitespace |
| `client` | Optional, but if sent must be `website`, `browser_extension`, or `desktop` |
| `messages` | Required, non-empty, max 20 messages |
| chat total content | Max 12000 characters across all messages |
| chat `role` | Required and non-whitespace |
| chat `content` | Required and non-whitespace |
| `audioFile` | Required for `/voice`, max 10 MB, supported audio type |

Still handle backend validation errors because client validation is only a UX improvement, not a security boundary.

## Error Handling UX

| Status | Meaning | Frontend behavior |
| --- | --- | --- |
| `400` | Validation or business error | Show field-level messages when `errors` exists; otherwise show the `error` message |
| `401` | Missing/expired/invalid auth | Attempt silent refresh once; if it fails, show login |
| `403` | Authenticated but not allowed | Show "not allowed" state; do not retry |
| `429` | Rate limited | Show wait message; do not loop retries |
| `5xx` | Backend or upstream failure | Show temporary failure state and allow manual retry |

Retries should be conservative. Do not retry validation errors, forbidden responses, or rate limits in a tight loop.

## Loading And Cancellation

Long operations are expected when network latency, OpenAI response time, or audio transcription is involved.

Frontends should:

- Show loading state for every AI request.
- Disable duplicate submit buttons while a request is in flight.
- Provide cancellation for long requests where the platform allows it.
- Use `AbortController` when a user closes a popup, changes selection, cancels, or navigates away.
- Discard stale responses if the user starts a newer request before the previous one returns.

Example:

```js
const controller = new AbortController();

const response = await apiFetch("/translate", {
  method: "POST",
  headers: {
    "Content-Type": "application/json"
  },
  body: JSON.stringify(request),
  signal: controller.signal
});

// Later:
controller.abort();
```

## Browser Extension Optimization

Browser extensions should do work on explicit user intent:

- Process selected text after a toolbar click, context-menu click, popup action, or keyboard shortcut.
- Avoid continuously scanning full pages.
- Avoid sending requests on every keystroke.
- Debounce or require explicit submit for large text.
- Keep content scripts small.
- Lazy-load heavier UI logic only when the extension opens.
- Avoid injecting visible UI into every page unless the user asked for it.
- Never expose stored tokens to page scripts.

## Desktop Optimization

Desktop clients should:

- Store tokens in OS credential storage.
- Release large documents, transcripts, and audio buffers after request completion.
- Avoid keeping full request/response histories in memory unless the user explicitly needs history.
- Add cancel buttons for long text/audio requests.
- Show clear network/loading/error states.
- Avoid background polling unless there is a concrete user-facing need.

## Website Optimization

Websites should:

- Use CORS only for known frontend origins.
- Avoid production token storage in normal page `localStorage` if a safer cookie-based auth design is available.
- Handle token expiry without forcing repetitive logins.
- Avoid sending every draft keystroke to the backend.
- Validate locally before submitting.

## Performance Rules For All Clients

- Send only the text or audio the user explicitly wants processed.
- Prefer selected text over whole-page or whole-document processing.
- Keep single text requests at or below 20000 characters.
- Use future chunking for larger documents instead of one huge request.
- Cache `/capabilities` briefly.
- Avoid duplicate requests while one is already running.
- Measure request duration client-side.
- Track endpoint, prompt key, client type, status code, and user-visible error category.
- Do not log full user text, transcripts, audio, custom prompt text, or AI output without a separate privacy design.
- Never expose the OpenAI API key in frontend code.

## What Usually Causes Slowness

For this app, user-visible slowness is most likely to come from:

- Network latency between client and backend.
- OpenAI response time.
- Audio upload size and transcription time.
- Over-aggressive frontend behavior, such as scanning pages or sending too many requests.
- Large text inputs.

The backend middleware and telemetry are lightweight compared with OpenAI calls and audio processing. Use client timings together with backend `UsageEvents` to identify where the delay is happening.
