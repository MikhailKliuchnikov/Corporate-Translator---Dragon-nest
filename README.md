# Corporate translator - backend

The backend of the application Corporate Translator. Build with ASP.NET 8.0, the backend's current function is to manage all the communication between OpenAI API and frontend. Made with object oriented principals in mind: Models, Services, Prompts and Controllers are separated from each other and are responsible for their own piece of work. Which makes the application scalable in the future as well as it creates cleaner information flow and makes the code cleaner and easier to read.
Right now, in the MVP stage of development, the Backend is more about dynamically flowing data, rather than about databases, user management etc.

Backend provides 3 POST methods:

- /chat - chat with AI
- /voice - recieves a FormData formated request
- /translate - a regular translator

And 2 GET methods:

- /health - Test-request to show that backend is alive
- /capabilities - Sends all the options Corporate Translator provides (languages, tones, features)

While GET methods are mostly static, POST methods are where the dynamic data lives. The flow is:
Controller recieves a request -> invokes it's specific service -> service manages data and invokes OpenAI service -> Controller sends a response back.

ErrorHandlingMiddleware is present to make sure the server does not crash whenever something goes wrong and instead sends a generic description of what did went wrong.

THe backend is deployed to DigitalOcean by the address: [Digital Ocean deployment: ASP.NET backend REST API](https://corporate-translator-backend-3a7cc.ondigitalocean.app/)

The link to the frontend repository: https://github.com/MikhailKliuchnikov/Frontend-Corporate-Translator
The repository contains a vercel-deployment of the page as well. ***README.md in the frontend-repository has the relevant information regarding the fronend. This README is specifically for backend part of the application.
The Backend is not essentially connected specifically to the frontend anyhow, acting as a stateless and independant REST API

In order to start the app: first decide which PORT you will be using.
Whatever PORT number you will decide to use (or use standart, aldreay cors-configured port: "http://localhost:5173")
in appsettings.json you would need to add that PORT to the "AllowedOrigins" as a string.

Afterwards, run in the folder:
dotnet build
dotnet run

Should be working now.