# Observability

The backend currently uses custom, privacy-safe usage telemetry stored in PostgreSQL. This is product usage telemetry, not full distributed tracing.

## Usage Telemetry Flow

For each relevant request, the app records safe metadata in a scoped telemetry context. After the response completes, `UsageTelemetryMiddleware` writes a `UsageEvent` record.

Telemetry write failures are logged but do not fail the user request.

## UsageEvent Fields

| Field | Meaning |
| --- | --- |
| `Id` | Database identifier |
| `OccurredAtUtc` | When the request occurred |
| `UserId` | Authenticated Identity user id, when available |
| `IpAddress` | Request IP address |
| `Endpoint` | Logical function name, such as `translate`, `chat`, or `voice` |
| `PromptKey` | Prompt key, when relevant |
| `Client` | Client value, when supplied or known |
| `InputLength` | Text length or total chat message content length |
| `AudioBytes` | Uploaded audio size for voice requests |
| `DurationMs` | Request duration |
| `StatusCode` | HTTP response status code |
| `Succeeded` | Whether the request completed successfully |
| `ErrorCategory` | High-level failure category |
| `OpenAiModel` | Configured chat/translation model |
| `OpenAiAudioModel` | Configured transcription model |

## Privacy Rule

Usage telemetry must not store:

- Full user text.
- Chat message content.
- Uploaded audio content.
- Transcripts.
- OpenAI outputs.
- Custom prompt text.
- Raw OpenAI responses.

Store metadata and lengths only.

## Client Observability Signals

Frontend clients should measure enough safe metadata to understand user-visible performance without storing private content.

Recommended client-side signals:

| Signal | Purpose |
| --- | --- |
| request duration | Shows user-visible latency |
| endpoint | Shows which function is slow or failing |
| prompt key | Shows which prompt paths are used |
| client type | Distinguishes website, browser extension, and desktop usage |
| status code | Separates validation, auth, rate-limit, and server failures |
| user-visible error category | Shows what users actually experience |

Frontend logs must not store:

- Full user text.
- Chat message content.
- Uploaded audio content.
- Transcripts.
- OpenAI outputs.
- Custom prompt text.
- Raw OpenAI responses.

Client timing plus backend `UsageEvents` helps determine whether slowness is coming from the frontend, network, backend, database, or OpenAI.

## Admin Usage API

All admin usage endpoints require the `AdminOnly` policy.

| Method | Endpoint | Purpose |
| --- | --- | --- |
| `GET` | `/admin/usage/summary` | Totals by endpoint with success/failure counts and average duration |
| `GET` | `/admin/usage/prompts` | Counts by prompt key |
| `GET` | `/admin/usage/clients` | Counts by client |
| `GET` | `/admin/usage/errors` | Counts by error category |

Each endpoint accepts optional `from` and `to` query parameters. The default range is the last 7 days. The maximum range is 90 days.

Example:

```http
GET /admin/usage/prompts?from=2026-05-01T00:00:00Z&to=2026-05-23T00:00:00Z
Authorization: Bearer YOUR_ADMIN_ACCESS_TOKEN
```

## Rate Limiting

Current default limits:

| Area | Partition | Limit |
| --- | --- | --- |
| AI endpoints | Authenticated user, falling back to IP | `60/minute` and `1000/day` |
| Voice endpoint | Authenticated user, falling back to IP | `10/minute` and `100/day` |
| Auth endpoints | IP address | `20/minute` |
| Public read endpoints | IP address | `120/minute` |

Rate-limited requests return:

```json
{
  "error": "Rate limit exceeded."
}
```

## Error Categories

Known telemetry error categories include:

- `rate_limited`
- `validation_or_business_error`
- `timeout_or_cancelled`
- `invalid_openai_response`
- `openai_failure`
- `unhandled_error`

## Future OpenTelemetry

OpenTelemetry is still useful for operational observability: traces, metrics, logs, latency investigation, infrastructure dashboards, and correlation across services.

The current `UsageEvents` table should remain useful even if OpenTelemetry is added later, because it answers product questions such as:

- Which prompt keys are used?
- Which clients are active?
- Which endpoints fail most often?
- How long do user-facing AI requests take?

A good future design is to keep `UsageEvents` for product analytics and add OpenTelemetry for infrastructure and request tracing.
