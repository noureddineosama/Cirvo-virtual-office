# syntax=docker/dockerfile:1
# Build context = repository root:  docker build -f src/Cirvo.Api/Dockerfile .
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY global.json Directory.Build.props Directory.Packages.props .editorconfig nuget.config* ./
COPY src/Cirvo.Domain/Cirvo.Domain.csproj src/Cirvo.Domain/
COPY src/Cirvo.Application/Cirvo.Application.csproj src/Cirvo.Application/
COPY src/Cirvo.Infrastructure/Cirvo.Infrastructure.csproj src/Cirvo.Infrastructure/
COPY src/Cirvo.Api/Cirvo.Api.csproj src/Cirvo.Api/
RUN dotnet restore src/Cirvo.Api/Cirvo.Api.csproj
COPY src/ src/
RUN dotnet publish src/Cirvo.Api/Cirvo.Api.csproj -c Release --no-restore -o /app /p:UseAppHost=false

# Chiseled-extra: no shell, no package manager, non-root by default, includes ICU & tzdata for en/ar localization.
FROM mcr.microsoft.com/dotnet/aspnet:11.0-resolute-chiseled-extra AS final
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080 DOTNET_EnableDiagnostics=0
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "Cirvo.Api.dll"]
