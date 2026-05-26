# https://hub.docker.com/_/microsoft-dotnet
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Corporate Translator - Dragon nest.sln", "./"]
COPY ["corporate_translator/global.json", "corporate_translator/"]
COPY ["corporate_translator/CorporateTranslator.Api/CorporateTranslator.Api.csproj", "corporate_translator/CorporateTranslator.Api/"]

RUN dotnet restore "corporate_translator/CorporateTranslator.Api/CorporateTranslator.Api.csproj"

COPY . .
RUN dotnet publish "corporate_translator/CorporateTranslator.Api/CorporateTranslator.Api.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:5025
EXPOSE 5025

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CorporateTranslator.Api.dll"]
