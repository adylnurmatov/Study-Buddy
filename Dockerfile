# ─── Stage 1: Build ───────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY StudyBuddy.sln ./
COPY src/StudyBuddy.Domain/StudyBuddy.Domain.csproj                 src/StudyBuddy.Domain/
COPY src/StudyBuddy.Application/StudyBuddy.Application.csproj       src/StudyBuddy.Application/
COPY src/StudyBuddy.Infrastructure/StudyBuddy.Infrastructure.csproj src/StudyBuddy.Infrastructure/
COPY src/StudyBuddy.API/StudyBuddy.API.csproj                       src/StudyBuddy.API/

RUN dotnet restore StudyBuddy.sln

COPY . .

WORKDIR /src/src/StudyBuddy.API
RUN dotnet publish -c Release -o /app/publish --no-restore

# ─── Stage 2: Runtime ─────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

RUN addgroup --system appgroup \
 && adduser  --system --ingroup appgroup appuser \
 && mkdir -p /app/logs \
 && chown -R appuser:appgroup /app

COPY --from=build --chown=appuser:appgroup /app/publish .

USER appuser

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Docker
ENV DOTNET_RUNNING_IN_CONTAINER=true

EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=10s --start-period=60s --retries=3 \
    CMD curl --fail http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "StudyBuddy.API.dll"]
