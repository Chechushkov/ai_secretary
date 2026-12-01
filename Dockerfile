# Multi-stage build для Secretary.Host.
# Контекст сборки — корень репозитория: docker build -t secretary-host:local .

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Сначала проекты, чтобы layer-кэш зависимостей срабатывал чаще.
COPY Directory.Build.props Directory.Packages.props Secretary.sln ./
COPY src/ ./src/
COPY tests/ ./tests/

RUN dotnet restore src/Secretary.Host/Secretary.Host.csproj
RUN dotnet publish src/Secretary.Host/Secretary.Host.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# curl нужен для healthcheck в docker-compose.
USER root
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish ./

# Не-root запуск.
RUN useradd --uid 10001 --create-home appuser
USER appuser

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Secretary.Host.dll"]
