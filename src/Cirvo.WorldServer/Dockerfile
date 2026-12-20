# syntax=docker/dockerfile:1
# Build context = repository root:  docker build -f src/Cirvo.WorldServer/Dockerfile .
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY global.json Directory.Build.props Directory.Packages.props .editorconfig nuget.config* ./
COPY src/Cirvo.Domain/Cirvo.Domain.csproj src/Cirvo.Domain/
COPY src/Cirvo.Application/Cirvo.Application.csproj src/Cirvo.Application/
COPY src/Cirvo.Infrastructure/Cirvo.Infrastructure.csproj src/Cirvo.Infrastructure/
COPY src/Cirvo.WorldServer/Cirvo.WorldServer.csproj src/Cirvo.WorldServer/
RUN dotnet restore src/Cirvo.WorldServer/Cirvo.WorldServer.csproj
COPY src/ src/
RUN dotnet publish src/Cirvo.WorldServer/Cirvo.WorldServer.csproj -c Release --no-restore -o /app /p:UseAppHost=false

# Chiseled-extra: no shell, no package manager, non-root by default, includes ICU & tzdata.
FROM mcr.microsoft.com/dotnet/aspnet:11.0-resolute-chiseled-extra AS final
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080 DOTNET_EnableDiagnostics=0
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "Cirvo.WorldServer.dll"]
