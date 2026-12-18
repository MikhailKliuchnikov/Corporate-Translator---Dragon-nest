# Corporate Translator: backend

The REST API behind Corporate Translator, a tool that turns everyday text into polished corporate
language (and back), with voice input and a chat mode. Built with ASP.NET Core 8. The API is
stateless: it validates requests, builds the prompts and talks to the OpenAI API, so the key never
reaches the browser.

Frontend: [Frontend-Corporate-Translator](https://github.com/MikhailKliuchnikov/Frontend-Corporate-Translator)

## Endpoints

| Method | Path | What it does |
|---|---|---|
| POST | `/translate` | Translates text into the chosen language and tone |
| POST | `/voice` | Takes an audio recording (`multipart/form-data`), transcribes and translates it |
| POST | `/chat` | Multi-turn chat with the assistant |
| GET | `/capabilities` | The languages, tones and features the app offers |
| GET | `/health` | Liveness check |

## Structure

Controllers, services, models and prompts are kept apart, each with one job:

```text
Controller → its service (Translation, Voice, Chat) → OpenAiService → response
```

- `Prompts/PromptTemplates.cs` holds every prompt in one place.
- `Middleware/ErrorHandlingMiddleware.cs` turns unexpected errors into a generic error response
  instead of a crash or a stack trace.
- Services sit behind interfaces, so they can be swapped or faked in tests.

## Run it locally

Requires the .NET 8 SDK and an OpenAI API key.

```sh
cd corporate_translator/CorporateTranslator.Api
dotnet user-secrets set "OpenAI:ApiKey" "<your key>"
dotnet run
```

The frontend's dev server (`http://localhost:5173`) is already allowed by CORS. To allow another
origin, add it to `AllowedOrigins` in `appsettings.json`.

With Docker, pass the key as an environment variable:

```sh
docker build -t corporate-translator-api .
docker run -p 5025:5025 -e OpenAI__ApiKey=<your key> corporate-translator-api
```

## Status

Built March–June 2026 and deployed to DigitalOcean App Platform. The deployment is shut down now;
the code is kept as a portfolio piece.
